using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LearnDOTNet.Controllers;
using LearnDOTNet.Controllers.Interfaces;
using LearnDOTNet.DTO;
using LearnDOTNet.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace LearnDOTNet.Controllers
{
    [ApiController]
    [Route("v1/api/products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService service)
        {
            _productService = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] QueryParameters query)
        {
            query.Validate();
            var products = await _productService.GetAllProducts(query);
            return Ok(ApiResponse<PaginatedResult<ProductReadDto>>.CreateSuccessResponse(products, 200));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var product = await _productService.GetProductById(id);
            if (product == null)
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string> { "Product not found" }, 404));

            return Ok(ApiResponse<ProductReadDto>.CreateSuccessResponse(product, 200));
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            var product = await _productService.CreateProduct(dto);
            return Created(nameof(GetProductById), ApiResponse<ProductReadDto>.CreateSuccessResponse(product, 201));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] ProductUpdateDto dto)
        {
            var product = await _productService.UpdateProductById(id, dto);
            if (product == null)
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string> { "Product not found" }, 404));

            return Ok(ApiResponse<ProductReadDto>.CreateSuccessResponse(product, 200));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var success = await _productService.DeleteProductById(id);
            if (!success)
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string> { "Product not found" }, 404));

            return Ok(ApiResponse<object>.CreateSuccessResponse(null, 204, "Deleted successfully"));
        }
    }
}
