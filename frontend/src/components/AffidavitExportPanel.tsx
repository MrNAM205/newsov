import { useState } from 'react';

interface AffidavitExportPanelProps {
  affidavitText: string;
  declarantName: string;
}

export default function AffidavitExportPanel({ affidavitText, declarantName }: AffidavitExportPanelProps) {
  const [filename, setFilename] = useState('');
  const [isExporting, setIsExporting] = useState(false);

  const handleExport = async () => {
    setIsExporting(true);
    const res = await fetch("/api/export-affidavit", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ affidavit_text: affidavitText, declarant_name: declarantName }),
    });
    const result = await res.json();
    setFilename(result.filename);
    setIsExporting(false);
  };

  return (
    <div className="widget-form">
      <hr />
      <h4>Export & Notarize</h4>
      <p>Generate a PDF of this affidavit for signing and submission.</p>
      <button onClick={handleExport} disabled={isExporting}>
        {isExporting ? 'Generating PDF...' : 'Generate PDF'}
      </button>
      {filename && (
        <a href={`/api/download-affidavit/${filename}`} download>
          <button className="download-button">Download: {filename}</button>
        </a>
      )}
    </div>
  );
}
