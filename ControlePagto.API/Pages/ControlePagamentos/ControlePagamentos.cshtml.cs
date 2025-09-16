using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ControlePagto.API.Data;
using ControlePagto.API.Models;
using ControlePagto.API.Services;

namespace ControlePagto.API.Pages.ControlePagamentos
{
    public class ControlePagamentosModel : PageModel
    {
        private readonly ControlePgtoContext _context;
        private readonly ControlePagamentosService _servico;

        public ControlePagamentosModel(ControlePgtoContext context, ControlePagamentosService servico)
        {
            _context = context;
            _servico = servico;
        }

        public IList<ControlePagamento> ListaPagamentos { get; set; } = new List<ControlePagamento>();

        public async Task OnGetAsync()
        {
            // Processa os arquivos CSV ao entrar na página
            await _servico.ProcessarArquivosAsync();

            // Carrega os dados atualizados do banco
            ListaPagamentos = await _context.ControlePagamentos
                .OrderByDescending(c => c.DataPedido)
                .ToListAsync();
        }
    }
}
