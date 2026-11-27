# Getting Started

This guide explains how to set up MovieQuotes for local development.

## Prerequisites

Before running MovieQuotes, make sure you have the following installed:

- [.NET SDK](https://dotnet.microsoft.com/en-us/download)
- [VLC](https://github.com/videolan/libvlcsharp)
- [FFmpeg](https://ffmpeg.org/)

for detailed installation guide see [installation guide](../installation-guide.md) 

## 1. Clone the Repository

Clone the repository and move into the project directory:

```bash
git clone https://github.com/ibram-reda/MovieQuotes.git
cd MovieQuotes/Src/MovieQuotes.UI/
```

and run the ui project 
```bash
dotnet run
```


## 2. Configure MovieQuotes
For first time running the app a configuration wizzered will take your through some steps. and u can change this latter in the setting page.

The main configuration includes:

- Movie library folder: folder that containes your movies 
- Data location folder: Folder in your storage system where movie quotes can store some cash files
- (optional) TMDB API key: optional TMDB APi keys

For detailed information about each setting, see the [Configuration Guide](configuration.md).



## 3. Prepare Your Movie Library

MovieQuotes works with your local movie files and their subtitle files.

Create a directory for your movie library and organize your movies according to the structure expected by the application.

For example:

```text
Movies/
├── Movie A/
│   ├── Movie A.mp4
│   ├── cover.jpg
│   └── subtitles
│       └── movie A.en.srt
│
├── Movie B/
│   ├── Movie B.mp4
│   ├── cover.jpg
│   └── subtitles
│       └── movie B.en.srt
│
└── Movie C/
│   ├── Movie C.mp4
│   ├── cover.jpg
│   └── subtitles
│       └── movie C.en.srt
```

The movie files provide the video context, while the subtitle files provide the dialogue that MovieQuotes uses to find and study phrases.


## 4. Optional: Set Up AI Assistance

MovieQuotes can use AI to help enrich study materials with information such as:

- Translation
- Definition
- Examples
- Synonyms
- Pronunciation
- Language level
- Additional learning information

For local development, MovieQuotes can be configured to use **Ollama**.

Install Ollama and download the model configured for your application.

For example:

```bash
ollama pull qwen3.5:9b
```
Make sure Ollama is running before using AI-assisted features.

See the [Configuration Guide](configuration.md) for AI configuration.


## Next Steps

After completing the setup, take a look at:

- [Configuration](configuration.md) — detailed application configuration
- [Architecture](architecture.md) — understand the project structure for development