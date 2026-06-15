(function () {
    'use strict';

    const root = document.querySelector('.temple-details');
    if (!root) return;

    const cfg = window.templePageConfig || {};
    const templeId = cfg.templeId;
    let selectedDate = cfg.selectedDate;
    let crowdChart = null;
    let activeTimeFrame = '1M';

    const datePicker = document.getElementById('visitDatePicker');
    const headcountDisplay = document.getElementById('headcountDisplay');
    const chartCanvas = document.getElementById('crowdChart');

    async function fetchHeadcount(date) {
        const res = await fetch(`/api/crowd/${templeId}/headcount?date=${encodeURIComponent(date)}`);
        if (!res.ok) {
            headcountDisplay.className = 'alert alert-warning mt-3 mb-0';
            headcountDisplay.textContent = 'Unable to load crowd data. Please try again.';
            headcountDisplay.classList.remove('d-none');
            return;
        }
        const data = await res.json();
        headcountDisplay.className = `alert mt-3 mb-0 ${data.highTraffic ? 'alert-danger' : 'alert-success'}`;
        headcountDisplay.textContent = data.displayMessage;
        headcountDisplay.classList.remove('d-none');
    }

    async function fetchChart(timeFrame) {
        const res = await fetch(`/api/crowd/${templeId}/chart?timeFrame=${encodeURIComponent(timeFrame)}`);
        if (!res.ok) return null;
        return res.json();
    }

    function renderChart(payload) {
        if (!chartCanvas || !payload?.points) return;

        const labels = payload.points.map(p => p.label);
        const values = payload.points.map(p => p.displayValue);
        const masked = payload.points.map(p => p.isMasked);

        if (crowdChart) {
            crowdChart.destroy();
        }

        crowdChart = new Chart(chartCanvas, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [{
                    label: 'Visitors (privacy-adjusted)',
                    data: values,
                    borderColor: '#0d6efd',
                    backgroundColor: 'rgba(13, 110, 253, 0.1)',
                    fill: true,
                    tension: 0.35,
                    pointRadius: ctx => masked[ctx.dataIndex] ? 3 : 4,
                    pointBackgroundColor: ctx => masked[ctx.dataIndex] ? '#adb5bd' : '#0d6efd'
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: true,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        callbacks: {
                            label: ctx => {
                                const idx = ctx.dataIndex;
                                if (masked[idx]) return ' Below privacy threshold (masked)';
                                return ` ${ctx.parsed.y} visitors`;
                            }
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        title: { display: true, text: 'Aggregate visitors' }
                    }
                }
            }
        });
    }

    async function refreshChart() {
        const data = await fetchChart(activeTimeFrame);
        if (data) renderChart(data);
    }

    async function refreshUserBookingState() {
        if (!cfg.isAuthenticated) return;

        const res = await fetch(`/Temples/MyBooking?templeId=${templeId}&date=${encodeURIComponent(selectedDate)}`);
        if (!res.ok) return;
        const data = await res.json();

        cfg.hasExistingBooking = data.hasExistingBooking;
        cfg.bookingId = data.bookingId ?? null;
        cfg.headCount = data.headCount ?? 1;

        const existingIdInput = document.getElementById('existingBookingId');
        const headInput = document.getElementById('headCountInput');
        const btnVisiting = document.getElementById('btnVisiting');
        const modalTitle = document.getElementById('bookingModalLabel');
        const btnSave = document.getElementById('btnSaveBooking');
        const btnCancel = document.getElementById('btnCancelBooking');

        if (existingIdInput) existingIdInput.value = data.bookingId || '';
        if (headInput && data.hasExistingBooking) headInput.value = data.headCount;

        if (btnVisiting) {
            btnVisiting.textContent = data.hasExistingBooking ? 'View / Edit My Visit' : "I'm Visiting";
        }
        if (modalTitle) {
            modalTitle.textContent = data.hasExistingBooking ? 'Update your visit' : 'Register your visit';
        }
        if (btnSave) {
            btnSave.textContent = data.hasExistingBooking ? 'Update entry' : 'Submit';
        }
        if (btnCancel) {
            btnCancel.classList.toggle('d-none', !data.hasExistingBooking);
        }
    }

    function syncBookingDate() {
        const bookingDate = document.getElementById('bookingVisitDate');
        if (bookingDate) bookingDate.value = selectedDate;
    }

    if (datePicker) {
        datePicker.addEventListener('change', async function () {
            selectedDate = datePicker.value;
            syncBookingDate();
            await fetchHeadcount(selectedDate);
            await refreshUserBookingState();
        });
    }

    document.querySelectorAll('[data-timeframe]').forEach(btn => {
        btn.addEventListener('click', async function () {
            document.querySelectorAll('[data-timeframe]').forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
            activeTimeFrame = btn.getAttribute('data-timeframe');
            await refreshChart();
        });
    });

    const btnVisiting = document.getElementById('btnVisiting');
    const bookingModalEl = document.getElementById('bookingModal');
    if (btnVisiting && bookingModalEl) {
        const modal = new bootstrap.Modal(bookingModalEl);
        btnVisiting.addEventListener('click', () => {
            syncBookingDate();
            modal.show();
        });
    }

    const btnSave = document.getElementById('btnSaveBooking');
    const bookingAlert = document.getElementById('bookingAlert');

    function showBookingAlert(message, isError) {
        if (!bookingAlert) return;
        bookingAlert.textContent = message;
        bookingAlert.className = `alert ${isError ? 'alert-danger' : 'alert-success'}`;
        bookingAlert.classList.remove('d-none');
    }

    if (btnSave) {
        btnSave.addEventListener('click', async function () {
            const form = document.getElementById('bookingForm');
            const formData = new FormData(form);
            const res = await fetch('/Temples/SaveBooking', {
                method: 'POST',
                body: formData
            });
            const data = await res.json().catch(() => ({}));
            if (!res.ok) {
                showBookingAlert(data.error || data.title || 'Validation failed.', true);
                return;
            }
            showBookingAlert(data.isUpdate ? 'Visit updated successfully.' : 'Visit registered successfully.', false);
            await refreshUserBookingState();
            await fetchHeadcount(selectedDate);
            await refreshChart();
        });
    }

    const btnCancelBooking = document.getElementById('btnCancelBooking');
    if (btnCancelBooking) {
        btnCancelBooking.addEventListener('click', async function () {
            const bookingId = document.getElementById('existingBookingId')?.value;
            if (!bookingId) return;
            if (!confirm('Cancel your visit registration for this date?')) return;

            const token = document.querySelector('#bookingForm input[name="__RequestVerificationToken"]')?.value;
            const body = new FormData();
            body.append('bookingId', bookingId);
            body.append('__RequestVerificationToken', token);

            const res = await fetch('/Temples/CancelBooking', { method: 'POST', body: body });
            const data = await res.json().catch(() => ({}));
            if (!res.ok) {
                showBookingAlert(data.error || 'Could not cancel booking.', true);
                return;
            }
            showBookingAlert('Visit cancelled.', false);
            cfg.hasExistingBooking = false;
            document.getElementById('headCountInput').value = 1;
            await refreshUserBookingState();
            await fetchHeadcount(selectedDate);
            await refreshChart();
            bootstrap.Modal.getInstance(bookingModalEl)?.hide();
        });
    }

    fetchHeadcount(selectedDate);
    refreshChart();
})();
