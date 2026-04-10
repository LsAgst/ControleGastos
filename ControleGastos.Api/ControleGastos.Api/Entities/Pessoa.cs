using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ControleGastos.Api.Entities
{
    public class Pessoa
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(200, ErrorMessage = "Nome deve ter no máximo 200 caracteres")]
        public string Nome { get; set; }

        // Usada para validar regras (ex: menor de 18 só pode ter despesas)
        [Range(0, int.MaxValue, ErrorMessage = "Idade inválida")]
        public int Idade { get; set; }

        // Lista de transações desta pessoa (ignorada no JSON para evitar loop)
        [JsonIgnore]
        public List<Transacao> Transacoes { get; set; } = new();
    }
}