// Giỏ hàng (chọn từng món / tất cả) + Mua ngay + đăng nhập/đăng ký + đặt hàng thật + lọc cửa hàng không nhảy trang
(function () {
    var F = window.FIT || {}, U = F.user, KEY = 'fit_cart_' + (U ? U.ma : 'guest'), PEND = 'fit_pending';
    var $ = function (s) { return document.querySelector(s); }, $$ = function (s) { return document.querySelectorAll(s); };
    function load() { try { return JSON.parse(localStorage.getItem(KEY)) || {}; } catch (e) { return {}; } }
    function save(c) { try { localStorage.setItem(KEY, JSON.stringify(c)); } catch (e) { } }
    function vnd(n) { return Number(n).toLocaleString('vi-VN') + ' ₫'; }
    function esc(s) { return String(s).replace(/[&<>"']/g, function (m) { return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[m]; }); }
    function show(sel, v) { var e = $(sel); if (e) e.classList.toggle('open', v); }
    function drawer(v) { show('#ftDrawer', v); show('#ftScrim', v); }
    function ctUrl(id) { return F.chiTietUrl.replace('__ID__', encodeURIComponent(id)); }

    // thông báo nhỏ thay cho việc bật giỏ hàng mỗi lần thêm món
    var toastT;
    function toast(msg) {
        var t = $('#ftToast'); if (!t) return;
        t.textContent = msg; t.classList.add('show'); clearTimeout(toastT);
        toastT = setTimeout(function () { t.classList.remove('show'); }, 1800);
    }

    // ----- giỏ hàng: mỗi món có ô chọn (mặc định đã chọn), đặt hàng chỉ tính các món đã chọn -----
    function isSel(it) { return it.sel !== false; }
    function chosen(c) { return Object.keys(c).filter(function (id) { return isSel(c[id]); }); }
    function sum(list) { return list.reduce(function (t, x) { return t + x.qty * x.price; }, 0); }

    function render() {
        var c = load(), ids = Object.keys(c), n = 0, nSel = 0, tien = 0, h = '';
        ids.forEach(function (id) {
            var it = c[id]; n += it.qty;
            if (isSel(it)) { nSel++; tien += it.qty * it.price; }
            h += '<div class="ft-line"><label class="ft-chk"><input type="checkbox" data-sel="' + esc(id) + '"' + (isSel(it) ? ' checked' : '') + '><span></span></label>' +
                '<a class="ft-line-img" href="' + ctUrl(id) + '"><img src="' + esc(it.img) + '" alt=""></a><div>' +
                '<a class="ft-line-name" href="' + ctUrl(id) + '">' + esc(it.name) + '</a><div class="ft-line-price">' + vnd(it.price) + '</div>' +
                '<div class="ft-qty"><button data-q="-1" data-id="' + esc(id) + '">−</button><span>' + it.qty + '</span><button data-q="1" data-id="' + esc(id) + '">+</button>' +
                '<button class="ft-del" data-del="' + esc(id) + '">Xóa</button></div></div></div>';
        });
        $('#ftList').innerHTML = h || '<p class="ft-empty">Giỏ hàng đang trống. Chọn vài món nhé!</p>';
        $('#ftCount').textContent = n; $('#ftCount').style.display = n ? 'flex' : 'none';
        $('#ftTotal').textContent = vnd(tien);
        var all = $('#ftAll'); all.checked = ids.length > 0 && nSel === ids.length; all.disabled = ids.length === 0;
        $('#ftSelInfo').textContent = ids.length ? '(' + nSel + '/' + ids.length + ')' : '';
        $('#ftDelSel').disabled = nSel === 0;
        var b = $('#btnOrder'); b.textContent = nSel ? 'Đặt hàng (' + nSel + ')' : 'Đặt hàng'; b.disabled = nSel === 0;
    }
    function add(d, q) {
        var c = load(); c[d.id] = c[d.id] || { name: d.name, price: +d.price, img: d.img, qty: 0 };
        c[d.id].qty = Math.min(255, c[d.id].qty + (q || 1)); save(c); render(); toast('Đã thêm vào giỏ hàng');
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
        $('#tl').classList.toggle('on', t == 'login'); $('#ts').classList.toggle('on', t == 'signup'); $('#mAuth').classList.toggle('reg', t == 'signup');
        $('#fl').style.display = t == 'login' ? 'block' : 'none'; $('#fs').style.display = t == 'signup' ? 'block' : 'none';
        $('#ttl').textContent = t == 'login' ? 'Chào mừng trở lại' : 'Tạo tài khoản Fit';
        $('#note').style.display = msg ? 'block' : 'none'; $('#note').textContent = msg || '';
        if (t == 'signup') fillXP('#sXP');
    }
    function openAuth(t, msg) { tab(t, msg); show('#mAuth', true); }

    // ----- đặt hàng (từ giỏ: các món đã chọn / từ "Mua ngay": đúng 1 món) -----
    var orderItems = [], orderFromCart = false;
    function openOrder(items, fromCart) {
        orderItems = items; orderFromCart = fromCart;
        $('#oItems').innerHTML = items.map(function (x) {
            return '<div class="o-line"><span>' + esc(x.name) + ' <i>× ' + x.qty + '</i></span><b>' + vnd(x.qty * x.price) + '</b></div>';
        }).join('');
        $('#oTotal').textContent = vnd(sum(items));
        $('#oForm').style.display = 'block'; $('#oOk').style.display = 'none'; $('#oErr').style.display = 'none';
        $('#oAddr').value = $('#oAddr').value || U.diaChi || '';
        $('#oPhone').value = $('#oPhone').value || U.dienThoai || '';
        fillXP('#oXP', U.xp); drawer(false); show('#mOrder', true);
    }
    function muaNgay(d, q) { openOrder([{ id: d.id, name: d.name, price: +d.price, img: d.img, qty: q }], false); }

    document.addEventListener('click', function (e) {
        var T = e.target, a = T.closest('[data-add]');
        if (a) {
            var q = a.dataset.useqty ? (parseInt((document.getElementById('ftQty') || {}).value) || 1) : 1;
            if (!U) { try { sessionStorage.setItem(PEND, JSON.stringify({ d: a.dataset, q: q })); } catch (x) { } openAuth('login', 'Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng.'); return; }
            add(a.dataset, q); return;
        }
        var bn = T.closest('[data-buynow]');
        if (bn) {
            var q2 = parseInt((document.getElementById('ftQty') || {}).value) || 1;
            if (!U) { try { sessionStorage.setItem(PEND, JSON.stringify({ d: bn.dataset, q: q2, buy: 1 })); } catch (x) { } openAuth('login', 'Vui lòng đăng nhập để mua hàng.'); return; }
            muaNgay(bn.dataset, q2); return;
        }
        var o = T.closest('[data-open]'); if (o) { openAuth(o.dataset.open); return; }
        if (T.closest('#ftCartBtn')) drawer(true);
        if (T.closest('#ftClose') || T.id == 'ftScrim') drawer(false);
        if (T.closest('.x') || T.classList.contains('md')) $$('.md').forEach(function (m) { m.classList.remove('open'); });
        if (T.id == 'tl') tab('login'); if (T.id == 'ts') tab('signup');
        var m = T.closest('[data-q]'); if (m) { var c = load(), it = c[m.dataset.id]; if (it) { it.qty += +m.dataset.q; if (it.qty < 1) delete c[m.dataset.id]; save(c); render(); } return; }
        var d = T.closest('[data-del]'); if (d) { var c2 = load(); delete c2[d.dataset.del]; save(c2); render(); return; }
        if (T.closest('#ftDelSel')) {
            var cd = load(), dd = chosen(cd);
            if (!dd.length) { toast('Hãy chọn sản phẩm cần xóa'); return; }
            if (!confirm('Xóa ' + dd.length + ' sản phẩm đã chọn khỏi giỏ hàng?')) return;
            dd.forEach(function (id) { delete cd[id]; }); save(cd); render(); toast('Đã xóa ' + dd.length + ' sản phẩm'); return;
        }
        var sc = T.closest('[data-scroll]'); if (sc) { var tr = document.getElementById(sc.dataset.target); tr.scrollBy({ left: +sc.dataset.scroll * tr.clientWidth * .8, behavior: 'smooth' }); return; }
        var st = T.closest('[data-step]'); if (st) { var i = document.getElementById('ftQty'); i.value = Math.max(1, (parseInt(i.value) || 1) + (+st.dataset.step)); return; }
        if (T.closest('#btnOrder')) {
            var cc = load(), ds = chosen(cc);
            if (!ds.length) { toast('Hãy chọn ít nhất một sản phẩm để đặt hàng'); return; }
            if (!U) { drawer(false); openAuth('login', 'Vui lòng đăng nhập để đặt hàng.'); return; }
            openOrder(ds.map(function (id) { return { id: id, name: cc[id].name, price: cc[id].price, img: cc[id].img, qty: cc[id].qty }; }), true);
        }
    });

    // ô chọn từng món / chọn tất cả
    document.addEventListener('change', function (e) {
        var T = e.target;
        if (T.matches && T.matches('[data-sel]')) { var c = load(); if (c[T.dataset.sel]) { c[T.dataset.sel].sel = T.checked; save(c); render(); } }
        else if (T.id === 'ftAll') { var c2 = load(); Object.keys(c2).forEach(function (id) { c2[id].sel = T.checked; }); save(c2); render(); }
        else if (T.name === 'pt') { $('#oPtNote').style.display = T.value === 'Tiền mặt' ? 'none' : 'block'; }
    });

    $('#oForm').addEventListener('submit', function (e) {
        e.preventDefault();
        var items = orderItems.map(function (x) { return { id: x.id, qty: x.qty }; });
        var pt = ($('#oForm input[name=pt]:checked') || {}).value || '';
        var fd = new FormData(); fd.append('__RequestVerificationToken', $('#oForm input[name=__RequestVerificationToken]').value);
        fd.append('dcgh', $('#oAddr').value); fd.append('maXP', $('#oXP').value); fd.append('dienThoai', $('#oPhone').value);
        fd.append('thanhToan', pt); fd.append('items', JSON.stringify(items));
        $('#oSubmit').disabled = true;
        fetch(F.orderUrl, { method: 'POST', body: fd }).then(function (r) { return r.json(); }).then(function (r) {
            $('#oSubmit').disabled = false;
            if (!r.ok) { $('#oErr').textContent = r.msg; $('#oErr').style.display = 'block'; return; }
            if (orderFromCart) { var c = load(); orderItems.forEach(function (x) { delete c[x.id]; }); save(c); }   // chỉ bỏ các món đã đặt, món chưa chọn vẫn ở trong giỏ
            render(); $('#code').textContent = r.msg; $('#oForm').style.display = 'none'; $('#oOk').style.display = 'block';
        }).catch(function () { $('#oSubmit').disabled = false; $('#oErr').textContent = 'Không kết nối được máy chủ.'; $('#oErr').style.display = 'block'; });
    });

    // ----- Cửa hàng: bấm bộ lọc / sắp xếp / trang chỉ đổi danh sách, không nhảy về đầu trang -----
    var yc = 0;
    function taiCuaHang(url, push, cuonDen) {
        var box = document.getElementById('shopAjax'); if (!box) { location.href = url; return; }
        var n = ++yc; box.style.minHeight = box.offsetHeight + 'px';   // giữ nguyên chiều cao, trang không bị giật khi đổi danh sách
        fetch(url, { headers: { 'X-Requested-With': 'XMLHttpRequest' } }).then(function (r) { if (!r.ok) throw 0; return r.text(); }).then(function (html) {
            if (n !== yc) return;
            var moi = new DOMParser().parseFromString(html, 'text/html').getElementById('shopAjax');
            if (!moi) { location.href = url; return; }
            box.innerHTML = moi.innerHTML; setTimeout(function () { if (n === yc) box.style.minHeight = ''; }, 400);
            var oTim = document.querySelector('.ft-search input[name=q]'); if (oTim) oTim.value = new URL(url, location.href).searchParams.get('q') || '';   // đồng bộ ô tìm trên thanh đầu
            document.title = new DOMParser().parseFromString(html, 'text/html').title || document.title;
            if (push) history.pushState({ shop: 1 }, '', url);
            if (cuonDen) window.scrollTo({ top: box.getBoundingClientRect().top + window.scrollY - 90, behavior: 'smooth' });
        }).catch(function () { location.href = url; });
    }
    document.addEventListener('click', function (e) {
        if (e.defaultPrevented || e.button !== 0 || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;
        var a = e.target.closest && e.target.closest('#shopAjax .ft-filter a[href], #shopAjax .ft-pills a[href], #shopAjax .ft-pager a[href]');
        if (!a) return;
        e.preventDefault(); taiCuaHang(a.href, true, !!a.closest('.ft-pager'));
    });
    window.addEventListener('popstate', function () { if (document.getElementById('shopAjax')) taiCuaHang(location.href, false, false); });

    render();
    if (F.authTab) openAuth(F.authTab, F.authError);
    if (U) {
        try {
            var p = JSON.parse(sessionStorage.getItem(PEND));
            if (p) { sessionStorage.removeItem(PEND); if (p.buy) muaNgay(p.d, p.q); else add(p.d, p.q); }
        } catch (x) { }
    }
})();

// Điện thoại: thanh menu chỉ hiện nút kính lúp; bấm vào thì mở ô tìm kiếm, bấm ra ngoài thì thu lại
(function () {
    var f = document.querySelector('.ft-nav .ft-search');
    if (!f) return;
    var inp = f.querySelector('input'), mq = window.matchMedia('(max-width:760px)');
    function dong() { f.classList.remove('open'); }
    f.addEventListener('submit', function (e) {
        if (mq.matches && !f.classList.contains('open')) { e.preventDefault(); f.classList.add('open'); inp.focus(); }
    });
    inp.addEventListener('blur', function () { setTimeout(function () { if (!inp.value.trim()) dong(); }, 150); });
    document.addEventListener('keydown', function (e) { if (e.key === 'Escape') dong(); });
    mq.addEventListener('change', dong);
})();
