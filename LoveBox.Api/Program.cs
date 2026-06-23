using Microsoft.EntityFrameworkCore;
using LoveBox.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Dodajemo podršku za kontrolere (tvoj AuthController)
builder.Services.AddControllers();
// JWT signing key MUST come from configuration (env var / server secret),
// never from source control. Fail closed if it's missing or too short.
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key is not configured or is too short (need >= 32 bytes). " +
        "Set it via environment variable Jwt__Key or user-secrets — do not hardcode it.");
}
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "PikiSaaS",
            ValidAudience = "Parovi",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// 2. Dodajemo Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Dodajemo bazu podataka (MySQL preko Pomelo provajdera)
var connString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connString, ServerVersion.AutoDetect(connString)));

var app = builder.Build();
app.UseAuthentication();

// 4. Uključujemo Swagger (samo dok razvijamo)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Ovo crta onaj lep interfejs u browseru!
}

app.UseHttpsRedirection();

app.UseAuthorization();

// 5. Mapiramo rute
app.MapControllers();

// --- BAZA: primeni migracije pri pokretanju ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        // Migrate() applies any pending EF migrations and creates the database
        // if needed. Unlike EnsureCreated(), this lets the schema evolve after
        // real data exists, without dropping anything.
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Greška prilikom primene migracija baze.");
    }
}
// ----------------------------------------------------

app.Run();
