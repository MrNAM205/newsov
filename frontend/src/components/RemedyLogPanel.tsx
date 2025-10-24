import { useEffect, useState } from 'react';
import { useRemedyStore } from '../state/remedyStore';

export default function RemedyLogPanel() {
  const { entries, fetchEntries, addEntry } = useRemedyStore();
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');

  useEffect(() => {
    fetchEntries();
  }, [fetchEntries]);

  const handleSubmit = () => {
    if (!title || !description) return; // Basic validation
    const timestamp = new Date().toISOString();
    addEntry({ title, description, timestamp });
    setTitle('');
    setDescription('');
  };

  return (
    <section className="widget">
      <h2>Remedy Log</h2>
      <ul className="log-list">
        {entries.map((entry, i) => (
          <li key={i}>
            <strong>{entry.title}</strong> — {entry.description} <em>({new Date(entry.timestamp).toLocaleString()})</em>
          </li>
        ))}
      </ul>
      <div className="widget-form">
        <input value={title} onChange={(e) => setTitle(e.target.value)} placeholder="Title" />
        <textarea value={description} onChange={(e) => setDescription(e.target.value)} placeholder="Description" />
        <button onClick={handleSubmit}>Add Entry</button>
      </div>
    </section>
  );
}