using AutoMapper;
using eticaretsitesi.DTOs;
using eticaretsitesi.Models;
using System.Linq;

namespace eticaretsitesi.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Category Mapping
            CreateMap<Category, CategoryDto>().ReverseMap();

            // Product Mapping (To List/Read operations)
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand != null ? src.Brand.Name : string.Empty))
                .ForMember(dest => dest.MainImageUrl, opt => opt.MapFrom(src => 
                    src.ProductImages != null && src.ProductImages.Any() 
                    ? src.ProductImages.First().ImageUrl 
                    : string.Empty));
                    
            CreateMap<Product, ProductCreateDto>().ReverseMap();
            CreateMap<ProductDto, Product>();
            // Brand Mapping
            CreateMap<Brand, BrandDto>().ReverseMap();

            // Order Mapping
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.Name} {src.User.Surname}" : "Anonim"));

            // OrderItem Mapping
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : "Silinmiş Ürün"));
        }
    }
}
