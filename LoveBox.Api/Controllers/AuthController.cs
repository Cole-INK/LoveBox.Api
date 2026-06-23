using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using LoveBox.Api.Data;
using LoveBox.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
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

        // 1. KREATOR (Kupuje i pravi prostor)
        [HttpPost("kreiraj")]
        public async Task<IActionResult> KreirajPar()
        {
            // Generišemo nasumičan, lep kod za uparivanje
            var rand = new Random();
            string kod = "LOVE-" + rand.Next(1000, 9999).ToString();

            var noviPar = new Par { PairingCode = kod };
            _context.Parovi.Add(noviPar);
            await _context.SaveChangesAsync();

            // Generišemo token gde piše da si ti Kreator
            var token = GenerisiToken(noviPar.Id, "Creator");

            return Ok(new
            {
                Token = token,
                Kod = kod,
                Poruka = "Prostor kreiran! Pošalji ovaj kod partneru."
            });
        }

        // 2. PARTNER (Unosi kod i uparuje se)
        [HttpPost("povezi")]
        public async Task<IActionResult> PoveziPar([FromBody] string unosKoda)
        {
            var par = await _context.Parovi.FirstOrDefaultAsync(p => p.PairingCode == unosKoda);

            if (par == null)
                return BadRequest("Pogrešan kod! Pokušaj ponovo.");

            // Generišemo token gde piše da je ona Partner
            var token = GenerisiToken(par.Id, "Partner");

            return Ok(new
            {
                Token = token,
                Poruka = "Upešno ste povezani u zajednički prostor!"
            });
        }

        // --- POMOĆNA METODA ZA JWT TOKEN ---
        private string GenerisiToken(Guid parId, string uloga)
        {
            var keyString = _config["Jwt:Key"] ?? "fallback_tajni_kljuc_koji_je_dugacak_32_karaktera";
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
                expires: DateTime.Now.AddDays(365), // Token traje godinu dana na telefonu
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
