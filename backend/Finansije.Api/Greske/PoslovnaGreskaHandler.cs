using Finansije.Application.Greske;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Finansije.Api.Greske;

// PoslovnaGreska -> odgovor sa njenim statusom i porukom; sve ostalo -> 500
public class PoslovnaGreskaHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception greska, CancellationToken ct)
    {
        if (greska is not PoslovnaGreska pg) return false;

        http.Response.StatusCode = pg.StatusKod;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            ProblemDetails = new ProblemDetails { Status = pg.StatusKod, Title = pg.Message }
        });
    }
}