using AutoMapper;
using ProductCrud.DTOs;
using ProductCrud.Models;

namespace ProductCrud.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductReadDto>();
        CreateMap<ProductCreateDto, Product>();
        CreateMap<ProductUpdateDto, Product>();
    }
}
