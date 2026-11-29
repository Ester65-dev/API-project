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
            CreateMap<Product, ProductDTOGet>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, UserDtoRegister>().ReverseMap();
            CreateMap<loguser, UserDtoLogin>().ReverseMap();

           

            CreateMap<Order, OrderDTOCreate>().ReverseMap();
            CreateMap<Order, OrderDTOGet>().ReverseMap();
            CreateMap<OrderItem, OrderItemDTO>().ReverseMap();

            CreateMap<Category, CategoryDTO>().ReverseMap();

        }
    }
}
