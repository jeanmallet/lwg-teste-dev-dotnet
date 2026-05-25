# LwgCarrinho — Projeto

## Contexto

Aplicação de gerenciamento de carrinho de compras desenvolvida como teste prático para a posição de **Desenvolvedor .NET** na Leanwork Group. O sistema simula o núcleo de um e-commerce: um usuário pode adicionar, remover e atualizar itens em um carrinho durante uma sessão de compra.

O projeto é composto por duas partes complementares:

- **Parte 1 — API REST** (`CarrinhoApi`): backend com ASP.NET Minimal API, persistência em SQL Server via Dapper, contêinerizado com Docker Compose.
- **Parte 2 — Interface Visual** (`CarrinhoWeb`): frontend com ASP.NET Razor Pages consumindo a API via JavaScript (fetch/jQuery), layout com Bootstrap.

## Objetivos

| ID  | Objetivo |
|-----|----------|
| O-1 | Expor 4 endpoints REST para gestão de carrinho: GET, POST, PUT e DELETE |
| O-2 | Persistir dados em SQL Server usando Dapper (SQL direto, sem ORM) |
| O-3 | Organizar a API com padrão Vertical Slices + REPR |
| O-4 | Prover interface visual responsiva com Razor Pages e Bootstrap |
| O-5 | Contêinerizar todos os serviços com docker-compose.yml |
| O-6 | Versionar scripts SQL junto ao repositório (pasta `/SQL`) |
| O-7 | Garantir qualidade com testes de integração via WebApplicationFactory |

## Escopo

**Inclui:**
- CRUD de itens do carrinho (um único carrinho global por simplicidade do teste)
- Validações de entrada (campos obrigatórios, valores positivos)
- Cálculos derivados (`PrecoTotal`, `TotalItens`, `ValorTotal`) feitos na camada de aplicação
- Testes de integração dos endpoints da API
- Interface HTML com tabela de itens + modal de adição + atualização inline de quantidade

**Exclui:**
- Autenticação/autorização de usuários
- Multi-tenant (múltiplos carrinhos por usuário)
- Checkout / pagamento
- Catálogo de produtos
