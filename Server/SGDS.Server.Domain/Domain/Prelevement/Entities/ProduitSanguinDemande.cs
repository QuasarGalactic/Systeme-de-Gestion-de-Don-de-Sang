/*
namespace SGDS.Server.Domain.Transfusion.Entities;

using System;
using SGDS.Server.Domain.Common.Entities;


public sealed class ProduitSanguinDemande : BaseEntity
{
    // =====================================
    // Relation avec Demande
    // =====================================

    public Guid DemandeId { get; private set; }


    public Demande Demande { get; private set; } = null!;



    // =====================================
    // Informations produit
    // =====================================

    public string TypeProduit { get; private set; } = string.Empty;


    public int Quantite { get; private set; }


    public string Notes { get; private set; } = string.Empty;



    // =====================================
    // EF Core
    // =====================================

    private ProduitSanguinDemande()
    {
    }



    // =====================================
    // Création contrôlée par Demande
    // =====================================

    internal ProduitSanguinDemande(
        Guid demandeId,
        string typeProduit,
        int quantite,
        string notes = "")
    {
        if (demandeId == Guid.Empty)
            throw new ArgumentException(
                "La demande est obligatoire.",
                nameof(demandeId));


        if (string.IsNullOrWhiteSpace(typeProduit))
            throw new ArgumentException(
                "Le type de produit est obligatoire.",
                nameof(typeProduit));


        if (quantite <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantite),
                "La quantité doit être supérieure à zéro.");



        Id = Guid.CreateVersion7();


        DemandeId = demandeId;


        TypeProduit = typeProduit.Trim();


        Quantite = quantite;


        Notes = notes?.Trim() ?? string.Empty;
    }




    // =====================================
    // Modification métier
    // =====================================

    public void Modifier(
        string typeProduit,
        int quantite,
        string notes = "")
    {
        if (string.IsNullOrWhiteSpace(typeProduit))
            throw new ArgumentException(
                "Le type de produit est obligatoire.",
                nameof(typeProduit));


        if (quantite <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantite),
                "La quantité doit être supérieure à zéro.");



        TypeProduit = typeProduit.Trim();


        Quantite = quantite;


        Notes = notes?.Trim() ?? string.Empty;


        EnregistrerModification("Utilisateur");
    }
}

*/