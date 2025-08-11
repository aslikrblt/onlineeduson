using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using OnlineEdu.WebUI.Models;
using OnlineEdu.WebUI.Services;

namespace OnlineEdu.WebUI.Controllers
{
    [Authorize(Roles = "Admin,Teacher")] // Sadece Admin ve Teacher erişebilir
    public class ImageGeneratorController : Controller
    {
        private readonly IImageGenerationService _imageGenerationService;
        private readonly ILogger<ImageGeneratorController> _logger;

        public ImageGeneratorController(IImageGenerationService imageGenerationService,
                                       ILogger<ImageGeneratorController> logger)
        {
            _imageGenerationService = imageGenerationService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Ekstra kontrol
            if (!User.IsInRole("Admin") && !User.IsInRole("Teacher"))
            {
                TempData["ErrorMessage"] = "Bu özelliği kullanmak için Admin veya Teacher yetkisine sahip olmalısınız.";
                return RedirectToAction("Index", "Home");
            }

            var model = new ImageGenerationRequest();
            ViewBag.AvailableModels = _imageGenerationService.GetAvailableModels();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateImage(ImageGenerationRequest request)
        {
            ViewBag.AvailableModels = _imageGenerationService.GetAvailableModels();

            // Token kontrolü - boşsa config'den alınacak
            if (string.IsNullOrEmpty(request.Prompt))
            {
                ModelState.AddModelError("Prompt", "Görsel açıklaması gereklidir");
                return View("Index", request);
            }

            try
            {
                var result = await _imageGenerationService.GenerateImageAsync(
                    request.ApiToken,
                    request.Prompt,
                    request.SelectedModel);

                if (result.Success)
                {
                    ViewBag.GeneratedImage = result.ImageUrl;
                    ViewBag.SuccessMessage = "Görsel başarıyla oluşturuldu!";
                }
                else
                {
                    ViewBag.ErrorMessage = result.ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Görsel oluşturma controller hatası");
                ViewBag.ErrorMessage = "Bir hata oluştu. Lütfen tekrar deneyin.";
            }

            return View("Index", request);
        }

        [HttpPost]
        public async Task<IActionResult> GenerateImageAjax([FromBody] ImageGenerationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Geçersiz veri gönderildi." });
            }

            var result = await _imageGenerationService.GenerateImageAsync(
                request.ApiToken,
                request.Prompt,
                request.SelectedModel);

            return Json(new
            {
                success = result.Success,
                imageUrl = result.ImageUrl,
                message = result.Success ? "Görsel oluşturuldu!" : result.ErrorMessage
            });
        }
    }
}