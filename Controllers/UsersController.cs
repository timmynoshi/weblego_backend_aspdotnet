using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using weblego_backend_aspdotnet.Models.DTOs;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateAdminUserRequestDto request)
        {
            if (request == null)
            {
                return BadRequest();
            }

            var success = await _userService.CreateAdminUserAsync(request);
            if (!success)
            {
                return BadRequest(new { Message = "Username hoặc email đã tồn tại." });
            }

            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetAdminUsersAsync();
            return Ok(users);
        }

        [HttpPut("{accountId:int}")]
        public async Task<IActionResult> UpdateUser(int accountId, [FromBody] UpdateAdminUserRequestDto request)
        {
            if (request == null)
            {
                return BadRequest();
            }

            var success = await _userService.UpdateAdminUserAsync(accountId, request);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPatch("{accountId:int}/status")]
        public async Task<IActionResult> ToggleUserStatus(int accountId, [FromBody] ToggleAdminUserStatusRequestDto request)
        {
            if (request == null)
            {
                return BadRequest();
            }

            var success = await _userService.ToggleAdminUserStatusAsync(accountId, request.IsActive);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
