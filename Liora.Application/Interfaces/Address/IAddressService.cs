using Liora.Application.DTOs.Address;

namespace Liora.Application.Interfaces.Address
{
    public interface IAddressService
    {
        Task<AddressResponseDto> CreateAddressAsync(int userId, CreateAddressDto dto);

        Task<List<AddressResponseDto>> GetAddressesAsync(int userId);

        Task<AddressResponseDto> GetAddressByIdAsync(int userId, int addressId);

        Task<AddressResponseDto> UpdateAddressAsync(int userId, int addressId, UpdateAddressDto dto);

        Task<bool> DeleteAddressAsync(int userId, int addressId);

        Task<AddressResponseDto> SetDefaultAddressAsync(int userId, int addressId);
    }
}
