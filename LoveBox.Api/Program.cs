using Microsoft.EntityFrameworkCore;
using LoveBox.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Dodajemo podršku za kontrolere (tvoj AuthController)
builder.Services.AddControllers();
var jwtKey = builder.Configuration["Jwt:Key"] ?? "Piki_Super_Tajni_Kljuc_Koji_Mora_Biti_Dugacak_Barem_32_Karaktera!";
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

// 3. Dodajemo bazu podataka (SQLite)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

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

// --- MAGIJA ZA BAZU (Automatsko kreiranje tabela) ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        // Ova linija proverava da li baza postoji i automatski primenjuje sve tabele!
        context.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Došlo je do greške prilikom kreiranja baze.");
    }
}
// ----------------------------------------------------

app.Run();
