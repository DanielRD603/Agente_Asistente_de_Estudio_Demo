using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StudyAssistantDemo.Configuration;
using StudyAssistantDemo.Models;
using StudyAssistantDemo.Techniques;

namespace StudyAssistantDemo.Controllers;

public class HomeController : Controller
{
    private const string HistorySessionKey = "StudyAssistant.History";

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
        model.History = GetHistory();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string selectedTechnique, string query)
    {
        var model = BuildModel();
        model.SelectedTechnique = selectedTechnique;
        model.Query = query;
        model.History = GetHistory();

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

            // Guardamos el turno en el historial de la sesión actual.
            var history = model.History;
            history.Add(new HistoryItem
            {
                Technique = technique.Name,
                Query = query,
                Response = model.Response
            });
            SaveHistory(history);
            model.History = history;
        }
        catch (Exception ex)
        {
            model.Error = ex.Message;
        }

        return View(model);
    }

    [HttpPost]
    public IActionResult ClearHistory()
    {
        HttpContext.Session.Remove(HistorySessionKey);
        return RedirectToAction(nameof(Index));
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

    private List<HistoryItem> GetHistory()
    {
        var json = HttpContext.Session.GetString(HistorySessionKey);
        if (string.IsNullOrEmpty(json))
        {
            return new List<HistoryItem>();
        }

        return JsonSerializer.Deserialize<List<HistoryItem>>(json) ?? new List<HistoryItem>();
    }

    private void SaveHistory(List<HistoryItem> history)
    {
        var trimmed = history.TakeLast(20).ToList();
        var json = JsonSerializer.Serialize(trimmed);
        HttpContext.Session.SetString(HistorySessionKey, json);
    }
}