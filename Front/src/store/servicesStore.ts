import { create } from 'zustand'
import { Service } from './interfaces/storeInterfaces';
import { getGenericData } from '../services/general';

interface ServiceStore {
    services: Array<Service>,
    isLoading: boolean,
    errors: string | null,
    fetchServices: () => Promise<void>,
};

export const useServiceStore = create<ServiceStore>((set) => ({
    services: [],
    isLoading: true,
    errors: null,
    fetchServices: async () => {
        set({ isLoading: true, errors: null });
        try {
            const services = await getGenericData<Service[]>("/services");
            set({ services, isLoading: false });
        } catch (e) {
            set({ errors: (e as Error).message, isLoading: false });
        }
    },
}));