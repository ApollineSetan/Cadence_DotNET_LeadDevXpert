document.addEventListener('DOMContentLoaded', function () {
    const tooltipList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipList.forEach(function (el) {
        new bootstrap.Tooltip(el);
    });
});