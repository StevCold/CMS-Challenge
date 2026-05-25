namespace CmsSync.Core.Interfaces
{
    /// <summary>
    /// basic abstraction over the authenticated caller.
    /// </summary>
    public interface IUserContext
    {
        string Email { get; }
        bool IsAuthenticated { get; }
        bool IsAdmin { get; }
    }
}
