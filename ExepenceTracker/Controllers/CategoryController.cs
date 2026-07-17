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

    public async Task<IActionResult> Category([FromBody]CategoryDto categoryDto)
    {
        return Ok(await _categoryService.CreateCategory(categoryDto));
    }
}
