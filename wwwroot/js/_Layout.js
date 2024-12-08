$(document).ready(function() {
    $('#formOrcamento').on('submit', function(e) {
        e.preventDefault(); // Impede o envio tradicional do formulário

        $.ajax({
            url: $(this).attr('SolicitaOrcamento'),
            type: 'POST',
            data: $(this).serialize(),
            success: function(result) {
                if (result.success) {
                    // Sucesso - pode fechar o modal ou mostrar mensagem
                    $('#dynamicModal').modal('hide');
                    // Ou mostrar mensagem de sucesso
                    showSuccessMessage("Orçamento solicitado com sucesso!");
                } else {
                    // Erro - atualiza o conteúdo do modal
                    $('#modalContent').html(result);
                }
            },
            error: function() {
                // Tratamento de erro de requisição
                showErrorMessage("Erro ao processar a solicitação.");
            }
        });
    });
});

function showSuccessMessage(message) {
    // Função para mostrar mensagem de sucesso
    $('.alert-container').html(`
        <div class="alert alert-success alert-dismissible fade show" role="alert">
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        </div>
    `);
}

function showErrorMessage(message) {
    // Função para mostrar mensagem de erro
    $('.alert-container').html(`
        <div class="alert alert-danger alert-dismissible fade show" role="alert">
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        </div>
    `);
}