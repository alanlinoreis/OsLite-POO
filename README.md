# 💻 Trabalho Prático — OS-Lite (Classes, Records, Structs e Enums com Navegabilidade Bidirecional)

Este repositório contém a implementação do **Trabalho Prático — OS-Lite**, desenvolvido conforme o enunciado da disciplina de **Programação Orientada a Objetos**.

O objetivo foi construir um modelo de domínio enxuto, expressivo e seguro, aplicando **Classes, Records, Structs, Enums, Invariantes e TDD**, com **navegabilidade bidirecional** e **sem herança ou polimorfismo**.

---

## 👤 Autor

**Alan Lino dos Reis**  
**Curso:** Ciência da Computação – UTFPR Medianeira  
**Disciplina:** Programação Orientada a Objetos  
**Professor:** Everton Coimbra

---

## 📚 Contexto

Uma pequena assistência técnica precisa registrar **ordens de serviço** para consertos de equipamentos.  
Cada **Cliente** possui várias **OrdensDeServico**, e cada ordem contém vários **ItensDeServico** (por composição).

---

## 🧱 Estrutura do Projeto

```
src/
 ├── OSLite.Domain/
 │    ├── Entities/
 │    │    ├── Cliente.cs
 │    │    ├── OrdemDeServico.cs
 │    │    └── ItemDeServico.cs
 │    ├── ValueObjects/
 │    │    ├── Money.cs
 │    │    └── Email.cs
 │    ├── Enums/
 │    │    ├── StatusOS.cs
 │    │    └── CategoriaItem.cs
 │    └── OSLite.Domain.csproj
 │
 ├── OSLite.Domain.Tests/
 │    ├── MoneyTests.cs
 │    ├── ItemDeServicoTests.cs
 │    ├── OrdemDeServicoTests.cs
 │    ├── ClienteTests.cs
 │    └── OSLite.Domain.Tests.csproj
```

---

## ⚙️ Tecnologias

- .NET 9.0  
- C# 13  
- xUnit (testes unitários)
- Tipos imutáveis (`record struct`, `record`)
- Enums para estados explícitos

---

## 🧩 Modelagem e Decisões

| Tipo | Classe / Record | Motivo |
|------|-----------------|--------|
| `class` | `Cliente`, `OrdemDeServico` | Entidades com identidade e ciclo de vida próprio |
| `record` | `ItemDeServico` | Parte de composição (igualdade por valor) |
| `record struct` | `Money` | Value Object imutável e leve |
| `record` | `Email` | Value Object com validação de formato |
| `enum` | `StatusOS`, `CategoriaItem` | Estados explícitos e legíveis |

---

## 🔒 Invariantes e Regras de Negócio

- `Money` não aceita valores negativos.  
- `ItemDeServico`: quantidade > 0, descrição não vazia.  
- `Cliente`: nome não vazio, e-mail válido.  
- `OrdemDeServico`:  
  - Cria com status inicial `Aberta`.  
  - Só inicia execução se tiver ao menos 1 item.  
  - Só pode adicionar/remover itens se `Status ∈ {Aberta, EmExecucao}`.  
  - Transições válidas:  
    - `Aberta → EmExecucao → Concluida`  
    - `Aberta|EmExecucao → Cancelada`  
  - `Total` é **derivado**, não armazenado.

---

## 🔁 Navegabilidade

- **Cliente ↔ OrdemDeServico (1:N bidirecional)**  
  - Adição e troca de cliente mantêm sincronismo automático.  
  - Coleções expostas como `IReadOnlyCollection`.

- **OrdemDeServico → ItensDeServico (1:N composição)**  
  - Itens pertencem exclusivamente à OS.  
  - Criação, remoção e total são controlados internamente.

---

## 🧪 Testes Unitários (TDD)

Os testes cobrem todos os casos felizes e de falha descritos no roteiro:

- `Money_nao_aceita_negativo`
- `ItemDeServico_cria_valido_e_calcula_subtotal`
- `OS_total_soma_subtotais_itens`
- `OS_aberta_inicia_execucao_quando_tem_itens`
- `OS_aberta_nao_inicia_sem_itens`
- `OS_nao_adiciona_itens_em_concluida_ou_cancelada`
- `OS_fluxo_aberta_para_execucao_para_concluida`
- `Bidirecional_Cliente_adiciona_ordem_sincroniza_cliente_na_ordem`
- `Bidirecional_OS_trocar_de_cliente_atualiza_colecoes_dos_clientes`
- `Email_invalido_deve_falhar`

Para executar:

```bash
dotnet restore
dotnet test
```

---

## 🧭 Critérios Atendidos

✅ Sem herança/polimorfismo  
✅ Somente 1:1 e 1:N  
✅ Tipos adequados e imutáveis  
✅ Invariantes protegidos (fail-fast)  
✅ Navegabilidade bidirecional funcional  
✅ Testes unitários (TDD)  
✅ Total derivado  
✅ Exceções e mensagens claras

---

## ✍️ Reflexão Final

Consulte o arquivo `Reflexao_OSLite.md` para a reflexão prática exigida.
