using Entities.Models;
using Moq;
using Repositorys;
using Service;
using Tests.TestData;

namespace Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repository = new();
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _service = new ProductService(_repository.Object);
        }

        [Fact]
        public async Task GetProducts_PassesFiltersAndReturnsRepositoryResult()
        {
            List<Product> products = TestEntities.Products();
            int?[] categoryIds = [TestEntities.RingsCategoryId];
            _repository
                .Setup(r => r.GetProductsAsync(2, 5, "ring", 10, 300, categoryIds))
                .ReturnsAsync((products, products.Count));

            var (items, totalCount) = await _service.GetProductsAsync(2, 5, "ring", 10, 300, categoryIds);

            Assert.Same(products, items);
            Assert.Equal(products.Count, totalCount);
        }

        [Fact]
        public async Task GetById_ReturnsProductFromRepository()
        {
            Product ring = TestEntities.Products()[0];
            _repository.Setup(r => r.GetById(TestEntities.SilverRingId)).ReturnsAsync(ring);

            Product result = await _service.GetById(TestEntities.SilverRingId);

            Assert.Same(ring, result);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            // No setup: an unconfigured mock returns null, like the repository does for an unknown id.
            Product result = await _service.GetById(TestEntities.UnknownId);

            Assert.Null(result);
        }
    }
}
