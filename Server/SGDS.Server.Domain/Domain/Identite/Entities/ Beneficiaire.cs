
/*
namespace SGDS.Server.Domain.Identite.Entities;

using System;
using SGDS.Shared.ValueObjects;
using System.Collections.Generic;
using SGDS.Server.Domain.Common.Entities;

public sealed class Beneficiaire : Personne
{
    // --- ATTRIBUTS DE PRISE EN CHARGE ---
    public string NumeroDossier { get; private set; } = string.Empty;
    public string RaisonSocialeBeneficiaire { get; private set; } = string.Empty; // Motif de l'aide
    public bool EstSousAssistance { get; private set; }

    // --- TRANSACTIONS ---
    private readonly List<AideRecue> _historiqueAides = new();
    public IReadOnlyCollection<AideRecue> HistoriqueAides => _historiqueAides.AsReadOnly();

    public Beneficiaire(
        string nom, 
        string prenom, 
        string email, 
        string telephone, 
        DateTime dateNaissance, 
        string lieuNaissance, 
        Genre genre, 
        string cin, 
        string nif,
        string numeroDossier) 
        : base(nom, prenom, email, telephone, dateNaissance, lieuNaissance, genre, cin, nif)
    {
        NumeroDossier = numeroDossier.Trim();
        EstSousAssistance = true;
    }

    // --- MÉTHODES MÉTIER ---

    public void EnregistrerAide(AideRecue aide)
    {
        if (aide == null) throw new ArgumentNullException(nameof(aide));
        
        _historiqueAides.Add(aide);
    }

    public void CloturerDossier()
    {
        EstSousAssistance = false;
    }
}*/