using DevIO.Business.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevIO.Data.Context
{
    public class MeuDbContext : DbContext
    {
        public MeuDbContext(DbContextOptions options) : base(options)
        {           
           
        }
        
        
        public DbSet<Fornecedor> Fornecedores { get; set; }
        
        public DbSet<Produto> Produtos { get; set; }

        public DbSet<Endereco> Endercoes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            #region Aplicação automática dos Mapeamentos

            /*
               * Objetivo:
                * Aplicar automaticamente todas as classes de configuração que implementam
                * IEntityTypeConfiguration<T> presentes no mesmo Assembly do DbContext.
                *
                * Benefício:
                * Centraliza os mapeamentos das entidades, evitando a necessidade de registrar
                * manualmente cada classe de configuração e facilitando a manutenção do projeto.
                *
                * Observação:
                * Sempre que uma nova classe de Mapping for criada, ela será localizada e
                * aplicada automaticamente pelo Entity Framework Core.
                
            */
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MeuDbContext).Assembly);

            #endregion
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MeuDbContext).Assembly);


            #region Configuração Global de Exclusão (DeleteBehavior)

            /*
             * Objetivo:
             * Definir o comportamento padrão para exclusão dos relacionamentos entre
             * as entidades do modelo.
             *
             * Benefício:
             * Evita exclusões em cascata (Cascade Delete) não intencionais, reduzindo
             * o risco de perda de dados relacionados.
             *
             * Observação:
             * O comportamento ClientSetNull fará com que o Entity Framework tente
             * definir a chave estrangeira como nula (quando permitido) ao invés de
             * excluir automaticamente os registros dependentes.
             */

            #endregion
            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys()))relationship.DeleteBehavior = DeleteBehavior.ClientSetNull;

            #region Configuração Global das Propriedades String

            /*
             * Objetivo:
             * Definir que todas as propriedades do tipo string serão criadas como
             * varchar(100) no banco de dados.Caso a configuração não seja sobrescrita individualmente.
             *
             * Benefício:
             * Evita que o Entity Framework utilize o tipo padrão nvarchar(max),
             * padronizando o banco de dados, reduzindo o espaço utilizado e
             * melhorando a organização das tabelas.
             *
             * Observação:
             * Caso alguma propriedade necessite de um tamanho diferente, essa
             * configuração poderá ser sobrescrita individualmente na classe de
             * Mapping da respectiva entidade.
             */
            #endregion
            foreach (var property in modelBuilder.Model.GetEntityTypes()
            .SelectMany(e => e.GetProperties()
            .Where(p => p.ClrType == typeof(string))))
                property.SetColumnType("Varchar(100)");



            base.OnModelCreating(modelBuilder);
        }
    }
}

