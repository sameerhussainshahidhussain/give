
document.addEventListener('DOMContentLoaded', () => {
  initSidebarToggle();
  initDashboardCharts();
  initTableSearches();
  initDashboardModalsAndActions();
  initAutoDismissAlerts();
});
function initAutoDismissAlerts() {
  setTimeout(() => {
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(alertEl => {
      alertEl.style.transition = 'opacity 0.4s ease, transform 0.4s ease';
      alertEl.style.opacity = '0';
      alertEl.style.transform = 'translateY(-8px)';
      setTimeout(() => {
        if (alertEl.parentNode) alertEl.remove();
      }, 400);
    });
  }, 1500);
}
function initSidebarToggle() {
  const toggleBtn = document.getElementById('sidebarToggle');
  const sidebar = document.querySelector('.dashboard-sidebar');
  let overlay = document.querySelector('.sidebar-overlay');

  if (!overlay && sidebar) {
    overlay = document.createElement('div');
    overlay.className = 'sidebar-overlay';
    document.body.appendChild(overlay);
  }

  if (toggleBtn && sidebar) {
    toggleBtn.addEventListener('click', () => {
      sidebar.classList.toggle('show');
      if (overlay) overlay.classList.toggle('active');
    });
  }

  if (overlay && sidebar) {
    overlay.addEventListener('click', () => {
      sidebar.classList.remove('show');
      overlay.classList.remove('active');
    });
  }
}
function showDashToast(message, type = 'success') {
  let toastContainer = document.getElementById('dashToastContainer');
  if (!toastContainer) {
    toastContainer = document.createElement('div');
    toastContainer.id = 'dashToastContainer';
    toastContainer.className = 'toast-container position-fixed top-0 end-0 p-3';
    toastContainer.style.zIndex = '9999';
    document.body.appendChild(toastContainer);
  }

  const toastId = 'dashToast-' + Date.now();
  const bgClass = type === 'success' ? 'bg-success text-white' : type === 'danger' ? 'bg-danger text-white' : 'bg-primary text-white';
  const icon = type === 'success' ? 'bi-check-circle-fill' : type === 'danger' ? 'bi-exclamation-triangle-fill' : 'bi-info-circle-fill';

  const toastHtml = `
    <div id="${toastId}" class="toast align-items-center ${bgClass} border-0 shadow-lg" role="alert" aria-live="assertive" aria-atomic="true">
      <div class="d-flex">
        <div class="toast-body d-flex align-items-center gap-2">
          <i class="bi ${icon} fs-5"></i>
          <div class="fw-medium">${message}</div>
        </div>
        <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
      </div>
    </div>
  `;

  toastContainer.insertAdjacentHTML('beforeend', toastHtml);
  const toastElement = document.getElementById(toastId);
  if (window.bootstrap && bootstrap.Toast) {
    const toast = new bootstrap.Toast(toastElement, { delay: 3500 });
    toast.show();
    toastElement.addEventListener('hidden.bs.toast', () => toastElement.remove());
  }
}
function initDashboardCharts() {
  if (typeof Chart === 'undefined') return;
  const adminTrendCanvas = document.getElementById('adminDonationChart');
  if (adminTrendCanvas) {
    new Chart(adminTrendCanvas, {
      type: 'line',
      data: {
        labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'],
        datasets: [{
          label: 'Donation Inflows ($)',
          data: [18500, 24000, 21000, 32000, 29000, 42000, 48000, 52000, 61000, 58000, 74000, 89500],
          borderColor: '#0f8a5f',
          backgroundColor: 'rgba(15, 138, 95, 0.1)',
          fill: true,
          tension: 0.4,
          pointRadius: 4,
          pointBackgroundColor: '#0f8a5f',
          pointHoverRadius: 6
        }, {
          label: 'Campaign Target ($)',
          data: [20000, 25000, 25000, 30000, 35000, 40000, 45000, 50000, 55000, 60000, 70000, 80000],
          borderColor: '#ff7a00',
          borderDash: [5, 5],
          backgroundColor: 'transparent',
          fill: false,
          tension: 0.4,
          pointRadius: 0
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: {
            position: 'top',
            labels: { usePointStyle: true, boxWidth: 8, font: { family: "'Plus Jakarta Sans', sans-serif", weight: '600' } }
          }
        },
        scales: {
          y: {
            beginAtZero: true,
            ticks: {
              callback: (val) => '$' + val.toLocaleString()
            },
            grid: { color: '#f1f5f9' }
          },
          x: {
            grid: { display: false }
          }
        }
      }
    });
  }
  const adminCausesCanvas = document.getElementById('adminCausesChart');
  if (adminCausesCanvas) {
    new Chart(adminCausesCanvas, {
      type: 'doughnut',
      data: {
        labels: ['Children Welfare', 'Education Support', 'Healthcare', 'Women Empowerment', 'Disabled Care', 'Community'],
        datasets: [{
          data: [35, 25, 18, 12, 6, 4],
          backgroundColor: [
            '#0f8a5f',
            '#ff7a00',
            '#0284c7',
            '#8b5cf6',
            '#ec4899',
            '#64748b'
          ],
          borderWidth: 2,
          borderColor: '#ffffff'
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: {
            position: 'bottom',
            labels: {
              boxWidth: 12,
              padding: 15,
              font: { family: "'Plus Jakarta Sans', sans-serif", size: 12 }
            }
          }
        },
        cutout: '68%'
      }
    });
  }
  const userDonationCanvas = document.getElementById('userDonationChart');
  if (userDonationCanvas) {
    new Chart(userDonationCanvas, {
      type: 'bar',
      data: {
        labels: ['Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov'],
        datasets: [{
          label: 'My Contributions ($)',
          data: [150, 300, 200, 450, 250, 500],
          backgroundColor: '#0f8a5f',
          borderRadius: 8
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false }
        },
        scales: {
          y: {
            beginAtZero: true,
            ticks: { callback: (val) => '$' + val },
            grid: { color: '#f1f5f9' }
          },
          x: {
            grid: { display: false }
          }
        }
      }
    });
  }
}
function initTableSearches() {
  const tableSearchInputs = document.querySelectorAll('.table-search-input');
  tableSearchInputs.forEach(input => {
    const targetTableId = input.getAttribute('data-table');
    const table = document.getElementById(targetTableId);
    if (!table) return;

    input.addEventListener('input', (e) => {
      const query = e.target.value.toLowerCase().trim();
      const rows = table.querySelectorAll('tbody tr');

      rows.forEach(row => {
        const text = row.textContent.toLowerCase();
        if (text.includes(query)) {
          row.style.display = '';
        } else {
          row.style.display = 'none';
        }
      });
    });
  });
}
function initDashboardModalsAndActions() {
  const actionForms = document.querySelectorAll('.dash-action-form');
  actionForms.forEach(form => {
    form.addEventListener('submit', (e) => {
      e.preventDefault();
      const successMsg = form.getAttribute('data-success-msg') || 'Action completed successfully!';
      const modalElement = form.closest('.modal');
      if (modalElement && window.bootstrap) {
        const modalInstance = bootstrap.Modal.getInstance(modalElement);
        if (modalInstance) modalInstance.hide();
      }

      showDashToast(successMsg, 'success');
      form.reset();
    });
  });
  const deleteBtns = document.querySelectorAll('.btn-delete-action');
  deleteBtns.forEach(btn => {
    btn.addEventListener('click', (e) => {
      e.preventDefault();
      const itemTitle = btn.getAttribute('data-item-title') || 'this item';
      if (confirm(`Are you sure you want to delete ${itemTitle}? This action can be undone by admin.`)) {
        const row = btn.closest('tr') || btn.closest('.dash-item-card');
        if (row) {
          row.style.opacity = '0.3';
          setTimeout(() => {
            row.remove();
            showDashToast(`Successfully deleted ${itemTitle}`, 'success');
          }, 300);
        }
      }
    });
  });
  const expressBtns = document.querySelectorAll('.btn-express-interest');
  expressBtns.forEach(btn => {
    btn.addEventListener('click', () => {
      btn.innerHTML = '<i class="bi bi-check-circle-fill me-1"></i> Registered';
      btn.classList.remove('btn-outline-primary', 'btn-primary-custom');
      btn.classList.add('btn-success');
      btn.disabled = true;
      showDashToast('Your interest has been registered! Programme details have been sent to your email.');
    });
  });
}

