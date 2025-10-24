import { create } from 'zustand';

const useCockpitStore = create((set) => ({
  financialStatus: {
    balance: '1,250.00 USD',
    assets: 'Silver, Land Patent',
    flow: 'Positive',
  },
  remedyLog: [
    { id: 1, date: '2025-10-23', entry: 'Affidavit of Truth served.' },
    { id: 2, date: '2025-10-21', entry: 'Notice of Default sent.' },
  ],
  jurisdictionalOverlay: {
    status: 'State National',
    venue: 'Common Law',
    lineage: 'Declaration of Status',
  },
}));

export default useCockpitStore;
