# EncryptionTest.Api

A .NET 9 API project demonstrating data encryption and integration with Azure Cosmos DB.

## Prerequisites

- .NET 9 SDK
- Azure Cosmos DB account
- Git

## Local Development Setup

### User Secrets Configuration

This project uses .NET User Secrets to keep sensitive data (like API keys and connection strings) out of source control. User secrets are stored locally on your machine and are never committed to Git.

#### Why User Secrets?

- **Security**: Prevents accidentally committing sensitive data to version control
- **Convenience**: No need to manage multiple configuration files
- **Developer-specific**: Each developer can have their own local secrets without conflicts

#### Setting Up User Secrets

The project has already been initialized with User Secrets ID: `410a8c37-a365-4261-ab24-b9bc7b24932d`

**Required Secrets:**

1. **Cosmos DB Account Key**
   ```bash
   dotnet user-secrets set "CosmosDb:AccountKey" "your-cosmos-db-key-here"
   ```

2. **Cosmos DB Account Endpoint** (if different from appsettings.Development.json)
   ```bash
   dotnet user-secrets set "CosmosDb:AccountEndpoint" "https://your-account.documents.azure.com:443/"
   ```

#### Common User Secrets Commands

**Navigate to the API project directory first:**
```bash
cd EncryptionTest.Api
```

**List all secrets:**
```bash
dotnet user-secrets list
```

**Set a secret:**
```bash
dotnet user-secrets set "KeyName" "KeyValue"
```

**Set a nested configuration secret:**
```bash
dotnet user-secrets set "Section:SubSection:Key" "Value"
```

**Remove a specific secret:**
```bash
dotnet user-secrets remove "KeyName"
```

**Clear all secrets:**
```bash
dotnet user-secrets clear
```

**Initialize user secrets (already done for this project):**
```bash
dotnet user-secrets init
```

#### Where Are Secrets Stored?

User secrets are stored in a JSON file on your local machine:

**Windows:**
```
%APPDATA%\Microsoft\UserSecrets\410a8c37-a365-4261-ab24-b9bc7b24932d\secrets.json
```

**macOS/Linux:**
```
~/.microsoft/usersecrets/410a8c37-a365-4261-ab24-b9bc7b24932d/secrets.json
```

You can manually view/edit this file, but it's recommended to use the `dotnet user-secrets` commands.

#### How Secrets Override Configuration

User secrets have higher priority than `appsettings.Development.json`. The configuration hierarchy is:

1. User Secrets (highest priority)
2. appsettings.Development.json
3. appsettings.json
4. Environment variables
5. Command-line arguments (highest priority overall)

In development mode, any secret in user secrets will override the same key in `appsettings.Development.json`.

### Getting Your Azure Cosmos DB Key

1. Go to [Azure Portal](https://portal.azure.com)
2. Navigate to your Cosmos DB account
3. Click on **Keys** in the left menu
4. Copy the **PRIMARY KEY** or **SECONDARY KEY**
5. Set it using the command:
   ```bash
   dotnet user-secrets set "CosmosDb:AccountKey" "your-copied-key"
   ```

⚠️ **Important**: Never commit your actual Cosmos DB key to Git. Always use user secrets for local development.

### First-Time Setup Checklist

- [ ] Clone the repository
- [ ] Navigate to the `EncryptionTest.Api` directory
- [ ] Verify user secrets are initialized: `dotnet user-secrets list`
- [ ] Set your Cosmos DB Account Key (see command above)
- [ ] Restore packages: `dotnet restore`
- [ ] Build the solution: `dotnet build`
- [ ] Run the API: `dotnet run`

## Running the Application

```bash
# From the solution root
dotnet run --project EncryptionTest.Api/EncryptionTest.Api.csproj

# Or from the EncryptionTest.Api directory
cd EncryptionTest.Api
dotnet run
```

## Project Structure

- **EncryptionTest.Api**: Main API project with endpoints and services
- **EncryptionTest.CosmosDb**: Cosmos DB repository implementations
- **EncryptionTest.Domain**: Domain entities and interfaces

## Security Best Practices

1. **Never commit secrets** to version control
2. **Rotate keys regularly** - If a key is accidentally exposed, regenerate it immediately in Azure Portal
3. **Use different keys** for different environments (dev, staging, production)
4. **For production**: Use Azure Key Vault or Azure App Configuration instead of hardcoded values

## Troubleshooting

### "The specified AccountKey is not valid" error

- Verify your Cosmos DB key is set correctly: `dotnet user-secrets list`
- Ensure the key hasn't been regenerated in Azure Portal
- Check that you're in the correct project directory when setting secrets

### Configuration not loading user secrets

- Confirm you're running in Development environment
- Check that `ASPNETCORE_ENVIRONMENT` or `DOTNET_ENVIRONMENT` is set to `Development`
- Verify the UserSecretsId in `EncryptionTest.Api.csproj` matches: `410a8c37-a365-4261-ab24-b9bc7b24932d`

## Additional Resources

- [User Secrets in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)
- [Azure Cosmos DB Documentation](https://learn.microsoft.com/en-us/azure/cosmos-db/)
- [.NET Configuration](https://learn.microsoft.com/en-us/dotnet/core/extensions/configuration)
