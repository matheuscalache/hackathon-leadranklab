# Lead Triage NLP UI

Vue.js application for Lead Triage NLP system.

## Getting Started

### Prerequisites

- Node.js (v16 or higher)
- npm or yarn

### Installation

```bash
npm install
```

### Development

Run the development server:

```bash
npm run dev
```

The application will be available at `http://localhost:3000`

### Build for Production

```bash
npm run build
```

The built files will be in the `dist` directory.

### Preview Production Build

```bash
npm run preview
```

## Features

- Fetches lead data from Azure Functions API
- Real-time filtering by priority, score, date, and status
- Sortable columns
- Client-side "Done" status tracking
- Message preview modal
- Responsive design
- Email reply functionality

## API Integration

The application connects to:
```
https://lead-triage-nlp-hgd5enh6dxfsauct.westeurope-01.azurewebsites.net/api/contact-requests
```

## Note

The original `index.html` file has been preserved. The Vue.js application is in:
- Entry point: `index-vue.html`
- Main app: `src/App.vue`
- Bootstrap: `src/main.js`
