using ExepenceTracker.Dto;
using ExepenceTracker.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExepenceTracker.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpPost("Create")]

    public async Task<IActionResult> CreateCategory([FromBody]CategoryDto categoryDto)
    {
        return Ok(await _categoryService.CreateCategory(categoryDto));
    }
        

    [HttpGet("GetCategory")]
    public async Task<IActionResult> GetCategory()
    {
        var result = await _categoryService.GetAllCategoryAsync();
        return Ok(result);
    }


    [HttpPut("UpdateCategory")]
    public async Task<IActionResult> UpdateCategory(CategoryUpdateDto categoryDto)
    {
        return Ok(await _categoryService.UpdateCategory(categoryDto));
    }


    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        return Ok(await _categoryService.DeleteCategory(id));
    }


    [HttpGet("GetByID/{id}")]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        return Ok(await _categoryService.GetCategoryById(id));
    }
}
