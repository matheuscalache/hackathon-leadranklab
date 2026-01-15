# Lead Triage NLP

A Natural Language Processing (NLP) system for triaging contact requests using TF-IDF scoring.

## About Natural Language Processing

Natural Language Processing (NLP) is defined as the interaction between the computer and the human language. Human language is messy, and there are a lot of different ways of saying the same thing. This project applies NLP techniques to analyze and prioritize incoming contact requests.

## TF-IDF Scoring

This system uses **TF-IDF (Term Frequency-Inverse Document Frequency)** to score and prioritize contact requests based on the intent level expressed in their messages.

### Why TF-IDF?

TF-IDF helps you quickly transform text into numeric features that emphasize meaningful words. For a lead triage system:

- **Fast to implement** - Simple algorithm that can be deployed quickly
- **No training data required** - Works with predefined vocabulary
- **Works well with linear models** - Easy to integrate with scoring systems
- **Transparent features** - Results can be easily interpreted and demonstrated

## Getting Started

### Prerequisites

For local Azure Functions development, you need to run Azurite (Azure Storage Emulator):

```bash
# Install Azurite globally
npm install -g azurite

# Run Azurite
azurite --silent --location /tmp/azurite --debug /tmp/azurite/debug.log
```

Keep Azurite running in a separate terminal while developing with Azure Functions.

### Running the Application

```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the API
dotnet run --project Lead-Triage-NLP.API/Lead-Triage-NLP.API.csproj

# Or run Azure Functions (requires Azurite to be running)
cd Lead-Triage-NLP.Functions
func start
```

## API Endpoints

- `GET /vocabulary` - Retrieve the vocabulary terms used for scoring
- `GET /contact-requests` - Get all contact requests with their triage scores

## Project Structure

- **Lead-Triage-NLP.API/** - ASP.NET Core Web API with minimal endpoints
- **Lead-Triage-NLP.Functions/** - Azure Functions HTTP triggers
- **Lead-Triage-NLP.Application/** - Application services and mappers
- **Lead-Triage-NLP.Domain/** - Domain entities, value objects, and business logic
- **Lead-Triage-NLP.Infrastructure.CosmosDb/** - Azure Cosmos DB repository implementations
- **Lead-Triage-NLP.Infrastructure.JsonData/** - JSON data files and file-based repositories
- **Lead-Triage-NLP.DataSeeder/** - Console app to seed contact requests and vocabulary into Cosmos DB
- **Lead-Triage-NLP.Shared/** - Shared utilities and attributes
- **Lead-Triage-NLP.UI/** - Frontend application

## Data Seeding

To seed data into Azure Cosmos DB:

```bash
cd Lead-Triage-NLP.DataSeeder
dotnet run
```

The DataSeeder will:
- Create the database and containers if they don't exist
- Upload contact requests from `Lead-Triage-NLP.Infrastructure.JsonData/Data/contact-requests.json`
- Upload vocabulary terms from `Lead-Triage-NLP.Infrastructure.JsonData/Data/vocabulary.json`
- Show progress and handle duplicates gracefully

See [Lead-Triage-NLP.DataSeeder/README.md](Lead-Triage-NLP.DataSeeder/README.md) for detailed configuration options.

## License

MIT
