using AutoMapper;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;

namespace LearnDOTNet.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductReadDto>();
            CreateMap<CreateProductDto, Product>();
            CreateMap<ProductUpdateDto, Product>();
        }
    }
}
