using AutoMapper;
using DTO;
using Entities.Models;
using Tests.TestData;

namespace Tests.Mappings
{
    public class MappingTests
    {
        private readonly IMapper _mapper = TestMapper.Create();

        [Fact]
        public void Product_ToProductDto_TakesCategoryNameFromCategory()
        {
            Product ring = TestEntities.ProductsWithCategories()[0];

            ProductDTOGet dto = _mapper.Map<ProductDTOGet>(ring);

            Assert.Equal(new ProductDTOGet(ring.Id, "Silver ring", "Rings", 50, "silver ring", "ring1.jpg"), dto);
        }

        [Fact]
        public void User_ToUserDto_CopiesNamesEmailAndId()
        {
            User sara = TestEntities.Users()[0];

            UserDto dto = _mapper.Map<UserDto>(sara);

            Assert.Equal(new UserDto("Sara", "Levi", TestEntities.SaraEmail, TestEntities.SaraId), dto);
        }

        [Fact]
        public void UserDto_ToUser_CopiesNamesEmailAndId()
        {
            UserDto dto = new("Sara", "Levi", TestEntities.SaraEmail, TestEntities.SaraId);

            User user = _mapper.Map<User>(dto);

            Assert.Equal(("Sara", "Levi", TestEntities.SaraEmail, TestEntities.SaraId), (user.Firstname, user.Lastname, user.Email, user.Id));
        }

        [Fact]
        public void UserDtoRegister_ToUser_CopiesAllFieldsIncludingPassword()
        {
            UserDtoRegister dto = new("Dina", "Katz", "dina@mail.com", "Pass#789");

            User user = _mapper.Map<User>(dto);

            Assert.Equal(("Dina", "Katz", "dina@mail.com", "Pass#789"), (user.Firstname, user.Lastname, user.Email, user.Password));
        }

        [Fact]
        public void UserDtoLogin_ToLoguser_CopiesEmailAndPassword()
        {
            UserDtoLogin dto = new(TestEntities.SaraEmail, TestEntities.SaraPassword);

            loguser login = _mapper.Map<loguser>(dto);

            Assert.Equal((TestEntities.SaraEmail, TestEntities.SaraPassword), (login.email, login.password));
        }

        [Fact]
        public void UserDtoUpdate_ToUser_CopiesAllFields()
        {
            UserDtoUpdate dto = new("Sara", "Levi", "sara.new@mail.com", "New#Pass1");

            User user = _mapper.Map<User>(dto);

            Assert.Equal(("Sara", "Levi", "sara.new@mail.com", "New#Pass1"), (user.Firstname, user.Lastname, user.Email, user.Password));
        }

        [Fact]
        public void Order_ToOrderDto_IncludesItemsWithProductNames()
        {
            Order order = TestEntities.OrdersWithProducts()[0];

            OrderDTOGet dto = _mapper.Map<OrderDTOGet>(order);

            Assert.Equal((order.Id, order.OrderDate, order.OrderSum, order.UserId), (dto.Id, dto.OrderDate, dto.OrderSum, dto.UserId));
            Assert.Equal(
                [new OrderItemGetDTO(TestEntities.SilverRingId, "Silver ring", 1), new OrderItemGetDTO(TestEntities.GoldRingId, "Gold ring", 1)],
                dto.OrderItems);
        }

        [Fact]
        public void OrderDtoCreate_ToOrder_IncludesItems()
        {
            OrderDTOCreate dto = new(TestEntities.SaraId, 250, [new OrderItemCreateDTO(TestEntities.SilverRingId, 2)]);

            Order order = _mapper.Map<Order>(dto);

            Assert.Equal((TestEntities.SaraId, 250), (order.UserId, order.OrderSum));
            OrderItem item = Assert.Single(order.OrderItems);
            Assert.Equal((TestEntities.SilverRingId, 2), (item.ProductId, item.Quantity));
        }

        [Fact]
        public void Category_ToCategoryDto_AndBack_KeepsIdAndName()
        {
            Category category = TestEntities.Categories()[0];

            CategoryDTO dto = _mapper.Map<CategoryDTO>(category);
            Category back = _mapper.Map<Category>(dto);

            Assert.Equal(new CategoryDTO(TestEntities.RingsCategoryId, "Rings"), dto);
            Assert.Equal((category.Id, category.CategoryName), (back.Id, back.CategoryName));
        }
    }
}
