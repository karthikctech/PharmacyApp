const API_BASE = '/api';

const MedicineApi = {
  async getAll(search) {
    const query = search ? `?search=${encodeURIComponent(search)}` : '';
    const res = await fetch(`${API_BASE}/medicines${query}`);
    if (!res.ok) throw new Error('Failed to load medicines');
    return res.json();
  },

  async create(payload) {
    const res = await fetch(`${API_BASE}/medicines`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });
    if (!res.ok) throw new Error('Failed to add medicine');
    return res.json();
  }
};

const SaleApi = {
  async record(payload) {
    const res = await fetch(`${API_BASE}/sales`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });
    if (!res.ok) {
      const body = await res.json().catch(() => ({}));
      throw new Error(body.message || 'Failed to record sale');
    }
    return res.json();
  }
};
