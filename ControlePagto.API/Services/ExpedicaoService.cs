using ControlePagto.API.Data;
using ControlePagto.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace ControlePagto.API.Services
{
    public class ExpedicaoService
    {
        private readonly ControlePgtoContext _context;
        private readonly string _pastaExpedicao = Path.Combine(Directory.GetCurrentDirectory(), "Arquivos", "Expedicao");

        public ExpedicaoService(ControlePgtoContext context)
        {
            _context = context;
        }

        public async Task GerarExpedicaoAsync(NotificacaoCliente cliente)
        {
            if (cliente.StatusPedido != "APROVADO") return;

            var mensagem = $"Olá, Equipe de Expedição. O pedido #{cliente.NumeroPedido} do cliente {cliente.ClienteNome} foi aprovado e está pronto para ser enviado.";

            var expedicao = new NotificacaoExpedicao
            {
                ClienteCpf = cliente.ClienteCpf,
                ClienteNome = cliente.ClienteNome,
                NumeroPedido = cliente.NumeroPedido,
                DataPedido = cliente.DataPedido,
                ValorPagamento = cliente.ValorPagamento,
                StatusPedido = cliente.StatusPedido,
                StatusDescricao = cliente.StatusDescricao,
                ExpedicaoMensagem = mensagem
            };

            _context.NotificacoesExpedicao.Add(expedicao);
            await _context.SaveChangesAsync();

            if (!Directory.Exists(_pastaExpedicao))
                Directory.CreateDirectory(_pastaExpedicao);

            var nomeArquivo = $"{cliente.NumeroPedido}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            var caminho = Path.Combine(_pastaExpedicao, nomeArquivo);

            await File.WriteAllTextAsync(caminho, expedicao.ExpedicaoMensagem);
        }
    }
}
