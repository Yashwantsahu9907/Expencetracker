using ExepenceTracker.Dto;
using ExepenceTracker.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExepenceTracker.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ExpenceController : ControllerBase
{
    private readonly IExpenceService _expenseService;

    // Constructor Injection
    public ExpenceController(IExpenceService expenseService)
    {
        _expenseService = expenseService;
    }

    // Create Expense
    [Authorize]   // allow to access only authenticate person 
    [HttpPost("CreateExpence")]
    public async Task<IActionResult> CreateExpence([FromBody] ExpenceDto dto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);  // generate token match and store
        if (userIdClaim == null)
        {
            return Unauthorized("UserId claim not found.");
        }  
        int userId = int.Parse(userIdClaim.Value);   // convert string to integer
        var result = await _expenseService.CreateExpense(dto, userId);
        return Ok(result);
    }

    [Authorize]
    [HttpPut("UpdateExpence")]
    public async Task<IActionResult> UpdateExpence([FromBody] ExpenceUpdateDto dto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            return Unauthorized("UserId claim not found.");
        }
        int userId = int.Parse(userIdClaim.Value);
        var result = await  _expenseService.UpdateExpence(dto, userId);
        return Ok(result);
    }

    [Authorize]
    [HttpDelete("DeleteExpence/{id}")]
    public async Task<IActionResult> DeleteExpence(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            return Unauthorized("UserId claim not found.");
        }
        int userId = int.Parse(userIdClaim.Value);
        var result = await _expenseService.DeleteExpence(id, userId);
        return Ok(result);
    }




    // get Expense by id
    [Authorize]
    [HttpGet("GetExpenceById/{id}")]
    public async Task<IActionResult> GetExpenceById(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            return Unauthorized("UserId claim not found.");
        }
        int userId = int.Parse(userIdClaim.Value);
        var result = await _expenseService.GetExpenceById(id, userId);
        return Ok(result);
    }



    // Get all expense
    [Authorize]
    [HttpGet("GetAllExpence")]
    public async Task<IActionResult> GetAllExpence()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            return Unauthorized("UserId claim not found.");
        }
        int userId = int.Parse(userIdClaim.Value);
        var result = await _expenseService.GetAllExpence(userId);
        return Ok(result);
    }
}