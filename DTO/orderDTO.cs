using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public record OrderItemCreateDTO(int ProductId, int Quantity);
    public record OrderDTOCreate(int UserId, int OrderSum, List<OrderItemCreateDTO> OrderItems);
    public record OrderItemGetDTO(int ProductId, string ProductName, int Quantity);
    public record OrderDTOGet(int Id, DateOnly OrderDate, int OrderSum, int UserId, List<OrderItemGetDTO> OrderItems);

}