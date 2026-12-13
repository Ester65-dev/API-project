using Entities.Models;
using Moq;
using Repositorys;
using Service;
using Tests.TestData;

namespace Tests.Services
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _repository = new();
        private readonly OrderService _service;

        public OrderServiceTests()
        {
            _repository.Setup(r => r.PostOrder(It.IsAny<Order>())).ReturnsAsync((Order order) => order);
            _service = new OrderService(_repository.Object);
        }

        [Fact]
        public async Task Post_SetsOrderDateToToday()
        {
            Order order = new() { UserId = TestEntities.SaraId, OrderDate = new DateOnly(2000, 1, 1) };

            Order result = await _service.Post(order);

            Assert.Equal(DateOnly.FromDateTime(DateTime.Now), result.OrderDate);
        }

        [Fact]
        public async Task Post_SavesOrderThroughRepository()
        {
            Order order = new() { UserId = TestEntities.SaraId };

            await _service.Post(order);

            _repository.Verify(r => r.PostOrder(order), Times.Once);
        }

        [Fact]
        public async Task GetOrderById_ReturnsOrderFromRepository()
        {
            Order order = TestEntities.Orders()[0];
            _repository.Setup(r => r.GetOrderById(TestEntities.SaraOrderId)).ReturnsAsync(order);

            Order result = await _service.GetOrderById(TestEntities.SaraOrderId);

            Assert.Same(order, result);
        }

        [Fact]
        public async Task GetOrderById_UnknownId_ReturnsNull()
        {
            // No setup: an unconfigured mock returns null, like the repository does for an unknown id.
            Order result = await _service.GetOrderById(TestEntities.UnknownId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetOrder_ReturnsOrdersFromRepository()
        {
            List<Order> orders = TestEntities.Orders();
            _repository.Setup(r => r.GetOrder()).ReturnsAsync(orders);

            IEnumerable<Order> result = await _service.GetOrder();

            Assert.Same(orders, result);
        }
    }
}
