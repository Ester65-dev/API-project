using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{

    public record ProductDTOGet(
        int Id,
        string ProductName,
        string CategoryName,
        decimal Price,
        string Description,
        string ImageName
        );


}