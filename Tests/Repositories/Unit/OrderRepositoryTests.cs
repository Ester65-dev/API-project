using Entities.Models;
using Microsoft.EntityFrameworkCore;
using MockQueryable.Moq;
using Moq;
using Repositorys;
using Tests.TestData;

namespace Tests.Repositories.Unit
{
    public class OrderRepositoryTests
    {
        private readonly List<Order> _orders = TestEntities.OrdersWithProducts();
        private readonly Mock<DbSet<Order>> _ordersSet;
        private readonly Mock<estyUsersContext> _context = new();
        private readonly OrderRepository _repository;

        public OrderRepositoryTests()
        {
            _ordersSet = _orders.BuildMockDbSet();
            _context.Setup(c => c.Orders).Returns(_ordersSet.Object);
            _repository = new OrderRepository(_context.Object);
        }

        [Fact]
        public async Task PostOrder_AddsOrderAndSaves()
        {
            Order newOrder = new() { UserId = TestEntities.SaraId, OrderSum = 80 };

            Order result = await _repository.PostOrder(newOrder);

            Assert.Same(newOrder, result);
            _ordersSet.Verify(set => set.AddAsync(newOrder, It.IsAny<CancellationToken>()), Times.Once);
            _context.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetOrderById_ExistingId_ReturnsOrderWithItems()
        {
            Order order = await _repository.GetOrderById(TestEntities.SaraOrderId);

            Assert.Equal(2, order.OrderItems.Count);
        }

        [Fact]
        public async Task GetOrderById_UnknownId_ReturnsNull()
        {
            Order order = await _repository.GetOrderById(TestEntities.UnknownId);

            Assert.Null(order);
        }

        [Fact]
        public async Task GetOrder_ReturnsEveryOrder()
        {
            IEnumerable<Order> orders = await _repository.GetOrder();

            Assert.Equal([TestEntities.SaraOrderId, TestEntities.RivkaOrderId], orders.Select(o => o.Id));
        }
    }
}
