using Liora.Application.Interfaces.Address;
using AddressEntity = Liora.Domain.Entities.Address;
using Liora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Liora.Infrastructure.Repositories.Address
{
    public class AddressRepository : IAddressRepository
    {
        private readonly LioraDbContext _context;

        public AddressRepository(LioraDbContext context)
        {
            _context = context;
        }

        // Create address
        public async Task<AddressEntity> CreateAddressAsync(AddressEntity address)
        {
            await _context.Addresses.AddAsync(address);
            await _context.SaveChangesAsync();

            return address;
        }

        // Get all addresses of a user
        public async Task<List<AddressEntity>> GetAddressesByUserIdAsync(int userId)
        {
            return await _context.Addresses
                .Where(a => a.UserId == userId)
                .ToListAsync();
        }

        // Get address by ID and user ID
        public async Task<AddressEntity?> GetAddressByIdAsync(int addressId, int userId)
        {
            return await _context.Addresses
                .FirstOrDefaultAsync(a =>
                    a.Id == addressId &&
                    a.UserId == userId);
        }

        // Update address
        public async Task UpdateAddressAsync(AddressEntity address)
        {
            _context.Addresses.Update(address);
            await _context.SaveChangesAsync();
        }

        // Delete address
        public async Task<bool> DeleteAddressAsync(AddressEntity address)
        {
            _context.Addresses.Remove(address);
            await _context.SaveChangesAsync();

            return true;
        }

        // Reset default addresses
        public async Task ResetDefaultAddressesAsync(int userId)
        {
            var addresses = await _context.Addresses
                .Where(a => a.UserId == userId && a.IsDefault)
                .ToListAsync();

            foreach (var address in addresses)
            {
                address.IsDefault = false;
            }

            await _context.SaveChangesAsync();
        }
    }
}
