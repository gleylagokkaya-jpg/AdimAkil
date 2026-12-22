window.AA = (function () {
    'use strict';

    const tl = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 0 });
    const money = n => tl.format(Math.round(Number(n) || 0)) + ' ₺';
    const esc = s => String(s ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));

    function token() {
        const el = document.querySelector('#__aaToken input[name="__RequestVerificationToken"]')
            || document.querySelector('input[name="__RequestVerificationToken"]');
        return el ? el.value : '';
    }

    function toast(message, type = 'success') {
        const area = document.getElementById('toastArea');
        if (!area || !message) return;
        const el = document.createElement('div');
        el.className = `toast align-items-center text-bg-${type} border-0 show`;
        el.setAttribute('role', 'alert');
        el.innerHTML = `<div class="d-flex"><div class="toast-body fw-semibold">${esc(message)}</div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto"></button></div>`;
        el.querySelector('.btn-close').onclick = () => el.remove();
        area.appendChild(el);
        setTimeout(() => { el.style.transition = 'opacity .4s'; el.style.opacity = '0'; setTimeout(() => el.remove(), 400); }, 3800);
    }

    async function post(url, data, asText = false) {
        const fd = data instanceof FormData ? data : new FormData();
        if (!(data instanceof FormData)) Object.entries(data || {}).forEach(([k, v]) => fd.append(k, v));
        if (!fd.has('__RequestVerificationToken')) fd.append('__RequestVerificationToken', token());
        try {
            const res = await fetch(url, { method: 'POST', body: fd, headers: { 'X-Requested-With': 'XMLHttpRequest' } });
            const type = res.headers.get('content-type') || '';
            if (type.includes('application/json')) return await res.json();
            const text = await res.text();
            return asText ? { success: res.ok, html: text } : { success: false, message: 'Beklenmeyen yanıt (' + res.status + ')' };
        } catch (e) {
            return { success: false, message: 'Sunucuya ulaşılamadı.' };
        }
    }

    function qs(form) { return new URLSearchParams(new FormData(form)).toString(); }

    function initReveal() {
        const io = new IntersectionObserver(entries => entries.forEach(e => {
            if (e.isIntersecting) { e.target.classList.add('visible'); io.unobserve(e.target); }
        }), { threshold: .12 });
        document.querySelectorAll('.reveal:not(.visible)').forEach(el => io.observe(el));

        const co = new IntersectionObserver(entries => entries.forEach(e => {
            if (!e.isIntersecting) return;
            const el = e.target, target = parseInt(el.dataset.count, 10) || 0, start = performance.now(), dur = 1400;
            const step = now => {
                const p = Math.min(1, (now - start) / dur);
                el.textContent = tl.format(Math.round(target * (1 - Math.pow(1 - p, 3))));
                if (p < 1) requestAnimationFrame(step); else el.textContent = tl.format(target) + (target >= 100 ? '+' : '');
            };
            requestAnimationFrame(step);
            co.unobserve(el);
        }), { threshold: .5 });
        document.querySelectorAll('[data-count]').forEach(el => co.observe(el));
    }

    function initSelected(root = document) {
        root.querySelectorAll('select[data-selected]').forEach(s => {
            const v = s.dataset.selected;
            if (v && v !== '0') s.value = v;
        });
    }

    function initSearchForm(selector) {
        const form = document.querySelector(selector);
        if (!form) return;
        const p = form.querySelector('[name="PickupDate"]'), r = form.querySelector('[name="ReturnDate"]');
        const hint = form.querySelector('#searchHint');
        const update = () => {
            if (p.value) r.min = p.value;
            if (p.value && r.value && new Date(r.value) <= new Date(p.value)) {
                const d = new Date(p.value); d.setDate(d.getDate() + 1);
                r.value = toLocalIso(d);
            }
            if (hint && p.value && r.value) {
                const days = Math.max(1, Math.ceil((new Date(r.value) - new Date(p.value)) / 36e5 / 24));
                const disc = days >= 30 ? 20 : days >= 14 ? 15 : days >= 7 ? 10 : days >= 3 ? 5 : 0;
                hint.innerHTML = `⏱️ Kiralama süresi: <strong>${days} gün</strong>` + (disc ? ` · 🎁 <strong>%${disc}</strong> uzun kiralama indirimi uygulanacak` : '');
            }
        };
        p.addEventListener('change', update); r.addEventListener('change', update); update();
    }

    function toLocalIso(d) {
        const pad = n => String(n).padStart(2, '0');
        return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
    }

    function initEstimate(formSel, resultSel, url) {
        const form = document.querySelector(formSel), box = document.querySelector(resultSel);
        if (!form || !box) return;
        let timer;
        const run = async () => {
            box.style.opacity = .6;
            try {
                const res = await fetch(url + '?' + qs(form), { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
                const d = await res.json();
                if (!d.success) { box.innerHTML = `<div class="text-center py-4">😕 ${esc(d.message)}</div>`; return; }
                box.innerHTML = `
                    <div class="d-flex justify-content-between flex-wrap gap-2 mb-3 small">
                        <span>🚗 <strong>${d.count}</strong> araç üzerinden</span>
                        <span>⏱️ <strong>${d.days}</strong> gün${d.discountRate ? ` · 🎁 %${d.discountRate} indirim` : ''}${d.youngDriverFee ? ` · 🎓 genç sürücü +${money(d.youngDriverFee)}` : ''}</span>
                    </div>
                    <div class="estimate-grid">
                        <div><small>En düşük</small><strong>${money(d.minTotal)}</strong><em>${money(d.minDaily)}/gün</em></div>
                        <div class="avg"><small>Ortalama</small><strong>${money(d.avgTotal)}</strong><em>${money(d.avgDaily)}/gün</em></div>
                        <div><small>En yüksek</small><strong>${money(d.maxTotal)}</strong><em>${money(d.maxDaily)}/gün</em></div>
                    </div>`;
            } catch { box.innerHTML = '<div class="text-center py-4">Hesaplama yapılamadı.</div>'; }
            finally { box.style.opacity = 1; }
        };
        form.addEventListener('input', () => { clearTimeout(timer); timer = setTimeout(run, 300); });
        form.addEventListener('change', run);
        run();
    }

    function initCarFilter(formSel, gridSel) {
        const form = document.querySelector(formSel), grid = document.querySelector(gridSel);
        if (!form || !grid) return;
        const loading = document.getElementById('gridLoading'), count = document.getElementById('carCount');
        const price = form.querySelector('#maxPrice'), priceLbl = document.getElementById('maxPriceLabel');
        const caravan = form.dataset.caravan === 'true';
        const showPrice = () => { if (price) priceLbl.textContent = Number(price.value) >= 10000 ? 'Sınırsız' : money(price.value); };
        let timer;
        const run = async () => {
            loading?.classList.add('show');
            const params = new URLSearchParams(new FormData(form));
            if (price && Number(price.value) >= 10000) params.delete('MaxPrice');
            for (const [k, v] of [...params.entries()]) if (v === '') params.delete(k);
            const sort = document.querySelector('select[name="Sort"][form]');
            if (sort) params.set('Sort', sort.value);
            try {
                const res = await fetch(form.dataset.url + '?' + params.toString() + (caravan ? '&caravan=true' : ''), { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
                grid.innerHTML = await res.text();
                count.textContent = grid.querySelectorAll('.car-card').length;
                initReveal();
                params.delete('caravan');
                history.replaceState(null, '', location.pathname + (params.toString() ? '?' + params.toString() : ''));
            } finally { loading?.classList.remove('show'); }
        };
        form.addEventListener('change', run);
        form.addEventListener('input', e => { if (e.target === price) showPrice(); clearTimeout(timer); timer = setTimeout(run, 400); });
        form.addEventListener('submit', e => { e.preventDefault(); run(); });
        document.querySelector('select[name="Sort"][form]')?.addEventListener('change', run);
        document.getElementById('resetFilter')?.addEventListener('click', () => {
            form.querySelectorAll('select').forEach(s => s.value = '');
            form.querySelectorAll('input[type=search], input[type=number]').forEach(i => i.value = '');
            form.querySelectorAll('input[type=radio][value=""]').forEach(r => r.checked = true);
            if (price) price.value = 10000;
            showPrice(); run();
        });
        showPrice();
    }

    function initBooking(formSel, boxSel) {
        const form = document.querySelector(formSel), box = document.querySelector(boxSel);
        if (!form || !box) return;
        initSelected(form);
        const btn = form.querySelector('#bookBtn');
        const pick = form.querySelector('[name="PickupLocationId"]'), ret = form.querySelector('[name="ReturnLocationId"]');
        const pd = form.querySelector('[name="PickupDate"]'), rd = form.querySelector('[name="ReturnDate"]');
        pick.addEventListener('change', () => { if (!ret.value) ret.value = pick.value; });
        pd.addEventListener('change', () => { rd.min = pd.value; });
        let timer;
        const run = async () => {
            if (!pick.value || !ret.value || !pd.value || !rd.value) {
                box.className = 'quote-box mt-3';
                box.innerHTML = '<div class="small opacity-75">📍 Alış / dönüş yeri ve tarihleri seçin, fiyat anında hesaplansın.</div>';
                return;
            }
            const p = new URLSearchParams();
            ['CarId', 'PickupLocationId', 'ReturnLocationId', 'PickupDate', 'ReturnDate', 'DriverAge'].forEach(n => {
                const el = form.querySelector(`[name="${n}"]`); if (el) p.set(n.charAt(0).toLowerCase() + n.slice(1), el.value);
            });
            ['AdditionalDriver', 'ChildSeat', 'FullInsurance'].forEach(n => {
                p.set(n.charAt(0).toLowerCase() + n.slice(1), form.querySelector(`[name="${n}"]`).checked);
            });
            box.style.opacity = .6;
            try {
                const res = await fetch(form.dataset.quoteUrl + '?' + p.toString(), { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
                const d = await res.json();
                if (!d.isValid) {
                    box.className = 'quote-box mt-3 error';
                    box.innerHTML = `⚠️ ${esc(d.error)}`;
                    btn.disabled = true;
                    return;
                }
                btn.disabled = false;
                box.className = 'quote-box mt-3 fade-in';
                box.innerHTML = d.lines.map(l => `<div class="line ${l.amount < 0 ? 'neg' : ''}"><span>${esc(l.title)}</span><span>${l.amount < 0 ? '−' : ''}${money(Math.abs(l.amount))}</span></div>`).join('')
                    + `<div class="total"><span>Toplam (${d.days} gün)</span><strong>${money(d.total)}</strong></div>`
                    + `<div class="small opacity-75 mt-1">Depozito (bloke): ${money(d.deposit)}</div>`;
            } catch { box.innerHTML = 'Fiyat hesaplanamadı.'; }
            finally { box.style.opacity = 1; }
        };
        form.addEventListener('change', run);
        form.addEventListener('input', e => { if (e.target.name === 'DriverAge') { clearTimeout(timer); timer = setTimeout(run, 350); } });
        run();
    }

    function initLookup(formSel, resultSel) {
        const form = document.querySelector(formSel), box = document.querySelector(resultSel);
        if (!form || !box) return;
        const params = new URLSearchParams(location.search);
        document.getElementById('fillDemo')?.addEventListener('click', e => { e.preventDefault(); form.querySelector('[name="Email"]').value = 'demo@adimakil.com'; form.querySelector('[name="Code"]').focus(); });
        form.addEventListener('submit', async e => {
            e.preventDefault();
            box.innerHTML = '<div class="text-center py-4"><div class="spinner-border text-warning"></div></div>';
            const fd = new FormData(form);
            fd.set('Code', (fd.get('Code') || '').toString().trim().toUpperCase());
            const res = await post(form.action, fd, true);
            if (res.html) { box.innerHTML = res.html; initCancelButtons(box); }
            else box.innerHTML = `<div class="empty-state fade-in"><div class="empty-icon">🤔</div><h5>${esc(res.message)}</h5><p class="text-muted mb-0">Kodu ve e-postayı kontrol edip tekrar deneyin.</p></div>`;
        });
        if (params.get('code') && form.querySelector('[name="Email"]').value) form.requestSubmit();
    }

    function initCancelButtons(root) {
        root.querySelectorAll('[data-cancel-reservation]').forEach(btn => btn.addEventListener('click', async () => {
            if (!confirm('Rezervasyonunuzu iptal etmek istediğinize emin misiniz?')) return;
            const res = await post('/Reservation/Cancel', { code: btn.dataset.code, email: btn.dataset.email });
            toast(res.message, res.success ? 'success' : 'danger');
            if (res.success) {
                const card = btn.closest('.res-card');
                const badge = card.querySelector('[data-status-badge]');
                badge.className = 'badge rounded-pill text-bg-danger fs-6'; badge.textContent = 'İptal Edildi';
                card.querySelector('.res-steps')?.remove();
                btn.remove();
            }
        }));
    }

    function initContact(formSel) {
        const form = document.querySelector(formSel);
        if (!form) return;
        form.addEventListener('submit', async e => {
            e.preventDefault();
            if (window.jQuery && $(form).valid && !$(form).valid()) return;
            const btn = form.querySelector('[type=submit]');
            btn.disabled = true;
            const res = await post(form.action, new FormData(form));
            btn.disabled = false;
            toast(res.message, res.success ? 'success' : 'danger');
            if (res.success) {
                form.reset();
                form.insertAdjacentHTML('afterend', `<div class="alert alert-success mt-3 fade-in">✅ ${esc(res.message)}</div>`);
            }
        });
    }

    function initCarPreview(formSel, boxSel, url) {
        const form = document.querySelector(formSel), box = document.querySelector(boxSel);
        if (!form || !box) return;
        const run = async () => {
            const p = new URLSearchParams({
                bodyType: form.querySelector('[name="BodyType"]').value,
                colorHex: form.querySelector('[name="ColorHex"]').value,
                imageUrl: form.querySelector('[name="ImageUrl"]').value
            });
            const res = await fetch(url + '?' + p.toString());
            box.innerHTML = await res.text();
        };
        ['BodyType', 'ColorHex', 'ImageUrl'].forEach(n => form.querySelector(`[name="${n}"]`)?.addEventListener('change', run));
        form.querySelector('[name="ColorHex"]')?.addEventListener('input', () => {
            const body = box.querySelector('svg path[stroke]');
            if (body) body.setAttribute('fill', form.querySelector('[name="ColorHex"]').value);
        });
    }

    function setUnread(n) {
        const b = document.getElementById('unreadBadge');
        if (!b) return;
        b.textContent = n; b.classList.toggle('d-none', !n);
    }

    function initAdminAjax() {
        document.addEventListener('click', async e => {
            const btn = e.target.closest('[data-ajax-delete]');
            if (!btn) return;
            if (!confirm(btn.dataset.confirm || 'Silmek istediğinize emin misiniz?')) return;
            btn.disabled = true;
            const res = await post(btn.dataset.ajaxDelete, {});
            toast(res.message, res.success ? 'success' : 'danger');
            if (res.success) {
                const row = btn.closest('tr, [data-row]');
                if (row) { row.classList.add('removing'); setTimeout(() => row.remove(), 400); }
                if (res.unread !== undefined) setUnread(res.unread);
            } else btn.disabled = false;
        });
        document.addEventListener('change', async e => {
            const t = e.target;
            if (t.matches('[data-ajax-toggle]')) {
                const res = await post(t.dataset.ajaxToggle, {});
                if (res.success) { t.checked = !!res.value; toast('Değişiklik kaydedildi.', 'success'); }
                else { t.checked = !t.checked; toast(res.message || 'İşlem başarısız.', 'danger'); }
            }
            if (t.matches('[data-ajax-status]')) {
                const res = await post(t.dataset.ajaxStatus, { status: t.value });
                if (res.success) t.className = 'form-select form-select-sm status-select status-' + res.badge;
                toast(res.message, res.success ? 'success' : 'danger');
            }
        });
    }

    function initBlog() {
        const likeBtn = document.getElementById('likeBtn');
        likeBtn?.addEventListener('click', async () => {
            if (likeBtn.dataset.auth !== 'true') {
                toast('Beğenmek için giriş yapmalısın. Yönlendiriliyorsun…', 'warning');
                setTimeout(() => location.href = likeBtn.dataset.login, 1200);
                return;
            }
            likeBtn.disabled = true;
            const res = await post(likeBtn.dataset.url, {});
            likeBtn.disabled = false;
            if (!res.success) { toast(res.message, 'danger'); return; }
            likeBtn.classList.toggle('liked', res.liked);
            likeBtn.setAttribute('aria-pressed', res.liked);
            likeBtn.querySelector('.heart').textContent = res.liked ? '💛' : '🤍';
            document.getElementById('likeCount').textContent = res.count;
            if (res.liked) { likeBtn.classList.add('pop'); setTimeout(() => likeBtn.classList.remove('pop'), 500); }
        });

        const form = document.getElementById('commentForm');
        const list = document.getElementById('commentList');
        if (!list) return;
        const setCount = d => document.querySelectorAll('[data-comment-count]').forEach(el => el.textContent = Math.max(0, (parseInt(el.textContent, 10) || 0) + d));

        if (form) {
            const ta = form.querySelector('textarea[name="Content"]');
            const chars = document.getElementById('commentChars');
            const parent = form.querySelector('input[name="ParentId"]');
            const info = document.getElementById('replyInfo');
            ta.addEventListener('input', () => chars.textContent = ta.value.length);
            const clearReply = () => { parent.value = ''; info.classList.add('d-none'); };
            document.getElementById('cancelReply')?.addEventListener('click', e => { e.preventDefault(); clearReply(); });

            list.addEventListener('click', e => {
                const btn = e.target.closest('[data-reply-to]');
                if (!btn) return;
                parent.value = btn.dataset.replyTo;
                info.querySelector('span').textContent = btn.dataset.replyName;
                info.classList.remove('d-none');
                form.scrollIntoView({ behavior: 'smooth', block: 'center' });
                ta.focus();
            });

            form.addEventListener('submit', async e => {
                e.preventDefault();
                if (ta.value.trim().length < 3) { toast('Yorum en az 3 karakter olmalı.', 'warning'); return; }
                const btn = form.querySelector('[type=submit]');
                btn.disabled = true;
                const res = await post(form.action, new FormData(form), true);
                btn.disabled = false;
                if (res.html && res.html.includes('comment-item')) {
                    const tmp = document.createElement('div');
                    tmp.innerHTML = res.html.trim();
                    const item = tmp.firstElementChild;
                    const parentId = parent.value;
                    const target = parentId ? document.querySelector(`#comment-${parentId} > .flex-grow-1 > .comment-replies`) : null;
                    if (target) target.appendChild(item); else list.prepend(item);
                    document.getElementById('noComments')?.remove();
                    item.scrollIntoView({ behavior: 'smooth', block: 'center' });
                    ta.value = ''; chars.textContent = '0'; clearReply();
                    setCount(1);
                    toast('Yorumun yayınlandı, teşekkürler! 💬', 'success');
                } else {
                    toast(res.message || 'Yorum gönderilemedi.', 'danger');
                }
            });
        }

        list.addEventListener('click', async e => {
            const btn = e.target.closest('[data-delete-comment]');
            if (!btn) return;
            if (!confirm('Yorum silinsin mi? Yanıtları da silinir.')) return;
            const res = await post(list.dataset.deleteUrl, { id: btn.dataset.deleteComment });
            toast(res.message, res.success ? 'success' : 'danger');
            if (res.success) {
                const item = document.getElementById('comment-' + btn.dataset.deleteComment);
                const removed = 1 + (item?.querySelectorAll('.comment-item').length || 0);
                item?.classList.add('removing');
                setTimeout(() => item?.remove(), 350);
                setCount(-removed);
            }
        });
    }

    document.addEventListener('DOMContentLoaded', () => {
        initReveal();
        initSelected();
        initAdminAjax();
        const header = document.querySelector('.site-header');
        if (header) {
            const onScroll = () => header.classList.toggle('scrolled', window.scrollY > 10);
            window.addEventListener('scroll', onScroll, { passive: true }); onScroll();
        }
        document.getElementById('newsletterForm')?.addEventListener('submit', e => {
            e.preventDefault(); e.target.reset();
            toast('Teşekkürler! Kampanyalarımızdan ilk sen haberdar olacaksın. 🎉', 'success');
        });
        document.querySelectorAll('[data-copy]').forEach(b => b.addEventListener('click', () => {
            navigator.clipboard?.writeText(b.dataset.copy).then(() => toast('Kopyalandı: ' + b.dataset.copy, 'success'));
        }));
    });

    return { toast, post, esc, money, initSearchForm, initEstimate, initCarFilter, initBooking, initLookup, initCancelButtons, initContact, initCarPreview, setUnread, initBlog };
})();
