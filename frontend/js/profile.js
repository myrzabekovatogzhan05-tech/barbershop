document.addEventListener('DOMContentLoaded', async () => {
    // Check if user is logged in
    const token = localStorage.getItem('accessToken');
    if (!token) {
        window.location.href = 'login.html';
        return;
    }

    await loadUserInfo();
    await loadBookings();
});

function getRoleText(role) {
    const roleMap = {
        'admin': 'Әкімші',
        'master': 'Шебер',
        'client': 'Клиент'
    };
    return roleMap[role] || role;
}

async function loadUserInfo() {
    try {
        const user = await api.getCurrentUser();
        const userInfo = document.getElementById('userInfo');
        
        if (userInfo) {
            userInfo.innerHTML = `
                <p><strong>Аты:</strong> ${user.firstName} ${user.lastName}</p>
                <p><strong>Электрондық пошта:</strong> ${user.email}</p>
                <p><strong>Телефон:</strong> ${user.phone}</p>
                <p><strong>Рөлі:</strong> ${getRoleText(user.role)}</p>
            `;
        }
    } catch (error) {
        console.error('Error loading user info:', error);
    }
}

async function loadBookings() {
    try {
        const bookings = await api.getMyBookings();
        const bookingsList = document.getElementById('bookingsList');
        
        if (bookingsList) {
            if (bookings.length === 0) {
                bookingsList.innerHTML = '<p>Сізде әлі брондаулар жоқ</p>';
            } else {
                bookingsList.innerHTML = bookings.map(booking => {
                    const date = new Date(booking.dateTime);
                    const dateStr = date.toLocaleDateString('kk-KZ');
                    const timeStr = date.toLocaleTimeString('kk-KZ', { hour: '2-digit', minute: '2-digit' });
                    
                    return `
                        <div class="booking-item">
                            <h3>${booking.serviceName}</h3>
                            <p><strong>Шебер:</strong> ${booking.masterName}</p>
                            <p><strong>Күні және уақыты:</strong> ${dateStr} ${timeStr}</p>
                            <p><strong>Бағасы:</strong> ${booking.servicePrice} ₸</p>
                            <span class="status ${booking.status}">${getStatusText(booking.status)}</span>
                            ${booking.status === 'pending' || booking.status === 'confirmed' ? 
                                `<button class="btn btn-danger btn-small" onclick="cancelBooking(${booking.id})" style="margin-top: 1rem;">Бас тарту</button>` 
                                : ''}
                        </div>
                    `;
                }).join('');
            }
        }
    } catch (error) {
        console.error('Error loading bookings:', error);
    }
}

function getStatusText(status) {
    const statusMap = {
        'pending': 'Күтуде',
        'confirmed': 'Расталған',
        'completed': 'Аяқталған',
        'cancelled': 'Бас тартылған'
    };
    return statusMap[status] || status;
}

async function cancelBooking(id) {
    if (!confirm('Бұл брондауды бас тартуға сенімдісіз бе?')) {
        return;
    }
    
    try {
        await api.cancelBooking(id);
        await loadBookings();
    } catch (error) {
        alert(error.message || 'Брондауды бас тарту қатесі');
    }
}


