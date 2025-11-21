# ScoutSSG08

A minimalist static site generator built with C# and .NET 9.0.

## Features

- **Markdown/HTML first**: Write content in Markdown, design templates in HTML
- **Minimalist Design**: No unnecessary bloat – just the essentials
- **Customizable**: Easy and powerful customization for your unique design
- **CLI Tooling**: Manage your site with ease:
  - `init`: Set up a new project
  - `build`: Compile your markdown into a static site
  - `dev`: Start a local development server with live reloading
  - `serve`: Preview a built site before deploying

## Installation

```bash
dotnet tool install --global ScoutSSG08
```

## Getting Started

### 1. Initialize a Project

```bash
scoutssg08 init
```

### 2. Start Developing

```bash
scoutssg08 dev
```

### 3. Build for Production

```bash
scoutssg08 build
```

## Project Structure

```
.
├── config.json
└── site/
    ├── content/       # Your markdown files
    ├── static/        # CSS, images, assets
    └── templates/     # HTML templates
```

## License

MIT License

## Development

Built as a learning project to practice C# development.
