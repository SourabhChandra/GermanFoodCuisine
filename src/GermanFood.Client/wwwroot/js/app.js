// Browser Geolocation API wrapper for Blazor JS Interop
export function getCurrentPosition() {
    return new Promise((resolve, reject) => {
        if (!navigator.geolocation) {
            reject('Geolocation is not supported by this browser.');
            return;
        }
        navigator.geolocation.getCurrentPosition(
            position => resolve({
                latitude: position.coords.latitude,
                longitude: position.coords.longitude,
                accuracy: position.coords.accuracy
            }),
            error => reject(error.message),
            { enableHighAccuracy: true, timeout: 10000, maximumAge: 60000 }
        );
    });
}

// Bootstrap modal helpers
export function showModal(modalId) {
    const el = document.getElementById(modalId);
    if (el) {
        const modal = new bootstrap.Modal(el);
        modal.show();
    }
}

export function hideModal(modalId) {
    const el = document.getElementById(modalId);
    if (el) {
        const modalInstance = bootstrap.Modal.getInstance(el);
        if (modalInstance) modalInstance.hide();
    }
}

// Scroll to top of page
export function scrollToTop() {
    window.scrollTo({ top: 0, behavior: 'smooth' });
}
