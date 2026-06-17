using MasterPolAPI.Data;
using MasterPolAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MasterPolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PartnerTypesController : ControllerBase
    {
        private readonly MasterPolContext _context;

        public PartnerTypesController(MasterPolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PartnerTypeDto>>> GetPartnerTypes()
        {
            var partnerTypes = await _context.PartnerTypes
                .OrderBy(pt => pt.Id)
                .Select(pt => new PartnerTypeDto
                {
                    Id = pt.Id,
                    Name = pt.Name
                })
                .ToListAsync();

            return Ok(partnerTypes);
        }
    }
}