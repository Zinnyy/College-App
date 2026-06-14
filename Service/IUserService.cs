using College_App.Data;

namespace College_App.Service
{
    public interface IUserService
    {
        (string PasswordHash, string Salt) CreatePasswordHarsh(string password);

        Task<bool> CreateAsync(UserDto dto);
        Task<UserReadonlyDto> GetUserById(int id);
        Task<UserReadonlyDto> GetUserbyName(string name);
        Task<List<UserReadonlyDto>> GetUsersAsync();
        Task<bool> UpdateUser(UserDto dto);
        Task<bool> DeleteUser(int id);
        Task<LoginResponsDto> LoginUser(LoginsDto login);
    }
}
