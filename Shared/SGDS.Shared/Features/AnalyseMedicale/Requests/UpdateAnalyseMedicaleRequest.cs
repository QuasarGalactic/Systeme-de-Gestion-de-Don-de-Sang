
namespace SGDS.Shared.Features.AnalyseMedicale.Requests;

using System;

public class UpdateAnalyseMedicaleRequest
{
    public Guid Id { get; set; }
    public string CodeAnalyse { get; set; } = string.Empty;
    public string TypeAnalyse { get; set; } = string.Empty;
    public bool EstConforme { get; set; }
    public DateTime DateAnalyse { get; set; }
    public string? Remarques { get; set; }
}
