document.addEventListener('DOMContentLoaded', async () => {
    try {
        const services = await api.getServices();
        const servicesGrid = document.getElementById('servicesGrid');
        
        if (servicesGrid) {
            if (services.length === 0) {
                servicesGrid.innerHTML = '<p>Әлі қызметтер қосылмаған</p>';
            } else {
                servicesGrid.innerHTML = services.map(service => `
                    <div class="service-card">
                        ${service.photoUrl ? `
                            <div class="service-image">
                                <img src="${service.photoUrl}" alt="${service.name}" onerror="this.style.display='none'">
                            </div>
                        ` : ''}
                        <div class="service-card-content">
                            <h3>${service.name}</h3>
                            <p class="service-description">${service.description}</p>
                            <div class="service-meta">
                                <span class="service-duration">
                                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                        <circle cx="12" cy="12" r="10"></circle>
                                        <polyline points="12 6 12 12 16 14"></polyline>
                                    </svg>
                                    ${service.durationMinutes} мин
                                </span>
                                <div class="price">${service.price.toLocaleString()} ₸</div>
                            </div>
                            <a href="booking.html?serviceId=${service.id}" class="btn btn-primary btn-small">Брондау</a>
                        </div>
                    </div>
                `).join('');
            }
        }
    } catch (error) {
        console.error('Error loading services:', error);
    }
});


