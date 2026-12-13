using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{

    public record ProductDTOGet(
        int Id,
        string ProductName,
        string CategoryName,
        int? Price,
        string Description,
        string ImageName
        );

    public record ProductsPageDTO(List<ProductDTOGet> Items, int TotalCount);
}