using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ProductAPI.Application.DTOs;
using ProductAPI.Domain.Entites;

namespace ProductAPI.Application.Mapping
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductResponseDto>();

            CreateMap<CreateProductDto, Product>();

            CreateMap<UpdateProductDto, Product>();

            CreateMap<Item, ItemDto>();

            CreateMap<CreateItemDto, Item>();

            CreateMap<UpdateItemDto, Item>();
        }
    }
}
