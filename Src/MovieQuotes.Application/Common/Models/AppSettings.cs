using MovieQuotes.AI;

namespace MovieQuotes.Application.Common.Models;


public class AppSettings
{
    public string TmdbApiKey { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;

    // LLM Configuration
    public LLMService.LLMSettings LLMSettings { get; set; } =
     new LLMService.LLMSettings(false, string.Empty, string.Empty,string.Empty);

    public string VideoCashPath {get;set;} = string.Empty;
    public bool EnableOllamaIntegration { get; set; }
}
