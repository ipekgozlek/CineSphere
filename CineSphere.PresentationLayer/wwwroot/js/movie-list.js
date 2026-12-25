// Admin > Filmler sayfasının scripti (Areas/Admin/Views/Movie/MovieList.cshtml)
document.addEventListener('DOMContentLoaded', () => {
    /** @param {string} id */
    const byId = (id) => document.getElementById(id);

    const rows = /** @type {HTMLTableRowElement[]} */ (Array.from(document.querySelectorAll('#movieRows tr')));
    const search = /** @type {HTMLInputElement | null} */ (byId('movieSearch'));
    const category = /** @type {HTMLSelectElement | null} */ (byId('categoryFilter'));
    const status = /** @type {HTMLSelectElement | null} */ (byId('statusFilter'));
    const table = byId('movieTable');
    const filterEmpty = byId('filterEmpty');
    const tableInfo = byId('tableInfo');

    // Arama, kategori ve durum filtresi (film yoksa bu kısım çalışmaz)
    if (table && filterEmpty && tableInfo && search && category && status) {
        /** @param {HTMLTableRowElement} row */
        const matchesStatus = (row) => {
            switch (status.value) {
                case 'published': return row.dataset.published === 'true';
                case 'draft': return row.dataset.published === 'false';
                case 'featured': return row.dataset.featured === 'true';
                case 'trending': return row.dataset.trending === 'true';
                default: return true;
            }
        };

        const filter = () => {
            const words = search.value.trim().toLocaleLowerCase('tr');
            let shown = 0;
            rows.forEach((row) => {
                const title = (row.dataset.title || '').toLocaleLowerCase('tr');
                const match = title.includes(words)
                    && (category.value === 'all' || row.dataset.category === category.value)
                    && matchesStatus(row);
                row.hidden = !match;
                if (match) shown++;
            });
            table.hidden = shown === 0;
            filterEmpty.hidden = shown > 0;
            tableInfo.textContent = shown === rows.length
                ? `${rows.length} film`
                : `${rows.length} filmden ${shown} tanesi gösteriliyor`;
        };
        search.addEventListener('input', filter);
        category.addEventListener('change', filter);
        status.addEventListener('change', filter);
    }

    // Afiş yüklenemezse film ikonu görünür
    /** @type {NodeListOf<HTMLImageElement>} */ (document.querySelectorAll('.movie-cell__poster img')).forEach((img) => {
        const remove = () => img.remove();
        if (img.complete && img.naturalWidth === 0) remove();
        else img.addEventListener('error', remove);
    });

    /**
     * Bootstrap modal olayında pencereyi açan butonu verir.
     * @param {Event} event
     * @returns {HTMLElement | null}
     */
    const opener = (event) => /** @type {{ relatedTarget?: HTMLElement }} */(event).relatedTarget || null;

    // Detay penceresi: tıklanan filmin şablonunu içine kopyalar
    const movieModal = byId('movieModal');
    const movieModalBody = byId('movieModalBody');
    if (movieModal && movieModalBody) {
        movieModal.addEventListener('show.bs.modal', (event) => {
            const id = opener(event)?.dataset.movie;
            const template = id ? /** @type {HTMLTemplateElement | null} */ (byId(`movie-detail-${id}`)) : null;
            if (!template) { event.preventDefault(); return; }
            movieModalBody.replaceChildren(template.content.cloneNode(true));
            movieModalBody.querySelectorAll('img').forEach((img) => img.addEventListener('error', () => img.remove()));
        });
    }

    // Silme penceresi: tıklanan filmin adını ve adresini alır
    const deleteModal = byId('deleteModal');
    const deleteForm = /** @type {HTMLFormElement | null} */ (byId('deleteForm'));
    const deleteTitle = byId('deleteTitle');
    const deleteSubmit = /** @type {HTMLButtonElement | null} */ (byId('deleteSubmit'));
    if (deleteModal && deleteForm && deleteTitle && deleteSubmit) {
        deleteModal.addEventListener('show.bs.modal', (event) => {
            const button = opener(event);
            const url = button?.dataset.url;
            if (!button || !url) { event.preventDefault(); return; }
            deleteForm.action = url;
            deleteTitle.textContent = `${button.dataset.name || 'Film'} silinsin mi?`;
        });
        // Çift tıklamayla iki kez silme isteği gitmesin
        deleteForm.addEventListener('submit', () => { deleteSubmit.disabled = true; });
    }

    // Sonuç bildirimi
    const toast = byId('resultToast');
    const bs = /** @type {any} */ (window).bootstrap;
    if (toast && bs) bs.Toast.getOrCreateInstance(toast).show();
});
