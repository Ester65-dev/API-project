using DTO;
using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using MyWebApi.Controllers;
using Service;
using Tests.TestData;

namespace Tests.Controllers
{
    public class OrderControllerTests
    {
        private readonly Mock<IOrderService> _orderService = new();
        private readonly OrderController _controller;

        public OrderControllerTests()
        {
            _controller = new OrderController(_orderService.Object, TestMapper.Create());
        }

        [Fact]
        public async Task GetAll_ReturnsOrdersAsDtos()
        {
            _orderService.Setup(s => s.GetOrder()).ReturnsAsync(TestEntities.OrdersWithProducts());

            IEnumerable<OrderDTOGet> result = await _controller.Get();

            Assert.Equal([TestEntities.SaraOrderId, TestEntities.RivkaOrderId], result.Select(o => o.Id));
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsOkWithItemsAndProductNames()
        {
            Order order = TestEntities.OrdersWithProducts()[0];
            _orderService.Setup(s => s.GetOrderById(order.Id)).ReturnsAsync(order);

            ActionResult<OrderDTOGet> result = await _controller.Get(order.Id);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            OrderDTOGet dto = Assert.IsType<OrderDTOGet>(ok.Value);
            Assert.Equal(["Silver ring", "Gold ring"], dto.OrderItems.Select(i => i.ProductName));
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNotFound()
        {
            ActionResult<OrderDTOGet> result = await _controller.Get(TestEntities.UnknownId);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Post_SavesOrderAndReturnsCreatedWithFullOrder()
        {
            OrderDTOCreate request = new(TestEntities.SaraId, 250,
                [new OrderItemCreateDTO(TestEntities.SilverRingId, 1), new OrderItemCreateDTO(TestEntities.GoldRingId, 1)]);
            Order savedOrder = TestEntities.OrdersWithProducts()[0];
            _orderService.Setup(s => s.Post(It.IsAny<Order>())).ReturnsAsync(new Order { Id = savedOrder.Id });
            _orderService.Setup(s => s.GetOrderById(savedOrder.Id)).ReturnsAsync(savedOrder);

            ActionResult<OrderDTOGet> result = await _controller.Post(request);

            CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(savedOrder.Id, created.RouteValues?["id"]);
            OrderDTOGet dto = Assert.IsType<OrderDTOGet>(created.Value);
            Assert.Equal(2, dto.OrderItems.Count);
            _orderService.Verify(
                s => s.Post(It.Is<Order>(o => o.UserId == TestEntities.SaraId && o.OrderItems.Count == 2)),
                Times.Once);
        }
    }
}
