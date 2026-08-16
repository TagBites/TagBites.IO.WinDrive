namespace TagBites.IO;

/// <summary>
/// Provides a set of files blocked by the file system.
/// </summary>
[PublicAPI]
public class WinDriveAccessDenyFileCollection : HashSet<string>
{
    /// <summary>
    /// Gets or sets a value indicating whether file names are matched with case sensitivity.
    /// </summary>
    public bool IsCaseSensitive { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="WinDriveAccessDenyFileCollection"/> class.
    /// </summary>
    public WinDriveAccessDenyFileCollection() { }
    private WinDriveAccessDenyFileCollection(IEqualityComparer<string> comparer)
        : base(comparer)
    { }


    /// <summary>Adds the specified element to a set.</summary>
    /// <param name="item">The element to add to the set.</param>
    public new WinDriveAccessDenyFileCollection Add(string item)
    {
        base.Add(item);
        return this;
    }

    /// <summary>
    /// Add files specific for Windows: AutoRun.inf, Thumbs.db
    /// and files specific for explorer.exe: folder.gif, folder.jpg, desktop.ini, Desktop.ini, AutoRun.inf, Thumbs.db.
    /// </summary>
    public WinDriveAccessDenyFileCollection AddWindowsFiles()
    {
        Add("AutoRun.inf");
        Add("Thumbs.db");

        Add("folder.gif");
        Add("folder.jpg");
        Add("desktop.ini");
        Add("Desktop.ini");
        return this;
    }

    /// <summary>
    /// Add files for applications listed below.
    /// Git: .git, .gitignore, locale.alias, messages.mo, HEAD,
    /// Code: browser_init, browser_init.js, browser_init.json, browser_init.node.
    /// </summary>
    public WinDriveAccessDenyFileCollection AddCodeFiles()
    {
        // Git
        Add(".git");
        Add(".gitignore");
        Add("locale.alias");
        Add("messages.mo");
        Add("HEAD");

        // Code
        Add("browser_init");
        Add("browser_init.js");
        Add("browser_init.json");
        Add("browser_init.node");

        return this;
    }

    internal bool AllowAccess(string name) => !Contains(name);

    internal WinDriveAccessDenyFileCollection ToSnapshot()
    {
        var items = new WinDriveAccessDenyFileCollection(IsCaseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase)
        {
            IsCaseSensitive = IsCaseSensitive
        };

        foreach (var item in this)
            items.Add(item);

        return items;
    }
}
