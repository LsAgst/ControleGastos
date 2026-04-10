using System.ComponentModel.DataAnnotations;

namespace ControleGastos.Api.Entities
{
    public enum Finalidade
    {
        Receita = 0,  // Só para ganhos
        Despesa = 1,  // Só para gastos
        Ambas = 2     // Pode ser usado em receitas e despesas (ex: transferências)
    }

    // Classifica as transações (ex: Alimentação, Salário, Transporte)
    public class Categoria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Descrição é obrigatória")]
        [StringLength(400, ErrorMessage = "Descrição deve ter no máximo 400 caracteres")]
        public string Descricao { get; set; }

        // Valida se a categoria pode ser usada com o tipo da transação
        public Finalidade Finalidade { get; set; }
    }
}