const Render = {
  medicineTable(medicines, tbody, emptyState) {
    tbody.innerHTML = '';

    if (!medicines || medicines.length === 0) {
      emptyState.hidden = false;
      return;
    }
    emptyState.hidden = true;

    medicines.forEach(m => {
      const row = document.createElement('tr');

      if (m.isExpiringSoon) {
        row.classList.add('row-expiring');
      }
      if (m.isLowStock) {
        row.classList.add('row-low-stock');
      }

      row.innerHTML = `
        <td>${escapeHtml(m.fullName)}</td>
        <td>${formatDate(m.expiryDate)}</td>
        <td>${m.quantity}</td>
        <td>₹${Number(m.price).toFixed(2)}</td>
        <td>${escapeHtml(m.brand)}</td>
        <td><button class="sell-btn" data-id="${m.id}" data-name="${escapeHtml(m.fullName)}">Sell</button></td>
      `;

      tbody.appendChild(row);
    });
  }
};

function formatDate(dateStr) {
  const d = new Date(dateStr);
  return d.toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' });
}

function escapeHtml(str) {
  const div = document.createElement('div');
  div.textContent = str;
  return div.innerHTML;
}
