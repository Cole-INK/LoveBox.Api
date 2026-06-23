using LoveBox.Api.Data;
using LoveBox.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveBox.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PorukeController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PorukeController(AppDbContext context) => _context = context;

        private Guid DobijMojParId() => Guid.Parse(User.FindFirst("ParId")!.Value);

        [HttpPost("generisi-predloge")]
        [Authorize(Roles ="Creator")]
        public IActionResult GenerisiPredloge([FromBody] AtributiPartnera request)
        {
            // Ovde kasnije može da se ubaciti pravi poziv ka Gemini/OpenAI API-ju.
            // Za sada pametan mock sistem baziran na unetim rečima:

            var osobine = request.Osobine.Split(',').Select(o => o.Trim()).ToList();
            var predlozi = new List<string>();

            predlozi.Add($"Volim te zato što si uvek tu za mene.");
            predlozi.Add($"Tvoj osmeh mi je omiljeni deo dana.");

            // Dodajemo personalizovane poruke na osnovu unetih osobina
            foreach (var osobina in osobine)
            {
                if (string.IsNullOrWhiteSpace(osobina)) continue;

                predlozi.Add($"Obožavam tvoju stranu koja je {osobina.ToLower()}.");
                predlozi.Add($"Čak i kada si {osobina.ToLower()}, ti si savršena u mojim očima.");
                predlozi.Add($"Niko ne ume da bude {osobina.ToLower()} na tako simpatičan način kao ti.");
            }

            // Ako je uneo specifičan hobi/interesovanje
            if (!string.IsNullOrWhiteSpace(request.Hobi))
            {
                predlozi.Add($"Ne mogu da dočekam da opet zajedno uživamo u: {request.Hobi}.");
            }

            return Ok(predlozi);
        }

        [HttpPost("sacuvaj-paket")]
        [Authorize(Roles = "Creator")]
        public async Task<IActionResult> SacuvajPaketPoruka([FromBody] List<DnevnaPoruka> poruke)
        {
            var parId = DobijMojParId();

            foreach (var poruka in poruke)
            {
                poruka.ParId = parId;
                _context.DnevnePoruke.Add(poruka);
            }

            await _context.SaveChangesAsync();
            return Ok(new { poruka = $"Uspešno sačuvano {poruke.Count} poruka!" });
        }

        // --- 3. ČITANJE DANAŠNJE PORUKE (Za Partnera) ---
        [HttpGet("danasnja")]
        public async Task<IActionResult> DobijDanasnjuPoruku()
        {
            var danas = DateTime.UtcNow.Date;
            var poruka = await _context.DnevnePoruke
                .FirstOrDefaultAsync(p => p.ParId == DobijMojParId() && p.DatumPrikaza.Date == danas);

            if (poruka == null)
                return NotFound("Piki još uvek nije dodao poruku za današnji dan! 😭");

            // Obeleži kao pročitano
            if (!poruka.Procitano && User.IsInRole("Partner"))
            {
                poruka.Procitano = true;
                await _context.SaveChangesAsync();
            }

            return Ok(poruka);
        }
        // Pomoćna klasa za prijem podataka iz MAUI-ja
        public class AtributiPartnera
        {
            public string Osobine { get; set; } = string.Empty; // npr. "tvrdoglava, pametna, lepa"
            public string Hobi { get; set; } = string.Empty; // npr. "gledanje Naruta"
        }
    }
}

