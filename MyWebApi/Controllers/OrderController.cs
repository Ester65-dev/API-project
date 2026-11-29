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
       // GET api/<OrderController>/5
       [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOGet>> Get(int id)
        {
            Order order= await orderService.GetOrderById(id);
            OrderDTOGet orderDTO=_mapper.Map<OrderDTOGet>(order);
            if (orderDTO == null) 
                return NotFound();
            return orderDTO;
        }

        // POST api/<OrderController>
        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] OrderDTOGet orderdto)
        {
            Order order=_mapper.Map<Order>(orderdto);
            var createorder=await orderService.Post(order);
            return CreatedAtAction(nameof(Get), new { id = createorder.Id }, createorder);
        }

        // PUT api/<OrderController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<OrderController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
