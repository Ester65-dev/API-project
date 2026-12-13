using DTO;
using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using MyWebApi.Controllers;
using Service;
using Tests.TestData;

namespace Tests.Controllers
{
    public class CategoryControllerTests
    {
        private readonly Mock<ICategoryService> _categoryService = new();
        private readonly CategoryController _controller;

        public CategoryControllerTests()
        {
            _controller = new CategoryController(_categoryService.Object, TestMapper.Create());
        }

        [Fact]
        public async Task Get_ReturnsOkWithCategoriesAsDtos()
        {
            _categoryService.Setup(s => s.GetCategory()).ReturnsAsync(TestEntities.Categories());

            ActionResult<IEnumerable<CategoryDTO>> result = await _controller.Get();

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            IEnumerable<CategoryDTO> categories = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value);
            Assert.Equal(["Rings", "Necklaces"], categories.Select(c => c.CategoryName));
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsOkWithEmptyList()
        {
            _categoryService.Setup(s => s.GetCategory()).ReturnsAsync([]);

            ActionResult<IEnumerable<CategoryDTO>> result = await _controller.Get();

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value));
        }
    }
}
