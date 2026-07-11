using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StudyAssistantDemo.Configuration;
using StudyAssistantDemo.Models;
using StudyAssistantDemo.Techniques;

namespace StudyAssistantDemo.Controllers;

public class HomeController : Controller
{
    private readonly IEnumerable<IPromptingTechnique> _techniques;
    private readonly OllamaSettings _ollamaSettings;

    public HomeController(IEnumerable<IPromptingTechnique> techniques, IOptions<OllamaSettings> ollamaSettings)
    {
        _techniques = techniques;
        _ollamaSettings = ollamaSettings.Value;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var model = BuildModel();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string selectedTechnique, string query)
    {
        var model = BuildModel();
        model.SelectedTechnique = selectedTechnique;
        model.Query = query;

        if (string.IsNullOrWhiteSpace(query))
        {
            model.Error = "Debe escribir una consulta.";
            return View(model);
        }

        var technique = _techniques.FirstOrDefault(t => t.Name == selectedTechnique);
        if (technique is null)
        {
            model.Error = "Técnica no encontrada.";
            return View(model);
        }

        try
        {
            model.Response = await technique.ExecuteAsync(query);
        }
        catch (Exception ex)
        {
            model.Error = ex.Message;
        }

        return View(model);
    }

    private PromptViewModel BuildModel()
    {
        return new PromptViewModel
        {
            Model = _ollamaSettings.Model,
            BaseUrl = _ollamaSettings.BaseUrl,
            AvailableTechniques = _techniques.Select(t => t.Name).ToList(),
            SelectedTechnique = _techniques.First().Name
        };
    }
}
