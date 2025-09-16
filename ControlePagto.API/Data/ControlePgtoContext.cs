using ControlePagto.API.Models;
using ControlePagto.API.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace ControlePagto.API.Data
{
    public class ControlePgtoContext : DbContext
    {
        public ControlePgtoContext(DbContextOptions<ControlePgtoContext> options)
            : base(options)
        {
        }

        public DbSet<ControlePagamento> ControlePagamentos { get; set; }

        public DbSet<NotificacaoCliente> NotificacoesClientes { get; set; }

        public DbSet<NotificacaoExpedicao> NotificacoesExpedicao { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ControlePagamentoConfiguration());
        }
    }
}
