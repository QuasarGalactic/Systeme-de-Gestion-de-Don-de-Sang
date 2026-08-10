/*
namespace SGDS.Server.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using SGDS.Shared.Models;

public static class QueryableExtensions
{
    public static async Task<PagedListResponse<T>> ToPagedListAsync<T>(
        this IQueryable<T> source, 
        int pageNumber, 
        int pageSize, 
        CancellationToken ct = default)
    {
        // 1. Compter le total (pour la barre de pagination)
        var count = await source.CountAsync(ct);
        
        // 2. Extraire la page demandée
        var items = await source
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        
        // 3. Calculer le nombre de pages
        var totalPages = (int)Math.Ceiling(count / (double)pageSize);
        
        return new PagedListResponse<T>(items, pageNumber, totalPages, count);
    }
}

*/