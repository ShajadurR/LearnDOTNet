using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.DTO
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Category name is required and can't be Empty.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Category name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500, MinimumLength = 2, ErrorMessage = "Category discription must be between 2 and 500 characters.")]
        public string Discription { get; set; } = string.Empty;
    }
}