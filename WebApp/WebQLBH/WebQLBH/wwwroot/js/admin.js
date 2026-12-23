// Khung quản lý: bấm menu / nút / gửi biểu mẫu chỉ đổi phần nội dung (.ad-main),
// thanh trên cùng và menu bên trái đứng yên, không tải lại cả trang.
// Gặp trường hợp lạ (hết phiên đăng nhập, trang không có khung, lỗi mạng...) thì tự chuyển trang bình thường.
(function () {
    if (!document.querySelector('.ad-khung') || !window.fetch || !window.DOMParser || !window.URL) return;

    var yeuCau = 0;   // số thứ tự yêu cầu mới nhất, bỏ qua kết quả của yêu cầu cũ

    // ---- nhớ trạng thái danh sách (chữ trong ô tìm + vị trí cuộn) để quay lại từ Chi tiết / Sửa không bị reset ----
    var KHOA_NHO = 'ad_trang_thai_ds';
    function khoaDs(p) { var m = /^\/([^\/?#]+)(?:\/index)?\/?$/i.exec(p); return m ? m[1].toLowerCase() : null; }   // /SPs hoặc /SPs/Index -> "sps"
    function nhomTrang(p) { var m = /^\/([^\/?#]+)/.exec(p); return m ? m[1].toLowerCase() : null; }              // /SPs/Edit/3 -> "sps"
    function docNho() { try { return JSON.parse(sessionStorage.getItem(KHOA_NHO) || '{}'); } catch (_) { return {}; } }
    function ghiNho(s) { try { sessionStorage.setItem(KHOA_NHO, JSON.stringify(s)); } catch (_) { } }
    function luuDs() {
        var k = khoaDs(location.pathname), t = document.getElementById('ad-tim');
        if (!k || !t) return;
        var s = docNho(); s[k] = { q: t.value, y: window.scrollY }; ghiNho(s);
    }
    // tuTrang = đường dẫn trang vừa rời đi. Chỉ khôi phục khi quay về từ chính nhóm đó (Chi tiết, Sửa, Thêm, Xóa) hoặc bấm Back.
    function khoiPhucDs(tuTrang, opt) {
        var k = khoaDs(location.pathname), t = document.getElementById('ad-tim');
        if (!k || !t) return;
        var s = docNho();
        if (opt.fresh || (!opt.popstate && nhomTrang(tuTrang) !== k)) { delete s[k]; ghiNho(s); return; }   // bấm từ menu trái: danh sách mới tinh
        var st = s[k]; if (!st) return;
        if (st.q) { t.value = st.q; t.dispatchEvent(new Event('input', { bubbles: true })); }
        window.scrollTo(0, st.y || 0);
    }

    // ---- ô tìm kiếm trên danh sách (gắn ở document nên vẫn chạy sau khi đổi nội dung) ----
    document.addEventListener('input', function (e) {
        if (!e.target || e.target.id !== 'ad-tim') return;
        var k = e.target.value.trim().toLowerCase();
        var thay = 0;
        document.querySelectorAll('.ad-bang tbody tr').forEach(function (tr) {
            var hien = !k || tr.textContent.toLowerCase().indexOf(k) > -1;
            tr.style.display = hien ? '' : 'none';
            if (hien) thay++;
        });
        luuDs();
        var kq = document.getElementById('ad-khong-thay');
        if (kq) kq.style.display = thay === 0 ? '' : 'none';
    });

    // ---- nút mở menu trên điện thoại ----
    document.addEventListener('click', function (e) {
        if (e.target.closest && e.target.closest('#ad-menu-btn')) document.body.classList.toggle('mo-menu');
    });

    // ---- bấm liên kết trong menu hoặc trong nội dung ----
    document.addEventListener('click', function (e) {
        if (e.defaultPrevented || e.button !== 0 || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;
        var a = e.target.closest && e.target.closest('a[href]');
        if (!a || !a.closest('.ad-side, .ad-main')) return;
        if ((a.target && a.target !== '_self') || a.hasAttribute('download') || a.hasAttribute('data-full')) return;
        var u = new URL(a.href, location.href);
        if (u.origin !== location.origin) return;
        if (u.pathname === location.pathname && u.search === location.search && u.hash) return;   // neo trong cùng trang
        e.preventDefault();
        di(u.href, { fresh: !!a.closest('.ad-side') });
    });

    // ---- gửi biểu mẫu (Thêm, Sửa, Xóa, Tìm...) ----
    document.addEventListener('submit', function (e) {
        var f = e.target;
        if (e.defaultPrevented || !f.closest || !f.closest('.ad-main') || f.hasAttribute('data-full')) return;
        var u = new URL(f.getAttribute('action') || location.href, location.href);
        if (u.origin !== location.origin || /^\/account\//i.test(u.pathname)) return;   // đăng xuất, đổi mật khẩu: tải trang đầy đủ
        e.preventDefault();
        var nut = f.querySelector('[type=submit]');
        if (nut) nut.disabled = true;
        if ((f.method || 'get').toLowerCase() === 'post') {
            di(u.href, { method: 'POST', body: new FormData(f) });
        } else {
            u.search = new URLSearchParams(new FormData(f)).toString();
            di(u.href, {});
        }
    });

    // ---- nút Back / Forward của trình duyệt ----
    window.addEventListener('popstate', function (e) {
        di(location.href, { popstate: true, y: (e.state && e.state.y) || 0 });
    });

    function chuyenTrangDayDu(url) { location.href = url; }

    function di(url, opt) {
        var toi = ++yeuCau, tuTrang = location.pathname;
        luuDs();   // lưu ô tìm + vị trí cuộn của danh sách trước khi rời đi
        document.body.classList.add('dang-tai');
        if (!opt.popstate) {
            try { history.replaceState({ y: window.scrollY }, '', location.href); } catch (_) { }
        }
        var init = { credentials: 'same-origin', headers: { 'X-Requested-With': 'XMLHttpRequest' } };
        if (opt.method) { init.method = opt.method; init.body = opt.body; }

        fetch(url, init).then(function (r) {
            if (toi !== yeuCau) return;
            var loai = r.headers.get('content-type') || '';
            if (loai.indexOf('text/html') < 0) { chuyenTrangDayDu(r.redirected ? r.url : url); return; }
            return r.text().then(function (html) {
                if (toi !== yeuCau) return;
                var doc = new DOMParser().parseFromString(html, 'text/html');
                var main = document.querySelector('.ad-main');
                var nMain = doc.querySelector('.ad-main');
                if (!main || !nMain || !doc.querySelector('.ad-khung')) {
                    // trang đích không dùng khung này (trang đăng nhập, không có quyền...)
                    chuyenTrangDayDu(r.redirected ? r.url : (opt.method ? location.href : url));
                    return;
                }
                // thanh trên cùng: cập nhật tên, vai trò, mã chống giả mạo
                var top = document.querySelector('.ad-top'), nTop = doc.querySelector('.ad-top');
                if (top && nTop) top.innerHTML = nTop.innerHTML;
                // menu bên trái: cập nhật mục đang chọn / quyền, GIỮ NGUYÊN vị trí cuộn của menu
                var side = document.querySelector('.ad-side'), nSide = doc.querySelector('.ad-side');
                if (side && nSide) { var st = side.scrollTop; side.innerHTML = nSide.innerHTML; side.scrollTop = st; }
                document.body.className = doc.body.className;
                document.title = doc.title;
                main.innerHTML = nMain.innerHTML;

                var dich = r.url || url;
                if (!opt.popstate) {
                    try {
                        if (dich === location.href) history.replaceState({ y: 0 }, '', dich);
                        else history.pushState({ y: 0 }, '', dich);
                    } catch (_) { }
                }
                window.scrollTo(0, opt.popstate ? (opt.y || 0) : 0);
                khoiPhucDs(tuTrang, opt);
                main.setAttribute('tabindex', '-1');
                main.focus({ preventScroll: true });
                document.body.classList.remove('dang-tai', 'mo-menu');
            });
        }).catch(function () {
            if (toi === yeuCau) chuyenTrangDayDu(opt.method ? location.href : url);
        });
    }
})();
