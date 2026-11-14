using Finansije.Domain.Entiteti;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Finansije.Application.Abstrakcije;

public interface IFinansijeDbContext
{
    DbSet<Korisnik> Korisnici { get; }
    DbSet<Kategorija> Kategorije { get; }
    DbSet<Transakcija> Transakcije { get; }
    DbSet<Sef> Sefovi { get; }
    DbSet<SkrivenaKategorija> SkriveneKategorije { get; }

    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}