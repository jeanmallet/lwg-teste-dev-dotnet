# STATE

## Decisions

| Data       | Decisão | Motivo |
|------------|---------|--------|
| 2026-05-25 | Padrão arquitetural: Vertical Slices | Alinhado ao "desejável" do DESAFIO; cada feature é auto-contida |
| 2026-05-25 | Frontend: Razor Pages (não MVC) | Mais simples para projeto page-centric; menos boilerplate |
| 2026-05-25 | 2 projetos separados na mesma solution | Separação real de responsabilidades API vs Frontend |
| 2026-05-25 | Testes: WebApplicationFactory | Fidelidade real ao comportamento HTTP; sem mocks de repositório |
| 2026-05-25 | Carrinho único (sem userId) | Escopo do teste; autenticação está fora do escopo |
| 2026-05-25 | Cálculos na aplicação, não no SQL | Simplifica Dapper queries; `PrecoTotal`, `TotalItens`, `ValorTotal` calculados em C# |

## Risks (ver spec.md para detalhes completos)

- R-1: Carrinho sem identificação de usuário — sessão compartilhada
- R-2: Race condition em atualizações concorrentes sem transação explícita
- R-3: Divergência de ambiente Docker vs local na connection string
- R-4: Scope de TestContainers pode aumentar tempo de CI

## Preferences

- Idioma da spec: Português (BR)
- Convenção de IDs: RF-N, RNF-N, R-N, AC-N
