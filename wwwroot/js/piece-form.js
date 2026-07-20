document.addEventListener('DOMContentLoaded', function () {
    const typeSelect = document.getElementById('typeSelect');
    const tempoField = document.getElementById('tempoField');

    if (!typeSelect || !tempoField) return;

    function toggleTempoField() {
        const selectedText = typeSelect.options[typeSelect.selectedIndex].text;
        tempoField.style.display = selectedText.includes('Gamme') ? 'none' : 'block';
    }

    typeSelect.addEventListener('change', toggleTempoField);
    toggleTempoField();
});