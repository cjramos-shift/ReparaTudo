namespace ReparaTudo;
using System.Net;
using FluentFTP;

public class FtpService
{
    private readonly string _ftpHost;
    private readonly string _ftpUser;
    private readonly string _ftpPassword;
    private readonly ApplicationDbContext _context;

    public FtpService(ApplicationDbContext context)
    {
        _context = context;
        _ftpHost = context.PARAMETRO.Where(g => g.Ativo == true).FirstOrDefault(h => h.Nome == "FTP_Host")?.Valor ?? string.Empty;
        _ftpUser = context.PARAMETRO.Where(g => g.Ativo == true).FirstOrDefault(h => h.Nome == "FTP_User")?.Valor ?? string.Empty;
        _ftpPassword = context.PARAMETRO.Where(g => g.Ativo == true).FirstOrDefault(h => h.Nome == "FTP_Password")?.Valor ?? string.Empty;
    }

    public FtpService()
    {

    }

    public async Task VerificaDiretorioFtp(string directoryPath)
    {
        // Conecta ao servidor FTP
        using (var client = new FtpClient(_ftpHost, _ftpUser, _ftpPassword))
        {
            // Conecta ao servidor FTP
            client.Connect();

            // Verifica se o diretório existe
            if (!client.DirectoryExists(directoryPath))
            {
                // Cria o diretório
                client.CreateDirectory(directoryPath);
            }
        }
    }


    public async Task UploadFileAsync(string localFilePath, string remoteFileName)
    {
        try
        {
            var request = (FtpWebRequest)WebRequest.Create($"{_ftpHost}/{remoteFileName}");
            request.EnableSsl = false;
            request.Method = WebRequestMethods.Ftp.UploadFile;
            request.Credentials = new NetworkCredential(_ftpUser, _ftpPassword);

            using (var fileStream = File.OpenRead(localFilePath))
            using (var requestStream = await request.GetRequestStreamAsync())
            {
                await fileStream.CopyToAsync(requestStream);
            }
        }
        catch (Exception ex)
        {

        }
    }

    public void UploadFile(string localFilePath, string remoteFileName)
    {
        try
        {
            // Verificar se o arquivo local existe
            if (!File.Exists(localFilePath))
            {
                Console.WriteLine($"Arquivo local não encontrado: {localFilePath}");
                return;
            }

            // Criação do cliente FTP
            var client = new FtpClient(_ftpHost)
            {
                Credentials = new NetworkCredential(_ftpUser, _ftpPassword)
            };

            // Conectar ao servidor FTP
            client.Connect();

            // Realiza o upload (usando o método UploadFile)
            client.UploadFile(localFilePath, remoteFileName, FtpRemoteExists.Overwrite, true);

            Console.WriteLine($"Arquivo {remoteFileName} enviado com sucesso para {_ftpHost}");

            // Desconectar após o upload
            client.Disconnect();
        }
        catch (Exception ex)
        {
            // Exibir a mensagem de erro
            Console.WriteLine($"Erro ao fazer upload: {ex.Message}");
            throw; // Levantar novamente a exceção para controle externo, se necessário
        }
    }

    public string RemoveCaracterEspecial(string fileName)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            fileName = fileName.Replace(c, '_');
        }

        fileName = fileName.Replace("-", "");

        return fileName;
    }


    public async Task DownloadFileAsync(string remoteFileName, string localFilePath)
    {
        try
        {
            var request = (FtpWebRequest)WebRequest.Create($"{_ftpHost}/{remoteFileName}");
            request.Method = WebRequestMethods.Ftp.DownloadFile;
            request.Credentials = new NetworkCredential(_ftpUser, _ftpPassword);
            request.EnableSsl = false; // Habilitar FTPS
            request.UsePassive = true; // Melhor compatibilidade com firewalls
            request.UseBinary = true;  // Para transferir arquivos binários
            request.KeepAlive = false; // Conexão não persistente

            using (var response = (FtpWebResponse)await request.GetResponseAsync())
            using (var responseStream = response.GetResponseStream())
            using (var fileStream = File.Create(localFilePath))
            {
                if (responseStream != null)
                {
                    await responseStream.CopyToAsync(fileStream);
                }
            }
        }
        catch (Exception e)
        {

        }
    }

}