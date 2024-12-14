using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Minio;
using Minio.ApiEndpoints;
using Minio.DataModel.Args;

namespace ReparaTudo.Controllers;

public class FileController : Controller
{
    private readonly ILogger<FileController> _logger;
    private readonly IMinioClient _minioClient;


    private readonly string _baseDirectory;
    private ApplicationDbContext _context;

    public FileController(ApplicationDbContext context, ILogger<FileController> logger)
    {
        _logger = logger;
        _context = context;

        // Define o diretório base e garante que ele existe
        _baseDirectory = _context.PARAMETRO.Find("Dir_Anexo").Valor;

        if (!Directory.Exists(_baseDirectory))
        {
            Directory.CreateDirectory(_baseDirectory);
        }
    }

    public async Task<IActionResult> DownloadMinIO(string filePath)
    {

        if (ModelState.IsValid)
        {
            try
            {
                string bucketName = "anexo";

                // Verifica se o bucket existe
                bool bucketExists = await _minioClient.BucketExistsAsync(
                    new BucketExistsArgs().WithBucket(bucketName)
                );

                if (bucketExists)
                {
                    var listArgs = new ListObjectsArgs().WithBucket("anexo").WithRecursive(true);
                    _minioClient.ListObjectsAsync(listArgs).Subscribe(
                        item =>
                        {
                            Console.WriteLine($"Objeto encontrado: {item.Key}");
                        },
                        ex =>
                        {
                            Console.WriteLine($"Erro ao listar objetos: {ex.Message}");
                        },
                        () =>
                        {
                            Console.WriteLine("Listagem de objetos concluída.");
                        }
                    );
                }

                var statObjectArgs = new StatObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(filePath);

                var objectStat = await _minioClient.StatObjectAsync(statObjectArgs);

                // Criar MemoryStream para armazenar o conteúdo
                var memoryStream = new MemoryStream();

                // Utilizar GetObjectAsync para preencher o MemoryStream
                await _minioClient.GetObjectAsync(
                    new GetObjectArgs()
                        .WithBucket(bucketName)
                        .WithObject(filePath)
                        .WithCallbackStream(async stream =>
                        {
                            await stream.CopyToAsync(memoryStream);
                        })
                );

                memoryStream.Position = 0; // Resetar a posição para leitura
                return File(memoryStream, objectStat.ContentType);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao obter arquivo: {ex}");
                return BadRequest(new { error = ex.Message });
            }
        }

        return View("Error");
    }

    // Action para realizar o download de um arquivo
    [HttpGet, Authorize]
    public async Task<IActionResult> Download(string fileName, string ocorrencia)
    {
        try
        {
            string filePath = Path.Combine(_baseDirectory, ocorrencia, fileName);

            if (!System.IO.File.Exists(filePath))
            {
                var erro = new Log
                {
                    Descricao = $"O arquivo {fileName}, da pasta {filePath} não foi encontrado.",
                    Tipo = 2,
                    Url = "File/Download"
                };

                _context.SalvaLog(erro);

                return NotFound($"O arquivo {fileName} não foi encontrado.");
            }

            var memoryStream = new MemoryStream();
            using (var sourceStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                await sourceStream.CopyToAsync(memoryStream);
            }

            memoryStream.Position = 0; // Reseta a posição para leitura
            string contentType = "application/octet-stream"; // Ajuste conforme o tipo do arquivo
            return File(memoryStream, contentType, fileName);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao carregar o arquivo: {ex.Message}");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Upload(int ocorrenciaId, List<IFormFile> files)
    {
        if (files == null || files.Count == 0)
        {
            return BadRequest("Nenhum arquivo enviado.");
        }

        try
        {
            var anexosInseridos = new List<Anexo>();

            foreach (var file in files)
            {
                if (file.Length == 0) continue;

                // Criar subpasta com base no ID da ocorrência
                string folderPath = Path.Combine(_baseDirectory, ocorrenciaId.ToString());
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Gerar caminho completo do arquivo
                string filePath = Path.Combine(folderPath, file.FileName);

                // Salvar o arquivo no diretório
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Salvar registro na tabela ANEXO
                var anexo = new Anexo
                {
                    Nome = file.FileName,
                    Diretorio = filePath,
                    Extensao = Path.GetExtension(file.FileName),
                    DataCriacao = DateTime.Now
                };

                _context.ANEXO.Add(anexo);
                await _context.SaveChangesAsync(); // Salva o ID do anexo gerado
                anexosInseridos.Add(anexo);

                // Salvar registro na tabela OCORRENCIA_HISTORICO
                var ocorrenciaHistorico = new OcorrenciaHistorico
                {
                    Ocorrencia = ocorrenciaId,
                    Anexo = anexo.Id
                };

                _context.OCORRENCIA_HISTORICO.Add(ocorrenciaHistorico);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Arquivos enviados e salvos com sucesso."
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao fazer upload: {ex.Message}");
            return BadRequest(new { error = ex.Message });
        }
    }
}
