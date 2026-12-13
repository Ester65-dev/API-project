using AutoMapper;
using DTO;
using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        IMapper _mapper;
        IOrderService orderService;
        public OrderController(IOrderService orderService,IMapper mapper)
        {
            this.orderService = orderService;
            this._mapper = mapper;
        }

        // GET: api/<OrderController>
        [HttpGet]
        public async Task<IEnumerable<OrderDTOGet>> Get()
        {
            IEnumerable<Order> orders = await orderService.GetOrder();
            IEnumerable<OrderDTOGet> orderdto = _mapper.Map<IEnumerable<OrderDTOGet>>(orders);
            return orderdto;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOGet>> Get(int id)
        {
             Order order = await orderService.GetOrderById(id);
            if (order == null)
                return NotFound();
            return Ok(_mapper.Map<OrderDTOGet>(order));
        }

        [HttpPost]
        public async Task<ActionResult<OrderDTOGet>> Post([FromBody] OrderDTOCreate orderDto)
        {
           Order order = _mapper.Map<Order>(orderDto);
           Order created = await orderService.Post(order);
           Order full = await orderService.GetOrderById(created.Id);
           return CreatedAtAction(nameof(Get), new { id = full.Id }, _mapper.Map<OrderDTOGet>(full));
        }

       
    }
}
