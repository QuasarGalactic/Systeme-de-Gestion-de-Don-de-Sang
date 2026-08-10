
namespace SGDS.Server.Domain.Common.Entities;

using System;
using System.Collections.Generic;

public abstract class BaseEntity
{
    // Clé primaire universelle en Guid (UUIDv7)
    public Guid Id { get; protected set; }

    // --- PROPRIÉTÉS D'AUDIT ---
    public DateTime DateCreation { get; protected set; } = DateTime.UtcNow;
    public string? CreePar { get; protected set; }
    public DateTime? DateDerniereModification { get; protected set; }
    public string? ModifiePar { get; protected set; }

    // --- GESTION DES ÉVÉNEMENTS DE DOMAINE ---
    private readonly List<object> _domainEvents = new();
    public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

    protected BaseEntity()
    {
        // Génération séquentielle d'un GUID v7 à la création de l'entité (.NET 9+)
        Id = Guid.CreateVersion7();
    }

    public void AjouterEvenement(object eventItem)
    {
        _domainEvents.Add(eventItem);
    }

    public void RetirerEvenement(object eventItem)
    {
        _domainEvents.Remove(eventItem);
    }

    public void ClearEvenements()
    {
        _domainEvents.Clear();
    }

    public void DefinirAuteurCreation(string auteur)
    {
        CreePar = auteur;
    }

    public void EnregistrerModification(string auteur)
    {
        DateDerniereModification = DateTime.UtcNow;
        ModifiePar = auteur;
    }
}