using DevIO.Business.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevIO.Data.Mapping
{
    public class FornecedorMapping : IEntityTypeConfiguration<Fornecedor>
    {
        public void Configure(EntityTypeBuilder<Fornecedor> builder)
        {
            builder.HasKey(f => f.Id);

            builder.Property(f => f.Nome)
                .IsRequired()
                .HasColumnType("varchar(200)");


            builder.Property(f => f.Documento)
                .IsRequired()
                .HasColumnType("varchar(14)");

            #region Relacionamento Fornecedor - Endereco (1:1)
            /*
             * Objetivo:
             * Configurar o relacionamento um-para-um entre Fornecedor e Endereco,
             * definindo explicitamente que a entidade Endereco é o lado dependente
             * do relacionamento, através da chave estrangeira FornecedorId.
             *
             * Benefício:
             * Em relacionamentos 1:1, ambos os lados possuem a mesma cardinalidade,
             * então o EF Core não consegue inferir sozinho qual entidade deve
             * guardar a chave estrangeira. Por isso o método HasForeignKey exige
             * o parâmetro de tipo genérico explícito (HasForeignKey<Endereco>),
             * diferente do que ocorre em relacionamentos 1:N (como o de Produtos),
             * onde o lado dependente já é conhecido estruturalmente (sempre o lado
             * "muitos") e o tipo é inferido automaticamente pelo compilador.
             * Configurar explicitamente evita ambiguidades e documenta claramente
             * a intenção do relacionamento para quem for ler ou manter o código.
             * 
             * OBS:Se existe uma propriedade seguindo o padrão <NomeDaClasseNavegada><PK> (ex: FornecedorId, batendo com a Id de Fornecedor),
             * o EF Core reconhece isso automaticamente como a FK, e usa essa entidade como o lado "dependente" do relacionamento.
             * Por que então recomendo ser explícito mesmo assim?
             * Não é sorte, mas é frágil. Alguns cenários que quebram essa convenção:Nome da propriedade diferente do padrão
             * — se fosse IdFornecedor ao invés de FornecedorId, por exemplo, a convenção não reconhece, e aí sim você precisaria 
             * configurar manualmente.
             *
             * Observação:
             * Essa configuração pode ser removida caso o Endereco passe a ser
             * mapeado como Owned Type (via OwnsOne), cenário em que ele deixa de
             * ser uma entidade independente e passa a ser embutido na tabela
             * de Fornecedores.
             */
            #endregion
            builder.HasOne(f => f.Endereco)
                .WithOne(e => e.Fornecedor)
                .HasForeignKey<Endereco>(e => e.FornecedorId);


            #region Relacionamento Fornecedor - Produtos (1:N)
            /*
             * Objetivo:
             * Configurar o relacionamento um-para-muitos entre Fornecedor e Produto,
             * definindo Produto como o lado dependente através da chave estrangeira
             * FornecedorId.
             *
             * Benefício:
             * Diferente do relacionamento 1:1 com Endereco, aqui não há ambiguidade:
             * o lado "muitos" (Produtos) é sempre o dependente por definição
             * estrutural, permitindo que o EF Core infira o tipo automaticamente,
             * sem necessidade do parâmetro genérico explícito em HasForeignKey.
             *
             * Observação:
             * Essa configuração pode ser ajustada caso a regra de negócio exija
             * comportamento de delete diferente (ex: OnDelete(DeleteBehavior.Restrict)
             * para impedir exclusão de Fornecedor com Produtos vinculados).
             */
            #endregion
            builder.HasMany(f => f.Produtos)
                .WithOne(p => p.Fornecedor)
                .HasForeignKey(p => p.FornecedorId);
           
        }
    }
}
