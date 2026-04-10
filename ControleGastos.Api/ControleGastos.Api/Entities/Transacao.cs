using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ControleGastos.Api.Entities
{
    public enum TipoTransacao
    {
        Despesa = 0,  // Saída (gasto)
        Receita = 1   // Entrada (ganho)
    }

    public class Transacao
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Descrição é obrigatória")]
        [StringLength(400, ErrorMessage = "Descrição deve ter no máximo 400 caracteres")]
        public string Descricao { get; set; }

        // Sempre positivo (o tipo define se é entrada ou saída)
        [Range(0.01, double.MaxValue, ErrorMessage = "Valor deve ser positivo")]
        public decimal Valor { get; set; }

        [Required(ErrorMessage = "Tipo é obrigatório")]
        public TipoTransacao Tipo { get; set; }

        public int CategoriaId { get; set; }

        [JsonIgnore]
        public Categoria? Categoria { get; set; }

        public int PessoaId { get; set; }

        [JsonIgnore]
        public Pessoa? Pessoa { get; set; }
    }
}