using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories;

public interface IUserRepository
{
    IReadOnlyList<User> GetAll();
    PagedUsersResponse GetPage(int page, int pageSize);
    User? GetById(int id);
    User Add(CreateUserRequest request);
    bool Update(int id, UpdateUserRequest request);
    bool Delete(int id);
    bool IsEmailTakenByOtherUser(string email, int? excludeUserId);
}
