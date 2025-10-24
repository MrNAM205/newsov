import React from 'react';
import { useTelemetryStore } from '../state/telemetryStore';

interface LedgerEntry {
  description: string;
}

export default function TrustLedgerPanel() {
  const { trustLedger } = useTelemetryStore();

  return (
    <section className="widget">
      <h2>Trust Ledger</h2>
      <ul className="log-list">
        {trustLedger.map((entry: LedgerEntry, i: number) => (
          <li key={i}>{entry.description}</li>
        ))}
      </ul>
    </section>
  );
}
