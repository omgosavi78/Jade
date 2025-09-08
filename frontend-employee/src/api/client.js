import axios from 'axios';

// Get configuration from environment variables
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000';

// Create axios instance
const apiClient = axios.create({
  baseURL: API_BASE_URL,
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add request interceptor to include auth token
apiClient.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('authToken');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Add response interceptor to handle 401 errors
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('authToken');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// Mocks removed for production integration

// API functions
export const api = {
  // Auth functions
  async loginEmployee(email, password) {
    try {
      const response = await apiClient.post('/api/auth/employee/login', { email, password });
      localStorage.setItem('authToken', response.data.token);
      localStorage.setItem('user', JSON.stringify(response.data.user));
      return response.data;
    } catch (error) {
      throw new Error(error.response?.data?.message || 'Login failed');
    }
  },

  // Category functions
  async getCategories() {
    try {
      const response = await apiClient.get('/api/categories');
      return response.data;
    } catch (error) {
      throw new Error('Failed to fetch categories');
    }
  },

  // Policy functions
  async getPolicies(categoryId = null, query = null) {
    try {
      const params = new URLSearchParams();
      if (categoryId) params.append('categoryId', categoryId);
      if (query) params.append('q', query);
      
      const response = await apiClient.get(`/api/policies?${params.toString()}`);
      return response.data;
    } catch (error) {
      throw new Error('Failed to fetch policies');
    }
  },

  async getPolicy(id) {
    try {
      const response = await apiClient.get(`/api/policies/${id}`);
      return response.data;
    } catch (error) {
      throw new Error('Failed to fetch policy');
    }
  },

  // FAQ functions
  async getFaqs() {
    try {
      const response = await apiClient.get('/api/faqs');
      return response.data;
    } catch (error) {
      throw new Error('Failed to fetch FAQs');
    }
  },

  // Contribution functions
  async getContributions() {
    try {
      const response = await apiClient.get('/api/contributions');
      return response.data;
    } catch (error) {
      throw new Error('Failed to fetch contributions');
    }
  },

  async createContribution(contributionData) {
    try {
      const response = await apiClient.post('/api/contributions', contributionData);
      return response.data;
    } catch (error) {
      throw new Error('Failed to create contribution');
    }
  },

  async updateContribution(id, contributionData) {
    try {
      const response = await apiClient.put(`/api/contributions/${id}`, contributionData);
      return response.data;
    } catch (error) {
      throw new Error('Failed to update contribution');
    }
  },

  async deleteContribution(id) {
    try {
      await apiClient.delete(`/api/contributions/${id}`);
      return true;
    } catch (error) {
      throw new Error('Failed to delete contribution');
    }
  }
};

export default api;
