# .NET Razor Pages with Entity Framework and Vite

A modern .NET Razor Pages application pre-configured with Bootstrap, SCSS, jQuery, Entity Framework, and Vite for fast, optimized asset bundling.

## Features

- **ASP.NET Core Razor Pages** - Server-side rendering with .NET 10.0
- **Entity Framework Core** - Database integration (currently uses in-memory database)
- **Vite** - Lightning-fast frontend build tool with hot module replacement
- **Bootstrap 5** - Modern responsive UI framework
- **SCSS** - CSS preprocessing for better styling workflow
- **jQuery** - JavaScript library for DOM manipulation
- **Automated Build Pipeline** - Frontend assets automatically build with `dotnet build`

## Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (v18 or higher recommended)
- [npm](https://www.npmjs.com/) (comes with Node.js)

## Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/adantonio/RazorWithVite.git
   cd RazorWithVite
   ```

2. **Install dependencies**
   ```bash
   # Install Node.js dependencies
   npm install
   
   # Restore .NET dependencies
   dotnet restore
   ```

3. **Build and run**
   ```bash
   # Build (automatically runs npm build)
   dotnet build
   
   # Run the application
   dotnet run --project RazorWithVite/razorwithvite.csproj
   ```

4. **Open in browser**
   
   Navigate to `https://localhost:5001` or `http://localhost:5000`

## Development

### Quick Start

```bash
# Terminal 1: Run the .NET application
dotnet run --project RazorWithVite/razorwithvite.csproj

# Terminal 2: Run Vite dev server (from RazorWithVite directory)
cd RazorWithVite
npm run dev
```

### Building Assets
Frontend assets are automatically built when you run `dotnet build`. To manually build:

```bash
cd RazorWithVite
npm run build
```

### VS Code Integration
If you're using VS Code, build tasks are pre-configured in `.vscode/tasks.json`:
- Press `Cmd+Shift+B` to build the project
- Frontend assets will automatically be built before the .NET build

## Project Structure

```
RazorWithVite/
├── .vscode/             # VS Code tasks and settings
├── RazorWithVite/
│   ├── assets/          # Source files for Vite
│   │   ├── index.js     # Main JavaScript entry point
│   │   └── styles/      # SCSS stylesheets
│   ├── DBContext/       # Entity Framework database context
│   ├── Entities/        # Database models
│   ├── Pages/           # Razor Pages
│   ├── wwwroot/         # Static files (Vite build output)
│   ├── package.json     # Node.js dependencies
│   ├── vite.config.js   # Vite configuration
│   └── razorwithvite.csproj # .NET project file
└── README.md
```

## How It Works

### Automated Build Pipeline
The project is configured to automatically build frontend assets during `dotnet build`:
1. When you run `dotnet build`, a pre-build target executes `npm run build`
2. Vite processes files in `assets/` and outputs to `wwwroot/`
3. The .NET build includes the generated static assets
4. Everything is ready to run with `dotnet run`

### Asset Management
- **Source files**: Place JavaScript and SCSS in `assets/`
- **Build output**: Vite outputs to `wwwroot/dist/assets/` (automatically included in .NET publish). This can be modified in vite.config.js.
- **Development**: Use `dotnet watch` for hot module replacement
- **Production**: `npm run build` creates minified, optimized assets

## Configuration

### Database
Currently configured to use an in-memory database. To use a persistent database:

1. Update `DBContext/ApplicationContext.cs`
2. Install appropriate EF Core database provider (e.g., `Microsoft.EntityFrameworkCore.SqlServer`)
3. Update connection string in `appsettings.json`
4. Run migrations: `dotnet ef migrations add InitialCreate`
5. Update database: `dotnet ef database update`

### Vite Configuration
Customize build settings in `vite.config.js`:
- Entry points
- Build output paths
- Plugin configuration
- Development server settings

### Environment Variables
Create a `.env` file in the `RazorWithVite` directory for environment-specific settings (already ignored by git).

## Deployment

To publish the application for deployment:

```bash
dotnet publish -c Release -o ./publish
```

This will:
1. Run `npm run build` to generate production assets
2. Compile the .NET application
3. Output everything to the `./publish` directory

## Important Notes

⚠️ **In-Memory Database**: The default configuration uses an in-memory database that does not persist data between restarts. Replace with a production-ready database for real applications.

⚠️ **Node Modules**: Make sure to run `npm install` before building. The build process will fail if `node_modules` is missing.

## Troubleshooting

**Build fails with "npm: command not found"**
- Ensure Node.js and npm are installed and available in your PATH

**Assets not updating**
- Delete `wwwroot/assets/` and run `npm run build` manually
- Clear browser cache

## License

MIT License

Copyright (c) 2026 Andrew D'Antonio

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
