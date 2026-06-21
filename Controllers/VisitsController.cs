using Kol.DTOs;
using Kol.Entities;
using Kol.Exceptions;
using Kol.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kol.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitsController : ControllerBase
    {
        private readonly IVisitsService _visitsService;

        public VisitsController(IVisitsService visitsService)
        {
            _visitsService = visitsService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetVisit([FromRoute] int id)
        {
            try
            {
                var order = await _visitsService.GetVisitByIdAsync(id);
                return Ok(order);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VisitCreateDTO dto)
        {
            try
            {
                await _visitsService.CreateAsync(dto);
                return Created();
            }
            catch (NotFoundException e) { return NotFound(e.Message); }
            catch (Exception e) { return BadRequest(e.Message); }
        }
    }
}
