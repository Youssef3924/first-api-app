using C48_API_Project_G01.DTOS.clinics;
using C48_API_Project_G02.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace C48_API_Project_G02.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicController(IClinicService clinicService)
                {
            _clinicService = clinicService;
        }
        #region Get All
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
        => Ok(await _clinicService.GetAllAsync(ct));
        #endregion
        #region Get By Id
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>>GetById(int id,CancellationToken ct)
        {
            var clinic = await _clinicService.GetByIdAsync(id, ct);
            return clinic is null ? NotFound() : Ok(clinic);
        }

        #endregion
        #region Create 
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDto>>Create(CreateClinicDto dto,CancellationToken ct)
        {
            var clinic = await _clinicService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }
        #endregion
        #region Update
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult>Update(int id,UpdateClinicDto dto,CancellationToken ct)
        {
            return await _clinicService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
        }
        #endregion
        #region Delete
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
            => await _clinicService.DeleteAsync(id, ct) ? NoContent() : NotFound();
        #endregion
        #region Change Status
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id, UpdateClinicStatusDto dto, CancellationToken ct)
            => await _clinicService.ChangeStatusAsync(id, dto, ct) ? NoContent() : NotFound();
        #endregion
    }
}
