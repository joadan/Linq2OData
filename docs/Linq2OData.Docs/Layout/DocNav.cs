namespace Linq2OData.Docs.Layout;

/// <summary>Reading order of the guide pages, shared by the sidebar and the prev/next pager.</summary>
public static class DocNav
{
    public record Page(string Href, string Title);

    public static readonly List<Page> Pages =
    [
        new("", "Introduction"),
        new("getting-started", "Getting started"),
        new("querying", "Querying"),
        new("projections", "Projections"),
        new("crud", "Create, update & delete"),
        new("odata-versions", "OData versions"),
        new("generate-client", "Client generator"),
    ];

    public const string GitHubUrl = "https://github.com/joadan/Linq2OData";
    public const string NuGetUrl = "https://www.nuget.org/packages/Linq2OData.Core/";
}
