using Entities.Models;
using Repositorys;
using Tests.TestData;

namespace Tests.Repositories.Integration
{
    public class CategoryRepositoryIntegrationTests
    {
        [Fact]
        public async Task GetCategory_ReturnsEverySavedCategory()
        {
            using estyUsersContext context = new(TestDatabase.CreateSeeded());
            CategoryRepository repository = new(context);

            IEnumerable<Category> categories = await repository.GetCategory();

            Assert.Equal(TestEntities.Categories().Count, categories.Count());
        }

        [Fact]
        public async Task GetCategory_EmptyDatabase_ReturnsEmptyList()
        {
            using estyUsersContext context = new(TestDatabase.CreateEmpty());
            CategoryRepository repository = new(context);

            IEnumerable<Category> categories = await repository.GetCategory();

            Assert.Empty(categories);
        }
    }
}
