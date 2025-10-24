import React from 'react';
import useCockpitStore from '../store/cockpitStore';

const JurisdictionalOverlayPanel = () => {
  const { status, venue, lineage } = useCockpitStore((state) => state.jurisdictionalOverlay);

  return (
    <section className="widget">
      <h3>Jurisdictional Overlay</h3>
      <div className="telemetry-item">
        <strong>Status:</strong><span>{status}</span>
      </div>
      <div className="telemetry-item">
        <strong>Venue:</strong><span>{venue}</span>
      </div>
      <div className="telemetry-item">
        <strong>Lineage:</strong><span>{lineage}</span>
      </div>
    </section>
  );
};

export default JurisdictionalOverlayPanel;
