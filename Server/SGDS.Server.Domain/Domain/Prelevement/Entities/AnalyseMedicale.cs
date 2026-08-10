
namespace SGDS.Server.Domain.Prelevement.Entities;

using System;
using SGDS.Server.Domain.Common.Entities;
using SGDS.Shared.ValueObjects;

public class AnalyseMedicale : BaseEntity
{
    public string CodeAnalyse { get; private set; } = string.Empty;
    
    // Utilisation du Value Object au lieu de string
    public TypeAnalyse TypeAnalyse { get; private set; } = TypeAnalyse.VIH;
    
    public bool EstConforme { get; private set; }
    public DateTime DateAnalyse { get; private set; }
    public string? Remarques { get; private set; }

    // Relation Composition avec PocheSang
    public Guid PocheSangId { get; private set; }
    public virtual PocheSang PocheSang { get; private set; } = null!;

    private AnalyseMedicale() : base() { }

    public static AnalyseMedicale Creer(
        Guid pocheSangId,
        string codeAnalyse,
        TypeAnalyse typeAnalyse,
        bool estConforme,
        DateTime dateAnalyse,
        string auteur,
        string? remarques = null)
    {
        if (pocheSangId == Guid.Empty)
            throw new ArgumentException("L'analyse médicale doit être liée à une poche de sang.", nameof(pocheSangId));

        ArgumentException.ThrowIfNullOrWhiteSpace(codeAnalyse, nameof(codeAnalyse));
        ArgumentNullException.ThrowIfNull(typeAnalyse, nameof(typeAnalyse));

        var analyse = new AnalyseMedicale
        {
            PocheSangId = pocheSangId,
            CodeAnalyse = codeAnalyse.Trim().ToUpperInvariant(),
            TypeAnalyse = typeAnalyse,
            EstConforme = estConforme,
            DateAnalyse = dateAnalyse,
            Remarques = remarques
        };

        analyse.DefinirAuteurCreation(auteur);
        return analyse;
    }

    /// <summary>
    /// Surcharge acceptant directement la chaîne de caractères (ex: "VIH", "HEPATITE_B").
    /// </summary>
    public static AnalyseMedicale Creer(
        Guid pocheSangId,
        string codeAnalyse,
        string codeTypeAnalyse,
        bool estConforme,
        DateTime dateAnalyse,
        string auteur,
        string? remarques = null)
    {
        var typeAnalyse = TypeAnalyse.Creer(codeTypeAnalyse);
        return Creer(pocheSangId, codeAnalyse, typeAnalyse, estConforme, dateAnalyse, auteur, remarques);
    }
}