using Liora.Application.DTOs.Admin;

namespace Liora.Application.Interfaces.Admin
{
    public interface IAdminService
    {
        Task CreateAdminAsync(CreateAdminDto dto);
        Task<List<AdminResponseDto>> GetAllAdminsAsync();
        Task UpdateAdminStatusAsync(int adminId, UpdateAdminStatusDto dto, int currentAdminId);
    }
}           
