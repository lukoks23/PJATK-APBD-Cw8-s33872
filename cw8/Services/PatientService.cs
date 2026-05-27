using cw8.DTOs;
using cw8.Exceptions;
using cw8.Infrastructure;
using cw8.Models;
using Microsoft.EntityFrameworkCore;

namespace cw8.Services;

public class PatientService(ApbdContext ctx) : IPatientService
{
    public async Task<IEnumerable<PatientDto>> GetAllPatientsAsync(string? name, CancellationToken ct)
    {
        var resp = await ctx.Patients.Where(p =>
            name == null || (p.LastName + " " + p.FirstName).Contains(name) || (p.FirstName + " " + p.LastName).Contains(name)
            ).Select(p => new PatientDto(p.Pesel, p.FirstName, p.LastName, p.Age, p.Sex ? "Male" : "Female",
            p.Admissions.Select(ad => new AdmissionDto(ad.Id, ad.AdmissionDate, ad.DischargeDate,
                new WardDto(ad.Ward.Id, ad.Ward.Name, ad.Ward.Description))).ToArray(),
            p.BedAssignments.Select(be => new BedAssignmentDto(be.Id, be.From, be.To,
                    new BedDto(be.Bed.Id,
                        new BedTypeDto(be.Bed.BedType.Id, be.Bed.BedType.Name, be.Bed.BedType.Description),
                        new RoomDto(be.Bed.Room.Id, be.Bed.Room.HasTv,
                            new WardDto(be.Bed.Room.Ward.Id, be.Bed.Room.Ward.Name, be.Bed.Room.Ward.Description)))))
                .ToArray())).ToArrayAsync(ct);
        if (resp.Length == 0)
        {
            throw new NotFoundException("Patient not found");
        }
        return resp;
    }

    public async Task<PostResDto> AddBedAssignmentAsync(PostDto postDto, string pesel, CancellationToken ct)
    {
        try
        {
            if (postDto.From > postDto.To)
            {
                throw new ConflictException("From and To are non chronological");
            }

            await ctx.Database.BeginTransactionAsync(ct);
            var patient = await ctx.Patients.Where(pe => pe.Pesel == pesel).FirstOrDefaultAsync(ct);
            if (patient == null)
            {
                throw new NotFoundException("Patient not found");
            }

            var bedType = await ctx.BedTypes.Where(bt => bt.Name == postDto.BedType).FirstOrDefaultAsync(ct);
            if (bedType == null)
            {
                throw new NotFoundException("BedType not found");
            }

            var ward = await ctx.Wards.Where(w => w.Name == postDto.Ward).FirstOrDefaultAsync(ct);
            if (ward == null)
            {
                throw new NotFoundException("Ward not found");
            }

            var bed = await ctx.Beds.Where(bed => bed.BedType == bedType && bed.Room.Ward.Name == ward.Name)
                .Where(bed => bed.BedAssignments.All(ass => ass.From > postDto.To || ass.To < postDto.From))
                .FirstOrDefaultAsync(ct);
            if (bed == null)
            {
                throw new NotFoundException("Available Bed not found");
            }

            var res = new BedAssignment { BedId = bed.Id, PatientPesel = pesel, From = postDto.From, To = postDto.To };
            await ctx.BedAssignments.AddAsync(res, ct);
            await ctx.SaveChangesAsync(ct);
            await ctx.Database.CommitTransactionAsync(ct);
            return new PostResDto(res.BedId, res.From, res.To);
        }
        catch (NotFoundException ex)
        {
            await ctx.Database.RollbackTransactionAsync(ct);
            throw;
        }
    }
}