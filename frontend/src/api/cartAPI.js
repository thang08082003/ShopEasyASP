import api from './axiosConfig';

const cartAPI = {
  getCart: () => api.get('/api/cart'),
  addToCart: (productId, quantity = 1) => api.post('/api/cart', { productId, quantity }),
  removeCartItem: (productId) => api.delete(`/api/cart/${productId}`),
  clearCart: () => api.delete('/api/cart'),
  applyCoupon: (code, cartTotal = 0) => api.post('/api/coupons/apply', { code, cartTotal })
};

export default cartAPI;
