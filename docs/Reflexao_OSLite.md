# 💭 Reflexão Prática — OS-Lite

Durante o desenvolvimento do OS-Lite, a distinção entre **entidades** e **Value Objects** tornou o modelo mais coerente e previsível. As entidades (`Cliente` e `OrdemDeServico`) possuem identidade e ciclo de vida, enquanto `Money`, `Email` e `ItemDeServico` representam valores imutáveis e comparáveis por conteúdo. O uso de `record struct` em `Money` reduziu código e garantiu imutabilidade com custo baixo.

Os **enums** (`StatusOS` e `CategoriaItem`) eliminaram o uso de “strings mágicas” e tornaram as transições de estado autoexplicativas, evitando erros de digitação e melhorando a legibilidade dos testes.

A aplicação do **fail-fast** simplificou o TDD: cada regra tem um teste direto e objetivo, reduzindo ambiguidade e acelerando a depuração. A **navegabilidade bidirecional** exigiu atenção para manter sincronismo entre `Cliente` e `OrdemDeServico`, mas trouxe benefícios de consistência e clareza.

No fim, a modelagem com tipos adequados e imutabilidade explícita resultou em um domínio expressivo, testável e confiável — refletindo com precisão as regras do problema.
