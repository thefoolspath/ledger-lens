using System.Xml.Linq;

namespace LedgerLens.ArchitectureTests;

public sealed class ServiceBoundaryTests
{
    private static readonly string RepositoryRoot = FindRepositoryRoot();
    private static readonly string ServicesRoot = Path.Combine(RepositoryRoot, "src", "Services");

    [Fact]
    public void Domain_projects_are_dependency_free()
    {
        var domainProjects = Directory.EnumerateFiles(ServicesRoot, "*.Domain.csproj", SearchOption.AllDirectories);
        foreach (var project in domainProjects)
        {
            var document = XDocument.Load(project);
            Assert.Empty(document.Descendants("PackageReference"));
            Assert.Empty(document.Descendants("ProjectReference"));
        }
    }

    [Fact]
    public void Service_projects_do_not_reference_another_service()
    {
        foreach (var project in Directory.EnumerateFiles(ServicesRoot, "*.csproj", SearchOption.AllDirectories))
        {
            var owner = GetServiceName(project);
            var document = XDocument.Load(project);
            foreach (var reference in document.Descendants("ProjectReference"))
            {
                var include = Assert.IsType<XAttribute>(reference.Attribute("Include")).Value;
                var referencedPath = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(project)!, include));
                var referencedService = GetServiceName(referencedPath);
                if (referencedService is not null)
                {
                    Assert.Equal(owner, referencedService);
                }
            }
        }
    }

    [Fact]
    public void Application_and_infrastructure_dependencies_point_inward()
    {
        foreach (var project in Directory.EnumerateFiles(ServicesRoot, "*.csproj", SearchOption.AllDirectories))
        {
            var projectName = Path.GetFileNameWithoutExtension(project);
            var serviceReferences = XDocument.Load(project)
                .Descendants("ProjectReference")
                .Select(reference => reference.Attribute("Include")!.Value)
                .Where(include => include.Contains("LedgerLens.", StringComparison.Ordinal))
                .Select(Path.GetFileNameWithoutExtension)
                .Where(reference => reference is not null)
                .ToArray();

            if (projectName.EndsWith(".Application", StringComparison.Ordinal))
            {
                Assert.All(serviceReferences, reference => Assert.True(
                    reference!.EndsWith(".Domain", StringComparison.Ordinal) ||
                    string.Equals(reference, "LedgerLens.Application.Abstractions", StringComparison.Ordinal),
                    $"{projectName} has an unsupported outward dependency on {reference}."));
            }
            else if (projectName.EndsWith(".Infrastructure", StringComparison.Ordinal))
            {
                Assert.DoesNotContain(serviceReferences, reference => reference!.EndsWith(".Api", StringComparison.Ordinal));
                Assert.DoesNotContain(serviceReferences, reference => reference!.EndsWith(".Infrastructure", StringComparison.Ordinal));
            }
        }
    }

    [Fact]
    public void Database_projects_are_service_owned_and_hidden_behind_infrastructure()
    {
        var databaseProjects = Directory.EnumerateFiles(ServicesRoot, "*.Database.csproj", SearchOption.AllDirectories)
            .ToArray();
        Assert.Equal(3, databaseProjects.Length);

        foreach (var databaseProject in databaseProjects)
        {
            Assert.Contains(GetServiceName(databaseProject), new[] { "PortfolioCore", "IdentityAccessDemo", "ErrorCatalog" });
            Assert.Empty(XDocument.Load(databaseProject).Descendants("ProjectReference"));

            var databaseProjectName = Path.GetFileNameWithoutExtension(databaseProject);
            foreach (var project in Directory.EnumerateFiles(ServicesRoot, "*.csproj", SearchOption.AllDirectories))
            {
                var projectName = Path.GetFileNameWithoutExtension(project);
                var referencesDatabase = XDocument.Load(project)
                    .Descendants("ProjectReference")
                    .Select(reference => Path.GetFileNameWithoutExtension(reference.Attribute("Include")!.Value))
                    .Any(reference => string.Equals(reference, databaseProjectName, StringComparison.Ordinal));
                if (!referencesDatabase)
                {
                    continue;
                }

                Assert.True(
                    projectName.EndsWith(".Infrastructure", StringComparison.Ordinal) ||
                    projectName.EndsWith(".Migrations", StringComparison.Ordinal) ||
                    (GetServiceName(project) == "ErrorCatalog" && projectName.EndsWith(".Api", StringComparison.Ordinal)),
                    $"{projectName} must not reference {databaseProjectName} directly.");
                Assert.Equal(GetServiceName(project), GetServiceName(databaseProject));
            }

            var databaseSource = string.Join('\n', Directory.EnumerateFiles(
                    Path.GetDirectoryName(databaseProject)!,
                    "*.cs",
                    SearchOption.AllDirectories)
                .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
                .Select(File.ReadAllText));
            Assert.DoesNotContain(".Domain", databaseSource, StringComparison.Ordinal);
            Assert.DoesNotContain(".Application", databaseSource, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Business_tables_and_migrations_are_owned_by_their_services()
    {
        var businessTableFiles = Directory.EnumerateFiles(ServicesRoot, "*.cs", SearchOption.AllDirectories)
            .Where(file => File.ReadAllText(file).Contains("DbSet<", StringComparison.Ordinal))
            .ToArray();
        Assert.NotEmpty(businessTableFiles);
        Assert.Equal(["ErrorCatalog", "IdentityAccessDemo", "PortfolioCore"],
            businessTableFiles.Select(file => GetServiceName(file)!).Order().ToArray());

        var migrationDirectories = Directory.EnumerateDirectories(ServicesRoot, "Migrations", SearchOption.AllDirectories)
            .Where(directory => Directory.EnumerateFiles(directory, "*.cs", SearchOption.TopDirectoryOnly).Any())
            .ToArray();
        Assert.Equal(["ErrorCatalog", "IdentityAccessDemo", "PortfolioCore"],
            migrationDirectories.Select(directory => GetServiceName(directory)!).Order().ToArray());

        var source = string.Join('\n', Directory.EnumerateFiles(ServicesRoot, "*.cs", SearchOption.AllDirectories)
            .Select(File.ReadAllText));
        Assert.DoesNotContain("EnsureCreated", source, StringComparison.Ordinal);
    }

    private static string? GetServiceName(string path)
    {
        var relative = Path.GetRelativePath(ServicesRoot, path);
        return relative.StartsWith("..", StringComparison.Ordinal) ? null : relative.Split(Path.DirectorySeparatorChar)[0];
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "LedgerLens.slnx")))
            {
                return directory.FullName;
            }
        }
        throw new DirectoryNotFoundException("Could not locate the LedgerLens repository root.");
    }
}
