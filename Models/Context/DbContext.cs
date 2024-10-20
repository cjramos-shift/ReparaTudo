using Microsoft.EntityFrameworkCore;

namespace ReparaTudo
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Defina as suas tabelas aqui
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
    }
}
