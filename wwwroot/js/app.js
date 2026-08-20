const tbody = document.getElementById('medicineTableBody');
const emptyState = document.getElementById('emptyState');
const searchBox = document.getElementById('searchBox');

const addMedicineModal = document.getElementById('addMedicineModal');
const addMedicineBtn = document.getElementById('addMedicineBtn');
const cancelAddBtn = document.getElementById('cancelAddBtn');
const addMedicineForm = document.getElementById('addMedicineForm');

const sellModal = document.getElementById('sellModal');
const cancelSellBtn = document.getElementById('cancelSellBtn');
const sellForm = document.getElementById('sellForm');
const sellMedicineName = document.getElementById('sellMedicineName');

let searchTimer = null;

async function loadMedicines() {
  try {
    const medicines = await MedicineApi.getAll(searchBox.value.trim());
    Render.medicineTable(medicines, tbody, emptyState);
  } catch (err) {
    alert(err.message);
  }
}

searchBox.addEventListener('input', () => {
  clearTimeout(searchTimer);
  searchTimer = setTimeout(loadMedicines, 300);
});

addMedicineBtn.addEventListener('click', () => {
  addMedicineForm.reset();
  addMedicineModal.hidden = false;
});

cancelAddBtn.addEventListener('click', () => {
  addMedicineModal.hidden = true;
});

addMedicineForm.addEventListener('submit', async (e) => {
  e.preventDefault();
  const formData = new FormData(addMedicineForm);

  const payload = {
    fullName: formData.get('fullName'),
    notes: formData.get('notes'),
    expiryDate: formData.get('expiryDate'),
    quantity: Number(formData.get('quantity')),
    price: Number(formData.get('price')),
    brand: formData.get('brand')
  };

  try {
    await MedicineApi.create(payload);
    addMedicineModal.hidden = true;
    await loadMedicines();
  } catch (err) {
    alert(err.message);
  }
});

tbody.addEventListener('click', (e) => {
  if (!e.target.classList.contains('sell-btn')) return;

  const id = e.target.getAttribute('data-id');
  const name = e.target.getAttribute('data-name');

  sellForm.reset();
  sellForm.medicineId.value = id;
  sellMedicineName.textContent = name;
  sellModal.hidden = false;
});

cancelSellBtn.addEventListener('click', () => {
  sellModal.hidden = true;
});

sellForm.addEventListener('submit', async (e) => {
  e.preventDefault();
  const formData = new FormData(sellForm);

  const payload = {
    medicineId: Number(formData.get('medicineId')),
    quantitySold: Number(formData.get('quantitySold'))
  };

  try {
    await SaleApi.record(payload);
    sellModal.hidden = true;
    await loadMedicines();
  } catch (err) {
    alert(err.message);
  }
});

loadMedicines();
