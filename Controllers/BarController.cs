using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using protien_bar_api.Dtos;
using protien_bar_api.Services;

namespace protien_bar_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BarController : ControllerBase
    {
        private readonly IBarServices _services; 

        public BarController(IBarServices services)
        {
            _services = services; 
        }
        [HttpGet]
        public async Task<ActionResult<List<ResponseBarDto>>> GetAll()
        {
            return Ok(await _services.GetAllAsync());
        }
        [HttpGet("getById/{id}")]
        public async Task<ActionResult<ResponseBarDto>> GetById(int id)
        {
            ResponseBarDto? bar = await _services.GetByIdAsync(id); 
            if(bar is null)
            {
                return NotFound($"No Protein Bar with {id} exists");
            }
            return Ok(bar); 
        }
        [HttpPost("create")]
        public async Task<ActionResult<ResponseBarDto>> AddBar([FromBody] CreateBarDto dto)
        {
            ResponseBarDto bar = await _services.CreateAsync(dto); 
            return CreatedAtAction(nameof(GetById), new {id = bar.Id}, bar); 
        }
//         {
//     "Name" : "Peppermint Bark", 
//     "brand": "Barebells",
//     "calories":  200,
//     "protein": 20, 
//     "hasTried": true, 
//     "review": "One of my favorite bars of all time. Has a nice chew, almost like a built puff. Crunchies balance it", 
//     "rating": 10
// }
        [HttpPut("update/{id}")]
        public async Task<ActionResult<ResponseBarDto>> Update(int id, [FromBody] UpdateBarDto dto)
        {
            ResponseBarDto? bar = await _services.UpdateAsync(id, dto); 
            if(bar is null)
            {
               return NotFound($"No Protein Bar with {id} exists"); 
            }
            return Ok(bar); 
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _services.DeleteAsync(id);
            if (!isDeleted)
            {
                return NotFound($"No Protein Bar with {id} exists");
            }
            return NoContent(); 
        }
    }
}