import { lazy, Suspense, useState } from "react";
import "./App.css";

const ResidentsPage = lazy(() => import("residentApp/ResidentsPage"));
const TranslationPage = lazy(() => import("translationApp/TranslationPage"));
const EventsPage = lazy(() => import("eventsApp/EventsPage"));

type Page = "residents" | "translation" | "events";

export default function App() {
  const [activePage, setActivePage] = useState<Page | null>(null);

  return (
    <div className="layout">
      <aside className="sidebar">
        <div className="sidebar-header">
          <span className="sidebar-logo">G</span>
          <span className="sidebar-title">Gio</span>
        </div>
        <nav className="sidebar-nav">
          <button
            className={`nav-item ${activePage === "residents" ? "nav-item--active" : ""}`}
            onClick={() => setActivePage("residents")}
          >
            <span className="nav-item-icon">👥</span>
            Residents
          </button>
          <button
            className={`nav-item ${activePage === "translation" ? "nav-item--active" : ""}`}
            onClick={() => setActivePage("translation")}
          >
            <span className="nav-item-icon">🌐</span>
            Translation
          </button>
          <button
            className={`nav-item ${activePage === "events" ? "nav-item--active" : ""}`}
            onClick={() => setActivePage("events")}
          >
            <span className="nav-item-icon">📅</span>
            Events
          </button>
        </nav>
      </aside>

      <main className="main">
        {activePage === null && (
          <div className="welcome">
            <h1>Welcome to Gio</h1>
            <p>Select an option from the menu to get started.</p>
          </div>
        )}
        {activePage === "residents" && (
          <Suspense fallback={<div className="loading">Loading…</div>}>
            <ResidentsPage />
          </Suspense>
        )}
        {activePage === "translation" && (
          <Suspense fallback={<div className="loading">Loading…</div>}>
            <TranslationPage />
          </Suspense>
        )}
        {activePage === "events" && (
          <Suspense fallback={<div className="loading">Loading…</div>}>
            <EventsPage />
          </Suspense>
        )}
      </main>
    </div>
  );
}
