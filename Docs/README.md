# KeyTalk - Users & Certificates Management System

A modern Blazor Web Application with gRPC backend for managing users and their certificates. Built with .NET 8, Blazor Server, MudBlazor UI, and gRPC for efficient client-server communication.

## 📋 Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Technologies](#technologies)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Running the Application](#running-the-application)
- [Configuration](#configuration)
- [Proto Files & gRPC](#proto-files--grpc)
- [UI Components (MudBlazor)](#ui-components-mudblazor)
- [Development](#development)

## 🎯 Overview

KeyTalk is a full-stack application that demonstrates:
- **Frontend**: Blazor Server with MudBlazor Material Design components
- **Backend**: gRPC services for efficient binary communication
- **Architecture**: Clean separation with Bridge pattern for data access abstraction
- **Deployment**: Docker containerization for both frontend and backend

The application allows users to:
- View a list of users with their certificate counts
- Click on a user to see detailed information
- View all certificates associated with a user
- Hover over certificate counts to see certificate details in tooltips

## 🏗️ Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    Frontend (Blazor)                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  │
│  │   Components │  │    Bridge    │  │   Services   │  │
│  │  (UI Layer)  │──│  (Data Layer)│──│ (gRPC Client) │  │
│  └──────────────┘  └──────────────┘  └──────────────┘  │
└─────────────────────────────────────────────────────────┘
                          │
                          │ gRPC (HTTP/2)
                          │
┌─────────────────────────────────────────────────────────┐
│                  Backend (gRPC Server)                  │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐ │
│  │   Services    │──│Repository │──│    Models     │ │
│  │ (gRPC Impl)   │  │  (In-Memory)│  │  (Domain)    │ │
│  └──────────────┘  └──────────────┘  └──────────────┘ │
└─────────────────────────────────────────────────────────┘
                          │
                          │
┌─────────────────────────────────────────────────────────┐
│              Shared Proto Library                       │
│  ┌──────────────────────────────────────────────────┐  │
│  │  users.proto (Message & Service Definitions)     │  │
│  │  → Generates: C# classes, Client & Server stubs   │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
```

### Key Components

1. **Frontend (KeyTalk)**
   - Blazor Server application with MudBlazor UI
   - Bridge pattern for data access abstraction
   - Supports both Mock and gRPC backends

2. **Backend (KeyTalk.Backend)**
   - gRPC server implementing Users and Certificates services
   - In-memory repositories with seeded data
   - HTTP/2 protocol for efficient communication

3. **Shared Contracts Library (Contracts)**
   - Centralized proto file definitions
   - Generates both client and server stubs
   - Single source of truth for API contracts

### Data Flow

1. **User Action** → Blazor Component
2. **Component** → Calls Bridge interface
3. **Bridge** → Either Mock data or gRPC client
4. **gRPC Client** → Communicates with Backend (if in Grpc mode)
5. **Backend Service** → Repository → Returns data
6. **Response** → Flows back through the chain to update UI

## 🛠️ Technologies

- **.NET 8.0** - Framework and runtime
- **Blazor Server** - Web UI framework
- **MudBlazor 6.11.2** - Material Design component library
- **gRPC** - High-performance RPC framework
- **Protocol Buffers** - Efficient binary serialization
- **Docker** - Containerization
- **PowerShell** - Scripting for Docker operations

## 📁 Project Structure

```
keytalk/
├── Backend/                          # gRPC Backend Server
│   ├── Models/                      # Domain models
│   │   ├── User.cs
│   │   └── Certificate.cs
│   ├── Repositories/                # Data access layer
│   │   ├── IUserRepository.cs
│   │   ├── InMemoryUserRepository.cs
│   │   ├── ICertificateRepository.cs
│   │   └── InMemoryCertificateRepository.cs
│   ├── Services/                    # gRPC service implementations
│   │   ├── UsersService.cs
│   │   └── CertificatesService.cs
│   ├── Dockerfile                   # Backend Docker configuration
│   ├── KeyTalk.Backend.csproj
│   └── Program.cs                   # Backend entry point
│
├── Frontend/                         # Blazor Frontend Application
│   ├── Bridge/                       # Data Access Abstraction
│   │   ├── IUserCertificateBridge.cs    # Bridge interface
│   │   ├── MockedUserCertificateBridge.cs # Mock implementation
│   │   └── GrpcUserCertificateBridge.cs  # gRPC implementation
│   ├── Components/                   # Blazor Components
│   │   ├── Layout/
│   │   │   ├── MainLayout.razor         # Main layout with MudBlazor
│   │   │   └── Routes.razor             # Routing configuration
│   │   ├── Pages/
│   │   │   ├── Error.razor
│   │   │   └── NotFound.razor
│   │   ├── UserList.razor               # User table component
│   │   ├── UserDetailsDrawer.razor      # User details slide-out panel
│   │   ├── CertificateList.razor       # Certificate table component
│   │   └── App.razor                    # Root component
│   ├── Data/                         # Mock Data
│   │   └── MockDataStore.cs            # Seeded test data
│   ├── Pages/                        # Blazor Pages
│   │   └── Home.razor                 # Home page
│   ├── Services/                     # gRPC Client Wrappers
│   │   ├── UserServiceClientWrapper.cs
│   │   └── CertificateServiceClientWrapper.cs
│   ├── wwwroot/                      # Static files
│   │   └── css/
│   │       └── site.css
│   ├── Properties/                   # Application properties
│   │   └── launchSettings.json
│   ├── Dockerfile                    # Frontend Docker configuration
│   ├── KeyTalk.csproj                # Frontend project file
│   ├── Program.cs                    # Frontend entry point
│   ├── _Imports.razor                # Global imports
│   └── appsettings*.json             # Configuration files
│
├── Contracts/                        # Shared Contracts Library
│   ├── Protos/
│   │   └── users.proto              # gRPC service definitions
│   └── Contracts.csproj
│
├── docker-compose.yml               # Docker Compose configuration
├── docker-run.ps1                   # PowerShell script to run Docker
└── keytalk.sln                      # Solution file
```

## 🚀 Getting Started

### Prerequisites

- **.NET 8.0 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Docker Desktop** (for Docker deployment) - [Download](https://www.docker.com/products/docker-desktop)
- **PowerShell** (for running Docker scripts on Windows)

### Clone and Restore

```bash
# Clone the repository (if applicable)
git clone <repository-url>
cd keytalk

# Restore NuGet packages
dotnet restore
```

## 🏃 Running the Application

### Option 1: Docker (Recommended)

The easiest way to run both frontend and backend:

```powershell
# Windows PowerShell - Standard mode (one-time build)
.\docker-run.ps1
```

This script will:
1. Check for Docker installation
2. Clean local build artifacts (bin/obj folders)
3. Stop any existing containers
4. Build and start both frontend and backend inside Docker with `--no-cache` (fresh builds)
5. Enable watch mode to automatically rebuild on code changes
6. Make services available at:
   - **Frontend**: http://localhost:8080
   - **Backend**: http://localhost:50051

**Features:**
- **Always uses `--no-cache`**: Ensures fresh Docker builds every time
- **Watch mode enabled**: Monitors the project directory for code changes
- **Auto-rebuild**: Automatically rebuilds and restarts containers when files change
- **Smart filtering**: Ignores changes in `bin/`, `obj/`, `.git/`, and `.vs/` folders
- **Debouncing**: Uses a 3-second debounce to prevent multiple rebuilds
- **Detached mode**: Runs containers in the background
- **Press Ctrl+C**: To stop watching and clean up containers

**Note**: The script automatically cleans local build artifacts before building with Docker to ensure a clean build. Docker builds happen inside containers, so they're isolated from your local environment.

**Manual Docker commands:**
```bash
# Build and start all services
docker-compose -f docker-compose.yml up --build

# Stop all services
docker-compose -f docker-compose.yml down
```

### Option 2: Local Development

#### Run Backend First

```bash
cd Backend
dotnet run
```

Backend will be available at: `http://localhost:50051`

#### Run Frontend

In a new terminal:

```bash
# From project root
cd Frontend
dotnet run
```

Frontend will be available at: `https://localhost:5001` (or the port shown in console)

**Note**: Make sure to configure frontend to use gRPC backend (see Configuration section).

### Option 3: Build Solution

```bash
# Build entire solution
dotnet build keytalk.sln

# Build specific project
dotnet build Frontend/KeyTalk.csproj
dotnet build Backend/KeyTalk.Backend.csproj
dotnet build Contracts/Contracts.csproj
```

## ⚙️ Configuration

### Frontend Configuration

Edit `Frontend/appsettings.json` or `Frontend/appsettings.Development.json`:

```json
{
  "BackendMode": "Mock",           // Options: "Mock" or "Grpc"
  "GrpcBackendUrl": "http://localhost:50051"  // Only used when BackendMode=Grpc
}
```

**Backend Modes:**
- **`Mock`** (default): Uses in-memory mock data, no backend required
- **`Grpc`**: Connects to gRPC backend at `GrpcBackendUrl`

### Backend Configuration

Backend listens on:
- **Port 50051**: HTTP/2 (gRPC)
- **Port 50052**: HTTPS/2 (optional, for production)

Configured in `Backend/Program.cs`:

```csharp
options.ListenAnyIP(50051, listenOptions =>
{
    listenOptions.Protocols = HttpProtocols.Http2;
});
```

### Docker Configuration

Environment variables in `docker-compose.yml`:

```yaml
frontend:
  environment:
    - BackendMode=Grpc
    - GrpcBackendUrl=http://backend:50051  # Uses Docker service name
```

## 📡 Proto Files & gRPC

### What are Proto Files?

Proto files define the **contract** between frontend and backend using Protocol Buffers. They specify:
- **Data structures** (messages): `User`, `Certificate`
- **Service methods** (RPCs): `GetUsers`, `GetCertificates`
- **Request/Response types**: `GetUsersRequest`, `GetUsersResponse`

### Proto File Location

```
Contracts/Protos/users.proto
```

### How It Works

1. **Proto Definition** → Defines messages and services
2. **Code Generation** → `Grpc.Tools` generates C# classes automatically
3. **Shared Library** → Both frontend and backend reference `Contracts`
4. **Type Safety** → Same types used on both sides

### Generated Code

The proto file generates:
- **Message Types**: `User`, `Certificate`, `GetUsersRequest`, etc.
- **Client Stubs**: `UsersService.UsersServiceClient`
- **Server Base Classes**: `UsersService.UsersServiceBase`

All in the `Contracts` namespace.

### Benefits

- ✅ **Type Safety**: Shared types prevent mismatches
- ✅ **Efficiency**: Binary serialization (smaller than JSON)
- ✅ **Versioning**: Fields can be added/removed safely
- ✅ **Language Agnostic**: Can generate code for multiple languages

## 🎨 UI Components (MudBlazor)

MudBlazor provides Material Design components for Blazor. Here's how it's used in this project:

### Setup

Registered in `Frontend/Program.cs`:
```csharp
builder.Services.AddMudServices();
```

### Components Used

| Component | Usage | Location |
|-----------|-------|----------|
| `MudLayout` | Main application layout | `MainLayout.razor` |
| `MudAppBar` | Top navigation bar | `MainLayout.razor` |
| `MudTable` | Data tables for users/certificates | `UserList.razor`, `CertificateList.razor` |
| `MudCard` | Card containers | `UserList.razor` |
| `MudDrawer` | Slide-out panel for user details | `UserDetailsDrawer.razor` |
| `MudTooltip` | Hover tooltips | `UserList.razor` |
| `MudChip` | Badge for certificate count | `UserList.razor` |
| `MudProgressLinear` | Loading indicators | `UserList.razor`, `UserDetailsDrawer.razor` |
| `MudText` | Typography | Throughout |
| `MudGrid` / `MudItem` | Responsive grid layout | `UserDetailsDrawer.razor` |
| `MudContainer` | Responsive containers | Throughout |
| `MudDivider` | Horizontal separators | `UserDetailsDrawer.razor` |
| `MudIconButton` | Icon buttons | `MainLayout.razor`, `UserDetailsDrawer.razor` |
| `ISnackbar` | Toast notifications | `UserList.razor`, `UserDetailsDrawer.razor` |

### Example Usage

```razor
<MudCard>
    <MudCardContent>
        <MudTable Items="@users" Hover="true">
            <MudTh>Name</MudTh>
            <MudTd>@context.Name</MudTd>
        </MudTable>
    </MudCardContent>
</MudCard>
```

## 💻 Development

### Project Architecture Patterns

1. **Bridge Pattern**: `Frontend/Bridge/IUserCertificateBridge` abstracts data access
   - `MockedUserCertificateBridge`: Returns mock data
   - `GrpcUserCertificateBridge`: Calls gRPC services

2. **Repository Pattern**: Backend uses repositories for data access
   - `IUserRepository` / `InMemoryUserRepository`
   - `ICertificateRepository` / `InMemoryCertificateRepository`

3. **Service Layer**: gRPC services implement business logic
   - `UsersService`: Handles user-related operations
   - `CertificatesService`: Handles certificate operations

### Adding New Features

1. **Add Proto Definition**: Edit `Contracts/Protos/users.proto`
2. **Rebuild Contracts**: `dotnet build Contracts/Contracts.csproj`
3. **Implement Backend**: Add service method in `Backend/Services/`
4. **Update Bridge**: Add method to `Frontend/Bridge/IUserCertificateBridge` and implementations
5. **Create UI**: Add Blazor component using MudBlazor in `Frontend/Components/`

### Debugging

- **Frontend**: Use browser DevTools and Visual Studio debugger
- **Backend**: Check console output and logs
- **gRPC**: Use gRPC tools or check network tab in browser DevTools

### Testing

Currently uses in-memory data. To test with real backend:
1. Set `BackendMode=Grpc` in `Frontend/appsettings.json`
2. Start backend: `cd Backend && dotnet run`
3. Start frontend: `cd Frontend && dotnet run`

## 📝 Notes

- **Proto Generation**: Proto files are automatically generated during build
- **Docker Networking**: Frontend connects to backend using service name `backend` in Docker
- **Ports**: 
  - Frontend: 8080 (Docker) or 5001 (local)
  - Backend: 50051 (gRPC)
- **Data**: Currently uses in-memory repositories with seeded data (5 users, 11 certificates)

## 🔧 Troubleshooting

### Build Errors

- **Proto conflicts**: Ensure `Contracts` is built first
- **Missing references**: Run `dotnet restore`

### Docker Issues

- **Port conflicts**: Change ports in `docker-compose.yml`
- **Container not starting**: Check Docker logs: `docker-compose logs`

### gRPC Connection Issues

- **Backend not running**: Ensure backend is started before frontend
- **Wrong URL**: Check `GrpcBackendUrl` in configuration
- **Docker networking**: Use service name `backend` instead of `localhost`

## 📚 Additional Resources

- [Blazor Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- [MudBlazor Documentation](https://mudblazor.com/)
- [gRPC for .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/)
- [Protocol Buffers](https://protobuf.dev/)

## 📄 License

This project is licensed under the MIT License.

```
MIT License

Copyright (c) 2024 Pim van Roon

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
```

**Built with ❤️ using .NET 8, Blazor, MudBlazor, and gRPC**