import React from 'react';
import './App.css';
import FinancialStatusPanel from './components/FinancialStatusPanel';
import RemedyLogPanel from './components/RemedyLogPanel';
import JurisdictionalOverlayPanel from './components/JurisdictionalOverlayPanel';

function App() {
  return (
    <div className="cockpit">
      <nav className="navbar">
        <h1>Sovereign Financial Cockpit</h1>
      </nav>
      <main className="main-content">
        <header className="main-header">
          <h2>Telemetry Dashboard</h2>
        </header>
        <div className="widget-grid">
          <FinancialStatusPanel />
          <RemedyLogPanel />
          <JurisdictionalOverlayPanel />
        </div>
      </main>
    </div>
  );
}

export default App;
