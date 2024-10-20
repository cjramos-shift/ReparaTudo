// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Modal Solicitar orçamento
$(document).ready(function () {
    $('#btnOpenModal').on('click', function () {
        var url = $(this).data('url'); // Obtém a URL armazenada no botão
        var viewName = $(this).data('partial'); // Obtém o nome da view

        $.ajax({
            url: url,
            type: 'GET',
            data: { viewName: viewName },
            success: function (data) {
                $('#modalContent').html(data); // Insere o conteúdo no corpo do modal
                $('#dynamicModal').modal('show'); // Exibe o modal
            },
            error: function () {
                alert('Erro ao carregar o conteúdo.');
            }
        });
    });
});


// Função para ajustar dinamicamente o padding-top do main
function adjustPadding() {
    // Pega a altura do header/nav
    const navbarHeight = document.querySelector('.navbar').offsetHeight;
    // Aplica o padding-top ao main com base na altura da navbar
    document.querySelector('main').style.paddingTop = `${navbarHeight}px`;
}

// Chama a função quando a página carrega
window.onload = adjustPadding;

// Reajusta o padding caso a janela seja redimensionada (ex: dispositivos móveis)
window.onresize = adjustPadding;