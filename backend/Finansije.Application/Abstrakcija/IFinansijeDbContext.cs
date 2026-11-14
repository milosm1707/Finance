using Finansije.Domain.Entiteti;
using Microsoft.EntityFrameworkCore;

namespace Finansije.Application.Abstrakcije;

public interface IFinansijeDbContext
{
    DbSet<Korisnik> Korisnici { get; }
    DbSet<Kategorija> Kategorije { get; }
    DbSet<Transakcija> Transakcije { get; }
    DbSet<Sef> Sefovi { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}