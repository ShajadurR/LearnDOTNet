using System;
using System.ComponentModel.DataAnnotations;

namespace LearnDOTNet.DTO
{
    public class CreateProductDto
    {
        [Required]
        [StringLength(150, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }
        [Required]
        public Guid CategoryId { get; set; }
    }
}
