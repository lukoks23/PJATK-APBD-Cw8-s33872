using cw8.DTOs;

namespace cw8.Services;

public interface IPatientService
{
    Task<IEnumerable<PatientDto>> GetAllPatientsAsync(string? name, CancellationToken ct);
    Task<PostResDto> AddBedAssignmentAsync(PostDto postDto, string pesel, CancellationToken ct);
}