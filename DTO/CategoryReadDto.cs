using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.DTO
{
    public class CategoryReadDto
    {
        public Guid CategoryId { get; set; }
        public string? Name { get; set; }
        public string Discription { get; set; } = string .Empty;
        public DateTime CreatedAt { get; set; }
    }
}