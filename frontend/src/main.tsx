import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import 'bootstrap/dist/css/bootstrap.min.css'
import 'bootstrap-icons/font/bootstrap-icons.css'
import 'leaflet/dist/leaflet.css'
import 'bootstrap/dist/js/bootstrap.bundle.min.js'
import './index.css'
import App from './App.tsx'

// ─── Clear stale IndexedDB on startup ────────────────────────────────────────
// Chrome's IndexedDB can fill up and throw FILE_ERROR_NO_SPACE errors.
// We clear any NBSN-specific databases on each load to prevent this.
if ('indexedDB' in window) {
  try {
    // List and delete any IndexedDB databases created by this app
    if (indexedDB.databases) {
      indexedDB.databases().then(dbs => {
        dbs.forEach(db => {
          if (db.name) {
            indexedDB.deleteDatabase(db.name);
          }
        });
      }).catch(() => {});
    }
  } catch (_) {
    // Non-fatal — ignore if browser doesn't support databases()
  }
}

// ─── Global fetch patch ──────────────────────────────────────────────────────
// Prepend VITE_API_URL to any relative /api/ or /uploads/ request.
// This means every fetch('/api/...') call in every component works in production
// without each file needing to know the backend URL.
const API_BASE = (import.meta.env.VITE_API_URL as string | undefined ?? '').replace(/\/$/, '');

if (API_BASE) {
  const originalFetch = window.fetch.bind(window);
  window.fetch = (input: RequestInfo | URL, init?: RequestInit): Promise<Response> => {
    if (typeof input === 'string' && (input.startsWith('/api/') || input.startsWith('/uploads/'))) {
      return originalFetch(`${API_BASE}${input}`, init);
    }
    return originalFetch(input, init);
  };
}
// ────────────────────────────────────────────────────────────────────────────

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
)
