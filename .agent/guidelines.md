# ScoutSSG08 Development Guidelines

## Code Quality Standards

### File Organization
- **Maximum file length**: 1000 lines
- **One class per file** (except for small related types like enums)
- **File-scoped namespaces** (C# 10+ feature)
- **Meaningful names**: Classes, methods, and variables should be self-documenting

### Comments
- **Comment only non-obvious logic**: Don't state what the code does, explain WHY
- **XML documentation**: Required for all public APIs
- **TODO comments**: Use `// TODO:` for future improvements

### Code Style
- **Modern C# features**: Use C# 9.0+ features (records, pattern matching, init properties)
- **Async/await**: Use for all I/O operations (file reading, HTTP requests)
- **var keyword**: Use for obvious types, explicit types for clarity when needed
- **Null safety**: Use nullable reference types (`string?` vs `string`)

## Architecture Principles

### Project Structure
```
ScoutSSG08.Core/     # Core library - no dependencies on CLI
  ├── Models/        # Data classes (records, POCOs)
  ├── Parsers/       # Markdown, YAML, frontmatter parsing
  ├── Generators/    # HTML, sitemap, RSS generation
  └── Services/      # Business logic (BuildService, DevServer)

ScoutSSG08.Cli/      # CLI tool - depends on Core
  ├── Commands/      # Command implementations (init, build, dev, serve)
  └── Program.cs     # Entry point
```

### Separation of Concerns
- **Core library**: Pure logic, no console output, no file system assumptions
- **CLI project**: User interaction, command parsing, console output
- **Models**: Simple data containers, no business logic
- **Services**: Orchestrate operations, contain business logic

### Dependency Injection
- Use constructor injection for dependencies
- Keep dependencies minimal and explicit
- Prefer interfaces for testability

## C# Learning Focus Areas

As a junior dev, we'll emphasize:
- **LINQ**: For data transformation and filtering
- **Async/await**: For file I/O and HTTP operations
- **Records**: For immutable data models
- **Pattern matching**: For cleaner conditional logic
- **Extension methods**: For utility functions
- **Dependency injection**: For loose coupling

## NuGet Packages

### Core Dependencies
- `Markdig` - Markdown parsing
- `YamlDotNet` - YAML frontmatter parsing
- `Scriban` - Template engine (similar to Go templates)

### CLI Dependencies
- `System.CommandLine` - Modern CLI framework
- `Microsoft.Extensions.DependencyInjection` - DI container

## Testing
- Unit tests for Core library
- Integration tests for CLI commands
- Keep tests simple and focused

## Git Practices
- Commit after each working feature
- Clear commit messages
- Don't commit generated files (bin/, obj/, dist/)
