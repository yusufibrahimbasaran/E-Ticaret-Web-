// Favoriler için Javascript Kontrollü (Database Senkronizeli)

document.addEventListener('DOMContentLoaded', () => {
    initFavorites();
    
    // Back to Top Logic
    const backToTop = document.getElementById('backToTop');
    if (backToTop) {
        window.addEventListener('scroll', () => {
            if (window.scrollY > 300) {
                backToTop.style.display = 'flex';
            } else {
                backToTop.style.display = 'none';
            }
        });

        backToTop.addEventListener('click', (e) => {
            e.preventDefault();
            window.scrollTo({ top: 0, behavior: 'smooth' });
        });
    }
});

async function initFavorites() {
    // 1. Sunucudan mevcut favori ID'lerini çek (Giriş yapılmışsa)
    const favorites = await getServerFavorites();
    
    const favoriteBtns = document.querySelectorAll('.btn-favorite');
    
    favoriteBtns.forEach(btn => {
        const productId = parseInt(btn.getAttribute('data-product-id'));
        
        // Başlangıç durumunu ayarla
        if (favorites.includes(productId)) {
            setHeartActive(btn, true);
        }
        
        // Tıklama event listener
        btn.addEventListener('click', async (e) => {
            e.preventDefault();
            e.stopPropagation();
            await toggleFavorite(productId, btn);
        });
    });

    updateFavoritesBadge(favorites.length);
}

async function getServerFavorites() {
    try {
        const response = await fetch('/Favorites/GetStatus');
        if (response.ok) {
            return await response.json();
        }
    } catch (error) {
        console.error('Favoriler çekilemedi:', error);
    }
    return [];
}

async function toggleFavorite(productId, btnElement) {
    try {
        const response = await fetch('/Favorites/Toggle', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                // RequestVerificationToken gerekebilir ancak şu an Authorize ile yönetiyoruz
            },
            body: `productId=${productId}`
        });

        if (response.status === 401) {
            // Giriş yapılmamışsa login sayfasına yönlendir
            window.location.href = '/Auth/Login';
            return;
        }

        const result = await response.json();

        if (result.success) {
            setHeartActive(btnElement, result.isAdded);
            showToast(result.isAdded);
            
            // Badge'i güncellemek için tekrar listeyi al (veya manuel artır/azalt)
            const favorites = await getServerFavorites();
            updateFavoritesBadge(favorites.length);
        } else if (result.redirect) {
            window.location.href = '/Auth/Login';
        }
    } catch (error) {
        console.error('Favori işlemi başarısız:', error);
    }
}

function setHeartActive(btnElement, isActive) {
    const icon = btnElement.querySelector('i');
    if (isActive) {
        icon.classList.remove('bi-heart');
        icon.classList.add('bi-heart-fill');
        icon.classList.add('text-danger');
        icon.classList.add('heart-beat');
    } else {
        icon.classList.remove('bi-heart-fill');
        icon.classList.remove('text-danger');
        icon.classList.remove('heart-beat');
        icon.classList.add('bi-heart');
    }
}

function updateFavoritesBadge(count) {
    const badgeContainer = document.getElementById('favoritesBadgeCount');
    if (badgeContainer) {
        if (count > 0) {
            badgeContainer.innerHTML = `<span class="position-absolute top-0 start-100 translate-middle badge rounded-pill bg-danger shadow-sm" style="font-size: 0.45em; margin-top:5px; margin-left:-5px; animation: popIn 0.3s ease-out forwards;">${count}</span>`;
        } else {
            badgeContainer.innerHTML = '';
        }
    }
}

function showToast(isAdded) {
    const toastTitle = isAdded ? 'Favorilere Eklendi! 💖' : 'Favorilerden Çıkarıldı';
    const toastBody = isAdded ? 'Ürün başarıyla favoriler listenize kaydedildi.' : 'Ürün favori listenizden silindi.';
    const toastElement = document.getElementById('favoriteToast');
    
    if (!toastElement) return;

    document.getElementById('toastTitle').innerHTML = toastTitle;
    document.getElementById('toastBody').innerText = toastBody;
    
    const toast = new bootstrap.Toast(toastElement, { delay: 2000 });
    toast.show();
}
