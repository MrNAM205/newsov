import React from 'react';
import './App.css';
import RemedyLogPanel from './components/RemedyLogPanel';
import InstrumentUploadPanel from './components/InstrumentUploadPanel';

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
          <RemedyLogPanel />
          <InstrumentUploadPanel />
        </div>
      </main>
    </div>
  );
}

export default App;