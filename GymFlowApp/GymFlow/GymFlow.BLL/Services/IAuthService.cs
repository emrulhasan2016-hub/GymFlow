using GymFlow.BLL.DTOs;
using GymFlow.BLL.DTOs.Auth;

namespace GymFlow.BLL.Services
{
    public interface IAuthService
    {
        Task<UserDto> RegisterAsync(RegisterDto dto);
        Task<UserDto> RegisterTrainerAsync(RegisterTrainerDto dto);
        Task<string> LoginAsync(LoginDto dto);
    }
}
