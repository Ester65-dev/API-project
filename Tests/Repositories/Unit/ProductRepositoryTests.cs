using Entities.Models;
using MockQueryable.Moq;
using Moq;
using Repositorys;
using Tests.TestData;

namespace Tests.Repositories.Unit
{
    public class ProductRepositoryTests
    {
        private const int FirstPage = 1;
        private const int PageSize = 10;

        private readonly List<Product> _products = TestEntities.ProductsWithCategories();
        private readonly ProductRepository _repository;

        public ProductRepositoryTests()
        {
            Mock<estyUsersContext> context = new();
            context.Setup(c => c.Products).Returns(_products.BuildMockDbSet().Object);
            _repository = new ProductRepository(context.Object);
        }

        [Fact]
        public async Task GetProducts_NoFilters_ReturnsAllSortedByPrice()
        {
            var (items, totalCount) = await _repository.GetProductsAsync(FirstPage, PageSize, null, null, null, []);

            Assert.Equal(_products.Count, totalCount);
            Assert.Equal(items.OrderBy(p => p.Price), items);
        }

        [Fact]
        public async Task GetProducts_DescriptionFilter_ReturnsOnlyMatching()
        {
            var (items, totalCount) = await _repository.GetProductsAsync(FirstPage, PageSize, "silver", null, null, []);

            Assert.Equal(2, totalCount);
            Assert.All(items, p => Assert.Contains("silver", p.Description));
        }

        [Fact]
        public async Task GetProducts_PriceRange_ReturnsOnlyProductsInRange()
        {
            var (items, _) = await _repository.GetProductsAsync(FirstPage, PageSize, null, 60, 150, []);

            Assert.Equal([TestEntities.SilverChainId, TestEntities.PearlNecklaceId], items.Select(p => p.Id));
        }

        [Fact]
        public async Task GetProducts_CategoryFilter_ReturnsOnlyThatCategory()
        {
            var (items, _) = await _repository.GetProductsAsync(FirstPage, PageSize, null, null, null, [TestEntities.RingsCategoryId]);

            Assert.All(items, p => Assert.Equal(TestEntities.RingsCategoryId, p.CategoryId));
        }

        [Fact]
        public async Task GetProducts_SecondPage_SkipsFirstPageButCountsAll()
        {
            var (items, totalCount) = await _repository.GetProductsAsync(position: 2, skip: 3, null, null, null, []);

            Assert.Single(items);
            Assert.Equal(_products.Count, totalCount);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsProduct()
        {
            Product product = await _repository.GetById(TestEntities.GoldRingId);

            Assert.Equal("Gold ring", product.ProductName);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            Product product = await _repository.GetById(TestEntities.UnknownId);

            Assert.Null(product);
        }
    }
}
