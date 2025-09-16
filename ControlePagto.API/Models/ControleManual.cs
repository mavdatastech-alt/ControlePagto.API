namespace ControlePagto.API.Models
{
    public class ControleManual
    {
        public long Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public DateTime DataControleManual { get; set; }
        public string JustificaAlteracao { get; set; } = string.Empty;

        public ControlePagamento ControlePagamento { get; set; }               

        public ControleManual() { }

    }

}
