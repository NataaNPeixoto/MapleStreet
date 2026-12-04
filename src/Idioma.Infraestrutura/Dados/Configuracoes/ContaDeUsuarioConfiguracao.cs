using Idioma.Infraestrutura.Contas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

/// As colunas vêm do Identity (nomes em inglês, impostos pelo framework); a tabela e a ligação com o
/// usuário são nossas. O índice único em `UsuarioId` garante que um usuário tenha uma conta só — é ele
/// que impede duas contas criadas ao mesmo tempo de herdarem, ambas, o usuário 1.
public sealed class ContaDeUsuarioConfiguracao : IEntityTypeConfiguration<ContaDeUsuario>
{
    public void Configure(EntityTypeBuilder<ContaDeUsuario> conta)
    {
        conta.ToTable("Contas");
        conta.HasOne(c => c.Usuario).WithOne().HasForeignKey<ContaDeUsuario>(c => c.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        conta.HasIndex(c => c.UsuarioId).IsUnique();
    }
}
