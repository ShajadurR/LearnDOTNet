using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;

namespace LearnDOTNet.Profiles
{
    public class Categoryprofile : Profile
    {
        public Categoryprofile()
        {
            CreateMap<Category, CategoryReadDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<CategoryUpdateDto, Category>();
        }
    }
}