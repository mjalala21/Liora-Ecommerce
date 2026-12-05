using AddressEntity = Liora.Domain.Entities.Address;

namespace Liora.Application.Interfaces.Address
{
    public interface IAddressRepository
    {
        Task<AddressEntity> CreateAddressAsync(AddressEntity address);

        Task<List<AddressEntity>> GetAddressesByUserIdAsync(int userId);

        Task<AddressEntity?> GetAddressByIdAsync(int addressId, int userId);

        Task UpdateAddressAsync(AddressEntity address);

        Task<bool> DeleteAddressAsync(AddressEntity address);

        Task ResetDefaultAddressesAsync(int userId);
    }
}