# HEIC Converter

A simple desktop application for converting HEIC and HEIF images into more common image formats.

## About

HEIC Converter is a desktop application built with C# and Avalonia UI. It allows users to import HEIC/HEIF images,
select the files they want to convert, and convert them into other image formats.

The application currently targets Windows.

## Features

- Import HEIC and HEIF images
- Select individual images for conversion
- Remove imported images from the list
- Convert images to JPEG
- Convert images to PNG
- Display conversion progress
- Cancel an ongoing conversion
- Automatically avoid overwriting existing files

## Technologies

- **C#**
- **.NET 10**
- **Avalonia UI 12**
- **CommunityToolkit.Mvvm**
- **Magick.NET**
- **Microsoft.Extensions.DependencyInjection**

## Requirements

### For development

- .NET 10 SDK
- JetBrains Rider or Visual Studio
- A supported development environment

### For running the application

- Windows 10 or later (x64)
- No separate .NET installation required when using the self-contained release.

## Getting Started

### Clone the repository

```bash
git clone https://github.com/YOUR_USERNAME/HeicConverter.git
cd HeicConverter
```

### Run the application

```bash
dotnet restore
dotnet run
```

## Building for Windows

The application can be published as a self-contained Windows executable.

```bash
dotnet publish HeicConverter.csproj \
-c Release \
-r win-x64 \
--self-contained true \
-p:PublishSingleFile=true \
-p:IncludeNativeLibrariesForSelfExtract=true \
-p:PublishTrimmed=false \
-o ./publish/windows-x64
```

The published application can be found in:

```text
publish/windows-x64/
```

Copy the complete folder to your Windows machine and run `HeicConverter.exe`.

## Project Structure

```text
HeicConverter/
├── Assets/
├── Models/
├── Services/
├── ViewModels/
├── Views/
├── App.axaml
├── App.axaml.cs
├── Program.cs
└── HeicConverter.csproj
```

## License

No license has been specified yet.

Icons : https://fluenticons.co/?utm_source=chatgpt.com
