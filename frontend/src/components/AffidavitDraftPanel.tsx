import { useState } from 'react';
import AffidavitExportPanel from './AffidavitExportPanel'; // Import the new component

interface AffidavitDraftPanelProps {
  remedyTriggers: Record<string, string>;
  instrumentFilename: string;
}

export default function AffidavitDraftPanel({ remedyTriggers, instrumentFilename }: AffidavitDraftPanelProps) {
  const [name, setName] = useState('');
  const [affidavit, setAffidavit] = useState('');
  const [isDrafting, setIsDrafting] = useState(false);

  const handleDraft = async () => {
    if (!name) return;
    setIsDrafting(true);
    const res = await fetch("/api/draft-affidavit", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        remedy_triggers: remedyTriggers,
        instrument_filename: instrumentFilename,
        declarant_name: name,
      }),
    });

    const result = await res.json();
    setAffidavit(result.affidavit);
    setIsDrafting(false);
  };

  return (
    <section className="widget">
      <h2>Affidavit Drafting Gateway</h2>
      <div className="widget-form">
        <p>Draft an affidavit based on the remedy triggers found in <strong>{instrumentFilename}</strong>.</p>
        <input value={name} onChange={(e) => setName(e.target.value)} placeholder="Enter your full legal name as declarant" />
        <button onClick={handleDraft} disabled={!name || isDrafting}>
          {isDrafting ? 'Drafting...' : 'Draft Affidavit'}
        </button>
      </div>
      {affidavit && (
        <div className="invocation-result">
          <h4>Generated Affidavit:</h4>
          <pre>{affidavit}</pre>
          {/* Render the export panel now that we have the affidavit text */}
          <AffidavitExportPanel affidavitText={affidavit} declarantName={name} />
        </div>
      )}
    </section>
  );
}