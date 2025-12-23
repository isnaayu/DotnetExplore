using Api.Features.User.Responses;
using Domain.Entities;

namespace Api.Features.User.Mapping
{
    public static class CreateUsersMappingExtension
    {
        public static UserResponse MapToEntity(this Users user)
        => new 
        (
            user.UserId,
            user.Name
        );

        public static IEnumerable<UserResponse> MapToEntity(this IEnumerable<Users> users)
        {
            return users.Select(user => user.MapToEntity());
        }
    }
}
