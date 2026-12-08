// Thêm nút "con mắt" ở góc phải mọi ô nhập mật khẩu: bấm để xem / ẩn mật khẩu.
// Dùng chung cho trang cửa hàng, trang đăng nhập, đổi mật khẩu và các form quản lý.
// Tự áp dụng cả cho ô mật khẩu xuất hiện sau (cửa sổ đăng ký, nội dung tải bằng AJAX).
(function () {
    if (window.__matKhauMat) return;
    window.__matKhauMat = true;

    var css = '.mk-wrap{position:relative;display:block;width:100%}'
        + '.mk-wrap>input{padding-right:46px !important}'
        + '.mk-eye{position:absolute;top:50%;right:8px;transform:translateY(-50%);width:32px;height:32px;margin:0;padding:0;border:0;border-radius:50%;'
        + 'background:transparent;color:#5f7890;cursor:pointer;display:flex;align-items:center;justify-content:center}'
        + '.mk-eye:hover{background:rgba(47,106,156,.12);color:#24425c}'
        + '.mk-eye:focus-visible{outline:3px solid #5B9BCB;outline-offset:1px}'
        + '.mk-eye svg{width:20px;height:20px;pointer-events:none}'
        + 'input::-ms-reveal,input::-ms-clear{display:none}';
    var st = document.createElement('style');
    st.textContent = css;
    document.head.appendChild(st);

    var ATTR = 'fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"';
    var MAT_MO = '<svg viewBox="0 0 24 24" ' + ATTR + '><path d="M2 12s3.6-7 10-7 10 7 10 7-3.6 7-10 7S2 12 2 12z"/><circle cx="12" cy="12" r="3"/></svg>';
    var MAT_GACH = '<svg viewBox="0 0 24 24" ' + ATTR + '><path d="M17.94 17.94A10.9 10.9 0 0 1 12 19c-6.4 0-10-7-10-7a18.5 18.5 0 0 1 5.06-5.94M9.9 4.24A9.1 9.1 0 0 1 12 4c6.4 0 10 7 10 7a18.5 18.5 0 0 1-2.16 3.19M14.12 14.12a3 3 0 1 1-4.24-4.24"/><path d="M1 1l22 22"/></svg>';

    function them(inp) {
        if (inp.dataset.mk || !inp.parentNode) return;
        inp.dataset.mk = '1';
        var wrap = document.createElement('span');
        wrap.className = 'mk-wrap';
        inp.parentNode.insertBefore(wrap, inp);
        wrap.appendChild(inp);

        var nut = document.createElement('button');
        nut.type = 'button';
        nut.className = 'mk-eye';
        nut.setAttribute('aria-label', 'Hiện mật khẩu');
        nut.setAttribute('aria-pressed', 'false');
        nut.innerHTML = MAT_MO;
        nut.addEventListener('click', function () {
            var dangAn = inp.type === 'password';
            inp.type = dangAn ? 'text' : 'password';
            nut.innerHTML = dangAn ? MAT_GACH : MAT_MO;
            nut.setAttribute('aria-label', dangAn ? 'Ẩn mật khẩu' : 'Hiện mật khẩu');
            nut.setAttribute('aria-pressed', dangAn ? 'true' : 'false');
            inp.focus();
        });
        wrap.appendChild(nut);
    }

    function quet(goc) {
        if (goc.matches && goc.matches('input[type=password]')) them(goc);
        if (goc.querySelectorAll) goc.querySelectorAll('input[type=password]').forEach(them);
    }

    quet(document);
    new MutationObserver(function (ds) {
        ds.forEach(function (d) { d.addedNodes.forEach(function (n) { if (n.nodeType === 1) quet(n); }); });
    }).observe(document.documentElement, { childList: true, subtree: true });
})();
