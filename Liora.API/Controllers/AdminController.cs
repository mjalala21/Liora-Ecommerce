using Liora.Application.DTOs.Admin;
using Liora.Application.Interfaces.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims; 

namespace Liora.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("create-admin")]
        public async Task<IActionResult> CreateAdmin(CreateAdminDto dto)
        {
            await _adminService.CreateAdminAsync(dto);

            return Ok(new
            {
                message = "Admin account created successfully."
            });
        }

        [HttpGet("admins")]
        public async Task<IActionResult> GetAllAdmins()
        {
            var admins = await _adminService.GetAllAdminsAsync();

            return Ok(admins);
        }
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateAdminStatus(
    int id,
    UpdateAdminStatusDto dto)
        {
            var currentAdminId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            await _adminService.UpdateAdminStatusAsync(
                id,
                dto.Status,
                currentAdminId);

            return Ok(new
            {
                message = "Admin status updated successfully."
            });
        } 
    }
}