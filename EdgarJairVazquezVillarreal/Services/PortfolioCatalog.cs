namespace EdgarJairVazquezVillarreal.Services;

public static class PortfolioCatalog
{
    public sealed record FeaturedProject(string NameKey, string Icon, string IconClass, string SubtitleKey, string DescKey, string Href, string[] Tags, bool Wide = false);

    public static IReadOnlyList<FeaturedProject> Featured { get; } = new FeaturedProject[]
    {
        new("ProjCncName", "bi-vector-pen", "text-success", "ProjCncSubtitle", "ProjCncDesc", "docs/cncims",
            new[] { "C# / .NET", "WPF", "ESP32-S3", "FluidNC", "G-code", "DXF" }, true),
        new("CaseMaterialsName", "bi-boxes", "text-primary", "CaseMaterialsSubtitle", "CaseMaterialsDesc", "docs/industrial/materials",
            new[] { "ASP.NET Core", "React", "SQL Server", "BOM" }),
        new("CaseRoboticName", "bi-robot", "text-success", "CaseRoboticSubtitle", "CaseRoboticDesc", "docs/industrial/robotic-cell",
            new[] { "Siemens S7-1200", "TIA Portal", "FANUC", "PROFINET" }),
    };
}
