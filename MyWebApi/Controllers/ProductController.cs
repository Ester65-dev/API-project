using AutoMapper;
using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Service;
using DTO;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {


        IMapper mapper;
        IProductService ProductService;

        public ProductController(IProductService ProductService, IMapper mapper)
        {
            this.ProductService = ProductService;
            this.mapper = mapper;
        }

      

        [HttpGet]
        public async Task<ActionResult<ProductsPageDTO>> GetProductsAsync(
             int position = 1, int skip = 10, string? desc = null,
             int? minPrice = null, int? maxPrice = null, [FromQuery] int?[]? categoryId = null)
        {
             if (position < 1 || skip < 1)
                  return BadRequest("position and skip must be at least 1");

             var (items, totalCount) = await ProductService.GetProductsAsync(
              position, skip, desc, minPrice, maxPrice, categoryId ?? []);
            return Ok(new ProductsPageDTO(mapper.Map<List<ProductDTOGet>>(items), totalCount));
        }





        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTOGet>> Get(int id)
        {
        var product = await ProductService.GetById(id);
        if (product == null)
             return NotFound();
        return Ok(mapper.Map<ProductDTOGet>(product));
        }

       
    }
}
