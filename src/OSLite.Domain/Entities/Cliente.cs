using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using OSLite.Domain.ValueObjects;

namespace OSLite.Domain.Entities
{
    public sealed class Cliente
    {
        private readonly List<OrdemDeServico> _ordens = new();

        public int Id { get; private set; }
        public string Nome { get; private set; }
        public Email Email { get; private set; }
        public string? Telefone { get; private set; }

        public IReadOnlyCollection<OrdemDeServico> Ordens => new ReadOnlyCollection<OrdemDeServico>(_ordens);

        public Cliente(int id, string nome, Email email, string? telefone = null)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "Id must be > 0.");
            if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome cannot be empty.", nameof(nome));
            Id = id;
            Nome = nome;
            Email = email ?? throw new ArgumentNullException(nameof(email));
            Telefone = telefone;
        }

        // internal methods used by OrdemDeServico to keep bidirectional sync
        internal void AttachOrder(OrdemDeServico ordem)
        {
            if (ordem == null) throw new ArgumentNullException(nameof(ordem));
            if (!_ordens.Contains(ordem)) _ordens.Add(ordem);
        }

        internal void DetachOrder(OrdemDeServico ordem)
        {
            if (ordem == null) throw new ArgumentNullException(nameof(ordem));
            _ordens.Remove(ordem);
        }

        // Optional convenience methods for domain usage
        public OrdemDeServico AbrirOrdem(DateOnly dataAbertura)
        {
            var ordem = OrdemDeServico.CreateForCliente(this, dataAbertura);
            // CreateForCliente will attach it
            return ordem;
        }
    }
}
