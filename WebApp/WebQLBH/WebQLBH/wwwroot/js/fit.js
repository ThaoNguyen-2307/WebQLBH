// Giỏ hàng (localStorage, theo từng tài khoản) + đăng nhập/đăng ký + đặt hàng thật qua máy chủ
(function () {
    var F = window.FIT || {}, U = F.user, KEY = 'fit_cart_' + (U ? U.ma : 'guest'), PEND = 'fit_pending';
    var $ = function (s) { return document.querySelector(s); }, $$ = function (s) { return document.querySelectorAll(s); };
    function load() { try { return JSON.parse(localStorage.getItem(KEY)) || {}; } catch (e) { return {}; } }
    function save(c) { try { localStorage.setItem(KEY, JSON.stringify(c)); } catch (e) { } }
    function vnd(n) { return Number(n).toLocaleString('vi-VN') + ' ₫'; }
    function esc(s) { return String(s).replace(/[&<>"']/g, function (m) { return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[m]; }); }
    function show(sel, v) { var e = $(sel); if (e) e.classList.toggle('open', v); }
    function drawer(v) { show('#ftDrawer', v); show('#ftScrim', v); }
    function total(c) { return Object.keys(c).reduce(function (t, i) { return t + c[i].qty * c[i].price; }, 0); }

    function render() {
        var c = load(), ids = Object.keys(c), n = 0, h = '';
        ids.forEach(function (id) {
            var it = c[id]; n += it.qty;
            h += '<div class="ft-line"><img src="' + esc(it.img) + '" alt=""><div><div class="ft-line-name">' + esc(it.name) + '</div>' +
                '<div class="ft-line-price">' + vnd(it.price) + '</div><div class="ft-qty"><button data-q="-1" data-id="' + esc(id) + '">−</button><span>' + it.qty +
                '</span><button data-q="1" data-id="' + esc(id) + '">+</button><button class="ft-del" data-del="' + esc(id) + '">Xóa</button></div></div></div>';
        });
        $('#ftList').innerHTML = h || '<p class="ft-empty">Giỏ hàng đang trống. Chọn vài món nhé!</p>';
        $('#ftCount').textContent = n; $('#ftCount').style.display = n ? 'flex' : 'none';
        $('#ftTotal').textContent = vnd(total(c)); $('#oTotal').textContent = vnd(total(c));
    }
    function add(d, q) {
        var c = load(); c[d.id] = c[d.id] || { name: d.name, price: +d.price, img: d.img, qty: 0 };
        c[d.id].qty = Math.min(255, c[d.id].qty + (q || 1)); save(c); render(); drawer(true);
    }

    // ----- đăng nhập / đăng ký -----
    // Địa chỉ 2 bước: chọn Tỉnh/Thành rồi mới tới Xã/Phường của tỉnh đó (có hơn 3.000 xã/phường nên không đổ hết vào 1 ô)
    var MAC_DINH = '01';   // Khánh Hòa
    var tinhCache = null;
    function layTinh() {
        if (tinhCache) return Promise.resolve(tinhCache);
        return fetch(F.tinhUrl).then(function (r) { return r.json(); }).then(function (l) { tinhCache = l; return l; });
    }
    function nap(selXP, maTinh, chosen) {
        var s = $(selXP);
        if (!maTinh) { s.innerHTML = '<option value="">-- Chọn Xã/Phường --</option>'; return; }
        s.innerHTML = '<option value="">Đang tải...</option>';
        fetch(F.xpUrl + '?tinh=' + encodeURIComponent(maTinh)).then(function (r) { return r.json(); }).then(function (l) {
            s.innerHTML = '<option value="">-- Chọn Xã/Phường --</option>' + l.map(function (x) { return '<option value="' + esc(x.ma) + '">' + esc(x.ten) + '</option>'; }).join('');
            if (chosen) s.value = chosen;
        });
    }
    function fillXP(sel, chosen) {
        var t = $(sel === '#sXP' ? '#sTinh' : '#oTinh');
        var maTinh = chosen ? String(chosen).trim().substring(0, 2) : '';
        if (t.dataset.loaded) { t.value = maTinh || t.value || MAC_DINH; nap(sel, t.value, chosen); return; }
        layTinh().then(function (l) {
            t.innerHTML = '<option value="">-- Chọn Tỉnh/Thành --</option>' + l.map(function (x) { return '<option value="' + esc(x.ma) + '">' + esc(x.ten) + '</option>'; }).join('');
            t.dataset.loaded = 1;
            t.addEventListener('change', function () { nap(sel, t.value); });
            t.value = maTinh || MAC_DINH; nap(sel, t.value, chosen);
        });
    }
    function tab(t, msg) {
        $('#tl').classList.toggle('on', t == 'login'); $('#ts').classList.toggle('on', t == 'signup');
        $('#fl').style.display = t == 'login' ? 'block' : 'none'; $('#fs').style.display = t == 'signup' ? 'block' : 'none';
        $('#ttl').textContent = t == 'login' ? 'Chào mừng trở lại' : 'Tạo tài khoản Fit';
        $('#note').style.display = msg ? 'block' : 'none'; $('#note').textContent = msg || '';
        if (t == 'signup') fillXP('#sXP');
    }
    function openAuth(t, msg) { tab(t, msg); show('#mAuth', true); }

    document.addEventListener('click', function (e) {
        var T = e.target, a = T.closest('[data-add]');
        if (a) {
            if (!U) { try { sessionStorage.setItem(PEND, JSON.stringify({ d: a.dataset, q: 1 })); } catch (x) { } drawer(false); openAuth('login', 'Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng.'); return; }
            var q = a.dataset.useqty ? (parseInt((document.getElementById('ftQty') || {}).value) || 1) : 1; add(a.dataset, q); return;
        }
        var o = T.closest('[data-open]'); if (o) { openAuth(o.dataset.open); return; }
        if (T.closest('#ftCartBtn')) drawer(true);
        if (T.closest('#ftClose') || T.id == 'ftScrim') drawer(false);
        if (T.closest('.x') || T.classList.contains('md')) $$('.md').forEach(function (m) { m.classList.remove('open'); });
        if (T.id == 'tl') tab('login'); if (T.id == 'ts') tab('signup');
        var m = T.closest('[data-q]'); if (m) { var c = load(), it = c[m.dataset.id]; if (it) { it.qty += +m.dataset.q; if (it.qty < 1) delete c[m.dataset.id]; save(c); render(); } return; }
        var d = T.closest('[data-del]'); if (d) { var c2 = load(); delete c2[d.dataset.del]; save(c2); render(); return; }
        var sc = T.closest('[data-scroll]'); if (sc) { var tr = document.getElementById(sc.dataset.target); tr.scrollBy({ left: +sc.dataset.scroll * tr.clientWidth * .8, behavior: 'smooth' }); return; }
        var st = T.closest('[data-step]'); if (st) { var i = document.getElementById('ftQty'); i.value = Math.max(1, (parseInt(i.value) || 1) + (+st.dataset.step)); return; }
        if (T.closest('#btnOrder')) {
            if (!Object.keys(load()).length) { alert('Giỏ hàng đang trống.'); return; }
            if (!U) { drawer(false); openAuth('login', 'Vui lòng đăng nhập để đặt hàng.'); return; }
            $('#oForm').style.display = 'block'; $('#oOk').style.display = 'none'; $('#oErr').style.display = 'none';
            $('#oAddr').value = $('#oAddr').value || U.diaChi || ''; fillXP('#oXP', U.xp); show('#mOrder', true);
        }
    });

    // ----- đặt hàng: gửi lên máy chủ, ghi vào DonBH + CTBH -----
    $('#oForm').addEventListener('submit', function (e) {
        e.preventDefault();
        var c = load(), items = Object.keys(c).map(function (id) { return { id: id, qty: c[id].qty }; });
        var fd = new FormData(); fd.append('__RequestVerificationToken', $('#oForm input[name=__RequestVerificationToken]').value);
        fd.append('dcgh', $('#oAddr').value); fd.append('maXP', $('#oXP').value); fd.append('items', JSON.stringify(items));
        $('#oSubmit').disabled = true;
        fetch(F.orderUrl, { method: 'POST', body: fd }).then(function (r) { return r.json(); }).then(function (r) {
            $('#oSubmit').disabled = false;
            if (!r.ok) { $('#oErr').textContent = r.msg; $('#oErr').style.display = 'block'; return; }
            save({}); render(); $('#code').textContent = r.msg; $('#oForm').style.display = 'none'; $('#oOk').style.display = 'block';
        }).catch(function () { $('#oSubmit').disabled = false; $('#oErr').textContent = 'Không kết nối được máy chủ.'; $('#oErr').style.display = 'block'; });
    });

    render();
    if (F.authTab) openAuth(F.authTab, F.authError);
    if (U) { try { var p = JSON.parse(sessionStorage.getItem(PEND)); if (p) { sessionStorage.removeItem(PEND); add(p.d, p.q); } } catch (x) { } }
})();
