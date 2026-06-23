using Application.Dtos.LeaveRequests;
using FluentValidation;
using System;

namespace Application.Validators.LeaveRequest;

public class UpdateLeaveRequestValidator : AbstractValidator<LeaveRequestUpdateDto>
{
    public UpdateLeaveRequestValidator()
    {

        // RuleFor(x => x.Id)
        //     .NotEmpty().WithMessage("معرّف طلب الإجازة مطلوب لإتمام عملية التعديل.");

        RuleFor(x => x.StartDate)
            .GreaterThanOrEqualTo(DateTime.Today)
            .WithMessage("لا يمكن أن يكون تاريخ البدء في الماضي.")
            .When(x => x.StartDate.HasValue);

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate!.Value)
            .WithMessage("تاريخ نهاية الإجازة لا يمكن أن يكون قبل تاريخ البدء.")
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);

        // hasValue => return true or false (if null or not)
        // #!.value => returns the value and if nullable will not cause an error exception. 

        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("السبب لا يمكن أن يتجاوز 500 حرف.")
            .When(x => !string.IsNullOrEmpty(x.Reason));
    }
}