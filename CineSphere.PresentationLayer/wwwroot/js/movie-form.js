// Admin > Yeni Film formu (Areas/Admin/Views/AdminMovie/CreateMovie.cshtml)
// Canlı önizleme, karakter sayaçları, istemci doğrulaması ve kaydedilmemiş değişiklik uyarısı.
// Sunucu POST'ta MovieValidator ile yeniden doğrular.
(() => {
    'use strict';

    const form = document.getElementById('movieForm');
    if (!form) return;

    const $ = (id) => document.getElementById(id);
    // Alanlar id ile okunur: ASP.NET işaret kutularının yanına aynı adla gizli bir 'false' alanı ekler
    const field = (name) => $(name);

    /* Önizleme ============================================================= */
    const formatDuration = (minutes) => {
        if (!(minutes > 0)) return '';
        return minutes >= 60 ? `${Math.floor(minutes / 60)} sa ${minutes % 60} dk` : `${minutes} dk`;
    };

    const renderPreview = () => {
        const title = field('MovieTitle').value.trim();
        const previewTitle = $('previewTitle');
        previewTitle.textContent = title || 'Film adı';
        previewTitle.classList.toggle('is-empty', !title);

        const select = field('CategoryId');
        const category = select.value ? select.options[select.selectedIndex].text : '';
        const date = field('MovieReleaseDate').value;
        const year = date ? date.slice(0, 4) : '';
        const duration = formatDuration(Number(field('MovieDuration').value));
        $('previewMeta').textContent = [year, duration, category].filter(Boolean).join(', ') || 'Yıl, süre ve kategori';

        const published = $('statusPublished').checked;
        const status = $('previewStatus');
        status.className = `status ${published ? 'status--active' : 'status--inactive'}`;
        status.textContent = published ? 'Yayında' : 'Taslak';
        $('previewFeatured').hidden = !field('MovieIsFeatured').checked;
        $('previewTrending').hidden = !field('MovieIsTrending').checked;

        document.querySelectorAll('[data-counter]').forEach((counter) => {
            const input = field(counter.dataset.counter);
            if (!input) return;
            const max = input.maxLength;
            counter.textContent = `${input.value.length} / ${max}`;
            counter.classList.toggle('is-near', max > 0 && input.value.length >= max * 0.9);
        });
    };

    // Afiş adresi değişince önizleme yeniden yüklenir; açılamazsa ikon kalır
    const poster = $('previewPoster');
    let posterTimer = 0;
    const renderPoster = () => {
        clearTimeout(posterTimer);
        posterTimer = setTimeout(() => {
            const old = poster.querySelector('img');
            if (old) old.remove();
            const url = field('MoviePosterUrl').value.trim();
            if (!/^https?:\/\//i.test(url)) return;
            const img = document.createElement('img');
            img.alt = '';
            img.addEventListener('error', () => img.remove());
            img.src = url;
            poster.append(img);
        }, 300);
    };

    /* Doğrulama ============================================================ */
    const isUrl = (value) => /^https?:\/\/\S+$/i.test(value);
    const urlMessage = 'Adres http:// veya https:// ile başlamalıdır.';
    const rules = {
        MovieTitle: (v) => !v.trim() ? 'Film adı zorunludur.' : '',
        CategoryId: (v) => !v ? 'Bir kategori seçin.' : '',
        MovieOverview: (v) => !v.trim() ? 'Kısa özet zorunludur.' : '',
        MoviePosterUrl: (v) => !v.trim() ? 'Afiş adresi zorunludur.' : !isUrl(v.trim()) ? urlMessage : '',
        MovieBackdropUrl: (v) => v.trim() && !isUrl(v.trim()) ? urlMessage : '',
        MovieTrailerUrl: (v) => v.trim() && !isUrl(v.trim()) ? urlMessage : '',
        MovieReleaseDate: (v) => !v ? 'Vizyon tarihini girin.' : '',
        MovieDuration: (v) => !(Number(v) >= 1 && Number(v) <= 600) ? 'Süre 1 ile 600 dakika arasında olmalıdır.' : '',
        MovieImdbRating: (v) => v === '' || Number(v) < 0 || Number(v) > 10 ? 'IMDb puanı 0 ile 10 arasında olmalıdır.' : '',
        MovieAgeRating: (v) => !v ? 'Yaş sınırını seçin.' : '',
        MovieBudget: (v) => v !== '' && Number(v) < 0 ? 'Bütçe negatif olamaz.' : '',
        MovieBoxOffice: (v) => v !== '' && Number(v) < 0 ? 'Gişe negatif olamaz.' : ''
    };

    const showError = (name, message) => {
        const input = field(name);
        const error = document.querySelector(`[data-valmsg-for="${name}"]`);
        if (error) error.textContent = message;
        if (!input) return;
        if (message) input.setAttribute('aria-invalid', 'true');
        else input.removeAttribute('aria-invalid');
    };

    // Sunucudan hatayla dönüldüyse alanlar kırmızı görünsün
    document.querySelectorAll('.field__error').forEach((error) => {
        const name = error.dataset.valmsgFor;
        const input = name ? field(name) : null;
        if (input && error.textContent.trim()) input.setAttribute('aria-invalid', 'true');
    });

    let triedToSubmit = false;
    const check = (name) => {
        const message = rules[name](field(name).value);
        // İlk kaydetme denemesinden önce yazarken hata eklenmez, yalnızca düzeltilir
        if (triedToSubmit || !message) showError(name, message);
    };

    form.addEventListener('input', (event) => {
        const name = event.target.id;
        renderPreview();
        if (name === 'MoviePosterUrl') renderPoster();
        if (rules[name]) check(name);
    });
    form.addEventListener('change', (event) => {
        const name = event.target.id;
        renderPreview();
        if (rules[name]) check(name);
    });
    form.addEventListener('focusout', (event) => {
        const name = event.target.id;
        const value = event.target.value;
        if (rules[name] && value !== '') showError(name, rules[name](value));
    });

    /* Kaydedilmemiş değişiklikler ========================================== */
    const snapshot = () => {
        const data = new FormData(form);
        data.delete('__RequestVerificationToken');
        return new URLSearchParams(data).toString();
    };
    const initial = snapshot();
    let submitting = false;
    window.addEventListener('beforeunload', (event) => {
        if (submitting || snapshot() === initial) return;
        event.preventDefault();
        event.returnValue = '';
    });

    /* Gönderim ============================================================= */
    form.addEventListener('submit', (event) => {
        triedToSubmit = true;
        const invalid = Object.keys(rules).filter((name) => {
            const message = rules[name](field(name).value);
            showError(name, message);
            return message !== '';
        });
        if (invalid.length) {
            event.preventDefault();
            field(invalid[0]).focus();
            return;
        }
        submitting = true;
        const button = $('submitButton');
        button.disabled = true;
        button.querySelector('span').textContent = 'Kaydediliyor…';
    });

    renderPreview();
    renderPoster();
})();
