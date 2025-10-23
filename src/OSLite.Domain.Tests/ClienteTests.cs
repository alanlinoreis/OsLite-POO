using System;
using System.Linq;
using OSLite.Domain.Entities;
using OSLite.Domain.ValueObjects;
using Xunit;

namespace OSLite.Domain.Tests
{
    public class ClienteTests
    {
        [Fact]
        public void Bidirecional_Cliente_adiciona_ordem_sincroniza_cliente_na_ordem()
        {
            var cliente = new Cliente(1, "Nome", new Email("x@y.com"));
            var os = OrdemDeServico.CreateForCliente(cliente, DateOnly.FromDateTime(DateTime.Now), id: 100);
            Assert.Contains(os, cliente.Ordens);
            Assert.Equal(cliente.Id, os.ClienteId);
            Assert.Same(cliente, os.Cliente);
        }

        [Fact]
        public void Bidirecional_OS_trocar_de_cliente_atualiza_colecoes_dos_clientes()
        {
            var c1 = new Cliente(1, "C1", new Email("a@b.com"));
            var c2 = new Cliente(2, "C2", new Email("c@d.com"));
            var os = OrdemDeServico.CreateForCliente(c1, DateOnly.FromDateTime(DateTime.Now), id: 200);
            Assert.Contains(os, c1.Ordens);

            os.TrocarCliente(c2);

            Assert.DoesNotContain(os, c1.Ordens);
            Assert.Contains(os, c2.Ordens);
            Assert.Equal(c2.Id, os.ClienteId);
            Assert.Same(c2, os.Cliente);
        }

        [Fact]
        public void Cliente_nome_nao_vazio()
        {
            Assert.Throws<ArgumentException>(() => new Cliente(1, "", new Email("a@b.com")));
        }
    }
}
