using System;
using OSLite.Domain.Entities;
using OSLite.Domain.ValueObjects;
using OSLite.Domain.Enums;
using Xunit;

namespace OSLite.Domain.Tests
{
    public class ItemDeServicoTests
    {
        [Fact]
        public void Item_de_servico_cria_valido_e_calcula_subtotal()
        {
            var item = new ItemDeServico("Troca de tela", 2, new Money(150m), CategoriaItem.Pecas);
            Assert.Equal(300m, item.Subtotal.Value);
            Assert.Equal("Troca de tela", item.Descricao);
            Assert.Equal(2, item.Quantidade);
        }

        [Fact]
        public void Item_de_servico_nao_aceita_quantidade_invalida()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ItemDeServico("x", 0, new Money(1m)));
        }

        [Fact]
        public void Item_de_servico_nao_aceita_descricao_vazia()
        {
            Assert.Throws<ArgumentException>(() => new ItemDeServico("", 1, new Money(1m)));
        }
    }
}
