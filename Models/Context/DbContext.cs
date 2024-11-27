using Microsoft.EntityFrameworkCore;

namespace ReparaTudo
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tabelas
        public DbSet<Anexo> ANEXO { get; set; }
        public DbSet<Cliente> CLIENTE { get; set; }
        public DbSet<Endereco> ENDERECO { get; set; }
        public DbSet<EnderecoCliente> ENDERECO_CLIENTE { get; set; }
        public DbSet<Servico> SERVICO { get; set; }
        public DbSet<Grupo> GRUPO { get; set; }
        public DbSet<GrupoServico> GRUPO_SERVICO { get; set; }
        public DbSet<Historico> HISTORICO { get; set; }
        public DbSet<Ocorrencia> OCORRENCIA { get; set; }
        public DbSet<OcorrenciaHistorico> OCORRENCIA_HISTORICO { get; set; }
        public DbSet<Status> STATUS { get; set; }
        public DbSet<Perfil> PERFIL { get; set; }
        public DbSet<Usuario> USUARIO { get; set; }
        public DbSet<UsuarioPerfil> USUARIO_PERFIL { get; set; }
        public DbSet<Log> LOG { get; set; }
        public DbSet<Parametro> PARAMETRO { get; set; }

        // Views
        public DbSet<V_HistoricoOcorrencia> V_HISTORICO_OCORRENCIA { get; set; }
        public DbSet<V_EnderecoCliente> V_ENDERECO_CLIENTE { get; set; }
        public DbSet<V_Clientes> V_CLIENTES { get; set;}

        // Procedures
        public DbSet<P_BUSCA_OCORRENCIA> BuscaOcorrencia { get; set; }

        public async Task<OcorrenciaViewModel> BuscarOcorrenciasPorId(int IdOcorrencia)
        {
            var ocorrencia = new OcorrenciaViewModel();
            try
            {
                var result = await BuscaOcorrencia
                    .FromSqlRaw("CALL P_BUSCA_OCORRENCIA(@p0)", IdOcorrencia)
                    .ToListAsync();

                ocorrencia = result
                                .Select(r => new OcorrenciaViewModel
                                {
                                    IdOcorrencia = r.IdOcorrencia,
                                    IdStatus = (int)r.IdStatus,
                                    Status = r.Status,
                                    IdResponsavel = r.IdResponsavel,
                                    Responsavel = r.Responsavel,
                                    Cliente = r.Cliente,
                                    CPF = r.CPF,
                                    Telefone = r.Telefone,
                                    Celular = r.Celular,
                                    Email = r.Email,
                                    CEP = r.CEP,
                                    Estado = r.Estado,
                                    Cidade = r.Cidade,
                                    Logradouro = r.Logradouro,
                                    Bairro = r.Bairro,
                                    Numero = r.Numero,
                                    Complemento = r.Complemento,
                                    IdGrupo = (int)r.IdGrupo,
                                    IdServico = (int)r.IdServico,
                                    Grupo = r.Grupo,
                                    Servico = r.Servico,
                                    HistoricoDescricao = "",
                                    DataCriacao = r.DataCriacao
                                }).FirstOrDefault();
            }
            catch (Exception ex)
            {
                var erro = new Log
                {
                    Codigo = ex.Source,
                    Descricao = ex.Message,
                    Tipo = 2,
                    Url = "BuscarOcorrenciasPorId"
                };

                SalvaLog(erro);
            }

            return ocorrencia;
        }

        public void SalvaLog(Log log)
        {
            LOG.Add(log);
            SaveChanges();
        }
    }
}
