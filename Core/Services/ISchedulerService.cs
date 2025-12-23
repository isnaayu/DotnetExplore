namespace Core.Services
{
    public interface ISchedulerService
    {
        Task CheckUsersOverdue(string type,CancellationToken cancellationToken);
    }
}
