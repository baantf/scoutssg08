# ScoutSSG08 - Feature Backlog

This document tracks future enhancements and features for ScoutSSG08.

---

## High Priority

### Image Optimization
**Status:** Not Started  
**Effort:** Medium (~2-3 hours)  
**Impact:** High (performance, SEO, user experience)

**Description:**
Automatically optimize images during build process to improve site performance.

**Features:**
- Compress images (reduce file size without quality loss)
- Generate multiple sizes for responsive images (400px, 800px, 1200px, 1600px)
- Convert to modern formats (WebP, AVIF) with fallbacks
- Generate responsive HTML (`<picture>` tags with `srcset`)
- Configurable quality and size settings

**Technical Details:**
- Use SkiaSharp for cross-platform image processing
- Process images in `site/static/images/` during build
- Output multiple versions to `dist/images/`
- Update Markdown parser to generate responsive HTML

**Benefits:**
- 80% smaller file sizes
- 3-5x faster page loads
- Better SEO (Core Web Vitals)
- Improved mobile experience
- Lower bandwidth costs

**Configuration Example:**
```json
{
  "imageOptimization": {
    "enabled": true,
    "quality": 80,
    "formats": ["webp", "jpg"],
    "sizes": [400, 800, 1200, 1600]
  }
}
```

---

## Medium Priority

### Syntax Highlighting for Code Blocks
**Status:** Not Started  
**Effort:** Small (~1 hour)  
**Impact:** Medium (better developer experience)

**Description:**
Add syntax highlighting to code blocks in markdown.

**Implementation:**
- Use Markdig's syntax highlighting extension
- Add CSS for code themes (e.g., GitHub, Monokai)
- Support language detection

**Example:**
```markdown
```csharp
public class Example
{
    public void Method() { }
}
```
```

### Draft Posts Support
**Status:** Not Started  
**Effort:** Small (~1 hour)  
**Impact:** Low (convenience feature)

**Description:**
Allow marking posts as drafts to exclude from production builds.

**Implementation:**
- Add `draft: true` frontmatter field
- Skip draft posts in production builds
- Include drafts in dev mode
- Add `--include-drafts` flag to build command

**Example:**
```yaml
---
title: "Work in Progress"
draft: true
---
```

---

## Low Priority

### Hot Module Replacement (HMR)
**Status:** Not Started  
**Effort:** Large (~4-6 hours)  
**Impact:** Low (nice-to-have for dev experience)

**Description:**
Update only changed content without full page reload.

**Features:**
- CSS-only reload (no page refresh)
- Preserve scroll position
- Update content without losing form state
- Show build errors as overlay

**Technical Challenges:**
- Complex WebSocket message protocol
- Client-side diffing logic
- State preservation

### Pagination
**Status:** Not Started  
**Effort:** Medium (~2-3 hours)  
**Impact:** Low (only needed for large sites)

**Description:**
Automatically paginate long lists of posts.

**Features:**
- Configurable posts per page
- Generate pagination links
- SEO-friendly URLs (`/posts/page/2/`)

### Tags and Categories
**Status:** Not Started  
**Effort:** Medium (~2-3 hours)  
**Impact:** Medium (content organization)

**Description:**
Support tags and categories for content organization.

**Features:**
- Parse tags from frontmatter
- Generate tag pages
- Tag cloud widget
- Category archives

**Example:**
```yaml
---
title: "My Post"
tags: ["csharp", "tutorial", "web"]
category: "programming"
---
```

### Search Functionality
**Status:** Not Started  
**Effort:** Large (~4-6 hours)  
**Impact:** Medium (user experience for large sites)

**Description:**
Client-side search using generated index.

**Implementation:**
- Generate search index during build (JSON)
- Client-side search with Lunr.js or similar
- Search UI component

### Theme System
**Status:** Not Started  
**Effort:** Large (~6-8 hours)  
**Impact:** Medium (easier customization)

**Description:**
Support installable themes.

**Features:**
- Theme package structure
- Theme switching via config
- Default themes (blog, portfolio, docs)
- Theme inheritance

---

## Documentation Improvements

### Tutorial Series
**Status:** Not Started  
**Effort:** Medium (~3-4 hours)  
**Impact:** High (onboarding new users)

**Topics:**
- Getting started guide
- Creating your first blog
- Customizing templates
- Deploying to Netlify/Vercel/GitHub Pages
- Advanced features (frontmatter, custom fields)

### API Documentation
**Status:** Not Started  
**Effort:** Small (~1-2 hours)  
**Impact:** Medium (developer experience)

**Description:**
Generate API documentation from XML comments.

**Tools:**
- DocFX or similar
- Host on GitHub Pages

---

## Infrastructure

### Automated Testing
**Status:** Partial (basic tests exist)  
**Effort:** Medium (~2-3 hours)  
**Impact:** High (code quality)

**Improvements:**
- Increase test coverage (currently minimal)
- Integration tests for build process
- End-to-end tests for CLI commands
- Performance benchmarks

### CI/CD Pipeline
**Status:** Not Started  
**Effort:** Small (~1 hour)  
**Impact:** Medium (release automation)

**Features:**
- GitHub Actions workflow
- Automated testing on PR
- Automated NuGet publishing on release
- Version bumping automation

### Performance Optimization
**Status:** Not Started  
**Effort:** Medium (~2-3 hours)  
**Impact:** Medium (build speed)

**Ideas:**
- Parallel page generation
- Incremental builds (only rebuild changed files)
- Build caching
- Memory optimization for large sites

---

## Ideas for Exploration

### Plugin System
Allow users to extend ScoutSSG with custom plugins.

### Markdown Extensions
- Footnotes
- Table of contents generation
- Admonitions/callouts
- Mermaid diagrams

### Asset Pipeline
- SCSS/SASS compilation
- JavaScript bundling/minification
- CSS purging (remove unused styles)

### Analytics Integration
- Built-in support for Google Analytics
- Privacy-friendly alternatives (Plausible, Fathom)

### Comments System
- Integration with Disqus, Utterances, or Giscus
- Static comments (via GitHub issues)

---

## Completed Features

✅ **Core SSG Functionality** (v1.0.0)
- Markdown to HTML conversion
- YAML frontmatter parsing
- Template rendering (Scriban)
- Sitemap generation
- Static file copying

✅ **CLI Commands** (v1.0.0)
- `init` - Project scaffolding
- `build` - Site generation
- `dev` - Development server
- `serve` - Preview built site

✅ **WebSocket Live Reload** (v1.2.0)
- Automatic browser refresh on file changes
- WebSocket-based communication
- File watching with debouncing

✅ **Graceful Shutdown** (v1.2.1)
- Fixed Ctrl+C hanging issue
- Clean WebSocket connection cleanup

---

## How to Contribute

1. Pick a feature from the backlog
2. Create a feature branch
3. Implement with tests
4. Update documentation
5. Submit a pull request

---

**Last Updated:** 2025-11-21  
**Current Version:** 1.2.1
