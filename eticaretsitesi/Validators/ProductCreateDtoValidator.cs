using FluentValidation;
using eticaretsitesi.DTOs;

namespace eticaretsitesi.Validators
{
    public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDto>
    {
        public ProductCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ürün adı zorunludur.")
                .MaximumLength(100).WithMessage("Ürün adı en fazla 100 karakter olabilir.");

            RuleFor(x => x.Price)
                .NotEmpty().WithMessage("Fiyat alanı zorunludur.")
                .GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");

            RuleFor(x => x.Stock)
                .NotNull().WithMessage("Stok miktarı zorunludur.")
                .GreaterThanOrEqualTo(0).WithMessage("Stok miktarı negatif olamaz.");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Lütfen bir kategori seçiniz.");

            RuleFor(x => x.BrandId)
                .NotEmpty().WithMessage("Lütfen bir marka seçiniz.");
        }
    }
}
