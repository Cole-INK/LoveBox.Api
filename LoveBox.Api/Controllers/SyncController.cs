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
    public class SyncController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SyncController(AppDbContext context) => _context = context;

        private Guid DobijMojParId() => Guid.Parse(User.FindFirst("ParId")!.Value);

        // POST: api/sync
        // Accepts the client's aggregate payload, upserts every record by its Guid
        // with last-write-wins, then returns the full merged server state so the
        // client can reconcile. Offline-first: the client keeps its local copy and
        // simply overlays whatever comes back here.
        [HttpPost]
        public async Task<IActionResult> Sync([FromBody] SyncPayloadDto payload)
        {
            if (payload is null)
                return BadRequest("Prazan payload.");

            var parId = DobijMojParId();

            await UpsertKupone(parId, payload.Kuponi);
            await UpsertUspomene(parId, payload.Uspomene);
            await UpsertPoruke(parId, payload.DnevnePoruke);

            await _context.SaveChangesAsync();

            // Return the authoritative merged state for this couple.
            var merged = new SyncPayloadDto
            {
                Kuponi = await _context.Kuponi.Where(k => k.ParId == parId).ToListAsync(),
                Uspomene = await _context.Uspomene.Where(u => u.ParId == parId).ToListAsync(),
                DnevnePoruke = await _context.DnevnePoruke.Where(d => d.ParId == parId).ToListAsync()
            };

            return Ok(merged);
        }

        private async Task UpsertKupone(Guid parId, List<Kupon> incoming)
        {
            if (incoming.Count == 0) return;
            var ids = incoming.Select(x => x.Id).ToList();
            var existing = await _context.Kuponi
                .Where(k => k.ParId == parId && ids.Contains(k.Id))
                .ToDictionaryAsync(k => k.Id);

            foreach (var item in incoming)
            {
                item.ParId = parId; // never trust a client-supplied ParId
                if (existing.TryGetValue(item.Id, out var current))
                {
                    if (item.PoslednjaIzmenaUtc > current.PoslednjaIzmenaUtc)
                    {
                        current.Naslov = item.Naslov;
                        current.Opis = item.Opis;
                        current.Ikona = item.Ikona;
                        current.Iskoriscen = item.Iskoriscen;
                        current.PoslednjaIzmenaUtc = item.PoslednjaIzmenaUtc;
                    }
                }
                else
                {
                    _context.Kuponi.Add(item);
                }
            }
        }

        private async Task UpsertUspomene(Guid parId, List<Uspomena> incoming)
        {
            if (incoming.Count == 0) return;
            var ids = incoming.Select(x => x.Id).ToList();
            var existing = await _context.Uspomene
                .Where(u => u.ParId == parId && ids.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id);

            foreach (var item in incoming)
            {
                item.ParId = parId;
                if (existing.TryGetValue(item.Id, out var current))
                {
                    if (item.PoslednjaIzmenaUtc > current.PoslednjaIzmenaUtc)
                    {
                        current.Datum = item.Datum;
                        current.Naslov = item.Naslov;
                        current.Opis = item.Opis;
                        current.PoslednjaIzmenaUtc = item.PoslednjaIzmenaUtc;
                    }
                }
                else
                {
                    _context.Uspomene.Add(item);
                }
            }
        }

        private async Task UpsertPoruke(Guid parId, List<DnevnaPoruka> incoming)
        {
            if (incoming.Count == 0) return;
            var ids = incoming.Select(x => x.Id).ToList();
            var existing = await _context.DnevnePoruke
                .Where(d => d.ParId == parId && ids.Contains(d.Id))
                .ToDictionaryAsync(d => d.Id);

            foreach (var item in incoming)
            {
                item.ParId = parId;
                if (existing.TryGetValue(item.Id, out var current))
                {
                    if (item.PoslednjaIzmenaUtc > current.PoslednjaIzmenaUtc)
                    {
                        current.Tekst = item.Tekst;
                        current.DatumPrikaza = item.DatumPrikaza;
                        current.Procitano = item.Procitano;
                        current.PoslednjaIzmenaUtc = item.PoslednjaIzmenaUtc;
                    }
                }
                else
                {
                    _context.DnevnePoruke.Add(item);
                }
            }
        }

        public class SyncPayloadDto
        {
            public List<Kupon> Kuponi { get; set; } = new();
            public List<Uspomena> Uspomene { get; set; } = new();
            public List<DnevnaPoruka> DnevnePoruke { get; set; } = new();
        }
    }
}
