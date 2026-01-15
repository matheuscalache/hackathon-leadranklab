# API Models

This folder contains response models for the API endpoints with proper JSON serialization attributes.

## ContactRequestResponse

API response model for contact requests that matches the Vue.js application requirements.

### JSON Properties

```json
{
  "id": "guid",
  "message": "string",
  "email": "string", 
  "sentiment": 0-4,
  "sentimentDisplay": "High|Medium|Neutral|Medium Low|Low",
  "intentScore": 0.0-1.0,
  "dateCreated": "ISO 8601 date",
  "terms": []
}
```

### Sentiment Enum Values

The `sentiment` property maps to the `MessageSentiment` enum:

- `0` = High
- `1` = Medium
- `2` = Neutral
- `3` = Medium Low
- `4` = Low

### Intent Score

The `intentScore` determines the priority:

- **High**: >= 20
- **Medium**: >= 10 and < 20
- **Neutral:** >=0 and < 10
- **Medium Low:** >= -30 < 0
- **Low**: < -30


## TermResponse

API response model for individual terms in the TF-IDF analysis.

### JSON Properties

```json
{
  "word": "string",
  "termFrequency": 0.0,
  "inverseDocumentFrequency": 0.0,
  "tfIdfScore": 0.0,
  "sentimentScore": 0.0
}
```

## Usage

These models use `System.Text.Json.Serialization.JsonPropertyName` attributes to ensure proper camelCase JSON serialization that aligns with JavaScript/Vue.js conventions in the frontend application.
