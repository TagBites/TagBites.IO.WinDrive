using TagBites.IO;
using Xunit;

namespace TagBites.IO.WinDriveTests;

public class WinDriveTests
{
    [Fact]
    public void Constructor_NullDirectory_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new WinDrive(null!));
    }

    [Fact]
    public void Constructor_ValidDirectory_IsNotMounted()
    {
        using var drive = CreateDrive();

        Assert.False(drive.IsMounted);
        Assert.False(drive.IsDisposed);
    }

    [Fact]
    public void Dispose_SetsIsDisposed()
    {
        var drive = CreateDrive();

        drive.Dispose();

        Assert.True(drive.IsDisposed);
    }

    [Fact]
    public void AccessDenyCollections_AreEmptyByDefault()
    {
        using var drive = CreateDrive();

        Assert.Empty(drive.AccessDenyFiles);
        Assert.Empty(drive.AccessDenyProcesses);
    }

    private static WinDrive CreateDrive() => new(FileSystem.Local.GetDirectory(AppContext.BaseDirectory));
}

public class WinDriveAccessDenyFileCollectionTests
{
    [Fact]
    public void Add_ReturnsTheCollection()
    {
        var collection = new WinDriveAccessDenyFileCollection();

        var result = collection.Add("a.txt").Add("b.txt");

        Assert.Same(collection, result);
        Assert.Equal(2, collection.Count);
    }

    [Fact]
    public void Contains_IsOrdinalRegardlessOfIsCaseSensitive()
    {
        var collection = new WinDriveAccessDenyFileCollection { IsCaseSensitive = false }.Add("Thumbs.db");

        Assert.Contains("Thumbs.db", collection);
        Assert.DoesNotContain("thumbs.db", collection);
    }

    [Fact]
    public void AddWindowsFiles_AddsKnownEntries()
    {
        var collection = new WinDriveAccessDenyFileCollection().AddWindowsFiles();

        Assert.NotEmpty(collection);
    }

    [Fact]
    public void AddCodeFiles_AddsKnownEntries()
    {
        var collection = new WinDriveAccessDenyFileCollection().AddCodeFiles();

        Assert.NotEmpty(collection);
    }
}

public class WinDriveAccessDenyProcessCollectionTests
{
    [Fact]
    public void Add_ReturnsTheCollection()
    {
        var collection = new WinDriveAccessDenyProcessCollection();

        var result = collection.Add("explorer");

        Assert.Same(collection, result);
        Assert.Single(collection);
    }

    [Fact]
    public void Contains_IsOrdinalRegardlessOfIsCaseSensitive()
    {
        var collection = new WinDriveAccessDenyProcessCollection { IsCaseSensitive = false }.Add("Explorer");

        Assert.Contains("Explorer", collection);
        Assert.DoesNotContain("explorer", collection);
    }
}
