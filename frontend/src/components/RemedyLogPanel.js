import React from 'react';
import useCockpitStore from '../store/cockpitStore';

const RemedyLogPanel = () => {
  const remedyLog = useCockpitStore((state) => state.remedyLog);

  return (
    <section className="widget">
      <h3>Remedy Log</h3>
      <ul className="log-list">
        {remedyLog.map((item) => (
          <li key={item.id}>
            <strong>{item.date}:</strong> {item.entry}
          </li>
        ))}
      </ul>
    </section>
  );
};

export default RemedyLogPanel;
