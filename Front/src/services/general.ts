const BASE = import.meta.env.VITE_API_URL;
console.log(import.meta.env.BASE_URL);
export async function getGenericData<T>(path: string): Promise<T> {
    const res = await fetch(`${BASE}${path}`);
    if (!res.ok) throw new Error(`Error ${res.status}`);
    return res.json();
}