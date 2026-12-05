using Liora.Application.DTOs.Address;
using Liora.Application.Interfaces.Address;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Liora.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // POST: api/Address
        [HttpPost]
        public async Task<IActionResult> CreateAddress(CreateAddressDto dto)
        {
            var userId = GetUserId();

            var address = await _addressService.CreateAddressAsync(userId, dto);

            return CreatedAtAction(
                nameof(GetAddressById),
                new { addressId = address.Id },
                address);
        }

        // GET: api/Address
        [HttpGet]
        public async Task<IActionResult> GetAddresses()
        {
            var userId = GetUserId();

            var addresses = await _addressService.GetAddressesAsync(userId);

            return Ok(addresses);
        }

        // GET: api/Address/{addressId}
        [HttpGet("{addressId:int}")]
        public async Task<IActionResult> GetAddressById(int addressId)
        {
            var userId = GetUserId();

            var address = await _addressService.GetAddressByIdAsync(userId, addressId);

            return Ok(address);
        }

        // PUT: api/Address/{addressId}
        [HttpPut("{addressId:int}")]
        public async Task<IActionResult> UpdateAddress(
            int addressId, UpdateAddressDto dto)
        {
            var userId = GetUserId();

            var address = await _addressService.UpdateAddressAsync(
                userId, addressId, dto);

            return Ok(address);
        }

        // DELETE: api/Address/{addressId}
        [HttpDelete("{addressId:int}")]
        public async Task<IActionResult> DeleteAddress(int addressId)
        {
            var userId = GetUserId();

            await _addressService.DeleteAddressAsync(userId, addressId);

            return NoContent();
        }

        // PATCH: api/Address/{addressId}/default
        [HttpPatch("{addressId:int}/default")]
        public async Task<IActionResult> SetDefaultAddress(int addressId)
        {
            var userId = GetUserId();

            var address = await _addressService.SetDefaultAddressAsync(
                userId, addressId);

            return Ok(address);
        }
    }
}