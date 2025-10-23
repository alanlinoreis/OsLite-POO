using System;
using OSLite.Domain.ValueObjects;
using OSLite.Domain.Enums;

namespace OSLite.Domain.Entities
{
    /// <summary>
    /// Parte por composição da OrdemDeServico. Não tem identidade própria — é um VO/parte do agregado.
    /// Implementado como record para igualdade por valor e imutabilidade.
    /// </summary>
    public sealed record ItemDeServico
    {
        public string Descricao { get; init; }
        public int Quantidade { get; init; }
        public Money PrecoUnitario { get; init; }
        public CategoriaItem? Categoria { get; init; }

        public ItemDeServico(string descricao, int quantidade, Money precoUnitario, CategoriaItem? categoria = null)
        {
            if (string.IsNullOrWhiteSpace(descricao)) throw new ArgumentException("Descricao cannot be empty.", nameof(descricao));
            if (quantidade <= 0) throw new ArgumentOutOfRangeException(nameof(quantidade), "Quantidade must be > 0.");
            PrecoUnitario = precoUnitario; // Money validates non-negative
            Descricao = descricao;
            Quantidade = quantidade;
            Categoria = categoria;
        }

        public Money Subtotal => PrecoUnitario * Quantidade;
    }
}
