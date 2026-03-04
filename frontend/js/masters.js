document.addEventListener('DOMContentLoaded', async () => {
    try {
        const masters = await api.getMasters();
        const mastersGrid = document.getElementById('mastersGrid');
        
        if (mastersGrid) {
            if (masters.length === 0) {
                mastersGrid.innerHTML = '<p>Әлі шеберлер қосылмаған</p>';
            } else {
                mastersGrid.innerHTML = masters.map(master => `
                    <div class="master-card">
                        <a href="master-profile.html?id=${master.id}" class="master-card-link">
                            <div class="master-photo">
                                <img src="${master.photoUrl || 'https://picsum.photos/300/300?random=' + master.id}" 
                                     alt="${master.firstName} ${master.lastName}" 
                                     onerror="this.src='https://picsum.photos/300/300?random=' + ${master.id}">
                            </div>
                            <h3>${master.firstName} ${master.lastName}</h3>
                            <p class="specialization">${master.specialization}</p>
                            <p class="master-bio-preview">${master.bio || master.description || ''}</p>
                            <div class="master-experience">
                                <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                    <circle cx="12" cy="12" r="10"></circle>
                                    <polyline points="12 6 12 12 16 14"></polyline>
                                </svg>
                                <span>${master.experienceYears} жыл</span>
                            </div>
                            <div class="view-profile-btn">Профильді көру</div>
                        </a>
                    </div>
                `).join('');
            }
        }
    } catch (error) {
        console.error('Error loading masters:', error);
    }
});


