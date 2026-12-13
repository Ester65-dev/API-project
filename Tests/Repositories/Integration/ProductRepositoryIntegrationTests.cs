using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositorys;
using Tests.TestData;

namespace Tests.Repositories.Integration
{
    public class ProductRepositoryIntegrationTests : IDisposable
    {
        private const int FirstPage = 1;
        private const int PageSize = 10;

        private readonly DbContextOptions<estyUsersContext> _options = TestDatabase.CreateSeeded();
        private readonly estyUsersContext _context;
        private readonly ProductRepository _repository;

        public ProductRepositoryIntegrationTests()
        {
            _context = new estyUsersContext(_options);
            _repository = new ProductRepository(_context);
        }

        public void Dispose() => _context.Dispose();

        [Fact]
        public async Task GetProducts_NoFilters_ReturnsAllSortedByPriceWithCategory()
        {
            var (items, totalCount) = await _repository.GetProductsAsync(FirstPage, PageSize, null, null, null, []);

            Assert.Equal(TestEntities.Products().Count, totalCount);
            Assert.Equal(items.OrderBy(p => p.Price), items);
            Assert.All(items, p => Assert.NotNull(p.Category));
        }

        [Fact]
        public async Task GetProducts_AllFiltersTogether_ReturnsOnlyMatching()
        {
            var (items, totalCount) = await _repository.GetProductsAsync(
                FirstPage, PageSize, "silver", minPrice: 60, maxPrice: 100, [TestEntities.NecklacesCategoryId]);

            Product product = Assert.Single(items);
            Assert.Equal(TestEntities.SilverChainId, product.Id);
            Assert.Equal(1, totalCount);
        }

        [Fact]
        public async Task GetProducts_SeveralCategories_ReturnsProductsOfAll()
        {
            var (_, totalCount) = await _repository.GetProductsAsync(
                FirstPage, PageSize, null, null, null, [TestEntities.RingsCategoryId, TestEntities.NecklacesCategoryId]);

            Assert.Equal(TestEntities.Products().Count, totalCount);
        }

        [Fact]
        public async Task GetProducts_PageBeyondData_ReturnsEmptyItemsWithTotal()
        {
            var (items, totalCount) = await _repository.GetProductsAsync(position: 5, skip: PageSize, null, null, null, []);

            Assert.Empty(items);
            Assert.Equal(TestEntities.Products().Count, totalCount);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsProductWithCategory()
        {
            Product product = await _repository.GetById(TestEntities.PearlNecklaceId);

            Assert.Equal("Necklaces", product.Category.CategoryName);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            Product product = await _repository.GetById(TestEntities.UnknownId);

            Assert.Null(product);
        }
    }
}
