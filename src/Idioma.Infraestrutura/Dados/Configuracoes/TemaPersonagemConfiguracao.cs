using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class TemaPersonagemConfiguracao : IEntityTypeConfiguration<TemaPersonagem>
{
    public void Configure(EntityTypeBuilder<TemaPersonagem> participacao)
    {
        participacao.ToTable("TemasPersonagens");
        participacao.HasKey(p => new { p.TemaId, p.PersonagemId });
        participacao.HasOne(p => p.Tema).WithMany(t => t.Personagens).HasForeignKey(p => p.TemaId);
        participacao.HasOne(p => p.Personagem).WithMany(p => p.Temas).HasForeignKey(p => p.PersonagemId);

        participacao.HasData(
            new { TemaId = 1, PersonagemId = 1, Protagonista = true },
            new { TemaId = 1, PersonagemId = 6, Protagonista = false },
            new { TemaId = 2, PersonagemId = 1, Protagonista = true },
            new { TemaId = 2, PersonagemId = 2, Protagonista = false },
            new { TemaId = 2, PersonagemId = 7, Protagonista = false },
            new { TemaId = 3, PersonagemId = 1, Protagonista = true },
            new { TemaId = 3, PersonagemId = 5, Protagonista = false },
            new { TemaId = 3, PersonagemId = 8, Protagonista = false },
            new { TemaId = 4, PersonagemId = 1, Protagonista = true },
            new { TemaId = 4, PersonagemId = 9, Protagonista = false },
            new { TemaId = 4, PersonagemId = 10, Protagonista = false },
            // Mercado: Lia, Grace e Rosa (caixa). Estação: Lia, Theo e Frank (bilheteiro).
            new { TemaId = 5, PersonagemId = 1, Protagonista = true },
            new { TemaId = 5, PersonagemId = 3, Protagonista = false },
            new { TemaId = 5, PersonagemId = 11, Protagonista = false },
            new { TemaId = 6, PersonagemId = 1, Protagonista = true },
            new { TemaId = 6, PersonagemId = 4, Protagonista = false },
            new { TemaId = 6, PersonagemId = 12, Protagonista = false },
            // Maple Avenue (B1). Hotel: Lia, Grace e Sofia. Entrevista: Lia, Marcus e Mr. Hayes.
            // Consulta: Lia, Priya e Dana. Apartamento: Lia, Oliver e Mr. Russo.
            new { TemaId = 7, PersonagemId = 1, Protagonista = true },
            new { TemaId = 7, PersonagemId = 3, Protagonista = false },
            new { TemaId = 7, PersonagemId = 13, Protagonista = false },
            new { TemaId = 8, PersonagemId = 1, Protagonista = true },
            new { TemaId = 8, PersonagemId = 6, Protagonista = false },
            new { TemaId = 8, PersonagemId = 14, Protagonista = false },
            new { TemaId = 9, PersonagemId = 1, Protagonista = true },
            new { TemaId = 9, PersonagemId = 5, Protagonista = false },
            new { TemaId = 9, PersonagemId = 15, Protagonista = false },
            new { TemaId = 10, PersonagemId = 1, Protagonista = true },
            new { TemaId = 10, PersonagemId = 2, Protagonista = false },
            new { TemaId = 10, PersonagemId = 16, Protagonista = false },
            // Maple Heights (B2). Jornal: Lia, Theo e Nora. Assembleia: Lia, Mrs. Carter e Mr. Okafor.
            // Escritório: Lia, Oliver e Kenji. Cineclube: Lia, Priya e Ruby.
            new { TemaId = 11, PersonagemId = 1, Protagonista = true },
            new { TemaId = 11, PersonagemId = 4, Protagonista = false },
            new { TemaId = 11, PersonagemId = 17, Protagonista = false },
            new { TemaId = 12, PersonagemId = 1, Protagonista = true },
            new { TemaId = 12, PersonagemId = 10, Protagonista = false },
            new { TemaId = 12, PersonagemId = 18, Protagonista = false },
            new { TemaId = 13, PersonagemId = 1, Protagonista = true },
            new { TemaId = 13, PersonagemId = 2, Protagonista = false },
            new { TemaId = 13, PersonagemId = 19, Protagonista = false },
            new { TemaId = 14, PersonagemId = 1, Protagonista = true },
            new { TemaId = 14, PersonagemId = 5, Protagonista = false },
            new { TemaId = 14, PersonagemId = 20, Protagonista = false });
    }
}
