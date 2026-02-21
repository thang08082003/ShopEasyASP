import api from './axiosConfig';

const orderAPI = {
  getOrders: () => api.get('/api/orders'),
  checkout: (checkoutData) => api.post('/api/orders/checkout', checkoutData)
};

export default orderAPI;
