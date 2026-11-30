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
    LLMSettings settings;
    public LLMService(LLMSettings settings,ILogger<LLMService> logger)
    {
        this.logger = logger;
        this.settings = settings; 
        if (!settings.EnableOllamaIntegration)
        {
            logger.LogWarning("Ollama integration is disabled.");
            return ;   
        }

        chatClient = new OllamaApiClient(settings.OllamaApiUrl, settings.ModelName);
        generator = new StudyMaterialAiGenerator(chatClient); 
        this.logger = logger;
    }

    public async Task<StudyMaterialAiResponse?> GenerateAISuggestionForStudyMaterial(int id, string phrase, string content, CancellationToken cancellationToken = default)
    {
        if (!settings.EnableOllamaIntegration)
        {
            this.logger.LogWarning("Ollama integration is disabled. Cannot generate AI suggestion.");
            return null;
        }
        var cachedResponse = await LoadResponseFromCacheAsync(id);
        if (cachedResponse != null)
        {
            return cachedResponse;
        }

        this.logger.LogInformation("Generating AI suggestion for study material with ID: {id}",id);
        var aiResponse = await generator.GenerateAsync(phrase, content, cancellationToken);
        this.logger.LogInformation("AI suggestion generated for study material with ID: {id}",id);
        if (aiResponse.Value != null)
        {
            await SaveResponseToCacheAsync(id, aiResponse.Value);
        }
        return aiResponse.Value;
    }

    // Save the generated response to a file
    public async Task SaveResponseToCacheAsync(int id, StudyMaterialAiResponse response)
    {
        this.logger.LogInformation("Saving AI response to cache for ID: {id}", id);
        var fileName = $"response_{id}.json";
        if(!Directory.Exists(settings.AICacheDirectory))
        {
            logger.LogWarning("Cache directory {AICacheDirectory} does not exist. Creating it.", settings.AICacheDirectory);
            Directory.CreateDirectory(settings.AICacheDirectory);
        }
        var filePath = Path.Combine(settings.AICacheDirectory, fileName);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(filePath, json);
        this.logger.LogInformation("AI response saved to cache for ID: {id} at {filePath}", id, filePath);
    }

    // Load the response from a file
    public async Task<StudyMaterialAiResponse?> LoadResponseFromCacheAsync(int id)
    {
        this.logger.LogInformation("Loading AI response from cache for ID: {id}", id);
        var filePath = Path.Combine(settings.AICacheDirectory, $"response_{id}.json");
        if (!File.Exists(filePath))
        {
            this.logger.LogWarning("Cache file for ID: {id} not found.", id);
            return null;
        }
        this.logger.LogInformation("Cache file found for ID: {id}. Loading response.", id);
        var json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<StudyMaterialAiResponse>(json);
    }
}