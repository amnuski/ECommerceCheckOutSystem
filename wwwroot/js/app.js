// API Base URL
const API_BASE_URL = window.location.origin;

// Get token from localStorage
function getToken() {
    return localStorage.getItem('token');
}

// Get user info from localStorage
function getUser() {
    const userStr = localStorage.getItem('user');
    return userStr ? JSON.parse(userStr) : null;
}

// Check if user is authenticated
function isAuthenticated() {
    return !!getToken();
}

// Update UI based on auth state
function updateAuthUI() {
    const user = getUser();
    const isAuth = isAuthenticated();
    
    if (isAuth && user) {
        document.getElementById('userName').textContent = user.fullName || user.email;
        document.getElementById('loginItem').style.display = 'none';
        document.getElementById('registerItem').style.display = 'none';
        document.getElementById('ordersItem').style.display = 'block';
        document.getElementById('logoutItem').style.display = 'block';
        document.getElementById('logoutDivider').style.display = 'block';
    } else {
        document.getElementById('userName').textContent = 'Account';
        document.getElementById('loginItem').style.display = 'block';
        document.getElementById('registerItem').style.display = 'block';
        document.getElementById('ordersItem').style.display = 'none';
        document.getElementById('logoutItem').style.display = 'none';
        document.getElementById('logoutDivider').style.display = 'none';
    }
}

// Logout function
function logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    localStorage.removeItem('cart');
    updateAuthUI();
    updateCartCount();
    window.location.href = '/';
}

// Get cart from localStorage
function getCart() {
    const cartStr = localStorage.getItem('cart');
    return cartStr ? JSON.parse(cartStr) : [];
}

// Save cart to localStorage
function saveCart(cart) {
    localStorage.setItem('cart', JSON.stringify(cart));
}

// Add item to cart
function addToCart(productId, productName, price, imageUrl) {
    const cart = getCart();
    const existingItem = cart.find(item => item.productId === productId);
    
    if (existingItem) {
        existingItem.quantity += 1;
    } else {
        cart.push({
            productId,
            productName,
            price,
            imageUrl,
            quantity: 1
        });
    }
    
    saveCart(cart);
    updateCartCount();
}

// Remove item from cart
function removeFromCart(productId) {
    const cart = getCart();
    const filtered = cart.filter(item => item.productId !== productId);
    saveCart(filtered);
    updateCartCount();
    return filtered;
}

// Update item quantity in cart
function updateCartQuantity(productId, quantity) {
    const cart = getCart();
    const item = cart.find(item => item.productId === productId);
    
    if (item) {
        if (quantity <= 0) {
            return removeFromCart(productId);
        }
        item.quantity = quantity;
    }
    
    saveCart(cart);
    updateCartCount();
    return cart;
}

// Get cart total
function getCartTotal() {
    const cart = getCart();
    return cart.reduce((total, item) => total + (item.price * item.quantity), 0);
}

// Update cart count badge
function updateCartCount() {
    const cart = getCart();
    const count = cart.reduce((sum, item) => sum + item.quantity, 0);
    const cartCountEl = document.getElementById('cartCount');
    
    if (cartCountEl) {
        if (count > 0) {
            cartCountEl.textContent = count;
            cartCountEl.style.display = 'block';
        } else {
            cartCountEl.style.display = 'none';
        }
    }
}

// API Helper Functions
async function apiRequest(url, options = {}) {
    const token = getToken();
    const headers = {
        'Content-Type': 'application/json',
        ...options.headers
    };
    
    if (token) {
        headers['Authorization'] = `Bearer ${token}`;
    }
    
    const response = await fetch(url, {
        ...options,
        headers
    });
    
    if (!response.ok) {
        const error = await response.json().catch(() => ({ message: response.statusText }));
        throw new Error(error.message || 'Request failed');
    }
    
    return response.json();
}

// Login function
async function login(email, password) {
    const response = await apiRequest(`${API_BASE_URL}/api/auth/login`, {
        method: 'POST',
        body: JSON.stringify({ email, password })
    });
    
    localStorage.setItem('token', response.token);
    localStorage.setItem('user', JSON.stringify({
        email: response.email,
        fullName: response.fullName,
        role: response.role
    }));
    
    updateAuthUI();
    return response;
}

// Register function
async function register(email, password, fullName, role = 'User') {
    const response = await apiRequest(`${API_BASE_URL}/api/auth/register`, {
        method: 'POST',
        body: JSON.stringify({ email, password, fullName, role })
    });
    
    localStorage.setItem('token', response.token);
    localStorage.setItem('user', JSON.stringify({
        email: response.email,
        fullName: response.fullName,
        role: response.role
    }));
    
    updateAuthUI();
    return response;
}

// Create order
async function createOrder() {
    const cart = getCart();
    
    if (cart.length === 0) {
        throw new Error('Cart is empty');
    }
    
    const items = cart.map(item => ({
        productId: item.productId,
        quantity: item.quantity
    }));
    
    return await apiRequest(`${API_BASE_URL}/api/orders`, {
        method: 'POST',
        body: JSON.stringify({ items })
    });
}

// Get user orders
async function getUserOrders() {
    return await apiRequest(`${API_BASE_URL}/api/orders`);
}

// Get order by ID
async function getOrder(orderId) {
    return await apiRequest(`${API_BASE_URL}/api/orders/${orderId}`);
}

// Create payment
async function createPayment(orderId) {
    return await apiRequest(`${API_BASE_URL}/api/payment/create/${orderId}`, {
        method: 'POST'
    });
}

// Capture payment
async function capturePayment(orderId) {
    return await apiRequest(`${API_BASE_URL}/api/payment/capture/${orderId}`, {
        method: 'POST'
    });
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', function() {
    updateAuthUI();
    updateCartCount();
});
