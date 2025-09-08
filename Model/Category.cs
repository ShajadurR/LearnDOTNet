using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.Model
{
    public class Category
    {
        public Guid CategoryId { get; set; }
        public string? Name { get; set; }
        public string Discription { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public Category()
        {
            CategoryId = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
        }
    }
}