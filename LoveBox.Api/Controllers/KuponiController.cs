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
    public class KuponiController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public KuponiController(AppDbContext appDbContext)=>_appDbContext = appDbContext;

        //Vraca ParId iz JWT toketa
        private Guid DobijMojParId() => Guid.Parse(User.FindFirst("ParId")!.Value);

        [HttpGet]
        public async Task<IActionResult> VratiKupone()
        {
            var mojiKuponi=await _appDbContext.Kuponi
                .Where(k=>k.ParId==DobijMojParId())
                .ToListAsync();
            return Ok(mojiKuponi);
        }

        //POST: api/kuponi (Samo ti mozes da kreiras)
        [HttpPost]
        [Authorize(Roles ="Creator")]
        public async Task<IActionResult> KreirajKupon([FromBody] Kupon noviKupon)
        {
            noviKupon.ParId = DobijMojParId();
            noviKupon.Iskoriscen = false;
            noviKupon.PoslednjaIzmenaUtc = DateTime.UtcNow;

            _appDbContext.Kuponi.Add(noviKupon);
            await _appDbContext.SaveChangesAsync();
            return Ok(noviKupon);
        }

        //PUT: api/kuponi/{id}/iskoristi (Samo Partner moze da koristi)
        [HttpPut("{id:guid}/iskoristi")]
        [Authorize(Roles ="Partner")]
        public async Task<IActionResult> IskoristiKupon(Guid id)
        {
            var kupon= await _appDbContext.Kuponi
                .FirstOrDefaultAsync(k=>k.Id==id && k.ParId==DobijMojParId());

            if (kupon == null) return NotFound("Kupon nije pronadjen.");
            if (kupon.Iskoriscen) return BadRequest("Vec je iskoriscen!");

            kupon.Iskoriscen = true;
            kupon.PoslednjaIzmenaUtc = DateTime.UtcNow;
            await _appDbContext.SaveChangesAsync();

            return Ok(kupon);
        }


        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
