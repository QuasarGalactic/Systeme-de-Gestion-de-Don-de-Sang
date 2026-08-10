
namespace SGDS.Server.Domain.Prelevement.Entities;

using System;
using SGDS.Server.Domain.Common.Entities;
//using SGDS.Server.Domain.Transfusion.Entities;
using SGDS.Shared.ValueObjects;

public class ProduitSanguin : BaseEntity
{
    public string CodeProduit { get; private set; } = string.Empty;
    public TypeProduitSanguin TypeProduit { get; private set; } = null!;
    public GroupeSanguin GroupeSanguin { get; private set; } = null!;

    public DateTime DatePreparation { get; private set; }
    public DateTime DateExpiration { get; private set; }

    // --- NAVIGATION ET CLÉ ÉTRANGÈRE (Composition depuis PocheSang) ---
    public Guid PocheSangId { get; private set; }
    public PocheSang PocheSang { get; private set; } = null!;

    // Constructeur privé requis par EF Core
    private ProduitSanguin() : base() { }

    /// <summary>
    /// Factory Method accessible uniquement au sein du même assembly (PocheSang est l'Aggregate Root).
    /// </summary>
    internal static ProduitSanguin Creer(
        Guid pocheSangId,
        string codeProduit,
        TypeProduitSanguin typeProduit,
        GroupeSanguin groupeSanguin,
        DateTime datePreparation,
        DateTime dateExpiration,
        string auteur)
    {
        if (pocheSangId == Guid.Empty)
            throw new ArgumentException("Le produit sanguin doit être rattaché à une poche de sang.", nameof(pocheSangId));

        ArgumentException.ThrowIfNullOrWhiteSpace(codeProduit, nameof(codeProduit));
        ArgumentNullException.ThrowIfNull(typeProduit, nameof(typeProduit));
        ArgumentNullException.ThrowIfNull(groupeSanguin, nameof(groupeSanguin));

        if (dateExpiration <= datePreparation)
            throw new ArgumentException("La date d'expiration doit être postérieure à la date de préparation.", nameof(dateExpiration));

        var produit = new ProduitSanguin
        {
            PocheSangId = pocheSangId,
            CodeProduit = codeProduit.Trim().ToUpperInvariant(),
            TypeProduit = typeProduit,
            GroupeSanguin = groupeSanguin,
            DatePreparation = datePreparation,
            DateExpiration = dateExpiration
        };

        produit.DefinirAuteurCreation(auteur);
        return produit;
    }

    /// <summary>
    /// Surcharge acceptant le code du type et du groupe sanguin sous forme de chaîne.
    /// </summary>
    internal static ProduitSanguin Creer(
        Guid pocheSangId,
        string codeProduit,
        string codeTypeProduit,
        string codeGroupeSanguin,
        DateTime datePreparation,
        DateTime dateExpiration,
        string auteur)
    {
        var typeProduit = TypeProduitSanguin.FromString(codeTypeProduit);
        var groupeSanguin = GroupeSanguin.FromCode(codeGroupeSanguin);

        return Creer(pocheSangId, codeProduit, typeProduit, groupeSanguin, datePreparation, dateExpiration, auteur);
    }

    /// <summary>
    /// Indique si le produit est périmé par rapport à une date donnée.
    /// </summary>
    public bool EstPerime(DateTime dateReference)
    {
        return dateReference >= DateExpiration;
    }

    public bool EstPerime()
    {
        return EstPerime(DateTime.UtcNow);
    }
}