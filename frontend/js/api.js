const API_BASE_URL = 'http://localhost:5000/api';

class ApiClient {
    constructor() {
        this.baseUrl = API_BASE_URL;
    }

    async request(endpoint, options = {}) {
        const url = `${this.baseUrl}${endpoint}`;
        const token = localStorage.getItem('accessToken');
        
        const config = {
            ...options,
            headers: {
                'Content-Type': 'application/json',
                ...(token && { 'Authorization': `Bearer ${token}` }),
                ...options.headers,
            },
        };

        try {
            const response = await fetch(url, config);
            
            // Check if response is ok before trying to parse JSON
            let data;
            try {
                const text = await response.text();
                if (!text) {
                    data = {};
                } else {
                    data = JSON.parse(text);
                }
            } catch (jsonError) {
                // If response is not JSON, create error message
                if (!response.ok) {
                    const errorText = await response.text().catch(() => 'Unknown error');
                    throw new Error(`Server error: ${response.status} ${response.statusText}. ${errorText}`);
                }
                throw new Error('Invalid response from server');
            }

            if (!response.ok) {
                if (response.status === 401) {
                    // Try to refresh token
                    const refreshed = await this.refreshToken();
                    if (refreshed) {
                        // Retry original request
                        config.headers['Authorization'] = `Bearer ${localStorage.getItem('accessToken')}`;
                        const retryResponse = await fetch(url, config);
                        const retryData = await retryResponse.json();
                        if (!retryResponse.ok) {
                            throw new Error(retryData.message || `Request failed: ${retryResponse.status}`);
                        }
                        return retryData;
                    }
                    throw new Error('Рұқсат жоқ. Қайта кіріңіз.');
                }
                // Log full error details for debugging
                console.error('API Error Details:', {
                    status: response.status,
                    statusText: response.statusText,
                    url: url,
                    data: data,
                    headers: Object.fromEntries(response.headers.entries())
                });
                const errorMessage = data?.message || data?.details || data?.title || `Request failed: ${response.status} ${response.statusText}`;
                throw new Error(errorMessage);
            }

            return data;
        } catch (error) {
            // Handle network errors
            if (error.message === 'Failed to fetch' || error.name === 'TypeError') {
                throw new Error('Серверге қосылу мүмкін емес. Бэкендтің http://localhost:5000 адресінде жұмыс істеп тұрғанын тексеріңіз');
            }
            // Re-throw with more details
            if (error.message) {
                throw error;
            }
            throw new Error(`Request failed: ${error}`);
        }
    }

    async refreshToken() {
        const refreshToken = localStorage.getItem('refreshToken');
        if (!refreshToken) {
            return false;
        }

        try {
            const response = await fetch(`${this.baseUrl}/auth/refresh`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({ refreshToken }),
            });

            if (response.ok) {
                const data = await response.json();
                localStorage.setItem('accessToken', data.accessToken);
                localStorage.setItem('refreshToken', data.refreshToken);
                return true;
            }
            return false;
        } catch (error) {
            return false;
        }
    }

    // Auth
    async login(email, password) {
        return this.request('/auth/login', {
            method: 'POST',
            body: JSON.stringify({ email, password }),
        });
    }

    async register(userData) {
        return this.request('/auth/register', {
            method: 'POST',
            body: JSON.stringify(userData),
        });
    }

    // Services
    async getServices() {
        return this.request('/services');
    }

    async getService(id) {
        return this.request(`/services/${id}`);
    }

    async createService(serviceData) {
        return this.request('/services', {
            method: 'POST',
            body: JSON.stringify(serviceData),
        });
    }

    async updateService(id, serviceData) {
        return this.request(`/services/${id}`, {
            method: 'PUT',
            body: JSON.stringify(serviceData),
        });
    }

    async deleteService(id) {
        return this.request(`/services/${id}`, {
            method: 'DELETE',
        });
    }

    // Masters
    async getMasters() {
        return this.request('/masters');
    }

    async getMaster(id) {
        return this.request(`/masters/${id}`);
    }

    async createMaster(masterData) {
        return this.request('/masters', {
            method: 'POST',
            body: JSON.stringify(masterData),
        });
    }

    async updateMaster(id, masterData) {
        return this.request(`/masters/${id}`, {
            method: 'PUT',
            body: JSON.stringify(masterData),
        });
    }

    async deleteMaster(id) {
        return this.request(`/masters/${id}`, {
            method: 'DELETE',
        });
    }

    // Bookings
    async getAvailableSlots(masterId, date) {
        return this.request(`/bookings/masters/${masterId}/slots?date=${date.toISOString()}`);
    }

    async createBooking(bookingData) {
        return this.request('/bookings', {
            method: 'POST',
            body: JSON.stringify(bookingData),
        });
    }

    async getMyBookings() {
        return this.request('/bookings/my');
    }

    async getMasterBookings(masterId, date) {
        const dateParam = date ? `?date=${date.toISOString()}` : '';
        return this.request(`/bookings/masters/${masterId}${dateParam}`);
    }

    async getAllBookings() {
        return this.request('/bookings/all');
    }
    
    async getMasterServices(masterId) {
        return this.request(`/masters/${masterId}/services`);
    }

    async getMasterReviews(masterId) {
        return this.request(`/masters/${masterId}/reviews`);
    }

    async updateBookingStatus(id, status) {
        return this.request(`/bookings/${id}/status`, {
            method: 'PUT',
            body: JSON.stringify({ status }),
        });
    }

    async cancelBooking(id) {
        return this.request(`/bookings/${id}`, {
            method: 'DELETE',
        });
    }

    async getCurrentUser() {
        return this.request('/users/me');
    }
}

const api = new ApiClient();


