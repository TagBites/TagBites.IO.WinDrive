using System.Runtime.InteropServices;
using DokanNet;
using DokanNet.Logging;

namespace TagBites.IO;

/// <summary>
/// Mounts a Windows drive backed by a directory in any file system.
/// </summary>
[PublicAPI]
public sealed class WinDrive : IDisposable
{
    private readonly DirectoryLink _directory;
    private Dokan? _dokan;
    private DokanInstance? _dokanInstance;

    /// <summary>
    /// Gets or sets the name of the drive.
    /// </summary>
    public string? Name { get; set; }
    /// <summary>
    /// Gets or sets the mount point, either a drive letter such as <c>V:\</c> or a folder path such as <c>C:\MyDrive</c> on an NTFS partition.
    /// </summary>
    /// <remarks>The letter <c>V</c> is used when it is free, otherwise the first free letter counting down from <c>Z</c>.</remarks>
    public string? MountPoint { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the drive is read-only.
    /// </summary>
    public bool IsReadOnly { get; set; }
    /// <summary>
    /// Gets or sets a value indicating whether a single thread processes all events.
    /// </summary>
    /// <remarks>A single thread easily becomes a bottleneck. Default: <c>false</c>.</remarks>
    public bool IsSingleThread { get; set; }
    /// <summary>
    /// Gets or sets a value indicating whether the drive is mounted as a network drive.
    /// </summary>
    public bool IsNetworkDrive { get; set; }

    /// <summary>
    /// Provides a set of files blocked by the file system.
    /// </summary>
    public WinDriveAccessDenyFileCollection AccessDenyFiles { get; } = [];
    /// <summary>
    /// Provides a set of processes blocked by the file system.
    /// </summary>
    public WinDriveAccessDenyProcessCollection AccessDenyProcesses { get; } = [];

    /// <summary>
    /// Gets a value indicating whether this instance has been disposed.
    /// </summary>
    public bool IsDisposed { get; private set; }

    /// <summary>
    /// Gets or sets a value indicating whether the drive is mounted.
    /// </summary>
    public bool IsMounted
    {
        get => _dokanInstance != null;
        set
        {
            if (value)
                Mount();
            else
                Dismount();
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WinDrive"/> class for a specified directory.
    /// </summary>
    /// <param name="directory">A directory used as drive content.</param>
    /// <exception cref="ArgumentNullException" />
    public WinDrive(DirectoryLink directory) => _directory = directory ?? throw new ArgumentNullException(nameof(directory));


    /// <summary>
    /// Mounts the drive.
    /// </summary>
    public void Mount()
    {
        ThrowIfDisposed();

        if (IsMounted)
            return;

        if (string.IsNullOrEmpty(MountPoint))
            MountPoint = GetDefaultMountPoint();

        try
        {
            // HACK to additional error in ~Dokan (constructor failed, _dokan is null)
            DokanInit();
            // --

            _dokan = new Dokan(new NullLogger());

            var operations = (IDokanOperations)new DokanOperations(_directory)
            {
                Name = Name,
                AccessDenyFiles = AccessDenyFiles.Count > 0 ? AccessDenyFiles.ToSnapshot() : null,
                AccessDenyProcesses = AccessDenyProcesses.Count > 0 ? AccessDenyProcesses.ToSnapshot() : null,
            };
            //operations = new Mirror("D:\\TestFiles");

            var dokanBuilder = new DokanInstanceBuilder(_dokan)
                .ConfigureOptions(options =>
                {
                    if (IsReadOnly)
                        options.Options |= DokanOptions.WriteProtection;
                    if (IsNetworkDrive)
                        options.Options |= DokanOptions.NetworkDrive;

                    options.Options &= ~DokanOptions.CaseSensitive;

                    options.SingleThread = IsSingleThread;
                    options.MountPoint = MountPoint;
                });

#if DEBUG
            operations = new TagBites.IO.Utils.DokanTrackOperations(operations);
#endif

            _dokanInstance = dokanBuilder.Build(operations);
        }
        catch
        {
            Dismount();
            throw;
        }
    }
    /// <summary>
    /// Dismounts the drive.
    /// </summary>
    public void Dismount()
    {
        if (_dokanInstance != null)
            try { _dokanInstance.Dispose(); }
            catch { /* ignored */ }
            finally { _dokanInstance = null; }

        if (_dokan != null)
            try { _dokan.Dispose(); }
            catch { /* ignored */ }
            finally { _dokan = null; }
    }

    /// <summary>
    /// Dismounts the drive and releases all resources used by this instance.
    /// </summary>
    public void Dispose()
    {
        if (IsDisposed)
            return;

        IsDisposed = true;
        Dismount();
    }
    private void ThrowIfDisposed()
    {
        if (IsDisposed)
            throw new ObjectDisposedException(null);
    }

    private static string GetDefaultMountPoint()
    {
        var letters = DriveInfo.GetDrives().Where(x => x.Name.Length == 3).Select(x => char.ToUpperInvariant(x.Name[0])).ToHashSet();
        if (!letters.Contains('V'))
            return "V:\\";

        for (var i = 'Z'; i > 'A'; i--)
            if (!letters.Contains(i))
                return $"{i}:\\";

        throw new IOException("No drive letter is available.");
    }

    [DllImport("dokan2.dll", ExactSpelling = true)]
    private static extern void DokanInit();
}
