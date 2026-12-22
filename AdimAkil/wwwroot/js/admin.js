window.AdminLive = (function () {
    'use strict';
    let unseen = 0;
    const tl = new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 0 });

    function setText(sel, value) {
        document.querySelectorAll(sel).forEach(el => {
            if (el.textContent !== String(value)) {
                el.textContent = value;
                el.classList.add('flash-num');
                setTimeout(() => el.classList.remove('flash-num'), 900);
            }
        });
    }

    function setBadge(id, n) {
        const b = document.getElementById(id);
        if (!b) return;
        b.textContent = n;
        b.classList.toggle('d-none', !n);
    }

    function addNotification(n) {
        const list = document.getElementById('notifList');
        if (!list) return;
        if (list.querySelector('.text-muted.p-3')) list.innerHTML = '';
        const item = document.createElement(n.url ? 'a' : 'div');
        item.className = 'notif-item fade-in';
        if (n.url) item.href = n.url;
        item.innerHTML = `<span class="notif-icon">${AA.esc(n.icon)}</span>
            <span class="flex-grow-1"><strong>${AA.esc(n.title)}</strong><small class="d-block">${AA.esc(n.message)}</small></span>
            <small class="text-muted">${AA.esc(n.time)}</small>`;
        list.prepend(item);
        while (list.children.length > 20) list.lastElementChild.remove();

        unseen++;
        const c = document.getElementById('notifCount');
        c.textContent = unseen; c.classList.remove('d-none');
        document.getElementById('notifBtn')?.classList.add('ring');
        setTimeout(() => document.getElementById('notifBtn')?.classList.remove('ring'), 1200);

        AA.toast(`${n.icon} ${n.title}: ${n.message}`, n.type === 'cancel' ? 'danger' : n.type === 'info' ? 'primary' : 'success');
        if (n.type === 'reservation') document.getElementById('newResBadge')?.classList.remove('d-none');
    }

    function start(url) {
        if (!window.signalR) return;
        const status = document.getElementById('liveStatus');
        const conn = new signalR.HubConnectionBuilder()
            .withUrl(url)
            .withAutomaticReconnect()
            .configureLogging(signalR.LogLevel.Warning)
            .build();

        conn.on('notify', addNotification);

        conn.on('counters', c => {
            setText('[data-live="pending"]', c.pending);
            setText('[data-live="active"]', c.active);
            setText('[data-live="total"]', c.total);
            setText('[data-live="unread"]', c.unread);
            setText('[data-live="revenue"]', tl.format(Math.round(c.revenue)) + ' ₺');
            setBadge('pendingBadge', c.pending);
            setBadge('unreadBadge', c.unread);
        });

        conn.on('onlineUsers', names => {
            const box = document.getElementById('onlineUsers');
            if (box) box.innerHTML = names.length ? names.map(n => `<span class="online-pill">● ${AA.esc(n)}</span>`).join('') : '—';
        });

        const setLive = (ok, text) => { if (status) { status.classList.toggle('off', !ok); status.textContent = '● ' + text; } };
        conn.onreconnecting(() => setLive(false, 'Bağlanıyor…'));
        conn.onreconnected(() => setLive(true, 'Canlı'));
        conn.onclose(() => setLive(false, 'Çevrimdışı'));

        conn.start().then(() => setLive(true, 'Canlı')).catch(() => setLive(false, 'Çevrimdışı'));

        document.getElementById('notifBtn')?.addEventListener('click', () => {
            unseen = 0;
            document.getElementById('notifCount')?.classList.add('d-none');
        });
        document.getElementById('notifClear')?.addEventListener('click', e => {
            e.stopPropagation();
            document.getElementById('notifList').innerHTML = '<div class="text-muted small p-3">Bildirim yok.</div>';
        });
        document.getElementById('broadcastForm')?.addEventListener('submit', e => {
            e.preventDefault();
            const input = e.target.querySelector('input');
            if (!input.value.trim()) return;
            conn.invoke('Broadcast', input.value).then(() => { input.value = ''; }).catch(() => AA.toast('Duyuru gönderilemedi.', 'danger'));
        });
        return conn;
    }

    return { start };
})();

window.AdminTrack = (function () {
    'use strict';
    let timer, lastQuery = '';

    async function locate(params) {
        const input = document.getElementById('plateInput');
        const box = document.getElementById('trackResult');
        box.style.opacity = .5;
        try {
            const res = await fetch(input.dataset.locateUrl + '?' + new URLSearchParams(params), { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
            const type = res.headers.get('content-type') || '';
            if (type.includes('application/json')) {
                const d = await res.json();
                box.innerHTML = `<div class="alert alert-warning fade-in">${AA.esc(d.message)}</div>`;
            } else {
                box.innerHTML = await res.text();
                box.scrollIntoView({ behavior: 'smooth', block: 'start' });
                const plate = box.querySelector('.plate-lg')?.textContent;
                if (plate) history.replaceState(null, '', location.pathname + '?plate=' + encodeURIComponent(plate));
            }
        } finally { box.style.opacity = 1; }
    }

    function renderSuggestions(items, q) {
        const list = document.getElementById('plateSuggest');
        if (!items.length) {
            list.innerHTML = q.length >= 2 ? `<div class="suggest-empty">“${AA.esc(q)}” ile eşleşen araç yok</div>` : '';
            return;
        }
        list.innerHTML = items.map(i => `
            <button type="button" class="suggest-item" data-id="${i.id}">
                <span class="plate plate-sm">${AA.esc(i.plate)}</span>
                <span class="flex-grow-1 text-start"><strong>${AA.esc(i.name)}</strong><small class="d-block text-muted">📍 ${AA.esc(i.location || 'Lokasyon yok')} ${i.city ? '(' + AA.esc(i.city) + ')' : ''}</small></span>
                <span class="badge text-bg-${AA.esc(i.badge)}">${AA.esc(i.state)}</span>
            </button>`).join('');

        const exact = items.find(i => i.exact) || (items.length === 1 ? items[0] : null);
        if (exact) { locate({ id: exact.id }); }
    }

    async function suggest(q) {
        const input = document.getElementById('plateInput');
        const res = await fetch(input.dataset.suggestUrl + '?q=' + encodeURIComponent(q), { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
        renderSuggestions(await res.json(), q);
    }

    function init() {
        const input = document.getElementById('plateInput');
        if (!input) return;
        input.addEventListener('input', () => {
            const q = input.value.trim();
            clearTimeout(timer);
            if (q === lastQuery) return;
            timer = setTimeout(() => { lastQuery = q; suggest(q); }, 220);
        });
        input.addEventListener('keydown', e => {
            if (e.key === 'Enter') { e.preventDefault(); if (input.value.trim()) locate({ plate: input.value.trim() }); }
        });
        document.getElementById('plateSuggest').addEventListener('click', e => {
            const b = e.target.closest('[data-id]');
            if (b) locate({ id: b.dataset.id });
        });
        document.addEventListener('click', e => {
            const b = e.target.closest('[data-locate]');
            if (b) { locate({ id: b.dataset.locate }); }
        });

        const modalEl = document.getElementById('moveModal');
        const modal = modalEl ? new bootstrap.Modal(modalEl) : null;
        document.addEventListener('click', e => {
            const b = e.target.closest('[data-move-car]');
            if (!b || !modal) return;
            modalEl.querySelector('[name="id"]').value = b.dataset.moveCar;
            modal.show();
        });
        document.getElementById('moveForm')?.addEventListener('submit', async e => {
            e.preventDefault();
            const f = e.target;
            const res = await AA.post(f.dataset.url, new FormData(f));
            AA.toast(res.message, res.success ? 'success' : 'danger');
            if (res.success) { modal.hide(); setTimeout(() => location.reload(), 900); }
        });
    }

    return { init, locate };
})();
