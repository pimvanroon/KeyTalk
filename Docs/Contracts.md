# Contracts - Shared gRPC Contracts Library

This is a shared library project that contains the gRPC proto file definitions and generates both client and server stubs.

## Purpose

Following .NET best practices, this shared library:
- **Centralizes proto definitions** - Single source of truth for all proto files
- **Generates both client and server stubs** - Using `GrpcServices="Both"`
- **Eliminates conflicts** - No duplicate generation between frontend and backend
- **Enables code sharing** - Both projects reference the same generated types

## Structure

```
Contracts/
├── Protos/
│   └── users.proto      # Proto definitions for Users and Certificates services
└── Contracts.csproj     # Project file with proto generation configuration
```

## Usage

Both the frontend (`KeyTalk`) and backend (`KeyTalk.Backend`) projects reference this library via project reference:

```xml
<ItemGroup>
  <ProjectReference Include="..\Contracts\Contracts.csproj" />
</ItemGroup>
```

## Generated Code

The proto file generates:
- **Message types**: `User`, `Certificate`, `GetUsersRequest`, `GetUsersResponse`, etc.
- **Client stubs**: `UsersService.UsersServiceClient`, `CertificatesService.CertificatesServiceClient`
- **Server base classes**: `UsersService.UsersServiceBase`, `CertificatesService.CertificatesServiceBase`

All generated code is in the `Contracts` namespace.

## Benefits

1. **No Build Conflicts**: Proto files are generated once in this library
2. **Type Safety**: Both frontend and backend use the same generated types
3. **Maintainability**: Single place to update proto definitions
4. **Standard Practice**: Follows Microsoft's recommended approach for gRPC in .NET

