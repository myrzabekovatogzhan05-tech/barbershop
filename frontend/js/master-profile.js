document.addEventListener('DOMContentLoaded', async () => {
    try {
        // Get master ID from URL
        const urlParams = new URLSearchParams(window.location.search);
        const masterId = urlParams.get('id');
        
        if (!masterId) {
            document.getElementById('masterProfile').innerHTML = '<p class="error">Шебер ID табылмады</p>';
            return;
        }

        const master = await api.getMaster(masterId);
        const allServices = await api.getServices();
        const masterServices = allServices.filter(s => master.serviceIds && master.serviceIds.includes(s.id));
        
        let reviews = [];
        try {
            reviews = await api.getMasterReviews(masterId);
            console.log('Loaded reviews:', reviews);
        } catch (error) {
            console.error('Error loading reviews:', error);
            reviews = [];
        }
        
        const profileDiv = document.getElementById('masterProfile');
        profileDiv.innerHTML = `
            <div class="master-profile-header">
                <div class="master-profile-photo">
                    <img src="${master.photoUrl || 'https://picsum.photos/400/400?random=100'}" alt="${master.firstName} ${master.lastName}" onerror="this.src='https://picsum.photos/400/400?random=100'">
                </div>
                <div class="master-profile-info">
                    <h2>${master.firstName} ${master.lastName}</h2>
                    <p class="master-specialization">${master.specialization}</p>
                    <div class="master-stats">
                        <div class="stat-item">
                            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                <circle cx="12" cy="12" r="10"></circle>
                                <polyline points="12 6 12 12 16 14"></polyline>
                            </svg>
                            <span>${master.experienceYears} жыл тәжірибе</span>
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="master-profile-content">
                <div class="master-section">
                    <h3>Туралы</h3>
                    <p class="master-description">${master.description || master.bio || 'Тәжірибелі кәсіби шаштараз'}</p>
                    ${master.bio && master.description !== master.bio ? `<p class="master-bio">${master.bio}</p>` : ''}
                </div>
                
                ${master.skills ? `
                <div class="master-section">
                    <h3>Дағдылар</h3>
                    <div class="skills-tags">
                        ${master.skills.split(',').map(skill => `<span class="skill-tag">${skill.trim()}</span>`).join('')}
                    </div>
                </div>
                ` : ''}
                
                <div class="master-section">
                    <h3>Қызметтер</h3>
                    ${masterServices.length > 0 ? `
                        <div class="master-services-grid">
                            ${masterServices.map(service => `
                                <div class="master-service-card">
                                    ${service.photoUrl ? `<div class="service-image"><img src="${service.photoUrl}" alt="${service.name}" onerror="this.style.display='none'"></div>` : ''}
                                    <h4>${service.name}</h4>
                                    <p>${service.description}</p>
                                    <div class="service-price">${service.price} ₸</div>
                                    <div class="service-duration">${service.durationMinutes} мин</div>
                                    <a href="booking.html?masterId=${master.id}&serviceId=${service.id}" class="btn btn-primary btn-small">Брондау</a>
                                </div>
                            `).join('')}
                        </div>
                    ` : '<p>Қызметтер жоқ</p>'}
                </div>
                
                <div class="master-section">
                    <h3>Пікірлер</h3>
                    ${reviews && reviews.length > 0 ? `
                        <div class="reviews-list">
                            ${reviews.map(review => `
                                <div class="review-item">
                                    <div class="review-header">
                                        <div class="review-rating">
                                            ${'★'.repeat(review.rating)}${'☆'.repeat(5 - review.rating)}
                                        </div>
                                        <div class="review-author">${review.clientName}</div>
                                        <div class="review-date">${new Date(review.createdAt).toLocaleDateString('kk-KZ')}</div>
                                    </div>
                                    ${review.comment ? `<p class="review-comment">${review.comment}</p>` : ''}
                                </div>
                            `).join('')}
                        </div>
                    ` : '<p>Әлі пікірлер жоқ</p>'}
                </div>
                
                <div class="master-actions">
                    <a href="booking.html?masterId=${master.id}" class="btn btn-primary">Уақыт брондау</a>
                </div>
            </div>
        `;
    } catch (error) {
        console.error('Error loading master profile:', error);
        document.getElementById('masterProfile').innerHTML = `<p class="error">Шебер профилін жүктеу қатесі: ${error.message}</p>`;
    }
});


