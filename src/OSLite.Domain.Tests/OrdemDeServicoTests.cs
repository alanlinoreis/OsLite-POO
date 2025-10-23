using System;
using System.Linq;
using OSLite.Domain.Entities;
using OSLite.Domain.ValueObjects;
using OSLite.Domain.Enums;
using Xunit;

namespace OSLite.Domain.Tests
{
    public class OrdemDeServicoTests
    {
        private Cliente CreateCliente() => new Cliente(1, "Cliente", new Email("a@b.com"));

        [Fact]
        public void OS_total_soma_subtotais_itens()
        {
            var c = CreateCliente();
            var os = OrdemDeServico.CreateForCliente(c, DateOnly.FromDateTime(DateTime.Now), id: 10);
            os.AdicionarItem(new ItemDeServico("A", 1, new Money(100m)));
            os.AdicionarItem(new ItemDeServico("B", 3, new Money(10m)));
            Assert.Equal(130m, os.Total.Value);
        }

        [Fact]
        public void OS_aberta_inicia_execucao_quando_tem_itens()
        {
            var c = CreateCliente();
            var os = OrdemDeServico.CreateForCliente(c, DateOnly.FromDateTime(DateTime.Now), id: 11);
            os.AdicionarItem(new ItemDeServico("A", 1, new Money(1m)));
            os.IniciarExecucao();
            Assert.Equal(StatusOS.EmExecucao, os.Status);
        }

        [Fact]
        public void OS_aberta_nao_inicia_sem_itens()
        {
            var c = CreateCliente();
            var os = OrdemDeServico.CreateForCliente(c, DateOnly.FromDateTime(DateTime.Now), id: 12);
            Assert.Throws<InvalidOperationException>(() => os.IniciarExecucao());
        }

        [Fact]
        public void OS_nao_adiciona_itens_em_concluida_ou_cancelada()
        {
            var c = CreateCliente();
            var os = OrdemDeServico.CreateForCliente(c, DateOnly.FromDateTime(DateTime.Now), id: 13);
            os.AdicionarItem(new ItemDeServico("A", 1, new Money(1m)));
            os.IniciarExecucao();
            os.Concluir();
            Assert.Throws<InvalidOperationException>(() => os.AdicionarItem(new ItemDeServico("B", 1, new Money(1m))));
            
            // new order canceled
            var os2 = OrdemDeServico.CreateForCliente(c, DateOnly.FromDateTime(DateTime.Now), id: 14);
            os2.AdicionarItem(new ItemDeServico("A", 1, new Money(1m)));
            os2.Cancelar();
            Assert.Throws<InvalidOperationException>(() => os2.AdicionarItem(new ItemDeServico("B", 1, new Money(1m))));
        }

        [Fact]
        public void OS_fluxo_aberta_para_execucao_para_concluida()
        {
            var c = CreateCliente();
            var os = OrdemDeServico.CreateForCliente(c, DateOnly.FromDateTime(DateTime.Now), id: 15);
            os.AdicionarItem(new ItemDeServico("A", 1, new Money(1m)));
            os.IniciarExecucao();
            os.Concluir();
            Assert.Equal(StatusOS.Concluida, os.Status);
        }
    }
}
