namespace MovieQuotes.AI;

using System.Text.Json;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using OllamaSharp;



public class LLMService
{
    public record LLMSettings( bool EnableOllamaIntegration, string OllamaApiUrl, string ModelName,string AICacheDirectory);
    
    IChatClient? chatClient ;
    StudyMaterialAiGenerator? generator;
    readonly string cacheDirectory = string.Empty;
    private readonly ILogger<LLMService> logger;
    bool isOllamaIntegrationEnabled ;
    public LLMService(LLMSettings settings,ILogger<LLMService> logger)
    {
        this.logger = logger;
        if (!settings.EnableOllamaIntegration)
        {
            logger.LogWarning("Ollama integration is disabled.");
            isOllamaIntegrationEnabled = false;
            return ;   
        }

        chatClient = new OllamaApiClient(settings.OllamaApiUrl, settings.ModelName);
        generator = new StudyMaterialAiGenerator(chatClient);
        cacheDirectory = settings.AICacheDirectory;
        this.logger = logger;
    }

    public async Task<StudyMaterialAiResponse?> GenerateAISuggestionForStudyMaterial(int id, string phrase, string content, CancellationToken cancellationToken = default)
    {
        if (!isOllamaIntegrationEnabled)
        {
            this.logger.LogWarning("Ollama integration is disabled. Cannot generate AI suggestion.");
            return null;
        }
        var cachedResponse = await LoadResponseFromCacheAsync(id);
        if (cachedResponse != null)
        {
            return cachedResponse;
        }

        var aiResponse = await generator.GenerateAsync(phrase, content, cancellationToken);
        if (aiResponse.Value != null)
        {
            await SaveResponseToCacheAsync(id, aiResponse.Value);
        }
        return aiResponse.Value;
    }

    // Save the generated response to a file
    public async Task SaveResponseToCacheAsync(int id, StudyMaterialAiResponse response)
    {
        var filePath = Path.Combine(cacheDirectory, $"response_{id}.json");
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(filePath, json);
    }

    // Load the response from a file
    public async Task<StudyMaterialAiResponse?> LoadResponseFromCacheAsync(int id)
    {
        var filePath = Path.Combine(cacheDirectory, $"response_{id}.json");
        if (!File.Exists(filePath))
        {
            return null;
        }
        var json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<StudyMaterialAiResponse>(json);
    }
}