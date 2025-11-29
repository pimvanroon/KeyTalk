# KeyTalk Backend - gRPC Server

This is the gRPC backend server for the KeyTalk application. It implements the Users and Certificates services defined in the proto files.

## Project Structure

```
Backend/
├── Models/              # Domain models (User, Certificate)
├── Repositories/        # Data access interfaces and implementations
├── Services/            # gRPC service implementations
├── Protos/              # Proto file definitions
└── Program.cs           # Application entry point
```

## Building

**Important**: Build the backend project separately to avoid proto file generation conflicts:

```bash
dotnet build Backend/KeyTalk.Backend.csproj
```

Or build from the Backend directory:
```bash
cd Backend
dotnet build
```

## Running

### Local Development

```bash
cd Backend
dotnet run
```

The backend will start on:
- **HTTP**: `http://localhost:50051`
- **HTTPS**: `https://localhost:50052` (if configured)

### Using Docker

```bash
# From the root directory
docker-compose -f Backend/docker-compose.yml up --build
```

Or use the combined docker-compose:
```bash
docker-compose -f docker-compose.yml up --build
```

## Services

### UsersService
- `GetUsers()` - Returns all users
- `GetUser(int userId)` - Returns a single user by ID

### CertificatesService
- `GetCertificates(int userId)` - Returns certificates for a user (or all if userId is 0)
- `GetCertificate(int certificateId)` - Returns a single certificate by ID

## Data

The backend uses in-memory repositories with seeded data:
- **5 Users**: John Doe, Jane Smith, Bob Johnson, Alice Williams, Charlie Brown
- **11 Certificates**: Linked to users (each user has 1-3 certificates)

## Configuration

The backend is configured to:
- Listen on port 50051 (HTTP/2 for gRPC)
- Use in-memory data repositories
- Log to console and debug output

## Integration with Frontend

The frontend can connect to this backend by:
1. Setting `BackendMode=Grpc` in `appsettings.json`
2. Setting `GrpcBackendUrl=http://localhost:50051` (or the backend URL)

## Future Enhancements

- Database support (EF Core)
- Authentication/Authorization
- Health checks
- Metrics and monitoring
- Rate limiting

