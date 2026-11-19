using Finansije.Api.Bezbednost;
using Finansije.Api.Greske;
using Finansije.Application;
using Finansije.Application.Abstrakcije;
using Finansije.Infrastructure;
using Finansije.Infrastructure.Persistence.Seed;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITrenutniKorisnik, TrenutniKorisnik>();
builder.Services.AddScoped<ISefKontekst, SefKontekst>();

// JWT: kljuc dolazi iz user-secrets, nikad iz appsettings.json
var jwt = builder.Configuration.GetSection("Jwt");
var jwtKljuc = jwt["Kljuc"];
if (string.IsNullOrWhiteSpace(jwtKljuc) || jwtKljuc.Length < 32)
    throw new InvalidOperationException("Jwt:Kljuc nije podešen ili je kraći od 32 karaktera.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;   // claim-ovi ostaju "sub", "email", "role"
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Izdavac"],
            ValidateAudience = true,
            ValidAudience = jwt["Publika"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKljuc)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "email",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<PoslovnaGreskaHandler>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();

var app = builder.Build();

// Test podaci: dotnet run --project Finansije.Api --launch-profile http -- --seed
if (args.Contains("--seed"))
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("Test podaci mogu da se ubace samo u Development okruženju.");

    await TestPodaci.UbaciAsync(app.Services);
    return;
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();