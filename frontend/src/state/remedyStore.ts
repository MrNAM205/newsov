import { create } from 'zustand';
import { RemedyEntry } from '../types/remedy';

interface RemedyState {
  entries: RemedyEntry[];
  fetchEntries: () => Promise<void>;
  addEntry: (entry: RemedyEntry) => Promise<void>;
}

export const useRemedyStore = create<RemedyState>((set) => ({
  entries: [],
  fetchEntries: async () => {
    const res = await fetch('/api/remedy-log');
    const data = await res.json();
    set({ entries: data });
  },
  addEntry: async (entry) => {
    await fetch('/api/remedy-log', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(entry),
    });
    set((state) => ({ entries: [...state.entries, entry] }));
  },
}));
