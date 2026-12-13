using Entities.Models;
using Moq;
using Repositorys;
using Service;
using Tests.TestData;

namespace Tests.Services
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task GetCategory_ReturnsCategoriesFromRepository()
        {
            List<Category> categories = TestEntities.Categories();
            Mock<ICategoryRepository> repository = new();
            repository.Setup(r => r.GetCategory()).ReturnsAsync(categories);
            CategoryService service = new(repository.Object);

            IEnumerable<Category> result = await service.GetCategory();

            Assert.Same(categories, result);
        }
    }
}
