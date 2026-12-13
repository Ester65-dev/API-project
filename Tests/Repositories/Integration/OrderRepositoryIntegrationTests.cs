using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositorys;
using Tests.TestData;

namespace Tests.Repositories.Integration
{
    public class OrderRepositoryIntegrationTests : IDisposable
    {
        private readonly DbContextOptions<estyUsersContext> _options = TestDatabase.CreateSeeded();
        private readonly estyUsersContext _context;
        private readonly OrderRepository _repository;

        public OrderRepositoryIntegrationTests()
        {
            _context = new estyUsersContext(_options);
            _repository = new OrderRepository(_context);
        }

        public void Dispose() => _context.Dispose();

        [Fact]
        public async Task PostOrder_SavesOrderWithItems()
        {
            Order newOrder = new()
            {
                UserId = TestEntities.SaraId,
                OrderDate = new DateOnly(2026, 3, 1),
                OrderSum = 80,
                OrderItems = [new OrderItem { ProductId = TestEntities.SilverChainId, Quantity = 1 }],
            };

            Order saved = await _repository.PostOrder(newOrder);

            using estyUsersContext verifyContext = new(_options);
            Order? stored = await verifyContext.Orders.Include(o => o.OrderItems).SingleOrDefaultAsync(o => o.Id == saved.Id);
            Assert.NotNull(stored);
            Assert.Single(stored.OrderItems);
        }

        [Fact]
        public async Task GetOrderById_ExistingId_LoadsItemsAndProducts()
        {
            Order order = await _repository.GetOrderById(TestEntities.SaraOrderId);

            Assert.Equal(2, order.OrderItems.Count);
            Assert.All(order.OrderItems, item => Assert.NotNull(item.Product));
        }

        [Fact]
        public async Task GetOrderById_UnknownId_ReturnsNull()
        {
            Order order = await _repository.GetOrderById(TestEntities.UnknownId);

            Assert.Null(order);
        }

        [Fact]
        public async Task GetOrder_ReturnsEveryOrderWithProducts()
        {
            IEnumerable<Order> orders = await _repository.GetOrder();

            Assert.Equal(TestEntities.Orders().Count, orders.Count());
            Assert.All(orders.SelectMany(o => o.OrderItems), item => Assert.NotNull(item.Product));
        }
    }
}
