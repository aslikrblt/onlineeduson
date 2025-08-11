using System.ComponentModel.DataAnnotations;

namespace OnlineEdu.WebUI.Models
{
    public class ImageGenerationRequest
    {
        [Display(Name = "Hugging Face API Token (Opsiyonel)")]
        public string ApiToken { get; set; } = string.Empty;

        [Required(ErrorMessage = "Görsel açıklaması gereklidir")]
        [Display(Name = "Görsel Açıklaması (İngilizce)")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olmalıdır")]
        public string Prompt { get; set; } = string.Empty;

        [Display(Name = "Model Seçimi")]
        public string SelectedModel { get; set; } = "stabilityai/stable-diffusion-xl-base-1.0";
    }

    public class ImageGenerationResponse
    {
        public bool Success { get; set; }
        public string? ImageBase64 { get; set; }
        public string? ErrorMessage { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class HuggingFaceApiResponse
    {
        public byte[]? ImageData { get; set; }
        public string? Error { get; set; }
    }
}