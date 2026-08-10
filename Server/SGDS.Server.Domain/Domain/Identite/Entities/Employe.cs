/*
namespace SGDS.Server.Domain.Identite.Entities;

using System;
using SGDS.Shared.ValueObjects;
using SGDS.Server.Domain.Common.Entities;

using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Server.Domain.Logistique.Entities;
using SGDS.Server.Domain.Transfusion.Entities;

// On retire l'héritage de 'Personne' car un employé EST une personne, 
// il ne doit pas en hériter de façon récursive.
public sealed class Employe : BaseEntity
{
    public Guid PersonneId { get; private set; } // Lien vers la personne
    public string Matricule { get; private set; }
    public string Poste { get; private set; }
    public DateTime DateEmbauche { get; private set; }
    public bool EstActif { get; private set; }

    public Employe(Guid personneId, string matricule, string poste, DateTime dateEmbauche)
    {
        Id = Guid.CreateVersion7();
        PersonneId = personneId;
        Matricule = matricule.Trim();
        Poste = poste.Trim();
        DateEmbauche = dateEmbauche;
        EstActif = true;
    }

    public void MettreAJourPoste(string nouveauPoste) => Poste = nouveauPoste.Trim();
    public void TerminerContrat() => EstActif = false;
}

*/