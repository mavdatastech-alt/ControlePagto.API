using ControlePagto.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControlePagto.API.Data.Configurations
{
    public class ControlePagamentoConfiguration : IEntityTypeConfiguration<ControlePagamento>
    {
        public void Configure(EntityTypeBuilder<ControlePagamento> builder)
        {
            builder.Property(p => p.ClienteCpf)
                   .HasMaxLength(11);

            builder.Property(p => p.ClienteNome)
                   .HasMaxLength(100);

            builder.Property(p => p.StatusPedido)
                   .HasMaxLength(20);

            builder.Property(p => p.StatusDescricao)
                   .HasMaxLength(255);            
        }
    }
}
