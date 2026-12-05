using Liora.Application.DTOs.Address;
using Liora.Application.Interfaces.Address;
using AddressEntity = Liora.Domain.Entities.Address;

namespace Liora.Application.Services.Address
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _addressRepository;

        public AddressService(IAddressRepository addressRepository)
        {
            _addressRepository = addressRepository;
        }

        // Create a new address
        public async Task<AddressResponseDto> CreateAddressAsync(
            int userId, CreateAddressDto dto)
        {
            var existingAddresses =
                await _addressRepository.GetAddressesByUserIdAsync(userId);

            bool makeDefault = dto.IsDefault || !existingAddresses.Any();

            if (makeDefault)
            {
                await _addressRepository.ResetDefaultAddressesAsync(userId);
            }

            var address = new AddressEntity
            {
                UserId = userId,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                AddressLine = dto.AddressLine,
                City = dto.City,
                State = dto.State,
                PostalCode = dto.PostalCode,
                Country = dto.Country,
                IsDefault = makeDefault
            };

            var createdAddress =
                await _addressRepository.CreateAddressAsync(address);

            return MapToDto(createdAddress);
        }

        // Get all addresses
        public async Task<List<AddressResponseDto>> GetAddressesAsync(int userId)
        {
            var addresses =
                await _addressRepository.GetAddressesByUserIdAsync(userId);

            return addresses.Select(MapToDto).ToList();
        }

        // Get address by ID
        public async Task<AddressResponseDto> GetAddressByIdAsync(
            int userId, int addressId)
        {
            var address =
                await _addressRepository.GetAddressByIdAsync(addressId, userId);

            if (address == null)
                throw new KeyNotFoundException("Address not found.");

            return MapToDto(address);
        }

        // Update address
        public async Task<AddressResponseDto> UpdateAddressAsync(
            int userId, int addressId, UpdateAddressDto dto)
        {
            var address =
                await _addressRepository.GetAddressByIdAsync(addressId, userId);

            if (address == null)
                throw new KeyNotFoundException("Address not found.");

            address.FullName = dto.FullName;
            address.PhoneNumber = dto.PhoneNumber;
            address.AddressLine = dto.AddressLine;
            address.City = dto.City;
            address.State = dto.State;
            address.PostalCode = dto.PostalCode;
            address.Country = dto.Country;

            await _addressRepository.UpdateAddressAsync(address);

            return MapToDto(address);
        }

        // Delete address
        public async Task<bool> DeleteAddressAsync(int userId, int addressId)
        {
            var address =
                await _addressRepository.GetAddressByIdAsync(addressId, userId);

            if (address == null)
                throw new KeyNotFoundException("Address not found.");

            bool wasDefault = address.IsDefault;

            await _addressRepository.DeleteAddressAsync(address);

            // If the deleted address was the default,
            // make another saved address the default.
            if (wasDefault)
            {
                var remainingAddresses =
                    await _addressRepository.GetAddressesByUserIdAsync(userId);

                var nextAddress = remainingAddresses.FirstOrDefault();

                if (nextAddress != null)
                {
                    nextAddress.IsDefault = true;
                    await _addressRepository.UpdateAddressAsync(nextAddress);
                }
            }

            return true;
        }

        // Set an address as default
        public async Task<AddressResponseDto> SetDefaultAddressAsync(
            int userId, int addressId)
        {
            var address =
                await _addressRepository.GetAddressByIdAsync(addressId, userId);

            if (address == null)
                throw new KeyNotFoundException("Address not found.");

            await _addressRepository.ResetDefaultAddressesAsync(userId);

            address.IsDefault = true;

            await _addressRepository.UpdateAddressAsync(address);

            return MapToDto(address);
        }

        // Convert Entity to Response DTO
        private static AddressResponseDto MapToDto(AddressEntity address)
        {
            return new AddressResponseDto
            {
                Id = address.Id,
                FullName = address.FullName,
                PhoneNumber = address.PhoneNumber,
                AddressLine = address.AddressLine,
                City = address.City,
                State = address.State,
                PostalCode = address.PostalCode,
                Country = address.Country,
                IsDefault = address.IsDefault
            };
        }
    }
}
