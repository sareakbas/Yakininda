// Yakınında – küçük yardımcı betikler (kütüphane kullanılmadı)

// 0) Sidebar: masaüstünde daralt/genişlet (hatırlanır), telefonda aç/kapat
(function () {
    var root = document.documentElement;
    var mobile = window.matchMedia("(max-width: 900px)");
    var toggle = document.querySelector("[data-sidebar-toggle]");
    if (!toggle) return;

    function sync() {
        var expanded = mobile.matches ? root.classList.contains("sidebar-open") : !root.classList.contains("sidebar-collapsed");
        toggle.setAttribute("aria-expanded", String(expanded));
    }
    function closeMobile() { root.classList.remove("sidebar-open"); sync(); }

    toggle.addEventListener("click", function () {
        if (mobile.matches) {
            root.classList.toggle("sidebar-open");
        } else {
            var collapsed = root.classList.toggle("sidebar-collapsed");
            try { localStorage.setItem("sidebar", collapsed ? "collapsed" : "open"); } catch (e) { }
        }
        sync();
    });
    document.querySelectorAll("[data-sidebar-close]").forEach(function (el) { el.addEventListener("click", closeMobile); });
    document.addEventListener("keydown", function (e) { if (e.key === "Escape") closeMobile(); });
    mobile.addEventListener("change", closeMobile);
    sync();
})();

// 1) Yazı boyutu: A− / A+ düğmeleri. Seçim tarayıcıda hatırlanır.
(function () {
    var MAX = 2;
    function current() { return parseInt(document.documentElement.dataset.textSize || "0", 10); }
    function set(size) {
        size = Math.max(0, Math.min(MAX, size));
        document.documentElement.dataset.textSize = String(size);
        try { localStorage.setItem("textSize", String(size)); } catch (e) { }
    }
    document.querySelectorAll("button[data-text-size]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            set(current() + (btn.dataset.textSize === "up" ? 1 : -1));
        });
    });
})();

// 2) İl → İlçe → Mahalle açılır menüleri
(function () {
    function clear(select) {
        if (!select) return;
        var first = select.options[0];
        select.innerHTML = "";
        select.appendChild(first);
        select.value = "0";
        clear(document.getElementById(select.dataset.cascadeTarget));
    }

    document.querySelectorAll("[data-cascade-target]").forEach(function (source) {
        source.addEventListener("change", async function () {
            var target = document.getElementById(source.dataset.cascadeTarget);
            clear(target);
            if (!source.value || source.value === "0") return;
            try {
                var response = await fetch(source.dataset.cascadeUrl + "?id=" + encodeURIComponent(source.value));
                var items = await response.json();
                items.forEach(function (item) {
                    var option = document.createElement("option");
                    option.value = item.id;
                    option.textContent = item.name;
                    target.appendChild(option);
                });
                target.focus();
            } catch (e) {
                alert("Liste yüklenemedi. Lütfen sayfayı yenileyin.");
            }
        });
    });
})();

// 3) Şifreyi göster / gizle
document.querySelectorAll("[data-toggle-password]").forEach(function (btn) {
    btn.addEventListener("click", function () {
        var input = document.getElementById(btn.dataset.togglePassword);
        var show = input.type === "password";
        input.type = show ? "text" : "password";
        btn.textContent = show ? "Gizle" : "Göster";
    });
});

// 4) Önemli işlemlerden önce "Emin misiniz?" sorusu
document.querySelectorAll("form[data-confirm]").forEach(function (form) {
    form.addEventListener("submit", function (e) {
        if (!confirm(form.dataset.confirm)) e.preventDefault();
    });
});

// 5) Mesajlar açılınca en son mesaja kaydır
(function () {
    var chat = document.querySelector(".chat");
    if (chat) chat.scrollTop = chat.scrollHeight;
})();
