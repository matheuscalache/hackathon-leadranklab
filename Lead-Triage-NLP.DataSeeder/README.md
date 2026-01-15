# Lead Triage NLP - Data Seeder

This console application seeds both contact request and vocabulary data from JSON files into Azure Cosmos DB.

## Features

- Automatically creates database and containers if they don't exist
- Uploads contact requests and vocabulary terms from JSON files
- Handles duplicate items gracefully (skips existing records)
- Progress tracking during upload
- Works with serverless Cosmos DB accounts

## Configuration

Edit `appsettings.json` to configure:

```json
{
  "CosmosDb": {
    "AccountEndpoint": "https://your-account.documents.azure.com:443/",
    "AccountKey": "your-account-key-here",
    "DatabaseName": "lead-triage-nlp"
  },
  "ContactRequests": {
    "ContainerName": "contact-requests",
    "PartitionKeyPath": "/id",
    "DataFile": "../Lead-Triage-NLP.Infrastructure.JsonData/Data/contact-requests.json"
  },
  "Vocabulary": {
    "ContainerName": "broker-vocabulary",
    "PartitionKeyPath": "/id",
    "DataFile": "../Lead-Triage-NLP.Infrastructure.JsonData/Data/vocabulary.json"
  }
}
```

### Configuration Options

**CosmosDb Section:**
- **AccountEndpoint**: Your Cosmos DB account endpoint URL
- **AccountKey**: Your Cosmos DB account primary or secondary key
- **DatabaseName**: Name of the database to create/use

**ContactRequests Section:**
- **ContainerName**: Name of the container for contact requests
- **PartitionKeyPath**: Partition key path (default: `/id`)
- **DataFile**: Relative path to the contact requests JSON data file

**Vocabulary Section:**
- **ContainerName**: Name of the container for vocabulary terms
- **PartitionKeyPath**: Partition key path (default: `/id`)
- **DataFile**: Relative path to the vocabulary JSON data file

## Usage

### Run from command line:

```bash
cd Lead-Triage-NLP.DataSeeder
dotnet run
```

### Build and run separately:

```bash
cd Lead-Triage-NLP.DataSeeder
dotnet build
dotnet run
```

## JSON Data Format

### Contact Requests

The contact requests JSON file should have this structure:

```json
{
  "messages": [
    {
      "id": "guid-here",
      "email": "user@example.com",
      "dateCreated": "2025-12-09T14:23:17Z",
      "message": "Message content here"
    }
  ]
}
```

### Vocabulary

The vocabulary JSON file should have this structure:

```json
{
  "terms": [
    {
      "id": "guid-here",
      "term": "vocabulary term",
      "weight": 1.5,
      "intent": "high"
    }
  ]
}
```

## Output

The tool will:
1. Connect to Cosmos DB
2. Create database if it doesn't exist
3. Create container if it doesn't exist
4. Upload all contact requests
5. Show progress and final statistics

Example output:
```
=== Lead Triage NLP - Data Seeder ===
Endpoint: https://lead-triage-nlp.documents.azure.com:443/
Database: lead-triage-nlp
Container: contact-requests
Data File: ../Lead-Triage-NLP.Infrastructure.JsonData/Data/contact-requests.json

✓ Connected to Cosmos DB
✓ Database 'lead-triage-nlp' ready
✓ Container 'contact-requests' ready

Found 106 contact requests to upload
Starting upload...

✓ Uploaded: 106/106 | Errors: 0

=== Upload Complete ===
Successfully uploaded: 106
Errors: 0
Total items: 106
```

## Error Handling

- **Duplicate items**: Skipped automatically (HTTP 409 Conflict)
- **Connection errors**: Displayed with full error details
- **Missing configuration**: Application exits with error message
- **File not found**: Exception thrown with file path

## Best Practices

1. **Test first**: Run against a test database before production
2. **Backup**: Always backup your Cosmos DB before seeding
3. **Credentials**: Never commit `appsettings.json` with real credentials to source control
4. **Cost**: Be aware of RU consumption, especially with large datasets
5. **Serverless accounts**: This tool is compatible with serverless Cosmos DB accounts

## Troubleshooting

### "Response status code does not indicate success: Unauthorized"
- Check your AccountKey is correct
- Verify the AccountEndpoint URL

### "File not found"
- Verify the DataFile path in appsettings.json
- Use relative paths from the executable directory

### "Setting offer throughput... is not supported for serverless accounts"
- This has been fixed - the tool doesn't set throughput for serverless accounts

## Security Note

⚠️ **Important**: The `appsettings.json` file contains sensitive credentials. 

- Add it to `.gitignore`
- Use Azure Key Vault or User Secrets for production
- Rotate keys regularly
