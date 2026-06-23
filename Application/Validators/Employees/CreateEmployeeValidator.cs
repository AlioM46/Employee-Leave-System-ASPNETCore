using Application.Dtos.Employees;
using FluentValidation;



namespace Application.Validators.Employees;

public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeRequestDto>
{
    public CreateEmployeeValidator()
    {
        RuleFor(x => x.Name)
                    .NotEmpty().WithMessage("اسم الموظف مطلوب.")
                    .MinimumLength(3).WithMessage("الاسم يجب أن لا يقل عن 3 أحرف.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("البريد الإلكتروني مطلوب.")
            .EmailAddress().WithMessage("صيغة البريد الإلكتروني غير صحيحة.");

        RuleFor(x => x.Department)
            .NotEmpty().WithMessage("اسم القسم مطلوب.");

        // RuleFor(x => x.ManagerId)
        //     // 💡 هذا السطر السحري يخبر الـ Validator: "إذا كان الحقل null، تخطى كل الشروط واعتبره ناجحاً"
        //     .Cascade(CascadeMode.Stop)

        //     // الشرط الأول: رقم موجب أو صفر (يشتغل فقط إذا لم يكن null)
        //     .GreaterThanOrEqualTo(0)
        //     .WithMessage("معرف المدير يجب أن يكون رقمًا موجبًا أو صفرًا.")

        //     // الشرط الثاني: لا يساوي الـ Id الخاص بنفس الموظف (يشتغل فقط إذا لم يكن null)
        //     .Must((model, managerId) => managerId != model.Id)
        //     .WithMessage("لا يمكن أن يكون المدير هو نفسه الموظف.")

        //     // 💡 نؤكد على تشغيل السلسلة كاملة فقط عند وجود قيمة
        //     .When(x => x.ManagerId.HasValue);
    }
}