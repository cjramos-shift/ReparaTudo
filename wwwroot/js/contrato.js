// Inicializa o Signature Pad
const canvas = document.getElementById('signaturePad');
const signaturePad = new SignaturePad(canvas);

// Ajustar o tamanho do canvas
function resizeCanvas() {
    const ratio = Math.max(window.devicePixelRatio || 1, 1);
    canvas.width = canvas.offsetWidth * ratio;
    canvas.height = canvas.offsetHeight * ratio;
    canvas.getContext('2d').scale(ratio, ratio);
    signaturePad.clear(); // Limpa a assinatura após o redimensionamento
}
window.addEventListener('resize', resizeCanvas);
resizeCanvas();

// Botão para limpar assinatura
document.getElementById('clearBtn').addEventListener('click', () => {
    signaturePad.clear();
});

// Botão para salvar PDF
document.getElementById('savePdfBtn').addEventListener('click', async () => {
    if (signaturePad.isEmpty()) {
        alert('Por favor, adicione sua assinatura.');
        return;
    }

    // Converte a assinatura em imagem Base64
    const assinatura = signaturePad.toDataURL('image/png');

    // Envia a assinatura para o servidor para gerar o PDF
    const response = await fetch('/Adm/GerarPDF', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ assinatura: assinatura })
    });

    if (response.ok) {
        const blob = await response.blob();
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'ContratoServico.pdf';
        document.body.appendChild(a);
        a.click();
        a.remove();
    } else {
        alert('Erro ao gerar o PDF.');
    }
});