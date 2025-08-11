using OnlineEdu.WebUI.Models;

namespace OnlineEdu.WebUI.Services
{
    public interface IImageGenerationService
    {
        Task<ImageGenerationResponse> GenerateImageAsync(string apiToken, string prompt, string model);
        List<string> GetAvailableModels();
    }
}
