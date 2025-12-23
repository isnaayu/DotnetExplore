
namespace Application.Security.Authetication
{
    public interface IChacedApiKeyValidation
    {
        Task<bool> IsValidApiKeyAsync(string apiKey);
    }
}
