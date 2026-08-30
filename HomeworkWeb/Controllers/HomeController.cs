using System.Diagnostics;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.ML;
using HomeworkWeb.Models;

namespace HomeworkWeb.Controllers;

public class HomeController : Controller
{
    private readonly PredictionEnginePool<TitanicData, TitanicPrediction> _titanicEngine;
    private readonly PredictionEnginePool<ImageModelInput, ImageModelOutput> _imageEngine;

    public HomeController(
        PredictionEnginePool<TitanicData, TitanicPrediction> titanicEngine,
        PredictionEnginePool<ImageModelInput, ImageModelOutput> imageEngine)
    {
        _titanicEngine = titanicEngine;
        _imageEngine = imageEngine;
    }

    public IActionResult Index()
    {
        return View();
    }

    // --- Task 1: Titanic ---
    public IActionResult Titanic()
    {
        return View();
    }

    [HttpPost]
    public IActionResult PredictTitanic(TitanicData inputData)
    {
        var prediction = _titanicEngine.Predict(inputData);
        ViewBag.Result = prediction.Survived ? "Виживе" : "Загине";
        return View("Titanic");
    }

    // --- Task 2: Image Classification ---
    public IActionResult ImageClassification()
    {
        return View();
    }

    [HttpPost]
    public IActionResult UploadAndPredict(IFormFile imageFile)
    {
        if (imageFile == null || imageFile.Length == 0)
            return RedirectToAction("ImageClassification");

        var tempPath = Path.GetTempFileName();
        using (var stream = new FileStream(tempPath, FileMode.Create))
        {
            imageFile.CopyTo(stream);
        }

        var input = new ImageModelInput { ImagePath = tempPath };
        var prediction = _imageEngine.Predict(input);

        System.IO.File.Delete(tempPath);

        ViewBag.Prediction = prediction.PredictedLabel;
        
        return View("ImageClassification");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
