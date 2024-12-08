document.addEventListener('DOMContentLoaded', function () {
    // Função para remover automaticamente os alertas após 5 segundos
    function autoCloseAlerts() {
        const alerts = document.querySelectorAll('.alert');
        alerts.forEach(function (alert) {
            // Use o método do Bootstrap para fechar o alerta após 5 segundos
            if (!alert.classList.contains('show-permanent')) {
                setTimeout(function () {
                    const bsAlert = new bootstrap.Alert(alert);
                    bsAlert.close();
                }, 8000);
            }
        });
    }

    // Chame a função quando o DOM estiver carregado
    autoCloseAlerts();
});