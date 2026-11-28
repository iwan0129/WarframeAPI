[![Build Status](https://github.com/iwan0129/WarframeAPI/actions/workflows/ci.yml/badge.svg)](https://github.com/iwan0129/WarframeAPI/actions)

<br />
<p align="center">
  <h3 align="center">Warframe API</h3>

  <p align="center">
    A modern, high-performance C# library for interacting with the Warframe API.
    <br />
    <a href="https://github.com/iwan0129/WarframeAPI"><strong>Explore the docs »</strong></a>
    <br />
    <br />
    <a href="https://github.com/iwan0129/WarframeAPI">View Demo</a>
    ·
    <a href="https://github.com/iwan0129/WarframeAPI/issues">Report Bug</a>
    ·
    <a href="https://github.com/iwan0129/WarframeAPI/issues">Request Feature</a>
  </p>
</p>

## Table of Contents

* [About the Project](#about-the-project)
* [Key Features](#key-features)
* [Codebase Documentation](#codebase-documentation)
* [Getting Started](#getting-started)
* [Usage](#usage)
* [Continuous Integration](#continuous-integration)
* [Roadmap](#roadmap)
* [Contributing](#contributing)
* [License](#license)
* [Contact](#contact)
* [Acknowledgements](#acknowledgements)

## About The Project

Warframe API is a lightweight and robust .NET 10 library designed to provide easy access to Warframe's game data. It handles the complexities of the API, such as non-standard date formats and deep JSON structures, providing a clean and type-safe interface for developers.

### Built With
* [C# 14.0](https://learn.microsoft.com/en-us/dotnet/csharp/)
* [.NET 10](https://dotnet.microsoft.com/)
* [System.Text.Json](https://learn.microsoft.com/en-us/dotnet/api/system.text.json)

## Key Features

* ✅ **Modern Architecture**: Interface-driven design for easy Dependency Injection.
* ✅ **Immutable Models**: Uses C# `record` types for all data models.
* ✅ **Robust Date Handling**: Custom converters for extreme API dates.
* ✅ **High Testability**: Fully unit-testable via mocked HTTP handlers.
* ✅ **Lightweight**: Minimal dependencies and high performance.

## Codebase Documentation

The project is designed with modern software engineering principles in mind, focusing on maintainability and testability.

### Architecture

The library utilizes an interface-driven architecture to decouple the API logic from its consumers.

* **`IWarframeAPI`**: The core contract defining all available API operations. This allows consumers to depend on an abstraction rather than a concrete implementation, facilitating easier unit testing and Dependency Injection.
* **`WarframeApiClient`**: The primary implementation of `IWarframeAPI`. It manages HTTP communication, handles JSON deserialization, and implements error handling logic.
* **`API` (Legacy Wrapper)**: To maintain backward compatibility, a static `API` class is provided, which acts as a thin wrapper around the `WarframeApiClient`.

### Data Models

All data models in the library are implemented as **C# `record` types**. This approach provides several benefits:
* **Immutability**: Once a model is created, its state cannot be changed, preventing accidental side effects.
* **Conciseness**: Reduces boilerplate code for constructors and properties.
* **Value-based Equality**: Simplifies comparisons between model instances.

### Error Handling & Utilities

* **`WarframeApiException`**: A custom exception type used to provide granular information about API-related failures.
* **`WarframeDateTimeConverter`**: A specialized `JsonConverter` that handles the unique and sometimes extreme date formats returned by the Warframe API, preventing deserialization errors.

## Getting Started

### Prerequisites

* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
* A compatible IDE (e.g., Visual Studio 2022, VS Code, JetBrains Rider)

### Installation

Clone the repository:

```sh
git clone https://github.com/iwan0129/WarframeAPI.git
```

### Building the Project

The project uses the modern `.slnx` solution format. You can build the solution using the .NET CLI:

```sh
dotnet build WarframeAPI.slnx
```

## Usage

Here is a quick example of how to use the library:

```csharp
using WarframeAPI;
using WarframeAPI.GameData;

// Using the client directly (recommended for DI)
var client = new WarframeApiClient();
var warframe = await client.Read<Warframe>();

Console.WriteLine($"Warframe: {warframe.Name}");

// Using the legacy static wrapper
var news = await API.Read<News[]>();
foreach (var item in news)
{
    Console.WriteLine($"- {item.Message}");
}
```

## Continuous Integration

We use **GitHub Actions** to ensure the stability and quality of the codebase. Every push and pull request triggers an automated workflow that:

1.  Sets up the .NET 10 environment.
2.  Restores all project dependencies.
3.  Builds the solution in `Release` mode.
4.  Executes the full suite of unit tests.

You can view the current build status in the [Actions tab](https://github.com/iwan0129/WarframeAPI/actions).

## Roadmap

See the [open issues](https://github.com/iwan0129/WarframeAPI/issues) for a list of proposed features (and known issues).

## Contributing

Contributions are what make the open source community such an amazing place to be learn, inspire, and create. Any contributions you make are **greatly appreciated**.

1. Fork the Project
2. Create your Feature Branch (`git checkout -b feature/AmazingFeature`)
3. Commit your Changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the Branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

Distributed under the GPL-3.0 License. See `LICENSE` for more information.

## Contact

uzunow0129@gmail.com

## Acknowledgements

* [Choose an Open Source License](https://choosealicense.com)
* [GitHub Pages](https://pages.github.com)