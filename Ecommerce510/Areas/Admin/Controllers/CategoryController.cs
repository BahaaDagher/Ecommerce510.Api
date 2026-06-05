using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce510.Api.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE} , {CD.ADMIN_ROLE} , {CD.EMPLOYEE_ROLE}")]
    public class CategoryController : ControllerBase
    {
        private IRepository<Category> _categoryRepository;// = new Repository<Category>();

        public CategoryController(IRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            //var categories = _context.Categories.AsQueryable();
            var categories = await _categoryRepository.GetAsync();

            return Ok(new ApiResponse<IEnumerable<Category>>()
            {
                IsSuccess = true,
                Message = "categories retrurned Successfully",
                Data = categories
            });
        }
        [HttpGet("getOne")]
        public async Task<IActionResult> GetOne(int id )
        {
            var category = await _categoryRepository.GetOneAsync(c=>c.Id == id);
            if (category is null) return NotFound(new ApiResponse<object>
            {
                IsSuccess = false , 
                Message = "invalid category Id" 
            });
            return Ok(new ApiResponse<Category>()
            {
                IsSuccess=true ,
                Message= "Category get Successfully",
                Data = category
            });
        }
        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
           
            var Createdcategory = await _categoryRepository.CreateAsync(category);
            await _categoryRepository.CommitAsync();
            //Response.Cookies.Append("success-notification", "category created successfully"); 
            //TempData["success-notification"] = "category created successfully";
            return CreatedAtAction( nameof(GetOne),new { id = Createdcategory.Entity.Id}, new ApiResponse<object>()
            {
                IsSuccess = true , 
                Message = "Category Careted Successfully"
            });
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit( int id , Category category)
        {
            //_context.Categories.Update(category);
            //_context.SaveChanges();
            var categoryInDb = await _categoryRepository.GetOneAsync(c => c.Id == id);
            if (categoryInDb is null) return NotFound(new ApiResponse<object>
            {
                IsSuccess = false,
                Message = "invalid category Id"
            });
            categoryInDb.Name = category.Name; 
            categoryInDb.Description = category.Description;
            categoryInDb.Status = category.Status;
            _categoryRepository.Update(categoryInDb);
            await _categoryRepository.CommitAsync();
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true  ,
                Message= "category Updated Successfully" , 
            });
        }
        [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE} , {CD.ADMIN_ROLE} ")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            //var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            var category = await _categoryRepository.GetOneAsync(c => c.Id == id);

            if (category == null)
                return NotFound(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "invalid category Id"
                });

            //_context.Remove(category);
            //_context.SaveChanges();
            _categoryRepository.Delete(category);
            await _categoryRepository.CommitAsync();

            return NoContent();
        }
    }
}
