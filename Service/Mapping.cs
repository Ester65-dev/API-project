using AutoMapper;
using Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;
using DTO;

namespace Service
{
    public class Mapping:Profile
    {
        public Mapping()
        {
            CreateMap<Product, ProductDTOGet>().ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName));
            
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, UserDtoRegister>().ReverseMap();
            CreateMap<loguser, UserDtoLogin>().ReverseMap();
            CreateMap<UserDtoUpdate, User>();

            CreateMap<Order, OrderDTOGet>();
            CreateMap<OrderItem, OrderItemGetDTO>()
            .ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName));
            CreateMap<OrderDTOCreate, Order>();
            CreateMap<OrderItemCreateDTO, OrderItem>();

            CreateMap<Category, CategoryDTO>().ReverseMap();

        }
    }
}
