using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Entities;

namespace ControleGastos.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Transacao> Transacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Uma pessoa tem várias transações (cascade delete)
            modelBuilder.Entity<Pessoa>()
                .HasMany(p => p.Transacoes)
                .WithOne(t => t.Pessoa)
                .HasForeignKey(t => t.PessoaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Valor monetário com 2 casas decimais
            modelBuilder.Entity<Transacao>()
                .Property(t => t.Valor)
                .HasPrecision(10, 2);

            // Dados iniciais para testes

            modelBuilder.Entity<Pessoa>().HasData(
                // Adultos - podem ter receitas e despesas
                new Pessoa { Id = 1, Nome = "João Silva", Idade = 30 },
                new Pessoa { Id = 2, Nome = "Maria Santos", Idade = 25 },
                new Pessoa { Id = 3, Nome = "Pedro Oliveira", Idade = 45 },
                new Pessoa { Id = 4, Nome = "Ana Costa", Idade = 28 },
                // Menores - só podem ter despesas
                new Pessoa { Id = 5, Nome = "Lucas Souza", Idade = 16 },
                new Pessoa { Id = 6, Nome = "Julia Almeida", Idade = 14 },
                new Pessoa { Id = 7, Nome = "Roberto Mendes", Idade = 18 },
                new Pessoa { Id = 8, Nome = "Carla Lima", Idade = 17 }
            );

            modelBuilder.Entity<Categoria>().HasData(
                // Despesas
                new Categoria { Id = 1, Descricao = "Alimentação", Finalidade = Finalidade.Despesa },
                new Categoria { Id = 2, Descricao = "Transporte", Finalidade = Finalidade.Despesa },
                new Categoria { Id = 3, Descricao = "Lazer", Finalidade = Finalidade.Despesa },
                new Categoria { Id = 4, Descricao = "Saúde", Finalidade = Finalidade.Despesa },
                new Categoria { Id = 5, Descricao = "Educação", Finalidade = Finalidade.Despesa },
                new Categoria { Id = 6, Descricao = "Moradia", Finalidade = Finalidade.Despesa },
                new Categoria { Id = 7, Descricao = "Vestuário", Finalidade = Finalidade.Despesa },
                // Receitas
                new Categoria { Id = 8, Descricao = "Salário", Finalidade = Finalidade.Receita },
                new Categoria { Id = 9, Descricao = "Investimentos", Finalidade = Finalidade.Receita },
                new Categoria { Id = 10, Descricao = "Freelance", Finalidade = Finalidade.Receita },
                new Categoria { Id = 11, Descricao = "Aluguel Recebido", Finalidade = Finalidade.Receita },
                new Categoria { Id = 12, Descricao = "Bônus", Finalidade = Finalidade.Receita },
                // Ambas
                new Categoria { Id = 13, Descricao = "Diversos", Finalidade = Finalidade.Ambas },
                new Categoria { Id = 14, Descricao = "Transferências", Finalidade = Finalidade.Ambas },
                new Categoria { Id = 15, Descricao = "Ajustes", Finalidade = Finalidade.Ambas }
            );

            modelBuilder.Entity<Transacao>().HasData(
                // RECEITAS
                new Transacao { Id = 1, Descricao = "Salário Abril", Valor = 5000.00m, Tipo = TipoTransacao.Receita, CategoriaId = 8, PessoaId = 1 },
                new Transacao { Id = 2, Descricao = "Projeto Freelance - Site Empresa X", Valor = 1500.00m, Tipo = TipoTransacao.Receita, CategoriaId = 10, PessoaId = 1 },
                new Transacao { Id = 3, Descricao = "Bônus Anual", Valor = 3000.00m, Tipo = TipoTransacao.Receita, CategoriaId = 12, PessoaId = 1 },
                new Transacao { Id = 4, Descricao = "Salário Abril", Valor = 4500.00m, Tipo = TipoTransacao.Receita, CategoriaId = 8, PessoaId = 2 },
                new Transacao { Id = 5, Descricao = "Rendimento Tesouro Direto", Valor = 250.00m, Tipo = TipoTransacao.Receita, CategoriaId = 9, PessoaId = 2 },
                new Transacao { Id = 6, Descricao = "Salário Abril", Valor = 7500.00m, Tipo = TipoTransacao.Receita, CategoriaId = 8, PessoaId = 3 },
                new Transacao { Id = 7, Descricao = "Aluguel Apartamento Centro", Valor = 2200.00m, Tipo = TipoTransacao.Receita, CategoriaId = 11, PessoaId = 3 },
                new Transacao { Id = 8, Descricao = "Salário Abril", Valor = 3800.00m, Tipo = TipoTransacao.Receita, CategoriaId = 8, PessoaId = 4 },
                new Transacao { Id = 9, Descricao = "Consultoria TI", Valor = 2000.00m, Tipo = TipoTransacao.Receita, CategoriaId = 10, PessoaId = 4 },
                new Transacao { Id = 10, Descricao = "Estágio - Primeira Remuneração", Valor = 1200.00m, Tipo = TipoTransacao.Receita, CategoriaId = 8, PessoaId = 7 },
                new Transacao { Id = 11, Descricao = "Reembolso de despesas", Valor = 150.00m, Tipo = TipoTransacao.Receita, CategoriaId = 13, PessoaId = 2 },
                new Transacao { Id = 12, Descricao = "Transferência recebida", Valor = 500.00m, Tipo = TipoTransacao.Receita, CategoriaId = 14, PessoaId = 4 },
                new Transacao { Id = 13, Descricao = "Supermercado Atacadão", Valor = 450.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 1, PessoaId = 1 },
                new Transacao { Id = 14, Descricao = "Uber para trabalho", Valor = 35.50m, Tipo = TipoTransacao.Despesa, CategoriaId = 2, PessoaId = 1 },
                new Transacao { Id = 15, Descricao = "Conta de luz", Valor = 180.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 6, PessoaId = 1 },
                new Transacao { Id = 16, Descricao = "Academia mensal", Valor = 99.90m, Tipo = TipoTransacao.Despesa, CategoriaId = 4, PessoaId = 1 },
                new Transacao { Id = 17, Descricao = "Cinema com família", Valor = 120.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 3, PessoaId = 2 },
                new Transacao { Id = 18, Descricao = "Farmácia - Medicamentos", Valor = 85.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 4, PessoaId = 2 },
                new Transacao { Id = 19, Descricao = "Feira orgânica", Valor = 150.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 1, PessoaId = 2 },
                new Transacao { Id = 20, Descricao = "Curso Udemy - Python Avançado", Valor = 299.90m, Tipo = TipoTransacao.Despesa, CategoriaId = 5, PessoaId = 3 },
                new Transacao { Id = 21, Descricao = "Restaurante Japonês", Valor = 280.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 1, PessoaId = 3 },
                new Transacao { Id = 22, Descricao = "Gasolina Posto Shell", Valor = 250.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 2, PessoaId = 3 },
                new Transacao { Id = 23, Descricao = "Aluguel mensal", Valor = 1500.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 6, PessoaId = 4 },
                new Transacao { Id = 24, Descricao = "Roupa nova para trabalho", Valor = 350.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 7, PessoaId = 4 },
                new Transacao { Id = 25, Descricao = "Internet fibra", Valor = 120.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 6, PessoaId = 7 },

                // DESPESAS
                new Transacao { Id = 26, Descricao = "Lanche na escola", Valor = 15.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 1, PessoaId = 5 }, // 16 anos
                new Transacao { Id = 27, Descricao = "Passagem ônibus", Valor = 8.50m, Tipo = TipoTransacao.Despesa, CategoriaId = 2, PessoaId = 5 },
                new Transacao { Id = 28, Descricao = "Material escolar", Valor = 85.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 5, PessoaId = 5 },
                new Transacao { Id = 29, Descricao = "Pizza com amigos", Valor = 45.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 3, PessoaId = 5 },
                new Transacao { Id = 30, Descricao = "Sorvete", Valor = 12.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 1, PessoaId = 6 }, // 14 anos
                new Transacao { Id = 31, Descricao = "Caderno universitário", Valor = 25.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 5, PessoaId = 6 },
                new Transacao { Id = 32, Descricao = "Tênis esportivo", Valor = 180.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 7, PessoaId = 6 },
                new Transacao { Id = 33, Descricao = "Lanche McDonald's", Valor = 28.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 1, PessoaId = 8 }, // 17 anos
                new Transacao { Id = 34, Descricao = "Ingresso parque", Valor = 65.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 3, PessoaId = 8 },

                //AMBAS
                new Transacao { Id = 35, Descricao = "Ajuste de saldo", Valor = 50.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 15, PessoaId = 1 },
                new Transacao { Id = 36, Descricao = "Transferência enviada", Valor = 200.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 14, PessoaId = 3 },
                new Transacao { Id = 37, Descricao = "Diversas pequenas despesas", Valor = 75.00m, Tipo = TipoTransacao.Despesa, CategoriaId = 13, PessoaId = 5 }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}