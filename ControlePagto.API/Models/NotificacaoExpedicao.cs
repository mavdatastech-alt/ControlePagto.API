using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ControlePagto.API.Models
{
    public class NotificacaoExpedicao
    {
        public long Id { get; set; }
        [Required]
        [MinLength(2)]
        public string ClienteCpf { get; set; }
        [ValidateNever]
        public string ClienteNome { get; set; }
        [ValidateNever]
        public long NumeroPedido { get; set; }
        [ValidateNever]
        public DateTime DataPedido { get; set; }
        [ValidateNever]
        public double ValorPagamento { get; set; }
        [ValidateNever]
        public string StatusPedido { get; set; }
        [ValidateNever]
        public string StatusDescricao { get; set; }
        [ValidateNever]
        public string ExpedicaoMensagem { get; set; } = string.Empty;

        public NotificacaoExpedicao() { }

    }
}
