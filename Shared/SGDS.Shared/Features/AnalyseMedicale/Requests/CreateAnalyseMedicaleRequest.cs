
namespace SGDS.Shared.Features.AnalyseMedicale.Requests;

using System;

public class CreateAnalyseMedicaleRequest
{
    public Guid PocheSangId { get; set; }
    public string CodeAnalyse { get; set; } = string.Empty;
    public string TypeAnalyse { get; set; } = string.Empty;
    public bool EstConforme { get; set; }
    public DateTime DateAnalyse { get; set; } = DateTime.UtcNow;
    public string? Remarques { get; set; }
}
