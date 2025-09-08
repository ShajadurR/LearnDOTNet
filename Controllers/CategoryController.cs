using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using LearnDOTNet.Services;
using LearnDOTNet.Controllers.Interfaces;
using LearnDOTNet.Helpers;

namespace LearnDOTNet.Controllers

{
    [ApiController]
    [Route("v1/api/categories")]
    public class CategoryController : ControllerBase
    {
        private InterfaceCategoyService _categoryService;

        public CategoryController(InterfaceCategoyService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET : /api/categories?pageNumber = 2 && pageSize = 2 => Read Categories
        [HttpGet]
        public async Task<IActionResult> GetCategories([FromQuery] QueryParameters queryParameters)
        {
            // Validating Query Parameters
            queryParameters.Validate();
            var categoryList = await _categoryService.GetAllCategories(queryParameters);
            return Ok(ApiResponse<PaginatedResult<CategoryReadDto>>.CreateSuccessResponse(categoryList, 200, "Categories returned successfully."));
        }

        // GET : /api/categories/{categoryId} => Read a Category by ID
        [HttpGet("{categoryId:guid}")]
        public async Task<IActionResult> GetCategoryById(Guid categoryId)
        {
            var category = await _categoryService.GetCategoryById(categoryId);
            if (category == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string>{
                    "Category is not found with this ID."
                }, 404, "Validation Failed."));
            }
            return Ok(ApiResponse<CategoryReadDto>.CreateSuccessResponse(category, 200, "Category returned successfully."));
        }

        // POST : /api/categories => Create a Category
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto categoryData)
        {

            var categoryReadDto = await _categoryService.CreateCategory(categoryData);

            return Created(nameof(GetCategoryById), ApiResponse<CategoryReadDto>.CreateSuccessResponse(categoryReadDto, 201, "Category createded successfully."));
        }

        // DELETE : /api/categories/{categoryId} => Delete a Category By ID
        [HttpDelete("{categoryId:guid}")]
        public async Task<IActionResult> DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = await _categoryService.DeleteCategoryById(categoryId);
            if (!foundCategory)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string>{
                    "Category with this ID dose not exist."
                }, 404, "Validation Failed."));
            }
            return Ok(ApiResponse<object>.CreateSuccessResponse(null, 204, "Category Delete successfully."));
        }

        // PUT : /api/categories/{categoryId} => Update a Category
        [HttpPut("{categoryId:guid}")]
        public async Task<IActionResult> UpdateCategoryById(Guid categoryId, [FromBody] CategoryUpdateDto categoryData)
        {
            var updateCategory = await _categoryService.UpdateCategoryById(categoryId, categoryData);
            if (updateCategory == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string>{
                    "Category is not found with this ID."
                }, 404, "Validation Failed."));
            }

            return Ok(ApiResponse<CategoryReadDto>.CreateSuccessResponse(updateCategory, 200, "Category deleted successfully."));
        }
    }
}