import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import 'bootstrap/dist/css/bootstrap.min.css'
import 'bootstrap-icons/font/bootstrap-icons.css'
import 'leaflet/dist/leaflet.css'
import 'bootstrap/dist/js/bootstrap.bundle.min.js'
import './index.css'
import App from './App.tsx'

// ─── Clear stale browser storage on startup ──────────────────────────────────
// Chrome's IndexedDB can fill up and throw FILE_ERROR_NO_SPACE errors.
// We proactively clear all IndexedDB databases and caches on each app load.
(async () => {
  try {
    // 1. Clear all IndexedDB databases
    if ('indexedDB' in window && typeof indexedDB.databases === 'function') {
      const dbs = await indexedDB.databases();
      await Promise.allSettled(
        dbs.map(db => db.name
          ? new Promise<void>((resolve) => {
              const req = indexedDB.deleteDatabase(db.name!);
              req.onsuccess = () => resolve();
              req.onerror = () => resolve();
              req.onblocked = () => resolve();
            })
          : Promise.resolve()
        )
      );
    }

    // 2. Clear Cache API storage
    if ('caches' in window) {
      const keys = await caches.keys();
      await Promise.allSettled(keys.map(k => caches.delete(k)));
    }

    // 3. Clear sessionStorage except the auth token (don't log the user out)
    const tokenToKeep = sessionStorage.getItem('token');
    const userToKeep  = sessionStorage.getItem('user');
    sessionStorage.clear();
    if (tokenToKeep) sessionStorage.setItem('token', tokenToKeep);
    if (userToKeep)  sessionStorage.setItem('user', userToKeep);

  } catch (_) {
    // Non-fatal — ignore errors from restricted contexts
  }
})();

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
