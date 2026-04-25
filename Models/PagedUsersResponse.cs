namespace UserManagementAPI.Models;

public sealed class PagedUsersResponse
{
    public IReadOnlyList<User> Items { get; init; } = Array.Empty<User>();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
}
