document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("ocorrenciaForm");

    form.addEventListener("submit", async (e) => {
        e.preventDefault(); // Impede o comportamento padrão de recarregar a página

        const formData = new FormData(form); // Obtém os dados do formulário
        const url = form.action; // Pega a URL definida no BeginForm

        try {
            const response = await fetch(url, {
                method: "POST",
                body: new URLSearchParams(formData),
            });

            if (response.ok) {
                const result = await response.json(); // Assumindo que o controller retorna JSON
                if (result.success) {
                    alert(result.message); // Substitua por um toast ou mensagem visual
                    location.reload();  // Isso recarrega a página inteira
                } else {
                    alert("Erro ao salvar a ocorrência: " + result.message);
                }
            } else {
                alert("Erro na requisição: " + response.statusText);
            }
        } catch (error) {
            alert("Erro inesperado: " + error.message);
        }
    });
});

document.getElementById("dropGrupo").addEventListener("change", function () {
    var grupoId = this.value;
    var servicoDropdown = document.getElementById("dropServico");

    // Limpa os itens atuais
    servicoDropdown.innerHTML = '<option value="">Selecione</option>';

    if (grupoId) {
        fetch('/Adm/GetServicosPorGrupo?idGrupo=' + grupoId)
            .then(response => response.json())
            .then(data => {
                data.forEach(function (item) {
                    var option = document.createElement("option");
                    option.value = item.value;
                    option.textContent = item.text;
                    servicoDropdown.appendChild(option);
                });
            })
            .catch(error => console.error('Erro ao buscar serviços:', error));
    }
});