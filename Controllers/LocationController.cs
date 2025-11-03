
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using weblego_backend_aspdotnet.Data;
using weblego_backend_aspdotnet.Models.Entities;

namespace weblego_backend_aspdotnet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocationController : ControllerBase
    {
        private readonly WebLegoContext _context;

        public LocationController(WebLegoContext context)
        {
            _context = context;
        }

        // GET: api/Location/provinces
        [HttpGet("provinces")]
        public async Task<ActionResult<IEnumerable<TinhTp>>> GetProvinces()
        {
            var provinces = await _context.TinhTps.ToListAsync();
            return Ok(provinces);
        }

        // GET: api/Location/wards/province/{provinceId}
        [HttpGet("wards/province/{provinceId}")]
        public async Task<ActionResult<IEnumerable<PhuongXa>>> GetWardsByProvince(string provinceId)
        {
            var wards = await _context.PhuongXas
                .Where(w => w.IdTinhTp == provinceId)
                .ToListAsync();

            if (!wards.Any())
            {
                return NotFound("No wards found for the given province ID.");
            }

            return Ok(wards);
        }
    }
}
