using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LearnDOTNet.Controllers;
using LearnDOTNet.Controllers.Interfaces;
using LearnDOTNet.Data;
using LearnDOTNet.DTO;
using LearnDOTNet.Helpers;
using LearnDOTNet.Model;
using LearnDOTNet.Services.Enums;
using Microsoft.EntityFrameworkCore;

namespace LearnDOTNet.Services
{
    public class CategoryService : InterfaceCategoyService
    {

        // Adding AppDbContext for Database
        private readonly AppDbContext _appDbContext;
        private readonly IMapper _mapper;

        public CategoryService(AppDbContext appDbContext, IMapper mapper)
        {
            _appDbContext = appDbContext;
            _mapper = mapper;
        }

        // Model=>DTO
        public async Task<PaginatedResult<CategoryReadDto>> GetAllCategories(QueryParameters queryParameters)
        {
            // Decompose Query Parameters into local variables
            var pageNumber = queryParameters.PageNumber;
            var pageSize = queryParameters.PageSize;
            var search = queryParameters.Search;
            var sortOrder = queryParameters.SortOrder;

            IQueryable<Category> query = _appDbContext.Categories;

            // Search by name & description
            // if (!string.IsNullOrWhiteSpace(search.ToLower()))
            // {
            //     query = query.Where(c => c.Name.ToLower().Contains(search) || (c.Discription.ToLower().Contains(search)));
            // }
            if (!string.IsNullOrWhiteSpace(search))
            {
                var formatedSearch = $"%{search.Trim()}%";
                query = query.Where(c => EF.Functions.ILike(c.Name, formatedSearch) || EF.Functions.ILike(c.Discription, formatedSearch));
            }

            // Sorthing
            if (string.IsNullOrWhiteSpace(sortOrder))
            {
                query = query.OrderBy(c => c.Name); // Default sorting
            }
            else
            {
                // var formatedSortOrder = sortOrder.Trim();
                // switch (formatedSortOrder.ToLower())
                // {
                //     case "name_asc":
                //         query = query.OrderBy(c => c.Name);
                //         break;
                //     case "name_desc":
                //         query = query.OrderByDescending(c => c.Name);
                //         break;
                //     case "createdat_asc":
                //         query = query.OrderBy(c => c.CreatedAt);
                //         break;
                //     case "createdat_desc":
                //         query = query.OrderByDescending(c => c.CreatedAt);
                //         break;
                //     default:
                //         query = query.OrderBy(c => c.Name); // Default sorting
                //         break;
                // }
                var formatedSortOrder = sortOrder.Trim().ToLower();
                if (Enum.TryParse<SortOrder>(formatedSortOrder, true, out var parsedSortOrder))
                {
                    query = parsedSortOrder switch
                    {
                        SortOrder.name_asc => query.OrderBy(c => c.Name),
                        SortOrder.name_desc => query.OrderByDescending(c => c.Name),
                        SortOrder.createdAt_asc => query.OrderBy(c => c.CreatedAt),
                        SortOrder.createdAt_desc => query.OrderByDescending(c => c.CreatedAt),
                        _ => query.OrderBy(c => c.Name) // Default sorting
                    };
                }

            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            var results = _mapper.Map<List<CategoryReadDto>>(items);

            return new PaginatedResult<CategoryReadDto>
            {
                Items = results,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<CategoryReadDto?> GetCategoryById(Guid categoryId)
        {
            var foundCategory = await _appDbContext.Categories.FindAsync(categoryId);

            return foundCategory == null ? null : _mapper.Map<CategoryReadDto>(foundCategory);
        }

        // DTO => Model => DTO
        public async Task<CategoryReadDto> CreateCategory(CreateCategoryDto categoryData)
        {
            var newCategory = _mapper.Map<Category>(categoryData);
            await _appDbContext.Categories.AddAsync(newCategory);
            await _appDbContext.SaveChangesAsync();
            return _mapper.Map<CategoryReadDto>(newCategory);
        }

        public async Task<CategoryReadDto?> UpdateCategoryById(Guid categoryId, CategoryUpdateDto categoryData)
        {
            var foundCategory = await _appDbContext.Categories.FindAsync(categoryId);
            if (foundCategory == null)
            {
                return null;
            }


            _mapper.Map(categoryData, foundCategory);
            _appDbContext.Categories.Update(foundCategory);
            await _appDbContext.SaveChangesAsync();

            return _mapper.Map<CategoryReadDto>(foundCategory);
        }

        public async Task<bool> DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = await _appDbContext.Categories.FindAsync(categoryId);
            if (foundCategory == null)
            {
                return false; // Return false if the category is not found
            }
            _appDbContext.Categories.Remove(foundCategory);
            await _appDbContext.SaveChangesAsync();
            return true; // Return true if the category was successfully deleted
        }
    }
}