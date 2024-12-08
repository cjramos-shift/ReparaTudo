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
                    location.reload();  // Recarrega a página inteira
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

document.getElementById("btnSalvaAnexo").addEventListener("click", function () {
    const input = document.getElementById("arquivos");
    const ocorrenciaId = document.getElementById("ocorrenciaId").value;
    const files = input.files;

    if (files.length === 0) {
        alert("Selecione pelo menos um arquivo.");
        return;
    }

    const formData = new FormData();

    formData.append("ocorrenciaId", ocorrenciaId); // Adiciona o ID

    for (let i = 0; i < files.length; i++) {
        formData.append("files", files[i]);
    }

    fetch("/File/Upload", {
        method: "POST",
        body: formData
    }).then(response => {
        if (response.ok) {
            location.reload();
            return response.json();
        } else {
            throw new Error("Erro ao enviar arquivos.");
        }
    }).then(data => {
        console.log("Sucesso:", data);
        alert("Arquivos enviados com sucesso!");
    }).catch(error => {
        console.error("Erro:", error);
        alert("Erro ao enviar os arquivos.");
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