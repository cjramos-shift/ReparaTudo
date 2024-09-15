// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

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
