// Services Management
async function loadServices() {
    try {
        const services = await api.getServices();
        const servicesList = document.getElementById('servicesList');
        
        if (servicesList) {
            if (services.length === 0) {
                servicesList.innerHTML = '<p>Қызметтер табылмады</p>';
            } else {
                servicesList.innerHTML = services.map(service => `
                    <div class="admin-item">
                        <div style="display: flex; gap: 1rem; align-items: center;">
                            ${service.photoUrl ? `<img src="${service.photoUrl}" alt="${service.name}" style="width: 100px; height: 100px; object-fit: cover; border-radius: 8px;" onerror="this.style.display='none'">` : ''}
                            <div>
                                <h3>${service.name}</h3>
                                <p>${service.description}</p>
                                <p><strong>Бағасы:</strong> ${service.price.toLocaleString()} ₸ | <strong>Ұзақтығы:</strong> ${service.durationMinutes} мин</p>
                            </div>
                        </div>
                        <div class="admin-item-actions">
                            <button class="btn btn-primary btn-small" onclick="window.editService(${service.id})">Өңдеу</button>
                            <button class="btn btn-danger btn-small" onclick="window.deleteService(${service.id})">Жою</button>
                        </div>
                    </div>
                `).join('');
            }
        }
    } catch (error) {
        console.error('Error loading services:', error);
        const servicesList = document.getElementById('servicesList');
        if (servicesList) {
            servicesList.innerHTML = `<p style="color: red;">Қате: ${error.message}</p>`;
        }
    }
}

function showServiceForm(serviceId = null) {
    const modal = document.getElementById('serviceModal');
    const form = document.getElementById('serviceForm');
    const title = document.getElementById('serviceModalTitle');
    
    if (serviceId) {
        title.textContent = 'Қызметті өңдеу';
        api.getService(serviceId).then(service => {
            document.getElementById('serviceId').value = service.id;
            document.getElementById('serviceName').value = service.name;
            document.getElementById('serviceDescription').value = service.description;
            document.getElementById('servicePrice').value = service.price;
            document.getElementById('serviceDuration').value = service.durationMinutes;
            document.getElementById('servicePhotoUrl').value = service.photoUrl || '';
        }).catch(error => {
            alert('Қызметті жүктеу қатесі: ' + error.message);
        });
    } else {
        title.textContent = 'Қызмет қосу';
        form.reset();
        document.getElementById('serviceId').value = '';
    }
    
    if (modal) {
        modal.style.display = 'block';
    }
}

async function saveService(e) {
    if (e) e.preventDefault();
    const serviceId = document.getElementById('serviceId').value;
    const serviceData = {
        name: document.getElementById('serviceName').value,
        description: document.getElementById('serviceDescription').value,
        price: parseFloat(document.getElementById('servicePrice').value),
        durationMinutes: parseInt(document.getElementById('serviceDuration').value),
        photoUrl: document.getElementById('servicePhotoUrl').value || ''
    };
    
    try {
        if (serviceId) {
            await api.updateService(serviceId, serviceData);
        } else {
            await api.createService(serviceData);
        }
        closeModal('serviceModal');
        await loadServices();
    } catch (error) {
        alert(error.message || 'Қызметті сақтау қатесі');
    }
}

async function deleteService(id) {
    if (!confirm('Бұл қызметті жоюға сенімдісіз бе?')) {
        return;
    }
    
    try {
        await api.deleteService(id);
        await loadServices();
    } catch (error) {
        alert(error.message || 'Қызметті жою қатесі');
    }
}

function editService(serviceId) {
    showServiceForm(serviceId);
}

// Masters Management
async function loadMasters() {
    try {
        const masters = await api.getMasters();
        const mastersList = document.getElementById('mastersList');
        
        if (mastersList) {
            if (masters.length === 0) {
                mastersList.innerHTML = '<p>Шеберлер табылмады</p>';
            } else {
                mastersList.innerHTML = masters.map(master => `
                    <div class="admin-item">
                        <div style="display: flex; gap: 1rem; align-items: center;">
                            ${master.photoUrl ? `<img src="${master.photoUrl}" alt="${master.firstName} ${master.lastName}" style="width: 100px; height: 100px; object-fit: cover; border-radius: 8px;" onerror="this.style.display='none'">` : ''}
                            <div>
                                <h3>${master.firstName} ${master.lastName}</h3>
                                <p>${master.specialization}</p>
                                <p><strong>Электрондық пошта:</strong> ${master.email} | <strong>Тәжірибе:</strong> ${master.experienceYears} жыл</p>
                            </div>
                        </div>
                        <div class="admin-item-actions">
                            <button class="btn btn-primary btn-small" onclick="window.editMaster(${master.id})">Өңдеу</button>
                            <button class="btn btn-danger btn-small" onclick="window.deleteMaster(${master.id})">Жою</button>
                        </div>
                    </div>
                `).join('');
            }
        }
    } catch (error) {
        console.error('Error loading masters:', error);
        const mastersList = document.getElementById('mastersList');
        if (mastersList) {
            mastersList.innerHTML = `<p style="color: red;">Қате: ${error.message}</p>`;
        }
    }
}

function editMaster(masterId) {
    showMasterForm(masterId);
}

function showMasterForm(masterId = null) {
    const modal = document.getElementById('masterModal');
    const form = document.getElementById('masterForm');
    const title = document.getElementById('masterModalTitle');
    
    if (masterId) {
        title.textContent = 'Шеберді өңдеу';
        api.getMaster(masterId).then(master => {
            document.getElementById('masterId').value = master.id;
            document.getElementById('masterFirstName').value = master.firstName;
            document.getElementById('masterLastName').value = master.lastName;
            document.getElementById('masterEmail').value = master.email;
            document.getElementById('masterPhone').value = master.phone;
            document.getElementById('masterSpecialization').value = master.specialization;
            document.getElementById('masterBio').value = master.bio;
            document.getElementById('masterDescription').value = master.description || '';
            document.getElementById('masterSkills').value = master.skills || '';
            document.getElementById('masterPhotoUrl').value = master.photoUrl || '';
            document.getElementById('masterExperience').value = master.experienceYears;
            document.getElementById('masterPassword').required = false;
        }).catch(error => {
            alert('Шеберді жүктеу қатесі: ' + error.message);
        });
    } else {
        title.textContent = 'Шебер қосу';
        form.reset();
        document.getElementById('masterId').value = '';
        document.getElementById('masterPassword').required = true;
    }
    
    if (modal) {
        modal.style.display = 'block';
    }
}

async function saveMaster(e) {
    if (e) e.preventDefault();
    const masterId = document.getElementById('masterId').value;
    const masterData = masterId ? {
        specialization: document.getElementById('masterSpecialization').value,
        bio: document.getElementById('masterBio').value,
        description: document.getElementById('masterDescription').value,
        skills: document.getElementById('masterSkills').value,
        photoUrl: document.getElementById('masterPhotoUrl').value,
        experienceYears: parseInt(document.getElementById('masterExperience').value) || 0
    } : {
        firstName: document.getElementById('masterFirstName').value,
        lastName: document.getElementById('masterLastName').value,
        email: document.getElementById('masterEmail').value,
        phone: document.getElementById('masterPhone').value,
        password: document.getElementById('masterPassword').value,
        specialization: document.getElementById('masterSpecialization').value,
        bio: document.getElementById('masterBio').value,
        description: document.getElementById('masterDescription').value,
        skills: document.getElementById('masterSkills').value,
        photoUrl: document.getElementById('masterPhotoUrl').value,
        experienceYears: parseInt(document.getElementById('masterExperience').value) || 0
    };
    
    try {
        if (masterId) {
            await api.updateMaster(masterId, masterData);
        } else {
            await api.createMaster(masterData);
        }
        closeModal('masterModal');
        await loadMasters();
    } catch (error) {
        alert(error.message || 'Шеберді сақтау қатесі');
    }
}

async function deleteMaster(id) {
    if (!confirm('Бұл шеберді жоюға сенімдісіз бе?')) {
        return;
    }
    
    try {
        await api.deleteMaster(id);
        await loadMasters();
    } catch (error) {
        alert(error.message || 'Шеберді жою қатесі');
    }
}

async function loadAllBookings() {
    try {
        console.log('Loading all bookings...');
        const bookings = await api.getAllBookings();
        console.log('Bookings loaded:', bookings);
        
        const bookingsList = document.getElementById('bookingsList');
        
        if (bookingsList) {
            if (!bookings || bookings.length === 0) {
                bookingsList.innerHTML = '<p>Брондаулар табылмады</p>';
            } else {
                bookingsList.innerHTML = bookings.map(booking => {
                    const date = new Date(booking.dateTime);
                    const dateStr = date.toLocaleDateString('kk-KZ');
                    const timeStr = date.toLocaleTimeString('kk-KZ', { hour: '2-digit', minute: '2-digit' });
                    
                    return `
                        <div class="admin-item">
                            <div>
                                <h3>${booking.serviceName || 'Жоқ'}</h3>
                                <p><strong>Клиент:</strong> ${booking.clientName || 'Жоқ'} (${booking.clientPhone || 'Жоқ'})</p>
                                <p><strong>Шебер:</strong> ${booking.masterName || 'Жоқ'}</p>
                                <p><strong>Күні және уақыты:</strong> ${dateStr} ${timeStr}</p>
                                <p><strong>Бағасы:</strong> ${booking.servicePrice || 0} ₸</p>
                                <span class="status ${booking.status || 'pending'}">${getBookingStatusText(booking.status)}</span>
                            </div>
                            <div class="admin-item-actions">
                                <select class="form-input" style="width: auto; margin-right: 1rem;" onchange="window.updateBookingStatus(${booking.id}, this.value)">
                                    <option value="pending" ${booking.status === 'pending' ? 'selected' : ''}>Күтуде</option>
                                    <option value="confirmed" ${booking.status === 'confirmed' ? 'selected' : ''}>Расталған</option>
                                    <option value="completed" ${booking.status === 'completed' ? 'selected' : ''}>Аяқталған</option>
                                    <option value="cancelled" ${booking.status === 'cancelled' ? 'selected' : ''}>Бас тартылған</option>
                                </select>
                            </div>
                        </div>
                    `;
                }).join('');
            }
        }
    } catch (error) {
        console.error('Error loading bookings:', error);
        const bookingsList = document.getElementById('bookingsList');
        if (bookingsList) {
            bookingsList.innerHTML = `<p style="color: red;">Брондауларды жүктеу қатесі: ${error.message || 'Белгісіз қате'}</p><p>Толық ақпарат үшін браузер консолін (F12) тексеріңіз</p>`;
        }
    }
}

function getBookingStatusText(status) {
    const statusMap = {
        'pending': 'Күтуде',
        'confirmed': 'Расталған',
        'completed': 'Аяқталған',
        'cancelled': 'Бас тартылған'
    };
    return statusMap[status] || status;
}

async function updateBookingStatus(id, status) {
    try {
        await api.updateBookingStatus(id, status);
        await loadAllBookings();
    } catch (error) {
        alert(error.message || 'Брондау мәртебесін жаңарту қатесі');
    }
}

function showTab(tabName, event) {
    if (event && event.target) {
        document.querySelectorAll('.tab-btn').forEach(btn => {
            btn.classList.remove('active');
        });
        event.target.classList.add('active');
    } else {
        // Fallback
        document.querySelectorAll('.tab-btn').forEach(btn => {
            btn.classList.remove('active');
        });
        const buttons = document.querySelectorAll('.tab-btn');
        if (tabName === 'services' && buttons[0]) buttons[0].classList.add('active');
        if (tabName === 'masters' && buttons[1]) buttons[1].classList.add('active');
        if (tabName === 'bookings' && buttons[2]) buttons[2].classList.add('active');
    }
    
    document.querySelectorAll('.admin-tab-content').forEach(tab => {
        tab.style.display = 'none';
    });
    const targetTab = document.getElementById(`${tabName}Tab`);
    if (targetTab) {
        targetTab.style.display = 'block';
    }

    if (tabName === 'services') {
        loadServices();
    } else if (tabName === 'masters') {
        loadMasters();
    } else if (tabName === 'bookings') {
        loadAllBookings();
    }
}

function closeModal(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.style.display = 'none';
    }
}

// Make functions globally accessible
window.showTab = showTab;
window.showServiceForm = showServiceForm;
window.showMasterForm = showMasterForm;
window.editService = editService;
window.editMaster = editMaster;
window.saveService = saveService;
window.saveMaster = saveMaster;
window.deleteService = deleteService;
window.deleteMaster = deleteMaster;
window.closeModal = closeModal;
window.updateBookingStatus = updateBookingStatus;

// Close modal when clicking outside
window.onclick = function(event) {
    const modals = document.querySelectorAll('.modal');
    modals.forEach(modal => {
        if (event.target === modal) {
            modal.style.display = 'none';
        }
    });
}

document.addEventListener('DOMContentLoaded', async () => {
    // Check if user is admin
    const user = JSON.parse(localStorage.getItem('user') || 'null');
    if (!user || user.role !== 'admin') {
        alert('Қол жеткізу тыйым салынған');
        window.location.href = 'index.html';
        return;
    }

    await loadServices();
});
