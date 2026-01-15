# Azure Deployment Configuration

## Architecture Overview

This project uses a **two-tier deployment architecture**:

1. **Azure Static Web Apps** - Hosts the frontend (Vue.js UI)
2. **Azure Functions (Standalone)** - Hosts the backend API

## Why This Architecture?

Azure Static Web Apps' managed Functions have limited support for .NET isolated worker runtime with external dependencies (like Cosmos DB). Therefore, we deploy Functions as a standalone Azure Functions app.

## Deployment Workflows

### 1. Static Web App Deployment
- **File**: `.github/workflows/azure-static-web-apps-lively-glacier-06dc1b203.yml`
- **Deploys**: Frontend UI only
- **Endpoint**: `https://lively-glacier-06dc1b203.3.azurestaticapps.net`

### 2. Azure Functions Deployment  
- **File**: `.github/workflows/azure-functions-lead-triage-nlp.yml`
- **Deploys**: Backend API Functions
- **Function App Name**: `Lead-Triage-NLP`
- **Expected Endpoint**: `https://lead-triage-nlp.azurewebsites.net`

## Configuration Steps

### 1. Verify Azure Functions App URL

Check your actual Azure Functions app URL in the Azure Portal:
1. Go to Azure Portal → Function Apps → `Lead-Triage-NLP`
2. Copy the URL (should be something like `https://lead-triage-nlp.azurewebsites.net` or the unique URL shown)
3. Update the `.env.production` file in `Lead-Triage-NLP.UI/` with the correct URL

### 2. Update Environment Variable

Edit `Lead-Triage-NLP.UI/.env.production`:
```env
VITE_API_BASE_URL=https://YOUR-ACTUAL-FUNCTIONS-URL.azurewebsites.net/api
```

Replace `YOUR-ACTUAL-FUNCTIONS-URL` with your actual Functions app URL.

### 3. Configure CORS

Ensure your Azure Functions app has CORS configured to allow requests from your Static Web App:

1. Go to Azure Portal → Function Apps → `Lead-Triage-NLP` → CORS
2. Add allowed origin: `https://lively-glacier-06dc1b203.3.azurestaticapps.net`

### 4. Set Application Settings

In Azure Functions app settings, ensure these are configured:
- `CosmosDb__AccountEndpoint` - Your Cosmos DB endpoint
- `CosmosDb__AccountKey` - Your Cosmos DB key  
- `CosmosDb__DatabaseName` - `lead-triage-nlp`

(Note: Use double underscores `__` in Azure Portal, they map to `:` in appsettings)

## Deployment Process

1. **Push to main branch** triggers both workflows
2. Static Web App deploys frontend
3. Functions app deploys backend API separately
4. Frontend calls standalone Functions endpoint

## Testing

After deployment:
- **Frontend**: `https://lively-glacier-06dc1b203.3.azurestaticapps.net`
- **API Health Check**: `https://YOUR-FUNCTIONS-URL.azurewebsites.net/api/health-check`
- **Contact Requests**: `https://YOUR-FUNCTIONS-URL.azurewebsites.net/api/contact-requests`
- **Vocabulary**: `https://YOUR-FUNCTIONS-URL.azurewebsites.net/api/vocabulary`

## Troubleshooting

### Functions Not Showing in Portal
✅ **Fixed**: Functions are deployed as standalone app, not managed by Static Web Apps

### Endpoints Not Working
1. Check Functions app URL is correct in `.env.production`
2. Verify CORS settings allow your Static Web App origin
3. Check Application Settings in Functions app
4. Review Functions deployment logs in GitHub Actions

### Local Development
- Frontend runs on `http://localhost:5173` (Vite)
- Functions run on `http://localhost:7071` (Azure Functions Core Tools)
- Uses `.env.development` which points to local Functions

## Next Steps

1. Find your actual Azure Functions URL in Azure Portal
2. Update `.env.production` with the correct URL
3. Commit and push changes
4. Verify deployment completes successfully
5. Test the endpoints
