using FluentValidation;
using Application.Dtos.LeaveRequests;

namespace Application.Validations.LeaveRequests;

public class CreateLeaveRequestValidator : AbstractValidator<CreateLeaveRequestDto>
{
    public CreateLeaveRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("معرّف الموظف مطلوب.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("تاريخ بدء الإجازة مطلوب.")
            .GreaterThanOrEqualTo(DateTime.Today).WithMessage("لا يمكن أن يكون تاريخ البدء في الماضي.");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("تاريخ نهاية الإجازة مطلوب.")
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("تاريخ نهاية الإجازة لا يمكن أن يكون قبل تاريخ البدء.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("سبب الإجازة مطلوب.")
            .MaximumLength(500).WithMessage("السبب لا يمكن أن يتجاوز 500 حرف.");
    }
}