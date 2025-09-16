using ControlePagto.API.Data;
using ControlePagto.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace ControlePagto.API.Services
{
    public class ControlePagamentosService
    {
        private readonly ControlePgtoContext _context;
        private readonly ClientesService _clientesService; // Injeção do serviço de clientes
        private readonly string _pastaArquivos = Path.Combine(Directory.GetCurrentDirectory(), "Arquivos", "Pedidos");

        // Construtor atualizado com ClientesService
        public ControlePagamentosService(ControlePgtoContext context, ClientesService clientesService)
        {
            _context = context;
            _clientesService = clientesService;
        }

        public async Task ProcessarArquivosAsync()
        {
            if (!Directory.Exists(_pastaArquivos)) return;

            var arquivos = Directory.GetFiles(_pastaArquivos, "*.csv");

            foreach (var caminho in arquivos)
            {
                var linhas = await File.ReadAllLinesAsync(caminho);
                if (linhas.Length == 0) continue;

                var dados = linhas[0].Split(';');
                if (dados.Length < 8) continue;

                var numeroPedido = long.Parse(dados[2]);
                var pagamento = await _context.ControlePagamentos.FirstOrDefaultAsync(p => p.NumeroPedido == numeroPedido);

                if (pagamento == null)
                {
                    pagamento = new ControlePagamento
                    {
                        NumeroPedido = numeroPedido
                    };
                    _context.ControlePagamentos.Add(pagamento);
                }

                pagamento.ClienteCpf = dados[0];
                pagamento.ClienteNome = dados[1];
                pagamento.DataPedido = DateTime.Parse(dados[3], new CultureInfo("pt-BR"));
                pagamento.ValorPedido = double.Parse(dados[4], CultureInfo.InvariantCulture);
                pagamento.ValorPagamento = double.Parse(dados[5], CultureInfo.InvariantCulture);
                pagamento.NotificacaoPagamento = bool.Parse(dados[6]);
                pagamento.AutenticidadePagamento = bool.Parse(dados[7]);

                pagamento.ValidadePagamento = false;
                pagamento.StatusPedido = string.Empty;
                pagamento.StatusDescricao = string.Empty;

                // Regras de validação
                if (pagamento.ValorPagamento == 0)
                {
                    pagamento.ValidadePagamento = false;
                    pagamento.StatusPedido = "PENDENTE";
                    pagamento.StatusDescricao = "Aguardando confirmação do pagamento";
                }
                else if (string.IsNullOrEmpty(pagamento.StatusPedido) && pagamento.ValorPedido != pagamento.ValorPagamento)
                {
                    pagamento.ValidadePagamento = true;
                    pagamento.StatusPedido = "INCONSISTENTE";
                    pagamento.StatusDescricao = "Valor pago diferente do valor esperado";
                }
                else if (string.IsNullOrEmpty(pagamento.StatusPedido) && !pagamento.NotificacaoPagamento)
                {
                    pagamento.StatusPedido = "RECUSADO";
                    pagamento.StatusDescricao = "Falha na verificação de notificação de pagamento.";
                }
                else if (string.IsNullOrEmpty(pagamento.StatusPedido) && !pagamento.AutenticidadePagamento)
                {
                    pagamento.StatusPedido = "RECUSADO";
                    pagamento.StatusDescricao = "Falha na verificação de autenticidade.";
                }
                else if (string.IsNullOrEmpty(pagamento.StatusPedido))
                {
                    pagamento.ValidadePagamento = true;
                    pagamento.StatusPedido = "APROVADO";
                    pagamento.StatusDescricao = "Pagamento confirmado com sucesso";
                }

                await _context.SaveChangesAsync();

                // Chama o serviço de Notificação do Cliente 
                await _clientesService.GerarNotificacaoAsync(pagamento);

                File.Delete(caminho);
            }
        }
    }
}
