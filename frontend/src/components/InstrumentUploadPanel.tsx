import { useState } from 'react';
import AffidavitDraftPanel from './AffidavitDraftPanel'; // Import the new component

// Define the structure of the API response
interface UploadResult {
  status: string;
  filename: string;
  timestamp: string;
  remedy_triggers: Record<string, string>;
  annotation: string;
}

export default function InstrumentUploadPanel() {
  const [file, setFile] = useState<File | null>(null);
  const [result, setResult] = useState<UploadResult | null>(null);
  const [isUploading, setIsUploading] = useState(false);

  const handleUpload = async () => {
    if (!file) return;
    setIsUploading(true);
    setResult(null);

    const formData = new FormData();
    formData.append("file", file);

    const res = await fetch("/api/upload-instrument", {
      method: "POST",
      body: formData,
    });

    const uploadResult: UploadResult = await res.json();
    setResult(uploadResult);
    setIsUploading(false);
  };

  const hasTriggers = result && Object.keys(result.remedy_triggers).length > 0;

  return (
    <>
      <section className="widget">
        <h2>Sovereign Invocation Gateway</h2>
        <div className="widget-form">
          <input type="file" onChange={(e) => setFile(e.target.files?.[0] || null)} disabled={isUploading} />
          <button onClick={handleUpload} disabled={!file || isUploading}>
            {isUploading ? 'Invoking...' : 'Invoke with Instrument'}
          </button>
        </div>
        {result && (
          <div className="invocation-result">
            <h4>Invocation Analysis:</h4>
            <p><strong>File:</strong> {result.filename}</p>
            <p><strong>Annotation:</strong> {result.annotation}</p>
            {hasTriggers && (
              <div>
                <strong>Remedy Triggers Found:</strong>
                <ul className="log-list">
                  {Object.entries(result.remedy_triggers).map(([k, v]) => (
                    <li key={k}>• {k} → {v}</li>
                  ))}
                </ul>
              </div>
            )}
          </div>
        )}
      </section>
      {hasTriggers && result && (
        <AffidavitDraftPanel
          remedyTriggers={result.remedy_triggers}
          instrumentFilename={result.filename}
        />
      )}
    </>
  );
}
