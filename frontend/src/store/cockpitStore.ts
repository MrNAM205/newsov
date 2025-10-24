import { create } from 'zustand';

interface FinancialStatus {
  balance: string;
  assets: string;
  flow: string;
}

interface RemedyLogEntry {
  id: number;
  date: string;
  entry: string;
}

interface JurisdictionalOverlay {
  status: string;
  venue: string;
  lineage: string;
}

interface CockpitState {
  financialStatus: FinancialStatus;
  remedyLog: RemedyLogEntry[];
  jurisdictionalOverlay: JurisdictionalOverlay;
}

const useCockpitStore = create<CockpitState>((set) => ({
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
