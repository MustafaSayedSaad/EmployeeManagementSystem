namespace Domain;

public interface IDatabaseTransaction : IDisposable
{
    Task CommitAsync();
    Task RollbackAsync();
}
