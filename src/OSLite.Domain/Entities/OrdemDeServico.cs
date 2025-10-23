using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using OSLite.Domain.Enums;
using OSLite.Domain.ValueObjects;

namespace OSLite.Domain.Entities
{
public sealed class OrdemDeServico
{
    private readonly List<ItemDeServico> _itens = new();

    public int Id { get; private set; }
    public int ClienteId { get; private set; }
    public Cliente Cliente { get; private set; }
    public DateOnly DataAbertura { get; private set; }
    public StatusOS Status { get; private set; }

    public IReadOnlyCollection<ItemDeServico> Itens => new ReadOnlyCollection<ItemDeServico>(_itens);

    private OrdemDeServico(int id, Cliente cliente, DateOnly dataAbertura)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Id must be > 0.");
        Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
        Id = id;
        ClienteId = cliente.Id;
        cliente.AttachOrder(this); // sincroniza bidirecional
        DataAbertura = dataAbertura;
        Status = StatusOS.Aberta;
    }

    public static OrdemDeServico CreateForCliente(Cliente cliente, DateOnly dataAbertura, int id = 1)
        => new(id, cliente, dataAbertura);

        private void AttachToCliente(Cliente cliente)
        {
            Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
            ClienteId = cliente.Id;
            cliente.AttachOrder(this);
        }

        // Change cliente, sincronizando coleções (remove do antigo, adiciona ao novo)
        public void TrocarCliente(Cliente novoCliente)
        {
            if (novoCliente == null) throw new ArgumentNullException(nameof(novoCliente));
            if (novoCliente.Id == ClienteId) return;

            // remove from old cliente
            Cliente.DetachOrder(this);

            // attach to new cliente
            AttachToCliente(novoCliente);
        }

        // Items management (composição: itens morrem com a ordem)
        public void AdicionarItem(ItemDeServico item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (Status == StatusOS.Concluida || Status == StatusOS.Cancelada)
                throw new InvalidOperationException("Cannot add items when order is concluded or canceled.");
            _itens.Add(item);
        }

        public void RemoverItem(ItemDeServico item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (Status == StatusOS.Concluida || Status == StatusOS.Cancelada)
                throw new InvalidOperationException("Cannot remove items when order is concluded or canceled.");
            _itens.Remove(item);
        }

        public Money Total => _itens.Aggregate(Money.Zero, (acc, it) => acc + it.Subtotal);

        // State transitions
        public void IniciarExecucao()
        {
            if (Status != StatusOS.Aberta) throw new InvalidOperationException("Only an 'Aberta' order can start execution.");
            if (!_itens.Any()) throw new InvalidOperationException("Cannot start execution with no items.");
            Status = StatusOS.EmExecucao;
        }

        public void Concluir()
        {
            if (Status != StatusOS.EmExecucao) throw new InvalidOperationException("Only an 'EmExecucao' order can be concluded.");
            Status = StatusOS.Concluida;
        }

        public void Cancelar()
        {
            if (Status == StatusOS.Concluida || Status == StatusOS.Cancelada)
                throw new InvalidOperationException("Cannot cancel a concluded or already canceled order.");
            Status = StatusOS.Cancelada;
        }
    }
}
