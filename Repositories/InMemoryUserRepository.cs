using System.Collections.Concurrent;
using UserManagementAPI.Exceptions;
using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private int _nextId;

    public InMemoryUserRepository()
    {
        var seed = new[]
        {
            new User
            {
                Id = 1,
                FullName = "Sample Employee",
                Email = "sample@techhive.internal",
                Department = "IT",
                JobTitle = "Support Specialist",
                CreatedAtUtc = DateTime.UtcNow
            }
        };
        foreach (var u in seed)
        {
            _users[u.Id] = u;
        }

        _nextId = _users.Keys.DefaultIfEmpty(0).Max();
    }

    public IReadOnlyList<User> GetAll() => _users.Values.OrderBy(u => u.Id).ToList();

    public PagedUsersResponse GetPage(int page, int pageSize)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page), "Page must be at least 1.");
        if (pageSize is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(pageSize), "pageSize must be between 1 and 100.");

        var ordered = _users.Values.OrderBy(u => u.Id).ToList();
        var total = ordered.Count;
        var items = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return new PagedUsersResponse
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public User? GetById(int id) => _users.GetValueOrDefault(id);

    public bool IsEmailTakenByOtherUser(string email, int? excludeUserId)
    {
        var normalized = NormalizeEmail(email);
        foreach (var u in _users.Values)
        {
            if (excludeUserId is not null && u.Id == excludeUserId.Value)
                continue;
            if (string.Equals(NormalizeEmail(u.Email), normalized, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    public User Add(CreateUserRequest request)
    {
        var fullName = request.FullName.Trim();
        var email = request.Email.Trim();
        var department = request.Department.Trim();
        var jobTitle = request.JobTitle.Trim();

        if (IsEmailTakenByOtherUser(email, excludeUserId: null))
            throw new DuplicateEmailException(email);

        var id = Interlocked.Increment(ref _nextId);
        var user = new User
        {
            Id = id,
            FullName = fullName,
            Email = email,
            Department = department,
            JobTitle = jobTitle,
            CreatedAtUtc = DateTime.UtcNow
        };
        _users[id] = user;
        return user;
    }

    public bool Update(int id, UpdateUserRequest request)
    {
        if (!_users.TryGetValue(id, out var existing))
            return false;

        var email = request.Email.Trim();
        if (IsEmailTakenByOtherUser(email, excludeUserId: id))
            throw new DuplicateEmailException(email);

        existing.FullName = request.FullName.Trim();
        existing.Email = email;
        existing.Department = request.Department.Trim();
        existing.JobTitle = request.JobTitle.Trim();
        return true;
    }

    public bool Delete(int id) => _users.TryRemove(id, out _);

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
