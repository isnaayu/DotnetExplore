using Application.Common.Response;
using Application.Interfaces;
using Infrastructure.Persistance.Repositories;
using Api.Features.User.Mapping;
using Api.Features.User.Responses;

namespace Api.Features.User.Get
{
    public class GetUsers : IEndpoint
    {
        public void MapEndpoint(WebApplication app)
        {
            app.MapGet("/api/v1/users", Handle)
                .WithName("GetUsers")
                .WithOpenApi();
        }

        public static async Task<IResult> Handle(
            HttpContext context,
            IUsersRepository usersRepository,
            ILogger<GetUsers> logger,
            CancellationToken cancellationToken
        )
        {
            var users = await usersRepository.GetAllAsync(cancellationToken);
            logger.LogDebug("Request getAll users", users);
            var response = new SuccessResponse<IEnumerable<UserResponse>>(users.MapToEntity());
            return Results.Ok(response);

        }



    }
}
