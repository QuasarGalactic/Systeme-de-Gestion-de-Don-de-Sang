namespace SGDS.Server.Infrastructure.Persistence.Interceptors;


using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SGDS.Server.Domain.Common.Entities;


public class AuditableEntityInterceptor : SaveChangesInterceptor
{
    // C'est ici que vous injecterez plus tard votre service de gestion des utilisateurs (ex: via JWT)
    private const string UtilisateurDefaut = "Systeme";

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        MettreAJourEntites(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, 
        InterceptionResult<int> result, 
        CancellationToken cancellationToken = default)
    {
        MettreAJourEntites(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void MettreAJourEntites(DbContext? context)
    {
        if (context == null) return;

        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                // Note : L'Id (Guid v7) et la DateCreation (DateTime.UtcNow) 
                // sont déjà initialisés par le constructeur de BaseEntity.
                entry.Entity.DefinirAuteurCreation(UtilisateurDefaut);
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.EnregistrerModification(UtilisateurDefaut);
            }
        }
    }
}