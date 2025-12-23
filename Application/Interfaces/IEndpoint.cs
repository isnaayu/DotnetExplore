using Microsoft.AspNetCore.Builder;

namespace Application.Interfaces
{
    public interface IEndpoint
    {
        void MapEndpoint(WebApplication app);
    }
}
