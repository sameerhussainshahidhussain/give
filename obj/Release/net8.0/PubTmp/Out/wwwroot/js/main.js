
document.addEventListener('DOMContentLoaded', () => {
  initNavbar();
  initDonationCalculator();
  initGalleryFilter();
  initProgrammesFilter();
  initNgoDirectoryFilter();
  initFormValidations();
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
function showToast(message, type = 'success') {
  let toastContainer = document.getElementById('toastContainer');
  if (!toastContainer) {
    toastContainer = document.createElement('div');
    toastContainer.id = 'toastContainer';
    toastContainer.className = 'toast-container position-fixed top-0 end-0 p-3';
    toastContainer.style.zIndex = '9999';
    document.body.appendChild(toastContainer);
  }

  const toastId = 'toast-' + Date.now();
  const bgClass = type === 'success' ? 'bg-success text-white' : type === 'danger' ? 'bg-danger text-white' : 'bg-primary text-white';
  const icon = type === 'success' ? 'bi-check-circle-fill' : type === 'danger' ? 'bi-exclamation-triangle-fill' : 'bi-info-circle-fill';

  const toastHtml = `
    <div id="${toastId}" class="toast align-items-center ${bgClass} border-0 shadow-lg" role="alert" aria-live="assertive" aria-atomic="true">
      <div class="d-flex">
        <div class="toast-body d-flex align-items-center gap-2">
          <i class="bi ${icon} fs-5"></i>
          <div>${message}</div>
        </div>
        <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
      </div>
    </div>
  `;

  toastContainer.insertAdjacentHTML('beforeend', toastHtml);
  const toastElement = document.getElementById(toastId);
  if (window.bootstrap && bootstrap.Toast) {
    const toast = new bootstrap.Toast(toastElement, { delay: 4000 });
    toast.show();
    toastElement.addEventListener('hidden.bs.toast', () => toastElement.remove());
  }
}
function initNavbar() {
  const navbar = document.querySelector('.navbar-main');
  if (navbar) {
    window.addEventListener('scroll', () => {
      if (window.scrollY > 40) {
        navbar.classList.add('shadow');
      } else {
        navbar.classList.remove('shadow');
      }
    });
  }
  document.querySelectorAll('.navbar-nav .nav-link').forEach(link => {
    link.addEventListener('click', function () {
      document.querySelectorAll('.navbar-nav .nav-link').forEach(l => {
        l.classList.remove('active', 'text-success', 'fw-bold');
      });
      this.classList.add('active', 'text-success', 'fw-bold');
    });
  });
}
function initDonationCalculator() {
  const presetBtns = document.querySelectorAll('.donation-preset-btn');
  const customAmountInput = document.getElementById('customAmountInput');
  const summaryAmount = document.getElementById('summaryAmount');
  const summaryCause = document.getElementById('summaryCause');
  const summaryTotal = document.getElementById('summaryTotal');
  const causeSelect = document.getElementById('causeSelect');
  const donationForm = document.getElementById('donationForm');
  const paymentMethods = document.querySelectorAll('input[name="paymentMethod"]');
  const summaryPayment = document.getElementById('summaryPayment');

  if (!summaryAmount) return;

  function updateAmount(val) {
    const num = parseFloat(val) || 0;
    summaryAmount.textContent = '$' + num.toLocaleString();
    if (summaryTotal) {
      summaryTotal.textContent = '$' + num.toLocaleString();
    }
  }

  presetBtns.forEach(btn => {
    btn.addEventListener('click', (e) => {
      e.preventDefault();
      presetBtns.forEach(b => b.classList.remove('active'));
      btn.classList.add('active');
      const amount = btn.getAttribute('data-amount');
      if (customAmountInput) customAmountInput.value = amount;
      updateAmount(amount);
    });
  });

  if (customAmountInput) {
    customAmountInput.addEventListener('input', (e) => {
      presetBtns.forEach(b => b.classList.remove('active'));
      presetBtns.forEach(b => {
        if (b.getAttribute('data-amount') === e.target.value) {
          b.classList.add('active');
        }
      });
      updateAmount(e.target.value);
    });
  }

  if (causeSelect && summaryCause) {
    try {
      const urlParams = new URLSearchParams(window.location.search);
      const paramCause = urlParams.get('cause');
      if (paramCause) {
        for (let i = 0; i < causeSelect.options.length; i++) {
          if (causeSelect.options[i].text.toLowerCase().includes(paramCause.toLowerCase()) ||
              causeSelect.options[i].value.toLowerCase().includes(paramCause.toLowerCase())) {
            causeSelect.selectedIndex = i;
            summaryCause.textContent = causeSelect.options[i].text;
            break;
          }
        }
      }
    } catch (e) {}

    causeSelect.addEventListener('change', () => {
      summaryCause.textContent = causeSelect.options[causeSelect.selectedIndex].text;
    });
  }

  if (paymentMethods && summaryPayment) {
    paymentMethods.forEach(pm => {
      pm.addEventListener('change', () => {
        summaryPayment.textContent = pm.value;
      });
    });
  }

  if (donationForm) {
    donationForm.addEventListener('submit', (e) => {
      e.preventDefault();
      if (!donationForm.checkValidity()) {
        e.stopPropagation();
        donationForm.classList.add('was-validated');
        return;
      }

      const modalElement = document.getElementById('donationConfirmModal');
      if (modalElement && window.bootstrap) {
        const modal = new bootstrap.Modal(modalElement);
        const donorName = document.getElementById('donorName')?.value || 'Kind Donor';
        const modalDonorName = document.getElementById('modalDonorName');
        const modalDonorAmount = document.getElementById('modalDonorAmount');
        const modalDonorCause = document.getElementById('modalDonorCause');

        if (modalDonorName) modalDonorName.textContent = donorName;
        if (modalDonorAmount) modalDonorAmount.textContent = summaryAmount.textContent;
        if (modalDonorCause) modalDonorCause.textContent = summaryCause ? summaryCause.textContent : 'General Welfare';

        modal.show();
      } else {
        showToast('Thank you for your generous donation pledge! A receipt will be sent to your email.');
      }
    });
  }
}
function initGalleryFilter() {
  const filterBtns = document.querySelectorAll('.gallery-filter-btn');
  const galleryItems = document.querySelectorAll('.gallery-grid-item');

  if (!filterBtns.length || !galleryItems.length) return;

  filterBtns.forEach(btn => {
    btn.addEventListener('click', () => {
      filterBtns.forEach(b => b.classList.remove('active'));
      btn.classList.add('active');
      const category = btn.getAttribute('data-filter');

      galleryItems.forEach(item => {
        if (category === 'all' || item.getAttribute('data-category') === category) {
          item.style.display = 'block';
          item.classList.add('animate__animated', 'animate__fadeIn');
        } else {
          item.style.display = 'none';
        }
      });
    });
  });
}
function initProgrammesFilter() {
  const filterBtns = document.querySelectorAll('.programme-filter-btn');
  const programmeItems = document.querySelectorAll('.programme-card-item');
  const searchInput = document.getElementById('programmeSearchInput');

  if (!programmeItems.length) return;

  let activeCategory = 'all';
  let searchTerm = '';

  function filterCards() {
    programmeItems.forEach(card => {
      const cardCategory = card.getAttribute('data-category') || '';
      const cardTitle = card.querySelector('.programme-title')?.textContent.toLowerCase() || '';
      const cardDesc = card.querySelector('.programme-desc')?.textContent.toLowerCase() || '';

      const matchCategory = activeCategory === 'all' || cardCategory === activeCategory;
      const matchSearch = !searchTerm || cardTitle.includes(searchTerm) || cardDesc.includes(searchTerm);

      if (matchCategory && matchSearch) {
        card.style.display = 'block';
      } else {
        card.style.display = 'none';
      }
    });
  }

  filterBtns.forEach(btn => {
    btn.addEventListener('click', () => {
      filterBtns.forEach(b => b.classList.remove('active'));
      btn.classList.add('active');
      activeCategory = btn.getAttribute('data-filter');
      filterCards();
    });
  });

  if (searchInput) {
    searchInput.addEventListener('input', (e) => {
      searchTerm = e.target.value.toLowerCase().trim();
      filterCards();
    });
  }
}
function initNgoDirectoryFilter() {
  const filterBtns = document.querySelectorAll('.ngo-filter-btn');
  const ngoCards = document.querySelectorAll('.ngo-card-item');
  const searchInput = document.getElementById('ngoSearchInput');

  if (!ngoCards.length) return;

  let activeCategory = 'all';
  let searchTerm = '';

  function filterNgos() {
    ngoCards.forEach(card => {
      const cardCategory = card.getAttribute('data-category') || '';
      const cardName = card.querySelector('.ngo-name')?.textContent.toLowerCase() || '';
      const cardDesc = card.querySelector('.ngo-desc')?.textContent.toLowerCase() || '';

      const matchCategory = activeCategory === 'all' || cardCategory === activeCategory;
      const matchSearch = !searchTerm || cardName.includes(searchTerm) || cardDesc.includes(searchTerm);

      if (matchCategory && matchSearch) {
        card.style.display = 'block';
      } else {
        card.style.display = 'none';
      }
    });
  }

  filterBtns.forEach(btn => {
    btn.addEventListener('click', () => {
      filterBtns.forEach(b => b.classList.remove('active'));
      btn.classList.add('active');
      activeCategory = btn.getAttribute('data-filter');
      filterNgos();
    });
  });

  if (searchInput) {
    searchInput.addEventListener('input', (e) => {
      searchTerm = e.target.value.toLowerCase().trim();
      filterNgos();
    });
  }
}
function initFormValidations() {
  const forms = document.querySelectorAll('.needs-validation');
  forms.forEach(form => {
    form.addEventListener('submit', (event) => {
      if (!form.checkValidity()) {
        event.preventDefault();
        event.stopPropagation();
      } else {
        if (form.id === 'contactForm') {
          event.preventDefault();
          showToast('Thank you! Your message has been sent successfully. Our team will contact you shortly.');
          form.reset();
          form.classList.remove('was-validated');
          return;
        }
        if (form.id === 'newsletterForm') {
          event.preventDefault();
          showToast('Thank you for subscribing to Give-AID monthly newsletters!');
          form.reset();
          form.classList.remove('was-validated');
          return;
        }
        if (form.id === 'helpQueryForm') {
          event.preventDefault();
          showToast('Your inquiry has been submitted! Support Ticket #GA-9824 created.');
          form.reset();
          form.classList.remove('was-validated');
          return;
        }
        if (form.id === 'registerForm') {
          event.preventDefault();
          showToast('Account registration successful! Redirecting to User Dashboard...');
          setTimeout(() => {
            window.location.href = 'user/dashboard.html';
          }, 1500);
          return;
        }
        if (form.id === 'loginForm') {
          event.preventDefault();
          const email = document.getElementById('loginEmail')?.value || '';
          showToast('Login successful! Redirecting...');
          setTimeout(() => {
            if (email.includes('admin')) {
              window.location.href = 'admin/dashboard.html';
            } else {
              window.location.href = 'user/dashboard.html';
            }
          }, 1200);
          return;
        }
      }
      form.classList.add('was-validated');
    }, false);
  });
}

