using AutoMapper;
using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.DTOs.Academic;
using HongHaDSS.API.Repositories;

namespace HongHaDSS.API.Services.Academic;

// ---------------- Attendance (Điểm danh) ----------------
public interface IAttendanceService
{
    Task<AttendanceDto> RecordAsync(AttendanceCreateDto dto);
    Task<List<AttendanceDto>> GetByStudentAsync(int studentId);
}

public class AttendanceService : IAttendanceService
{
    private readonly IRepository<Attendance> _repo;
    private readonly IMapper _mapper;
    public AttendanceService(IRepository<Attendance> repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

    public async Task<AttendanceDto> RecordAsync(AttendanceCreateDto dto)
    {
        var entity = _mapper.Map<Attendance>(dto);
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<AttendanceDto>(entity);
    }

    public async Task<List<AttendanceDto>> GetByStudentAsync(int studentId) =>
        _mapper.Map<List<AttendanceDto>>(await _repo.FindAsync(a => a.StudentId == studentId));
}

// ---------------- Tuition (Học phí) ----------------
public interface ITuitionService
{
    Task<TuitionDto> CreateAsync(TuitionCreateDto dto);
    Task<List<TuitionDto>> GetByStudentAsync(int studentId);
}

public class TuitionService : ITuitionService
{
    private readonly IRepository<Tuition> _repo;
    private readonly IMapper _mapper;
    public TuitionService(IRepository<Tuition> repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

    private static Domain.Enums.TuitionStatus ComputeStatus(decimal due, decimal paid, DateTime dueDate) =>
        paid >= due ? Domain.Enums.TuitionStatus.Paid :
        paid > 0 ? Domain.Enums.TuitionStatus.PartiallyPaid :
        DateTime.UtcNow > dueDate ? Domain.Enums.TuitionStatus.Overdue : Domain.Enums.TuitionStatus.Unpaid;

    public async Task<TuitionDto> CreateAsync(TuitionCreateDto dto)
    {
        var entity = _mapper.Map<Tuition>(dto);
        entity.Status = ComputeStatus(dto.AmountDue, dto.AmountPaid, dto.DueDate);
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<TuitionDto>(entity);
    }

    public async Task<List<TuitionDto>> GetByStudentAsync(int studentId) =>
        _mapper.Map<List<TuitionDto>>(await _repo.FindAsync(t => t.StudentId == studentId));
}

// ---------------- DisciplinaryRecord (Kỷ luật) ----------------
public interface IDisciplinaryService
{
    Task<DisciplinaryRecordDto> CreateAsync(DisciplinaryCreateDto dto);
    Task<List<DisciplinaryRecordDto>> GetByStudentAsync(int studentId);
}

public class DisciplinaryService : IDisciplinaryService
{
    private readonly IRepository<DisciplinaryRecord> _repo;
    private readonly IMapper _mapper;
    public DisciplinaryService(IRepository<DisciplinaryRecord> repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

    public async Task<DisciplinaryRecordDto> CreateAsync(DisciplinaryCreateDto dto)
    {
        var entity = _mapper.Map<DisciplinaryRecord>(dto);
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<DisciplinaryRecordDto>(entity);
    }

    public async Task<List<DisciplinaryRecordDto>> GetByStudentAsync(int studentId) =>
        _mapper.Map<List<DisciplinaryRecordDto>>(await _repo.FindAsync(d => d.StudentId == studentId));
}
