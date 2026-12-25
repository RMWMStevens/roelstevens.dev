namespace RoelStevens.Web.Tests;

public sealed class ThirdPartyNoticesTests
{
    [Fact]
    public void File_ForEveryLockedPackage_HasARow()
    {
        var notices = File.ReadAllText(Path.Combine(RepositoryRoot(), "THIRD-PARTY-NOTICES.md"));
        var missing = LockedPackages().Where(name => !notices.Contains($"| `{name}` |", StringComparison.Ordinal)).ToArray();

        Assert.True(
            missing.Length == 0,
            $"Add a row to THIRD-PARTY-NOTICES.md for each of these, with the licence its .nuspec names: {string.Join(", ", missing)}");
    }

    // Copied icons and fonts are in no lock file, so nothing else names them.
    [Theory]
    [InlineData("The GitHub mark from Octicons")]
    [InlineData("The LinkedIn logo from Bootstrap Icons")]
    [InlineData("The font Chakra Petch")]
    [InlineData("The font Caveat")]
    public void File_NamesWhatIsCopiedIn(string part)
    {
        var notices = File.ReadAllText(Path.Combine(RepositoryRoot(), "THIRD-PARTY-NOTICES.md"));

        Assert.Contains(part, notices, StringComparison.Ordinal);
    }

    private static SortedSet<string> LockedPackages()
    {
        var names = new SortedSet<string>(StringComparer.Ordinal);
        var lockFiles = Directory.EnumerateFiles(Path.Combine(RepositoryRoot(), "src"), "packages.lock.json", SearchOption.AllDirectories);
        foreach (var path in lockFiles)
        {
            using var lockFile = JsonDocument.Parse(File.ReadAllText(path));
            var packages = lockFile.RootElement.GetProperty("dependencies").EnumerateObject()
                .SelectMany(target => target.Value.EnumerateObject());
            foreach (var package in packages.Where(package => package.Value.GetProperty("type").GetString() != "Project"))
            {
                names.Add(package.Name);
            }
        }

        Assert.NotEmpty(names);
        return names;
    }

    // The first folder above the test build that holds the solution file.
    private static string RepositoryRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "RoelStevens.slnx")))
        {
            folder = folder.Parent;
        }

        Assert.NotNull(folder);
        return folder.FullName;
    }
}
