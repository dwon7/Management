using AutoMapper;
using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.DTOs.Academic;
using HongHaDSS.API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HongHaDSS.API.Services.Academic;

// ---------------- Faculty (Khoa/Viện) ----------------
public interface IFacultyService
{
    Task<List<FacultyDto>> GetAllAsync();
    Task<FacultyDto> CreateAsync(FacultyDto dto);
    Task<bool> UpdateAsync(int id, FacultyDto dto);
    Task<bool> DeleteAsync(int id);
}

public class FacultyService : IFacultyService
{
    private readonly IRepository<Faculty> _repo;
    private readonly IMapper _mapper;
    public FacultyService(IRepository<Faculty> repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

    public async Task<List<FacultyDto>> GetAllAsync() =>
        _mapper.Map<List<FacultyDto>>(await _repo.GetAllAsync());

    public async Task<FacultyDto> CreateAsync(FacultyDto dto)
    {
        var entity = _mapper.Map<Faculty>(dto);
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<FacultyDto>(entity);
    }

    public async Task<bool> UpdateAsync(int id, FacultyDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;
        entity.Code = dto.Code; entity.Name = dto.Name; entity.UpdatedAt = DateTime.UtcNow;
        _repo.Update(entity);
        return await _repo.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;
        _repo.Remove(entity);
        return await _repo.SaveChangesAsync();
    }
}

// ---------------- Major (Ngành đào tạo) ----------------
public interface IMajorService
{
    Task<List<MajorDto>> GetAllAsync();
    Task<MajorDto?> GetByIdAsync(int id);
    Task<MajorDto> CreateAsync(MajorDto dto);
    Task<bool> UpdateAsync(int id, MajorDto dto);
    Task<bool> DeleteAsync(int id);
}

public class MajorService : IMajorService
{
    private readonly IRepository<Major> _repo;
    public MajorService(IRepository<Major> repo) => _repo = repo;

    private static MajorDto ToDto(Major m) => new()
    {
        Id = m.Id, Code = m.Code, Name = m.Name, FacultyId = m.FacultyId,
        FacultyName = m.Faculty?.Name, TotalCreditsRequired = m.TotalCreditsRequired, TotalSemesters = m.TotalSemesters
    };

    public async Task<List<MajorDto>> GetAllAsync() =>
        await _repo.Query().Include(m => m.Faculty).Select(m => ToDto(m)).ToListAsync();

    public async Task<MajorDto?> GetByIdAsync(int id)
    {
        var m = await _repo.Query().Include(x => x.Faculty).FirstOrDefaultAsync(x => x.Id == id);
        return m == null ? null : ToDto(m);
    }

    public async Task<MajorDto> CreateAsync(MajorDto dto)
    {
        var entity = new Major
        {
            Code = dto.Code, Name = dto.Name, FacultyId = dto.FacultyId,
            TotalCreditsRequired = dto.TotalCreditsRequired, TotalSemesters = dto.TotalSemesters
        };
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, MajorDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;
        entity.Code = dto.Code; entity.Name = dto.Name; entity.FacultyId = dto.FacultyId;
        entity.TotalCreditsRequired = dto.TotalCreditsRequired; entity.TotalSemesters = dto.TotalSemesters;
        entity.UpdatedAt = DateTime.UtcNow;
        _repo.Update(entity);
        return await _repo.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;
        _repo.Remove(entity);
        return await _repo.SaveChangesAsync();
    }
}

// ---------------- ClassRoom (Lớp sinh hoạt) ----------------
public interface IClassRoomService
{
    Task<List<ClassRoomDto>> GetAllAsync();
    Task<ClassRoomDto> CreateAsync(ClassRoomDto dto);
    Task<bool> UpdateAsync(int id, ClassRoomDto dto);
    Task<bool> DeleteAsync(int id);
}

public class ClassRoomService : IClassRoomService
{
    private readonly IRepository<ClassRoom> _repo;
    public ClassRoomService(IRepository<ClassRoom> repo) => _repo = repo;

    private static ClassRoomDto ToDto(ClassRoom c) => new()
    {
        Id = c.Id, Code = c.Code, Name = c.Name, MajorId = c.MajorId, CohortYear = c.CohortYear,
        AdvisorUserId = c.AdvisorUserId, AdvisorName = c.Advisor?.FullName
    };

    public async Task<List<ClassRoomDto>> GetAllAsync() =>
        await _repo.Query().Include(c => c.Advisor).Select(c => ToDto(c)).ToListAsync();

    public async Task<ClassRoomDto> CreateAsync(ClassRoomDto dto)
    {
        var entity = new ClassRoom
        {
            Code = dto.Code, Name = dto.Name, MajorId = dto.MajorId,
            CohortYear = dto.CohortYear, AdvisorUserId = dto.AdvisorUserId
        };
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, ClassRoomDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;
        entity.Code = dto.Code; entity.Name = dto.Name; entity.MajorId = dto.MajorId;
        entity.CohortYear = dto.CohortYear; entity.AdvisorUserId = dto.AdvisorUserId; entity.UpdatedAt = DateTime.UtcNow;
        _repo.Update(entity);
        return await _repo.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;
        _repo.Remove(entity);
        return await _repo.SaveChangesAsync();
    }
}
