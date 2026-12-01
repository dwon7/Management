using FluentValidation;
using HongHaDSS.API.DTOs.Academic;
using HongHaDSS.API.DTOs.Auth;
using HongHaDSS.API.DTOs.Risk;
using HongHaDSS.API.DTOs.Student;

namespace HongHaDSS.API.Validators;

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Tên đăng nhập không được trống");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Mật khẩu không được trống");
    }
}

public class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MinimumLength(4).WithMessage("Tên đăng nhập tối thiểu 4 ký tự");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Email không hợp lệ");
        RuleFor(x => x.Password).MinimumLength(8).WithMessage("Mật khẩu tối thiểu 8 ký tự");
        RuleFor(x => x.FullName).NotEmpty().WithMessage("Họ tên không được trống");
    }
}

public class StudentCreateValidator : AbstractValidator<StudentCreateDto>
{
    public StudentCreateValidator()
    {
        RuleFor(x => x.StudentCode).NotEmpty().WithMessage("Mã sinh viên không được trống");
        RuleFor(x => x.FullName).NotEmpty().WithMessage("Họ tên không được trống");
        RuleFor(x => x.MajorId).GreaterThan(0).WithMessage("Chưa chọn ngành học");
        RuleFor(x => x.CohortYear).InclusiveBetween(2000, 2100).WithMessage("Khóa nhập học không hợp lệ");
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrEmpty(x.Email)).WithMessage("Email không hợp lệ");
    }
}

public class GradeUpsertValidator : AbstractValidator<GradeUpsertDto>
{
    public GradeUpsertValidator()
    {
        RuleFor(x => x.EnrollmentId).GreaterThan(0);
        RuleFor(x => x.AttendanceScore).InclusiveBetween(0, 10).WithMessage("Điểm chuyên cần phải trong khoảng 0-10");
        RuleFor(x => x.MidtermScore).InclusiveBetween(0, 10).WithMessage("Điểm giữa kỳ phải trong khoảng 0-10");
        RuleFor(x => x.FinalScore).InclusiveBetween(0, 10).WithMessage("Điểm cuối kỳ phải trong khoảng 0-10");
    }
}

public class RiskFactorConfigUpdateValidator : AbstractValidator<RiskFactorConfigUpdateDto>
{
    public RiskFactorConfigUpdateValidator()
    {
        RuleFor(x => x.Weight).InclusiveBetween(0, 100).WithMessage("Trọng số phải trong khoảng 0-100%");
    }
}
