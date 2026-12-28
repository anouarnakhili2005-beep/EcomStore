(() => {
  const PLACEHOLDER_IMG = '/images/placeholder-product.svg';
  const currencyFormatter = new Intl.NumberFormat('fr-MA', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  });

  function getAntiforgeryToken() {
    const meta = document.querySelector('meta[name="request-verification-token"]');
    return meta ? meta.getAttribute('content') : '';
  }

  function formatPrice(amount) {
    return `${currencyFormatter.format(Number(amount || 0))}\u00A0DH`;
  }

  function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text ?? '';
    return div.innerHTML;
  }

  function showToast(message, isError = false) {
    const stack = document.getElementById('tsToastStack');
    if (!stack || !message) return;

    const toast = document.createElement('div');
    toast.className = `ts-toast${isError ? ' is-error' : ''}`;
    toast.setAttribute('role', isError ? 'alert' : 'status');
    toast.innerHTML = `
      <span>${escapeHtml(message)}</span>
      <button type="button" class="btn-close btn-close-white btn-sm" aria-label="Fermer"></button>
    `;

    const closeBtn = toast.querySelector('button');
    const removeToast = () => {
      toast.classList.remove('is-visible');
      setTimeout(() => toast.remove(), 200);
    };
    closeBtn.addEventListener('click', removeToast);

    stack.appendChild(toast);
    requestAnimationFrame(() => toast.classList.add('is-visible'));
    setTimeout(removeToast, 3400);
  }

  function bumpBadge(el, value) {
    if (!el) return;
    el.textContent = String(value);
    el.classList.add('is-bump');
    setTimeout(() => el.classList.remove('is-bump'), 220);
  }

  function renderCart(cart) {
    if (!cart) return;

    bumpBadge(document.getElementById('cartBadgeCount'), cart.totalItems ?? 0);

    const body = document.getElementById('cartDrawerContent');
    if (!body) return;

    const items = Array.isArray(cart.items) ? cart.items : [];
    if (items.length === 0) {
      body.innerHTML = `
        <div class="text-center text-muted my-auto py-5">
          <p class="fw-semibold text-dark mb-1">Votre panier est vide</p>
          <p class="small mb-3">Parcourez le catalogue KOVA pour sélectionner vos équipements.</p>
          <a href="/Shop/Catalog" class="btn btn-ts-primary btn-sm">Explorer le catalogue</a>
        </div>`;
      return;
    }

    const remaining = Number(cart.remainingForFreeShipping ?? 0);
    const progress = Number(cart.freeShippingProgressPercent ?? 100);
    const shippingText = remaining <= 0
      ? '<span class="fw-semibold" style="color:var(--kova-green);">Livraison standard offerte !</span>'
      : `Ajoutez <strong class="ts-tabular">${formatPrice(remaining)}</strong> pour la livraison gratuite.`;

    const rowsHtml = items.map(item => `
      <div class="ts-cart-item">
        <a href="/Shop/Details/${item.produitId}">
          <img src="${escapeHtml(item.imageUrl || PLACEHOLDER_IMG)}"
               alt="${escapeHtml(item.nom)}"
               width="64" height="64"
               class="ts-cart-thumb"
               onerror="this.onerror=null;this.src='${PLACEHOLDER_IMG}';" />
        </a>
        <div class="flex-grow-1 min-w-0">
          <a href="/Shop/Details/${item.produitId}" class="fw-semibold small text-dark text-decoration-none d-block text-truncate">${escapeHtml(item.nom)}</a>
          <div class="small text-muted ts-tabular">${formatPrice(item.prix)}</div>
          <div class="d-flex align-items-center justify-content-between mt-2">
            <div class="ts-qty-group">
              <button type="button" class="ts-qty-btn js-cart-qty" data-id="${item.produitId}" data-delta="-1" aria-label="Diminuer la quantité de ${escapeHtml(item.nom)}">−</button>
              <span class="ts-qty-val">${item.quantite}</span>
              <button type="button" class="ts-qty-btn js-cart-qty" data-id="${item.produitId}" data-delta="1" aria-label="Augmenter la quantité de ${escapeHtml(item.nom)}">+</button>
            </div>
            <span class="fw-bold small ts-tabular">${formatPrice(item.sousTotal)}</span>
          </div>
        </div>
        <button type="button" class="btn btn-sm text-muted p-1 js-cart-remove" data-id="${item.produitId}" aria-label="Retirer ${escapeHtml(item.nom)} du panier">
          <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true">
            <line x1="18" y1="6" x2="6" y2="18"></line><line x1="6" y1="6" x2="18" y2="18"></line>
          </svg>
        </button>
      </div>
    `).join('');

    const shippingFeeText = Number(cart.shippingFee ?? 0) === 0
      ? '<span class="fw-semibold" style="color:var(--kova-green);">Gratuite</span>'
      : `<span class="ts-tabular">${formatPrice(cart.shippingFee)}</span>`;

    body.innerHTML = `
      <div class="ts-shipping-meter mb-3">
        <div class="small mb-2">${shippingText}</div>
        <div class="progress" style="height: 5px; background: #E2E5EB;">
          <div class="progress-bar" style="width: ${progress}%; background: ${remaining <= 0 ? 'var(--kova-green)' : 'var(--kova-ink)'};"></div>
        </div>
      </div>
      <div class="flex-grow-1 overflow-auto pe-1">${rowsHtml}</div>
      <div class="border-top pt-3 mt-3">
        <div class="d-flex justify-content-between small mb-1">
          <span class="text-muted">Sous-total</span>
          <span class="ts-tabular">${formatPrice(cart.totalAmount)}</span>
        </div>
        <div class="d-flex justify-content-between small mb-2">
          <span class="text-muted">Livraison</span>
          ${shippingFeeText}
        </div>
        <div class="d-flex justify-content-between align-items-center mb-3 pt-2 border-top">
          <span class="fw-semibold">Total estimé</span>
          <span class="fs-5 fw-bold ts-tabular">${formatPrice(cart.estimatedTotal ?? cart.totalAmount)}</span>
        </div>
        <div class="d-grid gap-2">
          <a href="/Shop/Checkout" class="btn btn-ts-primary py-2">Passer la commande</a>
          <a href="/Shop/Cart" class="btn btn-ts-outline btn-sm">Voir le panier</a>
        </div>
      </div>
    `;
  }

  async function postJson(url, payload) {
    const body = new URLSearchParams(payload);
    const response = await fetch(url, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8',
        'X-Requested-With': 'XMLHttpRequest',
        'Accept': 'application/json',
        'RequestVerificationToken': getAntiforgeryToken()
      },
      body: body.toString()
    });
    if (!response.ok) throw new Error('Requête échouée');
    return response.json();
  }

  // 1. Add to Cart (AJAX)
  document.addEventListener('submit', async (event) => {
    const form = event.target.closest('.js-add-to-cart-form');
    if (!form) return;

    event.preventDefault();
    const button = form.querySelector('button[type="submit"]');
    const produitId = form.querySelector('input[name="produitId"]')?.value;
    const quantite = form.querySelector('input[name="quantite"]')?.value || '1';
    if (!produitId) return;

    const originalHtml = button ? button.innerHTML : '';
    if (button) {
      button.disabled = true;
      button.textContent = 'Ajout…';
    }

    try {
      const data = await postJson('/Shop/AjouterAuPanier', { produitId, quantite });
      renderCart(data.cart);
      showToast(data.message || 'Ajouté au panier.', !data.success);
    } catch {
      showToast('Impossible d’ajouter cet article.', true);
    } finally {
      if (button) {
        button.disabled = false;
        button.innerHTML = originalHtml;
      }
    }
  });

  // 2. Cart Controls, Wishlist Toggle, Gallery Switcher & Detail Stepper
  document.addEventListener('click', async (event) => {
    const qtyBtn = event.target.closest('.js-cart-qty');
    if (qtyBtn) {
      qtyBtn.disabled = true;
      try {
        const data = await postJson('/Shop/ModifierQuantite', {
          produitId: qtyBtn.dataset.id,
          delta: qtyBtn.dataset.delta
        });
        renderCart(data.cart);
        if (!data.success && data.message) showToast(data.message, true);
      } catch {
        showToast('Erreur de mise à jour du panier.', true);
      } finally {
        qtyBtn.disabled = false;
      }
      return;
    }

    const removeBtn = event.target.closest('.js-cart-remove');
    if (removeBtn) {
      removeBtn.disabled = true;
      try {
        const data = await postJson('/Shop/RetirerDuPanier', { produitId: removeBtn.dataset.id });
        renderCart(data.cart);
        showToast(data.message || 'Article retiré.');
      } catch {
        showToast('Impossible de retirer cet article.', true);
      }
      return;
    }

    const wishBtn = event.target.closest('.js-wishlist-toggle');
    if (wishBtn) {
      const produitId = wishBtn.dataset.id;
      wishBtn.disabled = true;
      try {
        const data = await postJson('/Account/ToggleWishlist', { produitId });
        if (data.requiresAuth && data.loginUrl) {
          showToast(data.message || 'Connectez-vous pour enregistrer vos favoris.', true);
          setTimeout(() => { window.location.href = data.loginUrl; }, 850);
          return;
        }
        if (data.success) {
          document.querySelectorAll(`.js-wishlist-toggle[data-id="${produitId}"]`).forEach(btn => {
            btn.classList.toggle('is-active', Boolean(data.isFavorite));
            btn.setAttribute('aria-pressed', data.isFavorite ? 'true' : 'false');
          });
          bumpBadge(document.getElementById('wishlistBadgeCount'), data.count ?? 0);
          showToast(data.message || 'Favoris mis à jour.');
        }
      } catch {
        showToast('Impossible de modifier vos favoris.', true);
      } finally {
        wishBtn.disabled = false;
      }
      return;
    }

    const thumb = event.target.closest('.js-gallery-thumb');
    if (thumb) {
      const mainImg = document.getElementById('mainProductImage');
      if (mainImg && thumb.dataset.src) {
        mainImg.src = thumb.dataset.src;
        document.querySelectorAll('.js-gallery-thumb').forEach(t => t.classList.remove('is-active'));
        thumb.classList.add('is-active');
      }
      return;
    }

    const detailStep = event.target.closest('.js-detail-qty-step');
    if (detailStep) {
      const input = document.getElementById('detailQtyInput');
      const buyNowQty = document.getElementById('buyNowQtyInput');
      if (!input) return;
      const min = Number(input.min || 1);
      const max = Number(input.max || 99);
      const delta = Number(detailStep.dataset.delta || 0);
      const next = Math.min(max, Math.max(min, Number(input.value || 1) + delta));
      input.value = String(next);
      if (buyNowQty) buyNowQty.value = String(next);
    }
  });

  // 3. Spotlight Live Search (Ctrl+K / Cmd+K / '/')
  const searchModalEl = document.getElementById('kovaSearchModal');
  const searchInput = document.getElementById('kovaSpotlightInput');
  const searchResults = document.getElementById('kovaSpotlightResults');
  const searchViewAll = document.getElementById('kovaSpotlightAllLink');
  let searchTimer = null;

  async function loadSearchSuggestions(q) {
    if (!searchResults) return;
    try {
      const res = await fetch(`/Shop/SearchSuggest?q=${encodeURIComponent(q || '')}`, {
        headers: { 'Accept': 'application/json', 'X-Requested-With': 'XMLHttpRequest' }
      });
      if (!res.ok) return;
      const data = await res.json();
      const items = Array.isArray(data.items) ? data.items : [];

      if (searchViewAll) {
        searchViewAll.href = q ? `/Shop/Catalog?search=${encodeURIComponent(q)}` : '/Shop/Catalog';
      }

      if (items.length === 0) {
        searchResults.innerHTML = `
          <div class="text-center py-4 text-muted small">
            Aucun produit trouvé pour « ${escapeHtml(q)} ».
          </div>`;
        return;
      }

      searchResults.innerHTML = items.map(item => `
        <a href="/Shop/Details/${item.id}" class="kova-search-item">
          <img src="${escapeHtml(item.imageUrl || PLACEHOLDER_IMG)}" alt="${escapeHtml(item.nom)}" width="48" height="48" class="rounded" style="width:48px;height:48px;object-fit:cover;background:var(--kova-stage);flex-shrink:0;" onerror="this.onerror=null;this.src='${PLACEHOLDER_IMG}';" />
          <div class="flex-grow-1 min-w-0">
            <div class="fw-semibold small text-truncate">${escapeHtml(item.nom)}</div>
            <div class="small text-muted">${escapeHtml(item.marque)} — ${escapeHtml(item.categorie)}</div>
          </div>
          <div class="text-end ts-tabular flex-shrink-0">
            <div class="fw-bold small">${formatPrice(item.prix)}</div>
            ${!item.enStock ? '<div class="small text-danger" style="font-size:0.72rem;">Rupture</div>' : ''}
          </div>
        </a>
      `).join('');
    } catch {
      // Ignore transient network errors
    }
  }

  if (searchModalEl && searchInput) {
    searchModalEl.addEventListener('shown.bs.modal', () => {
      searchInput.focus();
      loadSearchSuggestions(searchInput.value.trim());
    });

    searchInput.addEventListener('input', () => {
      clearTimeout(searchTimer);
      searchTimer = setTimeout(() => loadSearchSuggestions(searchInput.value.trim()), 180);
    });

    document.addEventListener('keydown', (e) => {
      const tag = (document.activeElement?.tagName || '').toLowerCase();
      const isTyping = tag === 'input' || tag === 'textarea' || tag === 'select' || document.activeElement?.isContentEditable;

      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault();
        bootstrap.Modal.getOrCreateInstance(searchModalEl).toggle();
      } else if (e.key === '/' && !isTyping) {
        e.preventDefault();
        bootstrap.Modal.getOrCreateInstance(searchModalEl).show();
      }
    });
  }

  // 4. Live Promo Code validation on Checkout
  const applyPromoBtn = document.getElementById('applyPromoBtn');
  if (applyPromoBtn) {
    applyPromoBtn.addEventListener('click', async () => {
      const input = document.getElementById('CodePromo');
      const feedback = document.getElementById('promoFeedback');
      const code = (input?.value || '').trim();
      applyPromoBtn.disabled = true;
      const orig = applyPromoBtn.textContent;
      applyPromoBtn.textContent = 'Vérification…';
      try {
        const data = await postJson('/Shop/AppliquerCodePromo', { code });
        if (feedback) {
          feedback.textContent = data.message || '';
          feedback.className = `small mt-2 ${data.valid ? 'text-success fw-semibold' : 'text-danger'}`;
        }
        const discountRow = document.getElementById('checkoutDiscountRow');
        const discountVal = document.getElementById('checkoutDiscountVal');
        const shippingVal = document.getElementById('checkoutShippingVal');
        const finalVal = document.getElementById('checkoutFinalVal');
        const submitBtnTotal = document.getElementById('checkoutSubmitTotal');

        if (data.valid && Number(data.discountAmount) > 0) {
          if (discountRow) discountRow.classList.remove('d-none');
          if (discountVal) discountVal.textContent = `−${formatPrice(data.discountAmount)}`;
        } else if (discountRow) {
          discountRow.classList.add('d-none');
        }
        if (shippingVal && typeof data.shippingFee !== 'undefined') {
          shippingVal.textContent = Number(data.shippingFee) === 0 ? 'Gratuite' : formatPrice(data.shippingFee);
          shippingVal.className = Number(data.shippingFee) === 0 ? 'fw-semibold text-success' : 'ts-tabular';
        }
        if (finalVal && typeof data.finalTotal !== 'undefined') {
          finalVal.textContent = formatPrice(data.finalTotal);
        }
        if (submitBtnTotal && typeof data.finalTotal !== 'undefined') {
          submitBtnTotal.textContent = formatPrice(data.finalTotal);
        }
      } catch {
        if (feedback) {
          feedback.textContent = 'Erreur lors de la vérification du code promo.';
          feedback.className = 'small mt-2 text-danger';
        }
      } finally {
        applyPromoBtn.disabled = false;
        applyPromoBtn.textContent = orig;
      }
    });
  }
})();
