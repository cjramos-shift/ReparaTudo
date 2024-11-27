namespace ReparaTudo;
using System.Net;

public class FtpService
{
    private readonly string _ftpHost;
    private readonly string _ftpUser;
    private readonly string _ftpPassword;
    private readonly ApplicationDbContext _context;

    public FtpService(ApplicationDbContext context)
    {
        _context = context;
    }

    public FtpService()
    {
        _ftpHost = _context.PARAMETRO.FirstOrDefault(h => h.Nome == "FTP_Host")?.Valor ?? string.Empty;
        _ftpUser = _context.PARAMETRO.FirstOrDefault(h => h.Nome == "FTP_User")?.Valor ?? string.Empty;
        _ftpPassword = _context.PARAMETRO.FirstOrDefault(h => h.Nome == "FTP_Password")?.Valor ?? string.Empty;
    }

    public async Task UploadFileAsync(string localFilePath, string remoteFileName)
    {
        var request = (FtpWebRequest)WebRequest.Create($"{_ftpHost}/{remoteFileName}");
        request.EnableSsl = true;
        request.Method = WebRequestMethods.Ftp.UploadFile;
        request.Credentials = new NetworkCredential(_ftpUser, _ftpPassword);

        using (var fileStream = File.OpenRead(localFilePath))
        using (var requestStream = await request.GetRequestStreamAsync())
        {
            await fileStream.CopyToAsync(requestStream);
        }
    }

    public async Task DownloadFileAsync(string remoteFileName, string localFilePath)
    {
        var request = (FtpWebRequest)WebRequest.Create($"{_ftpHost}/{remoteFileName}");
        request.Method = WebRequestMethods.Ftp.DownloadFile;
        request.Credentials = new NetworkCredential(_ftpUser, _ftpPassword);
        request.EnableSsl = true; // Habilitar FTPS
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

}