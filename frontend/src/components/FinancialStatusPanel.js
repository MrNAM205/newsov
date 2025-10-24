import React from 'react';
import useCockpitStore from '../store/cockpitStore';

const FinancialStatusPanel = () => {
  const { balance, assets, flow } = useCockpitStore((state) => state.financialStatus);

  return (
    <section className="widget">
      <h3>Financial Status</h3>
      <div className="telemetry-item">
        <strong>Balance:</strong><span>{balance}</span>
      </div>
      <div className="telemetry-item">
        <strong>Assets:</strong><span>{assets}</span>
      </div>
      <div className="telemetry-item">
        <strong>Flow:</strong><span className={`flow-${flow?.toLowerCase()}`}>{flow}</span>
      </div>
    </section>
  );
};

export default FinancialStatusPanel;
