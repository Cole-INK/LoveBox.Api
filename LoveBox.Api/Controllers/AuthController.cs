using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using LoveBox.Api.Data;
using LoveBox.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace LoveBox.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // 1. KREATOR (pravi zajednički prostor i dobija kod za partnera)
        [HttpPost("kreiraj")]
        public async Task<IActionResult> KreirajPar()
        {
            // Unpredictable, longer code (not brute-forceable like LOVE-0000..9999).
            string kod = GenerisiKod();

            var noviPar = new Par { PairingCode = kod };
            _context.Parovi.Add(noviPar);
            await _context.SaveChangesAsync();

            var token = GenerisiToken(noviPar.Id, "Creator");

            return Ok(new
            {
                Token = token,
                Kod = kod,
                Poruka = "Prostor kreiran! Pošalji ovaj kod partneru."
            });
        }

        // 2. PARTNER (unosi kod i uparuje se) — kod je jednokratan.
        [HttpPost("povezi")]
        public async Task<IActionResult> PoveziPar([FromBody] PoveziRequest request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Kod))
                return BadRequest("Kod je obavezan.");

            var par = await _context.Parovi
                .FirstOrDefaultAsync(p => p.PairingCode == request.Kod);

            if (par == null)
                return BadRequest("Pogrešan kod! Pokušaj ponovo.");

            // One-time use: a code that has already been claimed can't be reused
            // by a stranger who guesses or intercepts it.
            if (par.PartnerPovezan)
                return BadRequest("Ovaj kod je već iskorišćen.");

            par.PartnerPovezan = true;
            await _context.SaveChangesAsync();

            var token = GenerisiToken(par.Id, "Partner");

            return Ok(new
            {
                Token = token,
                Poruka = "Uspešno ste povezani u zajednički prostor!"
            });
        }

        // --- POMOĆNE METODE ---

        // ~ 36^8 possibilities, cryptographically random.
        private static string GenerisiKod()
        {
            const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // no easily-confused chars
            Span<byte> bytes = stackalloc byte[8];
            RandomNumberGenerator.Fill(bytes);
            var sb = new StringBuilder("LOVE-");
            foreach (var b in bytes)
                sb.Append(alphabet[b % alphabet.Length]);
            return sb.ToString();
        }

        private string GenerisiToken(Guid parId, string uloga)
        {
            var keyString = _config["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(keyString))
                throw new InvalidOperationException("Jwt:Key is not configured.");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("ParId", parId.ToString()),
                new Claim(ClaimTypes.Role, uloga)
            };

            var token = new JwtSecurityToken(
                issuer: "PikiSaaS",
                audience: "Parovi",
                claims: claims,
                expires: DateTime.UtcNow.AddDays(365),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public class PoveziRequest
        {
            public string Kod { get; set; } = string.Empty;
        }
    }
}
