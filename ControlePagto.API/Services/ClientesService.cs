using ControlePagto.API.Data;
using ControlePagto.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace ControlePagto.API.Services
{
    public class ClientesService
    {
        private readonly ControlePgtoContext _context;
        private readonly ExpedicaoService _expedicaoService; // ✅ NOVO: injeção do serviço de expedição
        private readonly string _pastaClientes = Path.Combine(Directory.GetCurrentDirectory(), "Arquivos", "Clientes");

        // ✅ NOVO: construtor atualizado com ExpedicaoService
        public ClientesService(ControlePgtoContext context, ExpedicaoService expedicaoService)
        {
            _context = context;
            _expedicaoService = expedicaoService;
        }

        public async Task GerarNotificacaoAsync(ControlePagamento pagamento)
        {
            if (pagamento.StatusPedido == "PENDENTE") return;

            var mensagem = pagamento.StatusPedido switch
            {
                "RECUSADO" => $"Olá, {pagamento.ClienteNome} Agradecemos pelo seu pedido {pagamento.NumeroPedido}. No entanto, notamos que a sua transação não foi aprovada devido a uma falha de autenticação ou notificação de pagamento.",
                "INCONSISTENTE" => $"Olá, {pagamento.ClienteNome} Agradecemos pelo seu pedido {pagamento.NumeroPedido}. No entanto, notamos que a sua transação não foi aprovada devido a uma falha de inconsistência no pagamento.",
                "APROVADO" => $"Olá, {pagamento.ClienteNome} seu pedido {pagamento.NumeroPedido} foi aprovado com sucesso!",
                _ => null
            };

            if (mensagem == null) return;

            var notificacao = new NotificacaoCliente
            {
                ClienteCpf = pagamento.ClienteCpf,
                ClienteNome = pagamento.ClienteNome,
                NumeroPedido = pagamento.NumeroPedido,
                DataPedido = pagamento.DataPedido,
                ValorPagamento = pagamento.ValorPagamento,
                StatusPedido = pagamento.StatusPedido,
                StatusDescricao = pagamento.StatusDescricao,
                ClienteMensagem = mensagem
            };

            _context.NotificacoesClientes.Add(notificacao);
            await _context.SaveChangesAsync();

            // serviço de expedição após salvar cliente
            await _expedicaoService.GerarExpedicaoAsync(notificacao);

            // Gerar arquivo CSV com apenas ClienteMensagem
            if (!Directory.Exists(_pastaClientes))
                Directory.CreateDirectory(_pastaClientes);

            var nomeArquivo = $"{pagamento.NumeroPedido}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            var caminho = Path.Combine(_pastaClientes, nomeArquivo);

            await File.WriteAllTextAsync(caminho, notificacao.ClienteMensagem);
        }
    }
}
