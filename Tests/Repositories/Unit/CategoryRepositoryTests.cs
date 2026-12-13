using Entities.Models;
using MockQueryable.Moq;
using Moq;
using Repositorys;
using Tests.TestData;

namespace Tests.Repositories.Unit
{
    public class CategoryRepositoryTests
    {
        private static CategoryRepository CreateRepository(List<Category> categories)
        {
            Mock<estyUsersContext> context = new();
            context.Setup(c => c.Categories).Returns(categories.BuildMockDbSet().Object);
            return new CategoryRepository(context.Object);
        }

        [Fact]
        public async Task GetCategory_ReturnsEveryCategory()
        {
            CategoryRepository repository = CreateRepository(TestEntities.Categories());

            IEnumerable<Category> categories = await repository.GetCategory();

            Assert.Equal(["Rings", "Necklaces"], categories.Select(c => c.CategoryName));
        }

        [Fact]
        public async Task GetCategory_NoCategories_ReturnsEmptyList()
        {
            CategoryRepository repository = CreateRepository([]);

            IEnumerable<Category> categories = await repository.GetCategory();

            Assert.Empty(categories);
        }
    }
}
