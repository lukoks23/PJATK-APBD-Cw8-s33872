using cw8.DTOs;
using cw8.Services;
using Microsoft.AspNetCore.Mvc;

namespace cw8.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IPatientService patientService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPatientsAsync(string? name, CancellationToken token)
    {
        return Ok(await patientService.GetAllPatientsAsync(name, token));
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AddPatientBedAssignmentsAsync([FromBody] PostDto postDto,[FromRoute]string pesel, CancellationToken token)
    {
        return Created("Created: ",await patientService.AddBedAssignmentAsync(postDto, pesel, token));
    }
}