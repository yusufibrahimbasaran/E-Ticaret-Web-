// Dinamik Sepet (Offcanvas) JS Kontrolcüsü

document.addEventListener('DOMContentLoaded', () => {

    const cartOffcanvas = document.getElementById('cartOffcanvas');
    if (cartOffcanvas) {
        // Offcanvas açılırken içeriği yükle
        cartOffcanvas.addEventListener('show.bs.offcanvas', function () {
            loadCart();
        });
    }

    // Sepete Ekle Formlarını yakala (Event Delegation)
    document.body.addEventListener('submit', function (e) {
        const form = e.target;
        if (form.tagName === 'FORM' && form.getAttribute('action') && form.getAttribute('action').includes('/Cart/Add')) {
            e.preventDefault(); // Sayfa yenilemesini engelle
            
            const formData = new FormData(form);
            
            fetch('/Cart/AddAjax', {
                method: 'POST',
                body: formData
            })
            .then(response => response.text())
            .then(html => {
                // Toast Gösterisi (Ürün eklendi)
                const toastEl = document.getElementById('cartToast');
                if(toastEl) {
                    const toast = new bootstrap.Toast(toastEl, { delay: 2000 });
                    toast.show();
                }

                // Sepeti Aç (Böylece kullanıcı sepete eklendiğini görsel olarak da görür)
                if (cartOffcanvas) {
                    const offcanvas = bootstrap.Offcanvas.getInstance(cartOffcanvas) || new bootstrap.Offcanvas(cartOffcanvas);
                    // İçeriği güncelle
                    cartOffcanvas.innerHTML = html;
                    offcanvas.show();
                }
            })
            .catch(error => console.error('Sepete eklenirken hata oluştu:', error));
        }
    });

    // Sepetten Çıkarma Butonlarını yakala (Offcanvas İçinde)
    document.body.addEventListener('click', function (e) {
        // En yakın '.remove-from-cart-btn' elementini bul (İkon veya buton tıklanabilir)
        const removeBtn = e.target.closest('.remove-from-cart-btn');
        if (removeBtn) {
            e.preventDefault();
            
            const cartItemId = removeBtn.getAttribute('data-cartitemid');
            const productId = removeBtn.getAttribute('data-productid');
            
            const formData = new FormData();
            formData.append('cartItemId', cartItemId);
            formData.append('productId', productId);
            
            // Sepet içeriğini yarı saydam yapıp yükleniyor efekti ver
            const offcanvasBody = document.querySelector('.offcanvas-body');
            if (offcanvasBody) offcanvasBody.style.opacity = '0.5';

            fetch('/Cart/RemoveAjax', {
                method: 'POST',
                body: formData
            })
            .then(response => response.text())
            .then(html => {
                // Sepet içeriğini yenile
                if (cartOffcanvas) {
                    cartOffcanvas.innerHTML = html;
                }
            })
            .catch(error => console.error('Sepetten silinirken hata:', error));
        }
    });
});

function loadCart() {
    const cartOffcanvas = document.getElementById('cartOffcanvas');
    if(!cartOffcanvas) return;

    // Yükleniyor ikonu göster
    if (!cartOffcanvas.innerHTML.includes('cart-items-container')) {
        cartOffcanvas.innerHTML = `<div class="d-flex justify-content-center align-items-center h-100">
            <div class="spinner-border text-primary" role="status">
                <span class="visually-hidden">Yükleniyor...</span>
            </div>
        </div>`;
    } else {
        // Zaten yüklüyse ufak bir opacity darlığı ver
         const body = cartOffcanvas.querySelector('.offcanvas-body');
         if(body) body.style.opacity = '0.5';
    }

    fetch('/Cart/GetCartPartial')
        .then(response => response.text())
        .then(html => {
            cartOffcanvas.innerHTML = html;
        })
        .catch(error => console.error('Sepet yüklenirken hata:', error));
}
