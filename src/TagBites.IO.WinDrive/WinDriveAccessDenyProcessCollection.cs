using TagBites.IO.Utils;

namespace TagBites.IO;

/// <summary>
/// Provides a set of processes blocked by the file system.
/// </summary>
[PublicAPI]
public class WinDriveAccessDenyProcessCollection : HashSet<string>
{
    /// <summary>
    /// Gets or sets a value indicating whether process names are matched with case sensitivity.
    /// </summary>
    public bool IsCaseSensitive { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="WinDriveAccessDenyProcessCollection"/> class.
    /// </summary>
    public WinDriveAccessDenyProcessCollection() { }
    private WinDriveAccessDenyProcessCollection(IEqualityComparer<string> comparer)
        : base(comparer)
    { }


    /// <summary>Adds the specified element to a set.</summary>
    /// <param name="item">The element to add to the set.</param>
    public new WinDriveAccessDenyProcessCollection Add(string item)
    {
        base.Add(item);
        return this;
    }

    internal bool AllowAccess(int processId)
    {
        return ProcessNameCache.Instance.GetName(processId) is not { } processName || !Contains(processName);
    }

    internal WinDriveAccessDenyProcessCollection ToSnapshot()
    {
        var items = new WinDriveAccessDenyProcessCollection(IsCaseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase)
        {
            IsCaseSensitive = IsCaseSensitive
        };

        foreach (var item in this)
            items.Add(item);

        return items;
    }
}
