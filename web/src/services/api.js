import axios from 'axios'

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api'

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

// Auth API
export const authAPI = {
  register: (data) => api.post('/auth/register', data),
  login: (data) => api.post('/auth/login', data)
}

// Groups API
export const groupsAPI = {
  getAll: () => api.get('/groups'),
  create: (data) => api.post('/groups', data),
  getById: (id) => api.get(`/groups/${id}`),
  addMember: (groupId, data) => api.post(`/groups/${groupId}/members`, data),
  removeMember: (groupId, memberId) => api.delete(`/groups/${groupId}/members/${memberId}`)
}

// Sessions API
export const sessionsAPI = {
  getAll: () => api.get('/sessions'),
  create: (data) => api.post('/sessions', data),
  getById: (id) => api.get(`/sessions/${id}`),
  calculateDebts: (sessionId) => api.post(`/sessions/${sessionId}/calculate-debts`)
}

// Products API
export const productsAPI = {
  create: (data) => api.post('/products', data),
  update: (id, data) => api.put(`/products/${id}`, data),
  delete: (id) => api.delete(`/products/${id}`),
  addShare: (productId, data) => api.post(`/products/${productId}/shares`, data),
  removeShare: (productId, shareId) => api.delete(`/products/${productId}/shares/${shareId}`)
}

// Debts API
export const debtsAPI = {
  getUserDebts: (userId) => api.get(`/users/${userId}/debts`),
  markPaid: (debtId) => api.put(`/debts/${debtId}/mark-paid`)
}

export default api
