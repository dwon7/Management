using AutoMapper;
using HongHaDSS.API.Domain.Entities;
using HongHaDSS.API.DTOs.Academic;

namespace HongHaDSS.API.Mappings;

/// <summary>
/// Cấu hình AutoMapper cho các entity/DTO có quan hệ 1:1 đơn giản (giữ nguyên công nghệ như bản
/// LibrarySystem). Các DTO tổng hợp dữ liệu từ nhiều bảng (StudentDetailDto, RiskAssessmentDto,
/// StudyPathRecommendationDto...) được map thủ công trong Service để kiểm soát rõ luồng tính toán
/// của mô hình DSS.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Faculty, FacultyDto>();
        CreateMap<FacultyDto, Faculty>();

        CreateMap<Attendance, AttendanceDto>();
        CreateMap<AttendanceCreateDto, Attendance>();

        CreateMap<Tuition, TuitionDto>();
        CreateMap<TuitionCreateDto, Tuition>();

        CreateMap<DisciplinaryRecord, DisciplinaryRecordDto>();
        CreateMap<DisciplinaryCreateDto, DisciplinaryRecord>();
    }
}
