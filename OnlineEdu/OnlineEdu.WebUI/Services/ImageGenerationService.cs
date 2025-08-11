using OnlineEdu.WebUI.Models;
using System.Text;
using System.Text.Json;

namespace OnlineEdu.WebUI.Services
{
    public class ImageGenerationService : IImageGenerationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ImageGenerationService> _logger;
        private readonly IConfiguration _configuration;

        private readonly List<string> _availableModels = new()
        {
            "stabilityai/stable-diffusion-xl-base-1.0",
            "runwayml/stable-diffusion-v1-5",
            "CompVis/stable-diffusion-v1-4",
            "stabilityai/stable-diffusion-2-1"
        };

        public ImageGenerationService(HttpClient httpClient, ILogger<ImageGenerationService> logger, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<ImageGenerationResponse> GenerateImageAsync(string apiToken, string prompt, string model)
        {
            try
            {
                // Eğer token boşsa config'den al
                if (string.IsNullOrEmpty(apiToken))
                {
                    apiToken = _configuration["HuggingFace:ApiToken"];
                }

                if (string.IsNullOrEmpty(apiToken))
                {
                    return new ImageGenerationResponse
                    {
                        Success = false,
                        ErrorMessage = "API Token bulunamadı. Lütfen appsettings.json'da yapılandırın veya form üzerinden girin."
                    };
                }
                var apiUrl = $"https://api-inference.huggingface.co/models/{model}";

                var requestData = new
                {
                    inputs = prompt,
                    parameters = new
                    {
                        negative_prompt = "blurry, bad quality, distorted",
                        num_inference_steps = 20,
                        guidance_scale = 7.5
                    }
                };

                var json = JsonSerializer.Serialize(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiToken}");

                var response = await _httpClient.PostAsync(apiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"API Hatası: {response.StatusCode} - {errorContent}");

                    return new ImageGenerationResponse
                    {
                        Success = false,
                        ErrorMessage = $"API Hatası: {response.StatusCode}. " +
                                     (errorContent.Contains("loading") ? "Model yükleniyor, birkaç saniye sonra tekrar deneyin." :
                                      errorContent.Contains("authorization") ? "API token geçersiz." :
                                      "Görsel oluşturulamadı.")
                    };
                }

                var imageData = await response.Content.ReadAsByteArrayAsync();
                var base64String = Convert.ToBase64String(imageData);

                return new ImageGenerationResponse
                {
                    Success = true,
                    ImageBase64 = base64String,
                    ImageUrl = $"data:image/png;base64,{base64String}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Görsel oluşturma sırasında hata occurred");
                return new ImageGenerationResponse
                {
                    Success = false,
                    ErrorMessage = "Beklenmeyen bir hata oluştu. Lütfen tekrar deneyin."
                };
            }
        }

        public List<string> GetAvailableModels()
        {
            return _availableModels;
        }
    }
}