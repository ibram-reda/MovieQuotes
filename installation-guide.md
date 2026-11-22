### 1. install VLC and ffmpeg
`MovieQuotes` use [Vlc] as vedio player and use ffmpeg to cut and generate vedio clips
#### Linux
```bash
sudo apt update
sudo apt install -y vlc libvlc-dev ffmpeg
```
#### windows
on windows you don't need to install LibVLC just use the package  `VideoLAN.LibVLC.Windows` in Project MovieQoutes.UI
for ffmpeg on windows you can [download](ffmpeg.org/download.html) the binaries in some location and add a path to it in the environment variables ... just make the command `ffmpeg` avalible in the cmd. the following should be run successfully
```cmd
ffmpeg -version
```
 
### 2. install .NET sdk
[install .Net] in your system
#### linux
```bash
sudo apt-get update && \
  sudo apt-get install -y dotnet-sdk-10.0
```
#### windows
download the exe setup and follow the steps

check if every thing is fine
```bash
dotnet --list-sdks
```

### (optional) install dotnet tools
this app use entity framework to work with database so we need to [install entity framework tools] 
```bash
dotnet tool install --global dotnet-ef
```

### 3. run the application
navigate your terminal to the UI project
```bash
cd ./src/MovieQuotes.UI
```
and Build and run the appliation
```
dotnet run
```

### 4. Settings and first-time configuration
On first launch, MovieQuotes opens a setup window. Select an existing movies library folder and confirm the App data Folder. The setup is saved to `~/.config/MovieQuotes/appsettings.json`; subsequent launches skip setup while the saved library path and database settings remain valid.

TMDB, Ollama, display, and cache settings can be changed later from the Settings page. A TMDB API key is optional; without one, movie details can be entered manually.


### 5. populate with data and movies
download your vedios/Movies from internet or from anywhere but we need 3 basic file ber each movie we need Photo called `cover.jpg` we need vedio `<yourmovieName>.mp4` and subtitle file `<yourMovieName>.en.srt` locate your movies in folder structure like the  following - you can have optional more file like `info.json` file that contains IMDBID and description of the movie

```
<root folder>
├─── Pretty woman (1995)
│       ├── pretty.woman.180p.mp4
│       ├── cover.jpg
│       └── subtitles
│           └── pretty.woman.en.srt
├─── The Physician (2013)
│       ├── The.Physician.2013.1080p.mkv
│       ├── info.json
│       ├── cover.jpg
│       └── subtitles
│           └── The.Physician.2013.en.srt
```

info.json content example
```json
﻿{
  "IMDBId": "tt2101473",
  "Title": "The Physician",
  "Year": 2013,
  "Description": "In 11th-century Persia, a surgeons apprentice disguises himself as a Jew to study at a school that does not admit Christians."
}
```
you can automaticlly get this data in the application in the home view click the button called `change folder` and navigate to your root folder and select it, the data will apperear in out of sync Quee, click the auto add it will automaticaly added to your database.


[install .Net]: https://dotnet.microsoft.com/en-us/download

[vlc]: https://code.videolan.org/videolan/LibVLCSharp/-/blob/3.x/docs/linux-setup.md

[install entity framework tools]: https://learn.microsoft.com/en-gb/ef/core/cli/dotnet#installing-the-tools