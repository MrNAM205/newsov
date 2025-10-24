import { create } from 'zustand';

// Define interfaces for our state
interface LedgerEntry {
  description: string;
  // Future properties can be added here
}

interface TelemetryState {
  affidavitQueue: any[]; // Placeholder type
  publicRecordSync: boolean;
  trustLedger: LedgerEntry[];
  updateAffidavitQueue: (data: any[]) => void;
  togglePublicRecordSync: () => void;
  updateTrustLedger: (data: LedgerEntry[]) => void;
}

export const useTelemetryStore = create<TelemetryState>((set) => ({
  affidavitQueue: [],
  publicRecordSync: false,
  trustLedger: [
    { description: 'Initial Trust Corpus Deposit' },
    { description: 'Asset Transfer Confirmation' },
  ], // Adding initial mock data
  updateAffidavitQueue: (data) => set({ affidavitQueue: data }),
  togglePublicRecordSync: () => set((state) => ({ publicRecordSync: !state.publicRecordSync })),
  updateTrustLedger: (data) => set({ trustLedger: data }),
}));
