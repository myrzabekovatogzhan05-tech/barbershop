let selectedMaster = null;
let selectedService = null;
let selectedDate = null;
let selectedTime = null;

document.addEventListener('DOMContentLoaded', async () => {
    // Set minimum date to today
    const dateInput = document.getElementById('bookingDate');
    if (dateInput) {
        const today = new Date().toISOString().split('T')[0];
        dateInput.min = today;
    }

    // Check URL parameters
    const urlParams = new URLSearchParams(window.location.search);
    const masterIdParam = urlParams.get('masterId');
    const serviceIdParam = urlParams.get('serviceId');

    // Load masters
    await loadMasters();
    
    // Pre-select master if provided
    if (masterIdParam) {
        setTimeout(() => {
            const masterCard = document.querySelector(`[data-master-id="${masterIdParam}"]`);
            if (masterCard) {
                masterCard.click();
                
                // Pre-select service if provided
                if (serviceIdParam) {
                    setTimeout(() => {
                        const serviceCard = document.querySelector(`[data-service-id="${serviceIdParam}"]`);
                        if (serviceCard) {
                            serviceCard.click();
                        }
                    }, 500);
                }
            }
        }, 500);
    }
});

async function loadMasters() {
    try {
        const masters = await api.getMasters();
        const mastersSelection = document.getElementById('mastersSelection');
        
        if (mastersSelection) {
            mastersSelection.innerHTML = masters.map(master => `
                <div class="master-select-card" data-master-id="${master.id}" onclick="selectMaster(${master.id}, '${master.firstName} ${master.lastName}')">
                    ${master.photoUrl ? `<img src="${master.photoUrl}" alt="${master.firstName} ${master.lastName}" class="master-select-photo" onerror="this.style.display='none'">` : ''}
                    <h3>${master.firstName} ${master.lastName}</h3>
                    <p>${master.specialization}</p>
                </div>
            `).join('');
        }
    } catch (error) {
        console.error('Error loading masters:', error);
    }
}

function selectMaster(masterId, masterName) {
    selectedMaster = masterId;
    document.querySelectorAll('.master-select-card').forEach(card => {
        card.classList.remove('selected');
    });
    event.target.closest('.master-select-card').classList.add('selected');
    
    document.getElementById('serviceStep').style.display = 'block';
    loadServicesForMaster(masterId);
}

async function loadServicesForMaster(masterId) {
    try {
        // Use the dedicated endpoint for master services
        const masterServices = await api.getMasterServices(masterId);
        
        const servicesSelection = document.getElementById('servicesSelection');
        if (servicesSelection) {
            if (!masterServices || masterServices.length === 0) {
                servicesSelection.innerHTML = '<p style="color: var(--text-gray); padding: 2rem; text-align: center;">Бұл шебер үшін қызметтер жоқ. Басқа шеберді таңдаңыз.</p>';
            } else {
                servicesSelection.innerHTML = masterServices.map(service => `
                    <div class="service-select-card" data-service-id="${service.id}" onclick="selectService(${service.id}, '${service.name}', ${service.durationMinutes}, ${service.price})">
                        ${service.photoUrl ? `<img src="${service.photoUrl}" alt="${service.name}" class="service-select-photo" onerror="this.style.display='none'">` : ''}
                        <h3>${service.name}</h3>
                        <p>${service.description}</p>
                        <p><strong>${service.price.toLocaleString()} ₸</strong> • ${service.durationMinutes} мин</p>
                    </div>
                `).join('');
            }
        }
    } catch (error) {
        console.error('Error loading master services:', error);
        const servicesSelection = document.getElementById('servicesSelection');
        if (servicesSelection) {
            servicesSelection.innerHTML = `<p style="color: red;">Қызметтерді жүктеу қатесі: ${error.message}</p>`;
        }
    }
}

async function loadServices() {
    try {
        const services = await api.getServices();
        const servicesSelection = document.getElementById('servicesSelection');
        
        if (servicesSelection) {
            servicesSelection.innerHTML = services.map(service => `
                <div class="service-select-card" data-service-id="${service.id}" onclick="selectService(${service.id}, '${service.name}', ${service.durationMinutes}, ${service.price})">
                    ${service.photoUrl ? `<img src="${service.photoUrl}" alt="${service.name}" class="service-select-photo" onerror="this.style.display='none'">` : ''}
                    <h3>${service.name}</h3>
                    <p>${service.description}</p>
                    <p><strong>${service.price.toLocaleString()} ₸</strong> • ${service.durationMinutes} min</p>
                </div>
            `).join('');
        }
    } catch (error) {
        console.error('Error loading services:', error);
    }
}

function selectService(serviceId, serviceName, durationMinutes, price) {
    selectedService = { id: serviceId, name: serviceName, durationMinutes, price };
    document.querySelectorAll('.service-select-card').forEach(card => {
        card.classList.remove('selected');
    });
    event.target.closest('.service-select-card').classList.add('selected');
    
    document.getElementById('dateStep').style.display = 'block';
}

document.getElementById('bookingDate')?.addEventListener('change', async (e) => {
    selectedDate = new Date(e.target.value);
    document.getElementById('timeStep').style.display = 'block';
    await loadTimeSlots();
});

async function loadTimeSlots() {
    if (!selectedMaster || !selectedDate) return;
    
    try {
        const slots = await api.getAvailableSlots(selectedMaster, selectedDate);
        const timeSlots = document.getElementById('timeSlots');
        
        if (timeSlots) {
            timeSlots.innerHTML = slots.map(slot => {
                const timeStr = new Date(slot.dateTime).toLocaleTimeString('kk-KZ', { hour: '2-digit', minute: '2-digit' });
                return `
                    <div class="time-slot ${slot.isAvailable ? '' : 'disabled'}" 
                         onclick="${slot.isAvailable ? `selectTime('${slot.dateTime}')` : ''}">
                        ${timeStr}
                    </div>
                `;
            }).join('');
        }
    } catch (error) {
        console.error('Error loading time slots:', error);
    }
}

function selectTime(dateTimeStr) {
    selectedTime = new Date(dateTimeStr);
    document.querySelectorAll('.time-slot').forEach(slot => {
        slot.classList.remove('selected');
    });
    event.target.classList.add('selected');
    
    document.getElementById('confirmStep').style.display = 'block';
    showBookingSummary();
}

function showBookingSummary() {
    const summary = document.getElementById('bookingSummary');
    const master = document.querySelector('.master-select-card.selected h3').textContent;
    const service = selectedService.name;
    const dateStr = selectedDate.toLocaleDateString('kk-KZ');
    const timeStr = selectedTime.toLocaleTimeString('kk-KZ', { hour: '2-digit', minute: '2-digit' });
    
    summary.innerHTML = `
        <h3>Брондау мәліметтері</h3>
        <p><strong>Шебер:</strong> ${master}</p>
        <p><strong>Қызмет:</strong> ${service}</p>
        <p><strong>Күні:</strong> ${dateStr}</p>
        <p><strong>Уақыты:</strong> ${timeStr}</p>
        <p><strong>Бағасы:</strong> ${selectedService.price} ₸</p>
    `;
}

async function confirmBooking() {
    if (!selectedMaster || !selectedService || !selectedTime) {
        alert('Барлық өрістерді толтырыңыз');
        return;
    }
    
    const messageDiv = document.getElementById('bookingMessage');
    const notes = document.getElementById('bookingNotes')?.value || '';
    const clientName = document.getElementById('clientName')?.value || '';
    const clientPhone = document.getElementById('clientPhone')?.value || '';
    
    if (!clientName || !clientPhone) {
        messageDiv.textContent = 'Атыңызды және телефон нөміріңізді енгізіңіз';
        messageDiv.className = 'message error';
        return;
    }
    
    try {
        const bookingData = {
            masterId: selectedMaster,
            serviceId: selectedService.id,
            dateTime: selectedTime.toISOString(),
            clientName: clientName,
            clientPhone: clientPhone,
            notes: notes || null
        };
        
        await api.createBooking(bookingData);
        messageDiv.textContent = 'Брондау сәтті жасалды!';
        messageDiv.className = 'message success';
        
        setTimeout(() => {
            const token = localStorage.getItem('accessToken');
            if (token) {
                window.location.href = 'profile.html';
            } else {
                window.location.href = 'index.html';
            }
        }, 2000);
    } catch (error) {
        messageDiv.textContent = error.message || 'Брондау жасау қатесі';
        messageDiv.className = 'message error';
    }
}


