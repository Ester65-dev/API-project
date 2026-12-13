using Entities.Models;

namespace Tests.TestData
{
    /// <summary>
    /// Sample shop data shared by all tests. Every call returns new instances,
    /// so one test can change its data without affecting another.
    /// </summary>
    public static class TestEntities
    {
        public const int RingsCategoryId = 1;
        public const int NecklacesCategoryId = 2;

        public const int SilverRingId = 1;
        public const int GoldRingId = 2;
        public const int PearlNecklaceId = 3;
        public const int SilverChainId = 4;

        public const int SaraId = 1;
        public const string SaraEmail = "sara@mail.com";
        public const string SaraPassword = "Secret#123";

        public const int SaraOrderId = 1;
        public const int RivkaOrderId = 2;

        public const int UnknownId = 999;

        public static List<Category> Categories() =>
        [
            new Category { Id = RingsCategoryId, CategoryName = "Rings" },
            new Category { Id = NecklacesCategoryId, CategoryName = "Necklaces" },
        ];

        public static List<Product> Products() =>
        [
            new Product { Id = SilverRingId, ProductName = "Silver ring", Price = 50, CategoryId = RingsCategoryId, Description = "silver ring", ImageName = "ring1.jpg" },
            new Product { Id = GoldRingId, ProductName = "Gold ring", Price = 200, CategoryId = RingsCategoryId, Description = "gold ring", ImageName = "ring2.jpg" },
            new Product { Id = PearlNecklaceId, ProductName = "Pearl necklace", Price = 120, CategoryId = NecklacesCategoryId, Description = "pearl necklace", ImageName = "neck1.jpg" },
            new Product { Id = SilverChainId, ProductName = "Silver chain", Price = 80, CategoryId = NecklacesCategoryId, Description = "silver chain", ImageName = "neck2.jpg" },
        ];

        /// <summary>Products with their Category set, as EF returns them after Include.</summary>
        public static List<Product> ProductsWithCategories()
        {
            List<Category> categories = Categories();
            List<Product> products = Products();
            foreach (Product product in products)
                product.Category = categories.Single(c => c.Id == product.CategoryId);
            return products;
        }

        public static List<User> Users() =>
        [
            new User { Id = SaraId, Email = SaraEmail, Password = SaraPassword, Firstname = "Sara", Lastname = "Levi" },
            new User { Id = 2, Email = "rivka@mail.com", Password = "Rivka#456", Firstname = "Rivka", Lastname = "Cohen" },
        ];

        public static List<Order> Orders() =>
        [
            new Order
            {
                Id = SaraOrderId,
                UserId = SaraId,
                OrderDate = new DateOnly(2026, 1, 1),
                OrderSum = 250,
                OrderItems =
                [
                    new OrderItem { Id = 1, ProductId = SilverRingId, Quantity = 1 },
                    new OrderItem { Id = 2, ProductId = GoldRingId, Quantity = 1 },
                ],
            },
            new Order
            {
                Id = RivkaOrderId,
                UserId = 2,
                OrderDate = new DateOnly(2026, 2, 1),
                OrderSum = 120,
                OrderItems = [new OrderItem { Id = 3, ProductId = PearlNecklaceId, Quantity = 1 }],
            },
        ];

        /// <summary>Orders with each item's Product set, as EF returns them after ThenInclude.</summary>
        public static List<Order> OrdersWithProducts()
        {
            List<Product> products = Products();
            List<Order> orders = Orders();
            foreach (OrderItem item in orders.SelectMany(o => o.OrderItems))
                item.Product = products.Single(p => p.Id == item.ProductId);
            return orders;
        }
    }
}
