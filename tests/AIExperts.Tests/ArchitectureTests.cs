using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AIExperts.Tests;

[TestClass]
public sealed class ArchitectureTests
{
    [TestMethod]
    public void ContextsDoNotReferenceEachOther()
    {
        var repository = new DirectoryInfo(AppContext.BaseDirectory);
        while (repository is not null && !File.Exists(Path.Combine(repository.FullName, "AIExperts.sln")))
        {
            repository = repository.Parent;
        }

        Assert.IsNotNull(repository, "Cannot locate AIExperts.sln above the test output.");

        var contextsPath = Path.Combine(repository.FullName, "BC");
        var comparer = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
        var contextProjects = Directory.EnumerateDirectories(contextsPath)
            .SelectMany(directory => Directory.EnumerateFiles(directory, "*.csproj"))
            .ToArray();

        Assert.AreEqual(4, contextProjects.Length, "Expected the four context projects from docs/bc-map.md.");

        string[] forbiddenTargetFolders = ["BC", "AIExperts.Web", "tests"];
        var violations = new List<string>();
        foreach (var project in contextProjects)
        {
            var projectDirectory = Path.GetDirectoryName(project)!;
            var document = XDocument.Load(project);
            foreach (var reference in document.Descendants().Where(node => node.Name.LocalName == "ProjectReference"))
            {
                var include = (string?)reference.Attribute("Include");
                if (include is null)
                {
                    continue;
                }

                var referencePath = Path.GetFullPath(include.Replace('\\', '/'), projectDirectory);
                var targetFolder = Path.GetRelativePath(repository.FullName, referencePath)
                    .Split(Path.DirectorySeparatorChar)[0];
                if (forbiddenTargetFolders.Contains(targetFolder, comparer))
                {
                    violations.Add($"{Path.GetFileName(project)} -> {include}");
                }
            }
        }

        Assert.AreEqual(0, violations.Count, string.Join(Environment.NewLine, violations));
    }
}
