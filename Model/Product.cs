using System;

namespace LearnDOTNet.Model
{
    public class Product
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; } = null;
        public Guid CategoryId { get; set; } // Foreign Key
        public DateTime CreatedAt { get; set; }

        public Product()
        {
            ProductId = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
        }
    }
}
