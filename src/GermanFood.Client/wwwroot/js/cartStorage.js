// Cart storage using browser localStorage
export function saveCart(cartJson) {
    try {
        localStorage.setItem('germanfood_cart', cartJson);
    } catch (e) {
        console.warn('Could not save cart to localStorage:', e);
    }
}

export function loadCart() {
    try {
        return localStorage.getItem('germanfood_cart');
    } catch (e) {
        console.warn('Could not load cart from localStorage:', e);
        return null;
    }
}

export function clearCart() {
    try {
        localStorage.removeItem('germanfood_cart');
    } catch (e) {
        console.warn('Could not clear cart from localStorage:', e);
    }
}
