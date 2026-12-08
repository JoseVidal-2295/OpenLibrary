# OpenLibrary Client

Desktop application that consumes the public [Open Library API](https://openlibrary.org/developers/api) to search and display book information, built as an offline coding exercise.

## Highlights
- Layered architecture: `Model/`, `Presenter/`, `BussnesLayer/`, `Repository/`, `Shared/`
- **Repository pattern** with an interface (`IOpenlibraryRepository`) for the API calls
- Response **caching** (`Repository/Cache`) to avoid repeated requests

## Tech stack
- C# / .NET (Windows Forms)
- REST API consumption (HTTP + JSON)
- Model-View-Presenter (MVP)

## Getting started
Open `OfflineCodingExercise.sln` in Visual Studio and run the project.
