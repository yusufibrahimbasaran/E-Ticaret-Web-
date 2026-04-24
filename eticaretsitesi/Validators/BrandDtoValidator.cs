using FluentValidation;
using eticaretsitesi.DTOs;

namespace eticaretsitesi.Validators
{
    public class BrandDtoValidator : AbstractValidator<BrandDto>
    {
        public BrandDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Marka adı zorunludur.")
                .MaximumLength(50).WithMessage("Marka adı en fazla 50 karakter olabilir.");
        }
    }
}
