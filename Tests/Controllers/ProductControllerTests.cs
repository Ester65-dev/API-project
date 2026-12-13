using DTO;
using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using MyWebApi.Controllers;
using Service;
using Tests.TestData;

namespace Tests.Controllers
{
    public class ProductControllerTests
    {
        private readonly Mock<IProductService> _productService = new();
        private readonly ProductController _controller;

        public ProductControllerTests()
        {
            _controller = new ProductController(_productService.Object, TestMapper.Create());
        }

        [Fact]
        public async Task GetProducts_ValidPaging_ReturnsPageWithItemsAndTotal()
        {
            List<Product> products = TestEntities.ProductsWithCategories();
            _productService
                .Setup(s => s.GetProductsAsync(1, 10, null, null, null, It.IsAny<int?[]>()))
                .ReturnsAsync((products, products.Count));

            ActionResult<ProductsPageDTO> result = await _controller.GetProductsAsync();

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            ProductsPageDTO page = Assert.IsType<ProductsPageDTO>(ok.Value);
            Assert.Equal(products.Count, page.TotalCount);
            Assert.Equal("Rings", page.Items[0].CategoryName);
        }

        [Fact]
        public async Task GetProducts_NoCategories_PassesEmptyArrayToService()
        {
            await _controller.GetProductsAsync(categoryId: null);

            _productService.Verify(
                s => s.GetProductsAsync(1, 10, null, null, null, It.Is<int?[]>(ids => ids.Length == 0)),
                Times.Once);
        }

        [Fact]
        public async Task GetProducts_PassesFiltersToService()
        {
            int?[] categoryIds = [TestEntities.RingsCategoryId];

            await _controller.GetProductsAsync(2, 5, "ring", 10, 300, categoryIds);

            _productService.Verify(s => s.GetProductsAsync(2, 5, "ring", 10, 300, categoryIds), Times.Once);
        }

        [Theory]
        [InlineData(0, 10)]
        [InlineData(1, 0)]
        [InlineData(-1, -1)]
        public async Task GetProducts_InvalidPaging_ReturnsBadRequest(int position, int skip)
        {
            ActionResult<ProductsPageDTO> result = await _controller.GetProductsAsync(position, skip);

            Assert.IsType<BadRequestObjectResult>(result.Result);
            _productService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsOkWithProduct()
        {
            Product ring = TestEntities.ProductsWithCategories()[0];
            _productService.Setup(s => s.GetById(ring.Id)).ReturnsAsync(ring);

            ActionResult<ProductDTOGet> result = await _controller.Get(ring.Id);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal("Silver ring", Assert.IsType<ProductDTOGet>(ok.Value).ProductName);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNotFound()
        {
            ActionResult<ProductDTOGet> result = await _controller.Get(TestEntities.UnknownId);

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
