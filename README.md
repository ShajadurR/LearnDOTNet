<!-- 
############################## ASP.NET Web API: Simple Endpoints তৈরি করা | পর্ব ৩ #############################

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseHttpsRedirection();

// REST API => GET, POST, PUT, DELETE
##### Akane api kora holo #####
app.MapGet("/", () =>
{
    return "API is running!";
});

app.MapGet("/hello", () =>
{
    return "Get Method = Hello!";
});

app.MapPost("/hello",() =>
{
    return "POST Method = Hello!";
});

app.MapPut("/hello", () =>
{
    return "PUT Method = Hello!";
});

app.MapDelete("/hello",() =>
{
    return "DELETE Method = Hello!";
});

app.Run();

--------------------------------------------------------------------------------------------------------------------

########################### REST API এন্ডপয়েন্ট পরীক্ষা Postman নাকি Thunder Client | পর্ব ৪ ########################
Testing API => Postman, ThunderClient, REST client, SWAGGER APPI DOC.

############################## API টেস্টিং with Swagger in 2024 | পর্ব ৫ #############################
############################## API রেসপন্সের প্রকারভেদ | পর্ব ৬ #############################

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// REST API => GET, POST, PUT, DELETE
 Jodi akti statement thake tahole seta 1 line e kora jay, return & {} second bracate dewar proyojon nei 

app.MapGet("/", () => "API is running!");

app.MapGet("/hello", () =>
{
    var response = new
    {
        massage = "This is a JSON object",
        success = true
    };
    return response;
});
// Amra chaile akhane anonymous object return korte pari
app.MapGet("/anonymous", () =>
{
    var response = new
    {
        Massage = "This is a JSON object",
        Success = true
    };
    return Results.Ok(response);
    // Result holo ASP dotnet er ekta class, jeta HTTP response return kore OK mane holo 200
});
app.MapGet("/txthtml", () =>
{
    return Results.Content("<h1>Hello HTML<h1>","text/html");
    // HTML response return korar jonno Results.Content() use kora hoyeche
});

app.MapPost("/hello",() =>
{
    return Results.Created();
    // Results.Created() mane 201 Created status code return korbe
});

app.MapPut("/hello", () =>
{
    return Results.NoContent();
    // Results.NoContent() mane 204 No Content status code return korbe
});

app.MapDelete("/hello",() =>
{
    return Results.NoContent();
});

app.Run();


                ######################### Important Topic for this class  ########################

app.MapGet("/", () => "API is running!");

var products = new List<ProductDto>
{
    new ProductDto("Samsung",1234),
    new ProductDto("Apple",1638),
    new ProductDto("Smartphone", 800.00m),
    new ProductDto("Tablet", 400.00m)
};

app.MapGet("/products", () =>
{
    return Results.Ok(products);
});

app.Run();

// Product DTO make korbo-> product dto holo product dekhte kemon hobe.
public record ProductDto(string Name, decimal Price);

----------------------------------------------------------------------------------------------------------------------

######################################## Category CRUD REST ASP.NET Web API | পর্ব ৭ #############################

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

List<Category> categories = new List<Category>();

app.MapGet("/", () => "API is running!");

// GET : /api/categories => Read a Category 
app.MapGet("/api/categories", () =>
{
    return Results.Ok(categories);
});

// Post : /api/categories => Create a Category 
app.MapPost("/api/categories", () =>
{
    var newCattegory = new Category
    {
        CategoryId = Guid.Parse("c685d213-9004-4df5-9d5e-7e7591757dc6"),
        Name = "Electronics",
        Discription = "Devices and gadgets including phones, laptops, and other electronics equipments.",
        CreatedAt = DateTime.UtcNow
    };
    categories.Add(newCattegory);
    return Results.Created($"/api/categories/{newCattegory.CategoryId}", newCattegory);
});

// DELETE : /api/categories => DELETE a Category 
app.MapDelete("/api/categories", () =>
{
    var foundCategory = categories.FirstOrDefault(category => category.CategoryId == Guid.Parse("c685d213-9004-4df5-9d5e-7e7591757dc6"));
    if (foundCategory == null)
    {
        return Results.NotFound("Category with this ID does not exist.");
    }
    categories.Remove(foundCategory);
    return Results.NoContent();
});

// PUT : /api/categories => UPDATE a Category 
app.MapPut("/api/categories", () =>
{
    var foundCategory = categories.FirstOrDefault(category => category.CategoryId == Guid.Parse("c685d213-9004-4df5-9d5e-7e7591757dc6"));
    if (foundCategory == null)
    {
        return Results.NotFound("Category with this ID does not exist.");
    }
    foundCategory.Name = "Smartphones";
    foundCategory.Discription = "All Brand new smartphones with latest features.";
    return Results.NoContent();
});

app.Run();

public record Category
{
    public Guid CategoryId { get; set; }
    public string? Name { get; set; }
    public string? Discription { get; set; }
    public DateTime CreatedAt { get; set; }
    
};

//CRUD
//Create => Create a Category => POST : /api/categories
//Read => Read a Category => GET : /api/categories
//Update => Update a Category => PUT : /api/categories
//Delete => Deelete a Category => Delete : /api/categories

----------------------------------------------------------------------------------------------------------------------

###################### Passing Data via Route vs Query and Request Body Which is BEST | পর্ব ৮ #######################

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

List<Category> categories = new List<Category>();

app.MapGet("/", () => "API is running!");

// GET : /api/categories => Read a Category 
app.MapGet("/api/categories", ([FromQuery]string searchValue = "") =>
{
    // Search categories using the searchValue
    Console.WriteLine(searchValue);

    if (!string.IsNullOrEmpty(searchValue))
    {
        var searchCategories = categories.Where(c => !string.IsNullOrEmpty(c.Name) && c.Name.Contains(searchValue, StringComparison.OrdinalIgnoreCase)).ToList();
        return Results.Ok(searchCategories);
    }    
    return Results.Ok(categories);
});

// Post : /api/categories => Create a Category 
app.MapPost("/api/categories", ([FromBody] Category categoryData) =>
{
    Console.WriteLine($"Text: {categoryData}");

    var newCattegory = new Category
    {
        CategoryId = Guid.NewGuid(),
        Name = categoryData.Name,
        Discription = categoryData.Discription,
        CreatedAt = DateTime.UtcNow
    };
    categories.Add(newCattegory);
    return Results.Created($"/api/categories/{newCattegory.CategoryId}", newCattegory);
    // return Results.Ok();
});

// DELETE : /api/categories/{categoryId} => DELETE a Category 
app.MapDelete("/api/categories/{categoryId}", (Guid categoryId) =>
{
    var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
    if (foundCategory == null)
    {
        return Results.NotFound("Category with this ID does not exist.");
    }
    categories.Remove(foundCategory);
    return Results.NoContent();
});

// PUT : /api/categories/{categoryId} => UPDATE a Category 
app.MapPut("/api/categories/{categoryId}", (Guid categoryId, [FromBody] Category categoryData) =>
{
    var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
    if (foundCategory == null)
    {
        return Results.NotFound("Category with this ID does not exist.");
    }
    foundCategory.Name = categoryData.Name;
    foundCategory.Discription = categoryData.Discription;
    return Results.NoContent();
});

app.Run();

public record Category
{
    public Guid CategoryId { get; set; }
    public string? Name { get; set; }
    public string? Discription { get; set; }
    public DateTime CreatedAt { get; set; }
    
};



Test API:

GET http://localhost:5038/api/categories?searchValue=Clothing
###

POST http://localhost:5038/api/categories
Content-Type: application/json

{
    "name": "Clothing",
    "discription": "and accessories."
}


###

PUT http://localhost:5038/api/categories/9c2539f9-483d-4875-ae92-de4236274a35
Content-Type: application/json

{
    "name": "Electronics2",
    "discription": "and accessories2"
}


###

DELETE http://localhost:5038/api/categories/8a60f686-b5d4-48b9-bdc5-774c0dd3925c


----------------------------------------------------------------------------------------------------------------------
############################## ASP.NET Route Constraints to validate routes | পর্ব ৯ ###########################

akhane onnek kicu use kora jay validate routes er jonno (categoryId :guid) ba int ,string, range,etc

app.MapDelete("/api/categories/{categoryId :guid}", (Guid categoryId) =>
{
    var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
    if (foundCategory == null)
    {
        return Results.NotFound("Category with this ID does not exist.");
    }
    categories.Remove(foundCategory);
    return Results.NoContent();
});

// PUT : /api/categories/{categoryId} => UPDATE a Category 
app.MapPut("/api/categories/{categoryId :guid}", (Guid categoryId, [FromBody] Category categoryData) =>
{
    var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
    if (foundCategory == null)
    {
        return Results.NotFound("Category with this ID does not exist.");
    }
    foundCategory.Name = categoryData.Name;
    foundCategory.Discription = categoryData.Discription;
    return Results.NoContent();
});

----------------------------------------------------------------------------------------------------------------------
############################## ASP.NET বেসিক ইনপুট ভ্যালিডেশন করা | পর্ব ১০ #############################
app.MapGet("/", () => "API is running!");

// GET : /api/categories => Read a Category 
app.MapGet("/api/categories", ([FromQuery]string searchValue = "") =>
{

    if (!string.IsNullOrEmpty(searchValue))
    {
        var searchCategories = categories.Where(c => !string.IsNullOrEmpty(c.Name) && c.Name.Contains(searchValue, StringComparison.OrdinalIgnoreCase)).ToList();
        return Results.Ok(searchCategories);
    }    
    return Results.Ok(categories);
});

// Post : /api/categories => Create a Category 
app.MapPost("/api/categories", ([FromBody] Category categoryData) =>
{
    Console.WriteLine($"Text: {categoryData}");

    if (string.IsNullOrEmpty(categoryData.Name))
    {
        return Results.BadRequest("Category name is required and can't be Empty.");
    }

    var newCattegory = new Category
    {
        CategoryId = Guid.NewGuid(),
        Name = categoryData.Name,
        Discription = categoryData.Discription,
        CreatedAt = DateTime.UtcNow
    };
    categories.Add(newCattegory);
    return Results.Created($"/api/categories/{newCattegory.CategoryId}", newCattegory);
    // return Results.Ok();
});

// DELETE : /api/categories/{categoryId} => DELETE a Category 
app.MapDelete("/api/categories/{categoryId :guid}", (Guid categoryId) =>
{
    var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
    if (foundCategory == null)
    {
        return Results.NotFound("Category with this ID does not exist.");
    }
    categories.Remove(foundCategory);
    return Results.NoContent();
});

// PUT : /api/categories/{categoryId} => UPDATE a Category 
app.MapPut("/api/categories/{categoryId :guid}", (Guid categoryId, [FromBody] Category categoryData) =>
{
    if (categoryData == null)
    {
        return Results.BadRequest("Category data is missing.");
    }
    var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
    if (foundCategory == null)
    {
        return Results.NotFound("Category with this ID does not exist.");
    }
    if (!string.IsNullOrEmpty(categoryData.Name))
    {
        if (categoryData.Name.Length >= 2)
        {
            foundCategory.Name = categoryData.Name;
        }
        else
        {
            return Results.BadRequest("Category name must be at least 3 characters long.");
        }
        
    }
    if (!string.IsNullOrWhiteSpace(categoryData.Discription))
    {
        foundCategory.Discription = categoryData.Discription;
    }
    return Results.NoContent();
});

app.Run();

public record Category
{
    public Guid CategoryId { get; set; }
    public string? Name { get; set; }
    public string Discription { get; set; } = string .Empty;
    public DateTime CreatedAt { get; set; }
    
};


API TEST:

@LearnDOTNet_HostAddress = http://localhost:5038

GET http://localhost:5038/api/categories
###

POST http://localhost:5038/api/categories
Content-Type: application/json

{
    "name": "electronics",
    "discription": "and accessories."
}


###

PUT http://localhost:5038/api/categories/98f9faf2-951f-4f2a-9d83-b6806d445a0b
Content-Type: application/json
{
    "name": "",
    "discription": ""
}


###

DELETE http://localhost:5038/api/categories/8a60f686-b5d4-48b9-bdc5-774c0dd3925c

----------------------------------------------------------------------------------------------------------------------




######################### ASP.NET Core এ MVC আর্কিটেকচার বিস্তারিত ব্যাখ্যা উদাহরণ সহ | পর্ব ১১ ######################
create controller for read & fix bug easyly.

Program.cs File:
using System.Net.Security;
using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "API is running!");

app.MapControllers();
app.Run();
_______________________________________________________________
CategoryController.cs file:

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.Model;
using Microsoft.AspNetCore.Mvc;

namespace LearnDOTNet.Controllers

{
    [ApiController]
    [Route("/api/categories")]
    public class CategoryController : ControllerBase
    {
        private static List<Category> categories = new List<Category>();

        // GET : /api/categories => Read Categories
        [HttpGet]
        public IActionResult GetCategories([FromQuery] string searchValue = "")
        {
            if (!string.IsNullOrEmpty(searchValue))
            {
                var searchCategories = categories
                    .Where(c => c.Name.Contains(searchValue, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                return Ok(searchCategories);
            }
            return Ok(categories);
        }

        // POST : /api/categories => Create a Category
        [HttpPost]
        public IActionResult CreateCategory([FromBody] Category categoryData)
        {
            if (string.IsNullOrEmpty(categoryData.Name))
            {
                return BadRequest("Category name is required and can't be Empty.");
            }
            if (categoryData.Name.Length < 3)
            {
                return BadRequest("Category name must be at least 3 characters long.");
            }

            var newCategory = new Category
            {
                CategoryId = Guid.NewGuid(),
                Name = categoryData.Name,
                Discription = categoryData.Discription,
                CreatedAt = DateTime.UtcNow
            };

            categories.Add(newCategory);
            return Created($"/api/categories/{newCategory.CategoryId}", newCategory);
        }

        // DELETE : /api/categories/{categoryId} => Delete a Category By ID
        [HttpDelete("{categoryId:guid}")]
        public IActionResult DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return NotFound("Category with this ID does not exist.");
            }
            categories.Remove(foundCategory);
            return NoContent();
        }

        // PUT : /api/categories/{categoryId} => Update a Category
        [HttpPut("{categoryId:guid}")]
        public IActionResult UpdateCategoryById(Guid categoryId, [FromBody] Category categoryData)
        {
            if (categoryData == null)
            {
                return BadRequest("Category data is missing.");
            }
            var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return NotFound("Category with this ID does not exist.");
            }
            if (!string.IsNullOrEmpty(categoryData.Name))
            {
                if (categoryData.Name.Length < 3)
                {
                    return BadRequest("Category name must be at least 3 characters long.");
                }
                if (categoryData.Name.Length >= 2)
                {
                    foundCategory.Name = categoryData.Name;
                }
                else
                {
                    return BadRequest("Category name must be at least 3 characters long.");
                }
        
            }
            if (!string.IsNullOrWhiteSpace(categoryData.Discription))
            {
                if (categoryData.Discription.Length < 10)
                {
                    return BadRequest("Category description must be at least 10 characters long.");
                }
                foundCategory.Discription = categoryData.Discription;
            }
            return NoContent();
        }
    }
}
_______________________________________________________________
Category.cs File:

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
        public string Discription { get; set; } = string .Empty;
        public DateTime CreatedAt { get; set; }
    }
}
_______________________________________________________________


DOTNET.http Api testing file:

@LearnDOTNet_HostAddress = http://localhost:5038

GET http://localhost:5038/api/categories
###

POST http://localhost:5038/api/categories
Content-Type: application/json

{
    "name": "Smartphones",
    "discription": "Smart phone accessories."
}


###

PUT http://localhost:5038/api/categories/a7c1ddb9-76ce-4656-a8d8-f123f7b17c0e
Content-Type: application/json

{
    "name": "El",
    "discription": "Device and accessories."
}


###

DELETE http://localhost:5038/api/categories/8a60f686-b5d4-48b9-bdc5-774c0dd3925c
_______________________________________________________________


----------------------------------------------------------------------------------------------------------------------


############################## ASP.NET Core এ Model এবং DTO এর মধ্যে পার্থক্য | পর্ব ১২ ############################
* Model hocche kono akta entityr sompurno akta template bolte paren ba puro akta structure bola jay.
Entity => Product, Catagory, Order, USER(Akhane prottekta ak akta entity) Ei Model muloto jokhon amra Database er sathe connect korbo tokhon seta connect hobe.Jabotio joto connection ay model tai make korbe.
* DTO & MODEL amra 2 tai class er sahajje toiri kori.Karon DTO er moddhe puro templete ta thake na.
Model kaj korbe database er side e & DTO kaj korbe client side e.

CategoryController.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using Microsoft.AspNetCore.Mvc;

namespace LearnDOTNet.Controllers

{
    [ApiController]
    [Route("/api/categories")]
    public class CategoryController : ControllerBase
    {
        private static List<Category> categories = new List<Category>();

        // GET : /api/categories => Read Categories
        [HttpGet]
        public IActionResult GetCategories([FromQuery] string searchValue = "")
        {
            // if (!string.IsNullOrEmpty(searchValue))
            // {
            //     var searchCategories = categories
            //         .Where(c => c.Name.Contains(searchValue, StringComparison.OrdinalIgnoreCase))
            //         .ToList();
            //     return Ok(searchCategories);
            // }
            var categoryList = categories.Select(category => new CategoryReadDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Discription = category.Discription,
                CreatedAt = category.CreatedAt
            }).ToList();

            return Ok(categoryList);
        }

        // POST : /api/categories => Create a Category
        [HttpPost]
        public IActionResult CreateCategory([FromBody] CreateCategoryDto categoryData)
        {
            if (string.IsNullOrEmpty(categoryData.Name))
            {
                return BadRequest("Category name is required and can't be Empty.");
            }
            if (categoryData.Name.Length < 3)
            {
                return BadRequest("Category name must be at least 3 characters long.");
            }

            var newCategory = new Category
            {
                CategoryId = Guid.NewGuid(),
                Name = categoryData.Name,
                Discription = categoryData.Discription,
                CreatedAt = DateTime.UtcNow
            };

            categories.Add(newCategory);

            var categoryReadDto = new CategoryReadDto
            {
                CategoryId = newCategory.CategoryId,
                Name = newCategory.Name,
                Discription = newCategory.Discription,
                CreatedAt = newCategory.CreatedAt
            };

            return Created($"/api/categories/{newCategory.CategoryId}", categoryReadDto);
        }

        // DELETE : /api/categories/{categoryId} => Delete a Category By ID
        [HttpDelete("{categoryId:guid}")]
        public IActionResult DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return NotFound("Category with this ID does not exist.");
            }
            categories.Remove(foundCategory);
            return NoContent();
        }

        // PUT : /api/categories/{categoryId} => Update a Category
        [HttpPut("{categoryId:guid}")]
        public IActionResult UpdateCategoryById(Guid categoryId, [FromBody] CategoryUpdateDto categoryData)
        {
            if (categoryData == null)
            {
                return BadRequest("Category data is missing.");
            }
            var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return NotFound("Category with this ID does not exist.");
            }
            if (!string.IsNullOrEmpty(categoryData.Name))
            {
                if (categoryData.Name.Length < 3)
                {
                    return BadRequest("Category name must be at least 3 characters long.");
                }
                if (categoryData.Name.Length >= 2)
                {
                    foundCategory.Name = categoryData.Name;
                }
                else
                {
                    return BadRequest("Category name must be at least 3 characters long.");
                }
        
            }
            if (!string.IsNullOrWhiteSpace(categoryData.Discription))
            {
                if (categoryData.Discription.Length < 10)
                {
                    return BadRequest("Category description must be at least 10 characters long.");
                }
                foundCategory.Discription = categoryData.Discription;
            }
            return NoContent();
        }
    }
}

CategoryReadDTO:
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

CategoryUpdateDto.cs:
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.DTO
{
    public class CategoryUpdateDto
    {
        public string? Name { get; set; }
        public string Discription { get; set; } = string .Empty;
    }
}

CreateCategoryDto.cs:

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.DTO
{
    public class CreateCategoryDto
    {
        public string? Name { get; set; }
        public string Discription { get; set; } = string .Empty;
    }
}
----------------------------------------------------------------------------------------------------------------------

############################## ASP.NET Core এ Data Annotations এবং Validation locally & globally | পর্ব ১৩ ###########

Program.cs

using System.Net.Security;
using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Where(e => e.Value != null && e.Value.Errors.Count > 0)
                    .Select(e => new {
                        Field = e.Key,
                        Errors = e.Value != null ? e.Value.Errors.Select(x => x.ErrorMessage).ToArray() : new string[0]
                    }).ToList();
        var errorString = string.Join("; ", errors.Select(e => $"{e.Field} : {string.Join(", ", e.Errors)}"));
        return new BadRequestObjectResult(new
        {
            Message = "Validation failed",
            Errors = errorString
        });
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "API is running!");

app.MapControllers();
app.Run();



//CRUD
//Create => Create a Category => POST : /api/categories
//Read => Read a Category => GET : /api/categories
//Update => Update a Category => PUT : /api/categories
//Delete => Deelete a Category => Delete : /api/categories

// MVC => Model, View, Controller


CategoryController.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using Microsoft.AspNetCore.Mvc;

namespace LearnDOTNet.Controllers

{
    [ApiController]
    [Route("/api/categories")]
    public class CategoryController : ControllerBase
    {
        private static List<Category> categories = new List<Category>();

        // GET : /api/categories => Read Categories
        [HttpGet]
        public IActionResult GetCategories([FromQuery] string searchValue = "")
        {
            // if (!string.IsNullOrEmpty(searchValue))
            // {
            //     var searchCategories = categories
            //         .Where(c => c.Name.Contains(searchValue, StringComparison.OrdinalIgnoreCase))
            //         .ToList();
            //     return Ok(searchCategories);
            // }
            var categoryList = categories.Select(category => new CategoryReadDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Discription = category.Discription,
                CreatedAt = category.CreatedAt
            }).ToList();

            return Ok(categoryList);
        }

        // POST : /api/categories => Create a Category
        [HttpPost]
        public IActionResult CreateCategory([FromBody] CreateCategoryDto categoryData)
        {

            var newCategory = new Category
            {
                CategoryId = Guid.NewGuid(),
                Name = categoryData.Name,
                Discription = categoryData.Discription,
                CreatedAt = DateTime.UtcNow
            };

            categories.Add(newCategory);

            var categoryReadDto = new CategoryReadDto
            {
                CategoryId = newCategory.CategoryId,
                Name = newCategory.Name,
                Discription = newCategory.Discription,
                CreatedAt = newCategory.CreatedAt
            };

            return Created($"/api/categories/{newCategory.CategoryId}", categoryReadDto);
        }

        // DELETE : /api/categories/{categoryId} => Delete a Category By ID
        [HttpDelete("{categoryId:guid}")]
        public IActionResult DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return NotFound("Category with this ID does not exist.");
            }
            categories.Remove(foundCategory);
            return NoContent();
        }

        // PUT : /api/categories/{categoryId} => Update a Category
        [HttpPut("{categoryId:guid}")]
        public IActionResult UpdateCategoryById(Guid categoryId, [FromBody] CategoryUpdateDto categoryData)
        {
            if (categoryData == null)
            {
                return BadRequest("Category data is missing.");
            }
            var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return NotFound("Category with this ID does not exist.");
            }
            if (!string.IsNullOrEmpty(categoryData.Name))
            {
                if (categoryData.Name.Length < 3)
                {
                    return BadRequest("Category name must be at least 3 characters long.");
                }
                if (categoryData.Name.Length >= 2)
                {
                    foundCategory.Name = categoryData.Name;
                }
                else
                {
                    return BadRequest("Category name must be at least 3 characters long.");
                }
        
            }
            if (!string.IsNullOrWhiteSpace(categoryData.Discription))
            {
                if (categoryData.Discription.Length < 10)
                {
                    return BadRequest("Category description must be at least 10 characters long.");
                }
                foundCategory.Discription = categoryData.Discription;
            }
            return NoContent();
        }
    }
}

CreateReadDto.cs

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

CategoryUpdateDto

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.DTO
{
    public class CategoryUpdateDto
    {
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Category name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500, ErrorMessage = "Category discription can't exceed 500 characters.")]
        public string Discription { get; set; } = string.Empty;
    }
}

CreateCategoryDto.cs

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
        
        [StringLength(500, ErrorMessage = "Category discription can't exceed 500 characters.")]
        public string Discription { get; set; } = string.Empty;
    }
}

---------------------------------------------------------------------------------------------------------------------

############################## Centralized API Response and refactoring | পর্ব ১৪ ##########################

ApiResponse.cs:

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.Controllers
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string> Errors { get; set; }
        public int StatusCode { get; set; }

        public DateTime Timestamp { get; set; }

        // Constructor for successful Response

        // akhene jodi ami pablic use kori tahole amar categoryController e new keyword dara object toiri kore call korte hobe, ApiResponse<List<CategoryReadDto>> 
        // R jodi private kori tahole amar controller e object toiri kore call korte hobe na, just return korte hobe
        // public ApiResponse(T data, int StatusCode, string message = "")
        // {
        //     Success = true;
        //     Data = data;
        //     Message = message;
        //     StatusCode = StatusCode;
        //     Errors = null;
        //     Timestamp = DateTime.UtcNow;
        // }

        private ApiResponse(bool success, string message, T? data, List<string> errors, int StatusCode)
        {
            Success = success;
            Data = data;
            Message = message;
            StatusCode = StatusCode;
            Errors = errors;
            Timestamp = DateTime.UtcNow;
        }

        // Static  method for creating a successful Response
        public static ApiResponse<T> CreateSuccessResponse(T? data, int statusCode, string message = "")
        {
            return new ApiResponse<T>(true, message, data, null, statusCode);
        }
        // Constructor for error Response
        // Ata program.cs e use hobe, jekhane amra error response return korbo
        public static ApiResponse<T> ErrorResponse(List<string> errors, int statusCode, string message = "")
        {
            return new ApiResponse<T>(false, message, default(T), errors, statusCode);
        }
    }
}

CategoryController.cs:

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using Microsoft.AspNetCore.Mvc;

namespace LearnDOTNet.Controllers

{
    [ApiController]
    [Route("/api/categories")]
    public class CategoryController : ControllerBase
    {
        private static List<Category> categories = new List<Category>();

        // GET : /api/categories => Read Categories
        [HttpGet]
        public IActionResult GetCategories([FromQuery] string searchValue = "")
        {
            var categoryList = categories.Select(category => new CategoryReadDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Discription = category.Discription,
                CreatedAt = category.CreatedAt
            }).ToList();


            // This is for public ApiResponse<T> constructor
            // return Ok(new ApiResponse<List<CategoryReadDto>>(categoryList, 200, "Categories returned successfully."));
            // This is for public ApiResponse<T> constructor
            return Ok(ApiResponse<List<CategoryReadDto>>.CreateSuccessResponse(categoryList, 200, "Categories returned successfully."));
        }

        // POST : /api/categories => Create a Category
        [HttpPost]
        public IActionResult CreateCategory([FromBody] CreateCategoryDto categoryData)
        {

            var newCategory = new Category
            {
                CategoryId = Guid.NewGuid(),
                Name = categoryData.Name,
                Discription = categoryData.Discription,
                CreatedAt = DateTime.UtcNow
            };

            categories.Add(newCategory);

            var categoryReadDto = new CategoryReadDto
            {
                CategoryId = newCategory.CategoryId,
                Name = newCategory.Name,
                Discription = newCategory.Discription,
                CreatedAt = newCategory.CreatedAt
            };

            return Created($"/api/categories/{newCategory.CategoryId}", ApiResponse<CategoryReadDto>.CreateSuccessResponse(categoryReadDto, 201, "Category createded successfully."));
        }

        // DELETE : /api/categories/{categoryId} => Delete a Category By ID
        [HttpDelete("{categoryId:guid}")]
        public IActionResult DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string>{
                    "Category with this ID dose not exist."
                }, 404, "Validation Failed."));
            }
            categories.Remove(foundCategory);
            return Ok (ApiResponse<object>.CreateSuccessResponse(null, 204, "Category update successfully."));
        }

        // PUT : /api/categories/{categoryId} => Update a Category
        [HttpPut("{categoryId:guid}")]
        public IActionResult UpdateCategoryById(Guid categoryId, [FromBody] CategoryUpdateDto categoryData)
        {
            var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string>{
                    "Category is not found with this ID."
                }, 404, "Validation Failed."));
            }
                foundCategory.Name = categoryData.Name;
                foundCategory.Discription = categoryData.Discription;

            return Ok(ApiResponse<object>.CreateSuccessResponse(null, 204, "Category deleted successfully."));
        }
    }
}

CreateCategoryDto.cs:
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

CategoryReadDto.cs:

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

CategoryUpdateDto.cs:

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.DTO
{
    public class CategoryUpdateDto
    {
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Category name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500, MinimumLength = 2, ErrorMessage = "Category discription must be between 2 and 500 characters.")]
        public string Discription { get; set; } = string.Empty;
    }
}

Program.cs:

using System.Net.Security;
using System.Reflection.Metadata.Ecma335;
using LearnDOTNet.Controllers;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
    // var errors = context.ModelState.Where(e => e.Value != null && e.Value.Errors.Count > 0)
    //             .Select(e => new {
    //                 Field = e.Key,
    //                 Errors = e.Value != null ? e.Value.Errors.Select(x => x.ErrorMessage).ToArray() : new string[0]
    //             }).ToList();
    // var errorString = string.Join("; ", errors.Select(e => $"{e.Field} : {string.Join(", ", e.Errors)}"));
    // return new BadRequestObjectResult(new
    // {
    //     Message = "Validation failed",
    //     Errors = errorString
    // });

    var errors = context.ModelState.Where(e => e.Value != null && e.Value.Errors.Count > 0)
                .SelectMany(e => e.Value?.Errors != null ? e.Value.Errors.Select(x => x.ErrorMessage) : new List<string>()).ToList();
        return new BadRequestObjectResult(ApiResponse<object>.ErrorResponse(errors, 400, "Validation failed"));
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "API is running!");

app.MapControllers();
app.Run();



//CRUD
//Create => Create a Category => POST : /api/categories
//Read => Read a Category => GET : /api/categories
//Update => Update a Category => PUT : /api/categories
//Delete => Deelete a Category => Delete : /api/categories

// MVC => Model, View, Controller

---------------------------------------------------------------------------------------------------------------------

############################## Get a category by Id | পর্ব ১৫ ############################

CategoryController.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using Microsoft.AspNetCore.Mvc;

namespace LearnDOTNet.Controllers

{
    [ApiController]
    [Route("/api/categories")]
    public class CategoryController : ControllerBase
    {
        private static List<Category> categories = new List<Category>();

        // GET : /api/categories => Read Categories
        [HttpGet]
        public IActionResult GetCategories([FromQuery] string searchValue = "")
        {
            var categoryList = categories.Select(category => new CategoryReadDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Discription = category.Discription,
                CreatedAt = category.CreatedAt
            }).ToList();


            // This is for public ApiResponse<T> constructor
            // return Ok(new ApiResponse<List<CategoryReadDto>>(categoryList, 200, "Categories returned successfully."));
            // This is for public ApiResponse<T> constructor
            return Ok(ApiResponse<List<CategoryReadDto>>.CreateSuccessResponse(categoryList, 200, "Categories returned successfully."));
        }

        // GET : /api/categories/{categoryId} => Read a Category by ID
        [HttpGet("{categoryId:guid}")]
        public IActionResult GetCategoryById(Guid categoryId)
        {
            var foundCategory = categories.FirstOrDefault(c => c.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string>{
                    "Category is not found with this ID."
                }, 404, "Validation Failed."));
            }
            var categoryReadDto = new CategoryReadDto
            {
                CategoryId = foundCategory.CategoryId,
                Name = foundCategory.Name,
                Discription = foundCategory.Discription,
                CreatedAt = foundCategory.CreatedAt
            };


            // This is for public ApiResponse<T> constructor
            // return Ok(new ApiResponse<List<CategoryReadDto>>(categoryList, 200, "Categories returned successfully."));
            // This is for public ApiResponse<T> constructor
            return Ok(ApiResponse<CategoryReadDto>.CreateSuccessResponse(categoryReadDto, 200, "Category returned successfully."));
        }

        // POST : /api/categories => Create a Category
        [HttpPost]
        public IActionResult CreateCategory([FromBody] CreateCategoryDto categoryData)
        {

            var newCategory = new Category
            {
                CategoryId = Guid.NewGuid(),
                Name = categoryData.Name,
                Discription = categoryData.Discription,
                CreatedAt = DateTime.UtcNow
            };

            categories.Add(newCategory);

            var categoryReadDto = new CategoryReadDto
            {
                CategoryId = newCategory.CategoryId,
                Name = newCategory.Name,
                Discription = newCategory.Discription,
                CreatedAt = newCategory.CreatedAt
            };

            return Created($"/api/categories/{newCategory.CategoryId}", ApiResponse<CategoryReadDto>.CreateSuccessResponse(categoryReadDto, 201, "Category createded successfully."));
        }

        // DELETE : /api/categories/{categoryId} => Delete a Category By ID
        [HttpDelete("{categoryId:guid}")]
        public IActionResult DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string>{
                    "Category with this ID dose not exist."
                }, 404, "Validation Failed."));
            }
            categories.Remove(foundCategory);
            return Ok (ApiResponse<object>.CreateSuccessResponse(null, 204, "Category update successfully."));
        }

        // PUT : /api/categories/{categoryId} => Update a Category
        [HttpPut("{categoryId:guid}")]
        public IActionResult UpdateCategoryById(Guid categoryId, [FromBody] CategoryUpdateDto categoryData)
        {
            var foundCategory = categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string>{
                    "Category is not found with this ID."
                }, 404, "Validation Failed."));
            }
                foundCategory.Name = categoryData.Name;
                foundCategory.Discription = categoryData.Discription;

            return Ok(ApiResponse<object>.CreateSuccessResponse(null, 204, "Category deleted successfully."));
        }
    }
}
---------------------------------------------------------------------------------------------------------------------

############################## Best URL Naming Practices for REST API | পর্ব ১৬ ############################
1. Descriptive Name Use korte hobe.
2. Use plurals
3. Plurals/{SingleNoun} => /categories/{categoryID}
4. use hypen for multiple words for improving the readability => /product-categories
5. Versioning => http://localhost:5038/v1/api/categories
6. Avoid verbs in url path => /createCategory => POST/ ctegories 
---------------------------------------------------------------------------------------------------------------------

############################## MASTER Service and Dependency Injection | part 17 ###########################

1. GET/api/categories => Request => Controller => Services => Controller => Response

############################## Create CategoryService in ASP.NET | part 18 ###########################

Program.cs:
[using System.Net.Security;
using System.Reflection.Metadata.Ecma335;
using LearnDOTNet.Controllers;
using Microsoft.AspNetCore.Mvc;
using LearnDOTNet.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<CategoryService>();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Where(e => e.Value != null && e.Value.Errors.Count > 0)
                    .SelectMany(e => e.Value?.Errors != null ? e.Value.Errors.Select(x => x.ErrorMessage) : new List<string>()).ToList();
        return new BadRequestObjectResult(ApiResponse<object>.ErrorResponse(errors, 400, "Validation failed"));
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "API is running!");

app.MapControllers();
app.Run();



//CRUD
//Create => Create a Category => POST : /api/categories
//Read => Read a Category => GET : /api/categories
//Update => Update a Category => PUT : /api/categories
//Delete => Deelete a Category => Delete : /api/categories

// MVC => Model, View, Controller]
CategoryController.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using LearnDOTNet.Services;

namespace LearnDOTNet.Controllers

{
    [ApiController]
    [Route("v1/api/categories")]
    public class CategoryController : ControllerBase
    {
        private CategoryService _categoryService;

        public CategoryController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET : /api/categories => Read Categories
        [HttpGet]
        public IActionResult GetCategories([FromQuery] string searchValue = "")
        {
            var categoryList = _categoryService.GetAllCategories();
            return Ok(ApiResponse<List<CategoryReadDto>>.CreateSuccessResponse(categoryList, 200, "Categories returned successfully."));
        }

        // GET : /api/categories/{categoryId} => Read a Category by ID
        [HttpGet("{categoryId:guid}")]
        public IActionResult GetCategoryById(Guid categoryId)
        {
            var category = _categoryService.GetCategoryById(categoryId);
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
        public IActionResult CreateCategory([FromBody] CreateCategoryDto categoryData)
        {

            var categoryReadDto = _categoryService.CreateCategory(categoryData);

            return Created(nameof(GetCategoryById), ApiResponse<CategoryReadDto>.CreateSuccessResponse(categoryReadDto, 201, "Category createded successfully."));
        }

        // DELETE : /api/categories/{categoryId} => Delete a Category By ID
        [HttpDelete("{categoryId:guid}")]
        public IActionResult DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = _categoryService.DeleteCategoryById(categoryId);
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
        public IActionResult UpdateCategoryById(Guid categoryId, [FromBody] CategoryUpdateDto categoryData)
        {
            var updateCategory = _categoryService.UpdateCategoryById(categoryId, categoryData);
            if (updateCategory == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string>{
                    "Category is not found with this ID."
                }, 404, "Validation Failed."));
            }

            return Ok(ApiResponse<CategoryReadDto>.CreateSuccessResponse(updateCategory, 200, "Category deleted successfully."));
        }
    }
}]
CategoryService.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;

namespace LearnDOTNet.Services
{
    public class CategoryService
    {
        private static readonly List<Category> _categories = new List<Category>();


        public List<CategoryReadDto> GetAllCategories()
        {            // This method returns a list of CategoryReadDto objects
                     // by selecting the properties from the Category model.
            return _categories.Select(category => new CategoryReadDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Discription = category.Discription,
                CreatedAt = category.CreatedAt
            }).ToList();
        }

        public CategoryReadDto? GetCategoryById(Guid categoryId)
        {
            var foundCategory = _categories.FirstOrDefault(c => c.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return null; // Return null if the category is not found
            }
            return new CategoryReadDto
            {
                CategoryId = foundCategory.CategoryId,
                Name = foundCategory.Name,
                Discription = foundCategory.Discription,
                CreatedAt = foundCategory.CreatedAt
            };
        }

        public CategoryReadDto CreateCategory(CreateCategoryDto categoryData)
        {
            var newCategory = new Category
            {
                CategoryId = Guid.NewGuid(),
                Name = categoryData.Name,
                Discription = categoryData.Discription,
                CreatedAt = DateTime.UtcNow
            };
            _categories.Add(newCategory);
            return new CategoryReadDto
            {
                CategoryId = newCategory.CategoryId,
                Name = newCategory.Name,
                Discription = newCategory.Discription,
                CreatedAt = newCategory.CreatedAt
            };
        }

        public CategoryReadDto? UpdateCategoryById(Guid categoryId, CategoryUpdateDto categoryData)
        {
            var foundCategory = _categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return null;
            }
            foundCategory.Name = categoryData.Name;
            foundCategory.Discription = categoryData.Discription;

            return new CategoryReadDto
            {
                CategoryId = foundCategory.CategoryId,
                Name = foundCategory.Name,
                Discription = foundCategory.Discription,
                CreatedAt = foundCategory.CreatedAt
            };
        }

        public bool DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = _categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return false; // Return false if the category is not found
            }
            _categories.Remove(foundCategory);
            return true; // Return true if the category was successfully deleted
        }
    }
}]

---------------------------------------------------------------------------------------------------------------------

############################## Repository Pattern in ASP.NET | part 19 ###########################
Program.cs:
[using System.Net.Security;
using System.Reflection.Metadata.Ecma335;
using LearnDOTNet.Controllers;
using Microsoft.AspNetCore.Mvc;
using LearnDOTNet.Services;
using LearnDOTNet.Controllers.Interfaces;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<InterfaceCategoyService, CategoryService>();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Where(e => e.Value != null && e.Value.Errors.Count > 0)
                    .SelectMany(e => e.Value?.Errors != null ? e.Value.Errors.Select(x => x.ErrorMessage) : new List<string>()).ToList();
        return new BadRequestObjectResult(ApiResponse<object>.ErrorResponse(errors, 400, "Validation failed"));
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "API is running!");

app.MapControllers();
app.Run();



//CRUD
//Create => Create a Category => POST : /api/categories
//Read => Read a Category => GET : /api/categories
//Update => Update a Category => PUT : /api/categories
//Delete => Deelete a Category => Delete : /api/categories

// MVC => Model, View, Controller]

CategoryController.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using LearnDOTNet.Services;
using LearnDOTNet.Controllers.Interfaces;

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

        // GET : /api/categories => Read Categories
        [HttpGet]
        public IActionResult GetCategories([FromQuery] string searchValue = "")
        {
            var categoryList = _categoryService.GetAllCategories();
            return Ok(ApiResponse<List<CategoryReadDto>>.CreateSuccessResponse(categoryList, 200, "Categories returned successfully."));
        }

        // GET : /api/categories/{categoryId} => Read a Category by ID
        [HttpGet("{categoryId:guid}")]
        public IActionResult GetCategoryById(Guid categoryId)
        {
            var category = _categoryService.GetCategoryById(categoryId);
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
        public IActionResult CreateCategory([FromBody] CreateCategoryDto categoryData)
        {

            var categoryReadDto = _categoryService.CreateCategory(categoryData);

            return Created(nameof(GetCategoryById), ApiResponse<CategoryReadDto>.CreateSuccessResponse(categoryReadDto, 201, "Category createded successfully."));
        }

        // DELETE : /api/categories/{categoryId} => Delete a Category By ID
        [HttpDelete("{categoryId:guid}")]
        public IActionResult DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = _categoryService.DeleteCategoryById(categoryId);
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
        public IActionResult UpdateCategoryById(Guid categoryId, [FromBody] CategoryUpdateDto categoryData)
        {
            var updateCategory = _categoryService.UpdateCategoryById(categoryId, categoryData);
            if (updateCategory == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(new List<string>{
                    "Category is not found with this ID."
                }, 404, "Validation Failed."));
            }

            return Ok(ApiResponse<CategoryReadDto>.CreateSuccessResponse(updateCategory, 200, "Category deleted successfully."));
        }
    }
}]
CategoryService.cs
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.Controllers.Interfaces;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;

namespace LearnDOTNet.Services
{
    public class CategoryService : InterfaceCategoyService
    {
        private static readonly List<Category> _categories = new List<Category>();


        public List<CategoryReadDto> GetAllCategories()
        {            // This method returns a list of CategoryReadDto objects
                     // by selecting the properties from the Category model.
            return _categories.Select(category => new CategoryReadDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Discription = category.Discription,
                CreatedAt = category.CreatedAt
            }).ToList();
        }

        public CategoryReadDto? GetCategoryById(Guid categoryId)
        {
            var foundCategory = _categories.FirstOrDefault(c => c.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return null; // Return null if the category is not found
            }
            return new CategoryReadDto
            {
                CategoryId = foundCategory.CategoryId,
                Name = foundCategory.Name,
                Discription = foundCategory.Discription,
                CreatedAt = foundCategory.CreatedAt
            };
        }

        public CategoryReadDto CreateCategory(CreateCategoryDto categoryData)
        {
            var newCategory = new Category
            {
                CategoryId = Guid.NewGuid(),
                Name = categoryData.Name,
                Discription = categoryData.Discription,
                CreatedAt = DateTime.UtcNow
            };
            _categories.Add(newCategory);
            return new CategoryReadDto
            {
                CategoryId = newCategory.CategoryId,
                Name = newCategory.Name,
                Discription = newCategory.Discription,
                CreatedAt = newCategory.CreatedAt
            };
        }

        public CategoryReadDto? UpdateCategoryById(Guid categoryId, CategoryUpdateDto categoryData)
        {
            var foundCategory = _categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return null;
            }
            foundCategory.Name = categoryData.Name;
            foundCategory.Discription = categoryData.Discription;

            return new CategoryReadDto
            {
                CategoryId = foundCategory.CategoryId,
                Name = foundCategory.Name,
                Discription = foundCategory.Discription,
                CreatedAt = foundCategory.CreatedAt
            };
        }

        public bool DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = _categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return false; // Return false if the category is not found
            }
            _categories.Remove(foundCategory);
            return true; // Return true if the category was successfully deleted
        }
    }
}]
InterfaceCategoyService.cs
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;

namespace LearnDOTNet.Controllers.Interfaces
{
    public interface InterfaceCategoyService
    {
        List<CategoryReadDto> GetAllCategories();
        CategoryReadDto? GetCategoryById(Guid categoryId);

        CategoryReadDto CreateCategory(CreateCategoryDto categoryData);
        CategoryReadDto? UpdateCategoryById(Guid categoryId, CategoryUpdateDto categoryData);
        bool DeleteCategoryById(Guid categoryId);
    }
}]
---------------------------------------------------------------------------------------------------------------------

############################## Expert ASP.NET Developers RAVE About AutoMapper | part 20 ###########################

Auto mapper er kaj holo Model theke DTO te newa ba DTO theke Model e newa ata auto mapper er sahajje sohojei kora jabe.

CategoryProfile.cs:
[using System;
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
}]
CategoryService.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LearnDOTNet.Controllers.Interfaces;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;

namespace LearnDOTNet.Services
{
    public class CategoryService : InterfaceCategoyService
    {
        private static readonly List<Category> _categories = new List<Category>();
        private readonly IMapper _mapper;

        public CategoryService(IMapper mapper)
        {
            _mapper = mapper;
        }

        // Model=>DTO
        public List<CategoryReadDto> GetAllCategories()
        {
            return _mapper.Map<List<CategoryReadDto>>(_categories);
        }

        public CategoryReadDto? GetCategoryById(Guid categoryId)
        {
            var foundCategory = _categories.FirstOrDefault(c => c.CategoryId == categoryId);

            return foundCategory == null ? null : _mapper.Map<CategoryReadDto>(foundCategory);
        }

        // DTO => Model => DTO
        public CategoryReadDto CreateCategory(CreateCategoryDto categoryData)
        {
            var newCategory = _mapper.Map<Category>(categoryData);
            newCategory.CategoryId = Guid.NewGuid();
            newCategory.Discription = categoryData.Discription;

            _categories.Add(newCategory);
            return _mapper.Map<CategoryReadDto>(newCategory);
        }

        public CategoryReadDto? UpdateCategoryById(Guid categoryId, CategoryUpdateDto categoryData)
        {
            var foundCategory = _categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return null;
            }

            _mapper.Map(categoryData, foundCategory);

            return _mapper.Map<CategoryReadDto>(foundCategory);
        }

        public bool DeleteCategoryById(Guid categoryId)
        {
            var foundCategory = _categories.FirstOrDefault(category => category.CategoryId == categoryId);
            if (foundCategory == null)
            {
                return false; // Return false if the category is not found
            }
            _categories.Remove(foundCategory);
            return true; // Return true if the category was successfully deleted
        }
    }
}]
Program.cs:
[using System.Net.Security;
using System.Reflection.Metadata.Ecma335;
using LearnDOTNet.Controllers;
using Microsoft.AspNetCore.Mvc;
using LearnDOTNet.Services;
using LearnDOTNet.Controllers.Interfaces;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddScoped<InterfaceCategoyService, CategoryService>();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Where(e => e.Value != null && e.Value.Errors.Count > 0)
                    .SelectMany(e => e.Value?.Errors != null ? e.Value.Errors.Select(x => x.ErrorMessage) : new List<string>()).ToList();
        return new BadRequestObjectResult(ApiResponse<object>.ErrorResponse(errors, 400, "Validation failed"));
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "API is running!");

app.MapControllers();
app.Run();
]

---------------------------------------------------------------------------------------------------------------------

############################## Efcore and environment setup for database | part 21 ###########################

Install vs code below Packages:

dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.EntityFrameworkCore.Design

dotnet tool install --global dotnet-ef

See which packages install:
dotnet list package 


---------------------------------------------------------------------------------------------------------------------

############################## Connect database using context in ASP.NET | part 22 ###########################
AppDbContext.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.Model;
using Microsoft.EntityFrameworkCore;

namespace LearnDOTNet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Category> Categories { get; set; }
    }
}]
appsettings.json:
[{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=LearnDotNetDB;Username=postgres;Password={Sr007_naas}"
}
}
]
Program.cs:
[using System.Net.Security;
using System.Reflection.Metadata.Ecma335;
using LearnDOTNet.Controllers;
using Microsoft.AspNetCore.Mvc;
using LearnDOTNet.Services;
using LearnDOTNet.Controllers.Interfaces;
using LearnDOTNet.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddScoped<InterfaceCategoyService, CategoryService>();
// Database Connection
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Where(e => e.Value != null && e.Value.Errors.Count > 0)
                    .SelectMany(e => e.Value?.Errors != null ? e.Value.Errors.Select(x => x.ErrorMessage) : new List<string>()).ToList();
        return new BadRequestObjectResult(ApiResponse<object>.ErrorResponse(errors, 400, "Validation failed"));
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "API is running!");

app.MapControllers();
app.Run();



//CRUD
//Create => Create a Category => POST : /api/categories
//Read => Read a Category => GET : /api/categories
//Update => Update a Category => PUT : /api/categories
//Delete => Deelete a Category => Delete : /api/categories

// MVC => Model, View, Controller]

ei 2 ta command chalate hoy:
[
dotnet ef migrations add InitialCreate
dotnet ef database update
]
---------------------------------------------------------------------------------------------------------------------

############################## Asynchronous and CRUD categories | Part 23###########################

InterfaceCategoryServices.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;

namespace LearnDOTNet.Controllers.Interfaces
{
    public interface InterfaceCategoyService
    {
        Task<List<CategoryReadDto>> GetAllCategories();
        Task<CategoryReadDto?> GetCategoryById(Guid categoryId);

        Task<CategoryReadDto> CreateCategory(CreateCategoryDto categoryData);
        Task<CategoryReadDto?> UpdateCategoryById(Guid categoryId, CategoryUpdateDto categoryData);
        Task<bool> DeleteCategoryById(Guid categoryId);
    }
}]
CategoryService.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LearnDOTNet.Controllers.Interfaces;
using LearnDOTNet.Data;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;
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
        public async Task<List<CategoryReadDto>> GetAllCategories()
        {
            var categories = await _appDbContext.Categories.ToListAsync();
            return _mapper.Map<List<CategoryReadDto>>(categories);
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
            newCategory.CategoryId = Guid.NewGuid();
            newCategory.Discription = categoryData.Discription;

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
}]

CategoryController.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using LearnDOTNet.Services;
using LearnDOTNet.Controllers.Interfaces;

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

        // GET : /api/categories => Read Categories
        [HttpGet]
        public async Task<IActionResult> GetCategories([FromQuery] string searchValue = "")
        {
            var categoryList = await _categoryService.GetAllCategories();
            return Ok(ApiResponse<List<CategoryReadDto>>.CreateSuccessResponse(categoryList, 200, "Categories returned successfully."));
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
}]
---------------------------------------------------------------------------------------------------------------------

############################## Pagination feature in ASP.NET | part 24 ###########################

PaginatedResult.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.Controllers
{
    public class PaginatedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}]
CategoryServices.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LearnDOTNet.Controllers;
using LearnDOTNet.Controllers.Interfaces;
using LearnDOTNet.Data;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;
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
        public async Task<PaginatedResult<CategoryReadDto>> GetAllCategories(int pageNumber, int pageSize)
        {
            IQueryable<Category> query = _appDbContext.Categories;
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
            newCategory.CategoryId = Guid.NewGuid();
            newCategory.Discription = categoryData.Discription;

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
}]
CategoryController.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using LearnDOTNet.Services;
using LearnDOTNet.Controllers.Interfaces;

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
        public async Task<IActionResult> GetCategories([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var categoryList = await _categoryService.GetAllCategories(pageNumber, pageSize);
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
}]
InterfaceCategoryServices.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;

namespace LearnDOTNet.Controllers.Interfaces
{
    public interface InterfaceCategoyService
    {
        Task<PaginatedResult<CategoryReadDto>> GetAllCategories(int pageNumber, int pageSize);
        Task<CategoryReadDto?> GetCategoryById(Guid categoryId);

        Task<CategoryReadDto> CreateCategory(CreateCategoryDto categoryData);
        Task<CategoryReadDto?> UpdateCategoryById(Guid categoryId, CategoryUpdateDto categoryData);
        Task<bool> DeleteCategoryById(Guid categoryId);
    }
}]
---------------------------------------------------------------------------------------------------------------------

###################### Software Development Life Cycle | Jobs Related Software engineering | Bangla Tutorial ########

---------------------------------------------------------------------------------------------------------------------

############################## Searching in ASP.NET API | Part 25 ###########################
CategoryService.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LearnDOTNet.Controllers;
using LearnDOTNet.Controllers.Interfaces;
using LearnDOTNet.Data;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;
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
        public async Task<PaginatedResult<CategoryReadDto>> GetAllCategories(int pageNumber, int pageSize, string? search = null)
        {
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
            newCategory.CategoryId = Guid.NewGuid();
            newCategory.Discription = categoryData.Discription;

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
}]

CategoryController.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using LearnDOTNet.Services;
using LearnDOTNet.Controllers.Interfaces;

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
        public async Task<IActionResult> GetCategories([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            var categoryList = await _categoryService.GetAllCategories(pageNumber, pageSize, search);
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
}]

InterfaceCategoryService.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;

namespace LearnDOTNet.Controllers.Interfaces
{
    public interface InterfaceCategoyService
    {
        Task<PaginatedResult<CategoryReadDto>> GetAllCategories(int pageNumber, int pageSize, string? search = null);
        Task<CategoryReadDto?> GetCategoryById(Guid categoryId);

        Task<CategoryReadDto> CreateCategory(CreateCategoryDto categoryData);
        Task<CategoryReadDto?> UpdateCategoryById(Guid categoryId, CategoryUpdateDto categoryData);
        Task<bool> DeleteCategoryById(Guid categoryId);
    }
}]
---------------------------------------------------------------------------------------------------------------------

############################## Sorting in ASP.NET Web API | Part 26 ###########################
CategoryService.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LearnDOTNet.Controllers;
using LearnDOTNet.Controllers.Interfaces;
using LearnDOTNet.Data;
using LearnDOTNet.DTO;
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
        public async Task<PaginatedResult<CategoryReadDto>> GetAllCategories(int pageNumber, int pageSize, string? search = null, string? sortOrder = null)
        {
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
            newCategory.CategoryId = Guid.NewGuid();
            newCategory.Discription = categoryData.Discription;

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
}]
CategoryController.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using LearnDOTNet.Services;
using LearnDOTNet.Controllers.Interfaces;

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
        public async Task<IActionResult> GetCategories([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] string? sortOrder = null)
        {
            var categoryList = await _categoryService.GetAllCategories(pageNumber, pageSize, search, sortOrder);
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
}]
InterfaceCategoryDervice.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;

namespace LearnDOTNet.Controllers.Interfaces
{
    public interface InterfaceCategoyService
    {
        Task<PaginatedResult<CategoryReadDto>> GetAllCategories(int pageNumber, int pageSize, string? search = null, string? sortOrder = null);
        Task<CategoryReadDto?> GetCategoryById(Guid categoryId);

        Task<CategoryReadDto> CreateCategory(CreateCategoryDto categoryData);
        Task<CategoryReadDto?> UpdateCategoryById(Guid categoryId, CategoryUpdateDto categoryData);
        Task<bool> DeleteCategoryById(Guid categoryId);
    }
}]
SortOrder.cs:
[namespace LearnDOTNet.Services.Enums
{
    public enum SortOrder
    {
        name_asc,
        name_desc,
        createdAt_asc,
        createdAt_desc
    }
}]
---------------------------------------------------------------------------------------------------------------------
############################## Helper class for query parameters and best practice | Part 27 ########################

QueryParameters.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.Helpers
{
    public class QueryParameters
    {
        private const int maxPageSize = 50;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 6;

        public string? Search { get; set; } = null;
        public string? SortOrder { get; set; } = null;

        public QueryParameters Validate()
        {
            if (PageNumber < 1) PageNumber = 1;
            if (PageSize < 1) PageSize = 6;
            if (PageSize > maxPageSize) PageSize = maxPageSize;
            return this;
        }
    }
}]

CategoryService.cs:
[using System;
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
}]

Category.cs:
[using System;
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
}]

CategoryController.cs:
[using System;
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
}]

InterfaceCategoryService.cs:
[using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;
using LearnDOTNet.Helpers;

namespace LearnDOTNet.Controllers.Interfaces
{
    public interface InterfaceCategoyService
    {
        Task<PaginatedResult<CategoryReadDto>> GetAllCategories(QueryParameters queryParameters);
        Task<CategoryReadDto?> GetCategoryById(Guid categoryId);

        Task<CategoryReadDto> CreateCategory(CreateCategoryDto categoryData);
        Task<CategoryReadDto?> UpdateCategoryById(Guid categoryId, CategoryUpdateDto categoryData);
        Task<bool> DeleteCategoryById(Guid categoryId);
    }
}]

---------------------------------------------------------------------------------------------------------------------
