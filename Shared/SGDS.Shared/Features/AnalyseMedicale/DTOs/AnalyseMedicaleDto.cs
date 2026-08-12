
namespace SGDS.Shared.Features.AnalyseMedicale.DTOs;

using System;
using  SGDS.Shared.ValueObjects;

public class AnalyseMedicaleDto
{
    public Guid Id { get; set; }
    public string CodeAnalyse { get; set; } = string.Empty;
    public TypeAnalyse TypeAnalyse { get; set; } = null;
    public bool EstConforme { get; set; }
    public DateTime DateAnalyse { get; set; }
    public string? Remarques { get; set; }
    public Guid PocheSangId { get; set; }

    /* Propriétés d'audit
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? LastModifiedAt { get; set; }
    public string? LastModifiedBy { get; set; }
    */
}
