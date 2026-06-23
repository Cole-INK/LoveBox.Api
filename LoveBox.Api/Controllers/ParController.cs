using Microsoft.AspNetCore.Mvc;
using LoveBox.Api.Data;
using LoveBox.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace LoveBox.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ParController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public ParController (AppDbContext appDbContext)=> _appDbContext = appDbContext;
        private Guid DobijMojParId() => Guid.Parse(User.FindFirst("ParId")!.Value);


        //GET: api/par/uspomene (Kalendar)
        [HttpGet("uspomene")]
        public async Task<IActionResult> VratiUspomene()
        {
            var uspomene = await _appDbContext.Uspomene
                .Where(u=>u.ParId== DobijMojParId())
                .ToListAsync();

            return Ok(uspomene);
        }

        //POST: api/par/uspomene (Oboje mogu da dodaju)
        [HttpPost("uspomene")]
        public async Task<IActionResult> DodajUspomenu([FromBody] Uspomena novaUspomena)
        {
            novaUspomena.ParId= DobijMojParId();
            novaUspomena.PoslednjaIzmenaUtc = DateTime.UtcNow;
            _appDbContext.Uspomene.Add(novaUspomena);
            await _appDbContext.SaveChangesAsync();
            return Ok(novaUspomena);
        }

        //GET: api/par/sosporuka
        [HttpGet("sosporuka")]
        public async Task<IActionResult> VratiSosPoruku()
        {
            var par= await _appDbContext.Parovi.FindAsync(DobijMojParId());
            return Ok(new {poruka=par?.SosPoruka});
        }

        //PUT: api/par/sosporuka
        [HttpPut("sosporuka")]
        public async Task<IActionResult> PromeniSosPoruku([FromBody] SosPorukaRequest request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Poruka))
                return BadRequest("Poruka je obavezna.");

            var par = await _appDbContext.Parovi.FindAsync(DobijMojParId());
            if (par == null) return NotFound();

            par.SosPoruka = request.Poruka;
            await _appDbContext.SaveChangesAsync();
            return Ok();
        }

        public class SosPorukaRequest
        {
            public string Poruka { get; set; } = string.Empty;
        }
    }
}
