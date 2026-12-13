using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Tests.TestData
{
    /// <summary>
    /// An in-memory stand-in for the estyUsers database, used by the repository integration tests.
    /// Each call creates a separate database, so tests never share data.
    /// </summary>
    public static class TestDatabase
    {
        public static DbContextOptions<estyUsersContext> CreateEmpty() =>
            new DbContextOptionsBuilder<estyUsersContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        public static DbContextOptions<estyUsersContext> CreateSeeded()
        {
            DbContextOptions<estyUsersContext> options = CreateEmpty();

            using estyUsersContext context = new(options);
            context.Categories.AddRange(TestEntities.Categories());
            context.Products.AddRange(TestEntities.Products());
            context.Users.AddRange(TestEntities.Users());
            context.Orders.AddRange(TestEntities.Orders());
            context.SaveChanges();

            return options;
        }
    }
}
