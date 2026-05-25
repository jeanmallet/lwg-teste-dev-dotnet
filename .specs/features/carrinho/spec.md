# Spec: Gerenciamento de Carrinho de Compras

> Feature scope: **Large** — multi-componente (API + Frontend + DB + Docker)
> Arquitetura acordada: Vertical Slices · Razor Pages · 2 projetos · WebApplicationFactory

---

## 1. Contexto

O sistema gerencia um carrinho de compras de e-commerce. Um único carrinho existe no banco (escopo do teste — sem autenticação). O usuário pode consultar, adicionar, remover e atualizar itens via API REST. Uma interface web consome essa API e exibe o carrinho em tempo real.

**Problema que resolve:** Validar a capacidade do candidato de construir uma API REST moderna com .NET 10, organização por Vertical Slices, persistência com Dapper/SQL Server, interface Razor Pages responsiva e testes de integração.

---

## 2. Objetivos

Ver [PROJECT.md](../../project/PROJECT.md) — seção Objetivos (O-1 a O-7).

---

## 3. Requisitos Funcionais

### RF-1 — Obter Carrinho
**Endpoint:** `GET /api/carrinho`

O sistema deve retornar o estado atual do carrinho com todos os itens e os totais calculados.

```json
// Resposta 200 OK
{
  "itens": [
    {
      "id": 1,
      "nomeProduto": "Produto A",
      "quantidade": 2,
      "precoUnitario": 50.00,
      "precoTotal": 100.00
    }
  ],
  "totalItens": 2,
  "valorTotal": 100.00
}
```

- Retorna lista vazia (`"itens": []`, `"totalItens": 0`, `"valorTotal": 0.00`) quando não há itens.
- `totalItens` = soma de `quantidade` de todos os itens.
- `valorTotal` = soma de `precoTotal` de todos os itens.

---

### RF-2 — Adicionar Item
**Endpoint:** `POST /api/carrinho`

O sistema deve adicionar um novo item ao carrinho e retornar o item criado com ID gerado.

```json
// Corpo da requisição
{
  "nomeProduto": "Produto B",
  "quantidade": 1,
  "precoUnitario": 30.00
}

// Resposta 201 Created
{
  "mensagem": "Item adicionado com sucesso",
  "item": {
    "id": 2,
    "nomeProduto": "Produto B",
    "quantidade": 1,
    "precoUnitario": 30.00,
    "precoTotal": 30.00
  }
}
```

**Validações:**
- `nomeProduto`: obrigatório, não vazio/nulo → 400 Bad Request
- `quantidade`: inteiro ≥ 1 → 400 Bad Request
- `precoUnitario`: decimal > 0 → 400 Bad Request

---

### RF-3 — Remover Item
**Endpoint:** `DELETE /api/carrinho/{id}`

O sistema deve remover o item identificado por `{id}`.

```json
// Resposta 200 OK
{ "mensagem": "Item removido com sucesso" }
```

- Se `{id}` não existir → `404 Not Found` com mensagem de erro.

---

### RF-4 — Atualizar Quantidade
**Endpoint:** `PUT /api/carrinho/{id}`

O sistema deve atualizar a quantidade do item identificado por `{id}` e recalcular `precoTotal`.

```json
// Corpo da requisição
{ "quantidade": 3 }

// Resposta 200 OK
{
  "mensagem": "Quantidade atualizada com sucesso",
  "item": {
    "id": 1,
    "nomeProduto": "Produto A",
    "quantidade": 3,
    "precoUnitario": 50.00,
    "precoTotal": 150.00
  }
}
```

- Se `{id}` não existir → `404 Not Found`.
- `quantidade` deve ser inteiro ≥ 1 → 400 Bad Request.

---

### RF-5 — Interface Visual: Exibir Carrinho
A página Razor deve exibir uma tabela HTML com os itens do carrinho e os totais.

Colunas: Nome do Produto | Quantidade (editável) | Preço Unitário | Preço Total | Ação (Excluir).

Rodapé da tabela: Total de Itens | Valor Total.

---

### RF-6 — Interface Visual: Adicionar Item
Botão "Adicionar Item" abre modal com campos: Nome do Produto, Preço Unitário, Quantidade e botão "Adicionar".

Ao confirmar, chama `POST /api/carrinho` e atualiza a tabela sem reload de página.

---

### RF-7 — Interface Visual: Remover Item
Botão "Excluir" em cada linha chama `DELETE /api/carrinho/{id}` e remove a linha da tabela.

---

### RF-8 — Interface Visual: Atualizar Quantidade
Campo ou dropdown de quantidade em cada linha: ao alterar, chama `PUT /api/carrinho/{id}` automaticamente e atualiza `precoTotal` e totais na tabela.

---

## 4. Requisitos Não Funcionais

| ID    | Categoria       | Requisito |
|-------|-----------------|-----------|
| RNF-1 | Tecnologia      | API: ASP.NET Minimal API, .NET 10 |
| RNF-2 | Tecnologia      | Frontend: ASP.NET Razor Pages, .NET 10 |
| RNF-3 | Dados           | SQL Server com Dapper (sem ORM); SQL explícito |
| RNF-4 | Conteinerização | `docker-compose.yml` cobrindo API, Frontend e SQL Server |
| RNF-5 | Scripts SQL     | Pasta `/SQL` com todos os DDL/scripts versionados |
| RNF-6 | Organização     | API organizada por Vertical Slices + padrão REPR |
| RNF-7 | Frontend        | Bootstrap para layout responsivo |
| RNF-8 | Testes          | Testes de integração com WebApplicationFactory |
| RNF-9 | Documentação    | `README.md` com instruções de setup e execução |
| RNF-10 | Observabilidade | Erros HTTP devem retornar corpo JSON com `mensagem` |

---

## 5. Arquitetura Sugerida

### Visão Geral

```
┌──────────────────────────────────────┐
│          docker-compose.yml          │
│                                      │
│  ┌────────────┐   ┌────────────────┐ │
│  │ CarrinhoWeb│   │  CarrinhoApi   │ │
│  │ Razor Pages│──▶│  Minimal API   │ │
│  │  :8080     │   │    :5000       │ │
│  └────────────┘   └───────┬────────┘ │
│                           │ Dapper   │
│                   ┌───────▼────────┐ │
│                   │   SQL Server   │ │
│                   │    :1433       │ │
│                   └────────────────┘ │
└──────────────────────────────────────┘
```

### Padrão Vertical Slices (CarrinhoApi)

Cada feature é um slice auto-contido com Request, Handler e Response próprios:

```
Features/
├── ObterCarrinho/
│   ├── ObterCarrinhoEndpoint.cs    # MapGet("/api/carrinho")
│   ├── ObterCarrinhoHandler.cs     # lógica + query Dapper
│   └── ObterCarrinhoResponse.cs    # DTO de saída
├── AdicionarItem/
│   ├── AdicionarItemEndpoint.cs    # MapPost("/api/carrinho")
│   ├── AdicionarItemRequest.cs     # DTO de entrada + FluentValidation
│   ├── AdicionarItemHandler.cs
│   └── AdicionarItemResponse.cs
├── RemoverItem/
│   ├── RemoverItemEndpoint.cs      # MapDelete("/api/carrinho/{id}")
│   └── RemoverItemHandler.cs
└── AtualizarItem/
    ├── AtualizarItemEndpoint.cs    # MapPut("/api/carrinho/{id}")
    ├── AtualizarItemRequest.cs
    ├── AtualizarItemHandler.cs
    └── AtualizarItemResponse.cs
```

**Infraestrutura (cross-cutting):**
```
Infrastructure/
├── Database/
│   ├── SqlConnectionFactory.cs     # IDbConnection factory via Dapper
│   └── DatabaseExtensions.cs       # AddDatabase(services)
└── Validation/
    └── ValidationExtensions.cs     # AddFluentValidation(services)
```

### Estrutura da Solution

```
LwgCarrinho.sln
├── src/
│   ├── CarrinhoApi/
│   │   ├── Features/               # Vertical Slices
│   │   ├── Infrastructure/         # DB + Validação
│   │   ├── SQL/                    # Scripts DDL
│   │   ├── Program.cs
│   │   └── appsettings.json
│   └── CarrinhoWeb/
│       ├── Pages/
│       │   └── Carrinho/
│       │       ├── Index.cshtml
│       │       └── Index.cshtml.cs
│       ├── wwwroot/
│       │   └── js/carrinho.js      # Integração com API
│       ├── Program.cs
│       └── appsettings.json
├── tests/
│   └── CarrinhoApi.IntegrationTests/
│       ├── CarrinhoApiFactory.cs   # WebApplicationFactory
│       └── Features/               # Testes por feature
│           ├── ObterCarrinhoTests.cs
│           ├── AdicionarItemTests.cs
│           ├── RemoverItemTests.cs
│           └── AtualizarItemTests.cs
├── docker-compose.yml
└── README.md
```

---

## 6. Modelo de Domínio

### Entidades

```csharp
// Entidades de domínio (imutáveis, calculados em C#)

record ItemCarrinho(
    int Id,
    string NomeProduto,
    int Quantidade,
    decimal PrecoUnitario
)
{
    decimal PrecoTotal => Quantidade * PrecoUnitario;
}

record Carrinho(IReadOnlyList<ItemCarrinho> Itens)
{
    int TotalItens  => Itens.Sum(i => i.Quantidade);
    decimal ValorTotal => Itens.Sum(i => i.PrecoTotal);
}
```

### Tabelas SQL

```sql
-- Carrinhos
CREATE TABLE Carrinhos (
    Id          INT          IDENTITY(1,1) PRIMARY KEY,
    DataCriacao DATETIME2    NOT NULL DEFAULT GETDATE()
);

-- Carrinho_Itens
CREATE TABLE Carrinho_Itens (
    Id             INT            IDENTITY(1,1) PRIMARY KEY,
    CarrinhoId     INT            NOT NULL REFERENCES Carrinhos(Id),
    NomeProduto    NVARCHAR(200)  NOT NULL,
    Quantidade     INT            NOT NULL CHECK (Quantidade >= 1),
    PrecoUnitario  DECIMAL(18,2)  NOT NULL CHECK (PrecoUnitario > 0)
);
```

### Invariantes

| Invariante | Regra | Validado em |
|------------|-------|-------------|
| NomeProduto obrigatório | `not null, not empty` | Request + CHECK SQL |
| Quantidade positiva | `>= 1` | Request + CHECK SQL |
| PrecoUnitario positivo | `> 0` | Request + CHECK SQL |
| PrecoTotal calculado | `Quantidade * PrecoUnitario` | Aplicação (não armazenado) |
| Item não encontrado | retorna 404 | Handler |

---

## 7. Fluxos

### Fluxo: Adicionar Item

```
CarrinhoWeb (JS)
    │ POST /api/carrinho {nomeProduto, quantidade, precoUnitario}
    ▼
AdicionarItemEndpoint
    │ valida Request (FluentValidation) → 400 se inválido
    ▼
AdicionarItemHandler
    │ busca ou cria Carrinho único no banco
    │ INSERT INTO Carrinho_Itens (...) VALUES (...)
    │ retorna Id gerado
    ▼
AdicionarItemResponse {mensagem, item{id, nomeProduto, quantidade, precoUnitario, precoTotal}}
    │ 201 Created
    ▼
CarrinhoWeb — adiciona linha na tabela, atualiza totais
```

### Fluxo: Obter Carrinho

```
CarrinhoWeb (page load / JS)
    │ GET /api/carrinho
    ▼
ObterCarrinhoEndpoint
    ▼
ObterCarrinhoHandler
    │ SELECT ci.* FROM Carrinho_Itens ci
    │   INNER JOIN Carrinhos c ON c.Id = ci.CarrinhoId
    │ calcula TotalItens e ValorTotal em C#
    ▼
ObterCarrinhoResponse {itens[], totalItens, valorTotal}
    │ 200 OK
    ▼
CarrinhoWeb — renderiza tabela
```

### Fluxo: Remover Item

```
CarrinhoWeb (JS) — clica em Excluir
    │ DELETE /api/carrinho/{id}
    ▼
RemoverItemEndpoint
    ▼
RemoverItemHandler
    │ SELECT 1 FROM Carrinho_Itens WHERE Id = @id → 404 se não existe
    │ DELETE FROM Carrinho_Itens WHERE Id = @id
    ▼
200 OK {mensagem: "Item removido com sucesso"}
    ▼
CarrinhoWeb — remove linha da tabela, atualiza totais
```

### Fluxo: Atualizar Quantidade

```
CarrinhoWeb (JS) — altera campo quantidade
    │ PUT /api/carrinho/{id} {quantidade}
    ▼
AtualizarItemEndpoint
    │ valida quantidade >= 1 → 400 se inválido
    ▼
AtualizarItemHandler
    │ SELECT * FROM Carrinho_Itens WHERE Id = @id → 404 se não existe
    │ UPDATE Carrinho_Itens SET Quantidade = @quantidade WHERE Id = @id
    │ recalcula PrecoTotal em C#
    ▼
200 OK {mensagem, item{id, nomeProduto, quantidade, precoUnitario, precoTotal}}
    ▼
CarrinhoWeb — atualiza precoTotal da linha, atualiza totais
```

---

## 8. Plano de Implementação

| Fase | Escopo | Dependências | Estimativa |
|------|--------|--------------|------------|
| **F0** — Setup | Solution, projetos, docker-compose, appsettings | — | 1h |
| **F1** — SQL + Infra | Scripts DDL em `/SQL`, `SqlConnectionFactory`, seed do Carrinho único | F0 | 1h |
| **F2** — ObterCarrinho | Feature completa GET + teste de integração | F1 | 1h |
| **F3** — AdicionarItem | Feature completa POST + validações + teste | F2 | 1h |
| **F4** — RemoverItem | Feature completa DELETE + 404 + teste | F2 | 45min |
| **F5** — AtualizarItem | Feature completa PUT + 404 + teste | F2 | 45min |
| **F6** — CarrinhoWeb | Razor Pages + JS: tabela, modal, excluir, atualizar quantidade | F2-F5 | 2h |
| **F7** — Polish | README, validações de borda, responsividade Bootstrap | F6 | 1h |

**Total estimado: ~8,5h**

### Dependências críticas
- F1 deve criar o Carrinho singleton no banco (o DESAFIO não prevê multi-usuario)
- F2 deve estar pronto antes de F3-F5 (compartilham query de busca do Carrinho)
- F6 depende de todos os endpoints funcionais (F2-F5)

---

## 9. Critérios de Aceite

### AC-1 — GET /api/carrinho

| # | Dado | Quando | Então |
|---|------|--------|-------|
| AC-1.1 | Banco com 2 itens | GET /api/carrinho | 200 OK com `itens` contendo 2 elementos, `totalItens` e `valorTotal` corretos |
| AC-1.2 | Banco sem itens | GET /api/carrinho | 200 OK com `itens: []`, `totalItens: 0`, `valorTotal: 0.00` |

### AC-2 — POST /api/carrinho

| # | Dado | Quando | Então |
|---|------|--------|-------|
| AC-2.1 | Payload válido | POST /api/carrinho | 201 Created com item retornado incluindo `id` gerado e `precoTotal` calculado |
| AC-2.2 | `nomeProduto` vazio | POST /api/carrinho | 400 Bad Request com mensagem de erro |
| AC-2.3 | `quantidade = 0` | POST /api/carrinho | 400 Bad Request |
| AC-2.4 | `precoUnitario <= 0` | POST /api/carrinho | 400 Bad Request |
| AC-2.5 | Payload sem campos | POST /api/carrinho | 400 Bad Request |

### AC-3 — DELETE /api/carrinho/{id}

| # | Dado | Quando | Então |
|---|------|--------|-------|
| AC-3.1 | Item existente | DELETE /api/carrinho/1 | 200 OK com mensagem de sucesso; item não existe mais no banco |
| AC-3.2 | Item inexistente | DELETE /api/carrinho/9999 | 404 Not Found com mensagem de erro |

### AC-4 — PUT /api/carrinho/{id}

| # | Dado | Quando | Então |
|---|------|--------|-------|
| AC-4.1 | Item existente, quantidade válida | PUT /api/carrinho/1 `{quantidade: 3}` | 200 OK com item atualizado, `precoTotal` recalculado |
| AC-4.2 | Item inexistente | PUT /api/carrinho/9999 | 404 Not Found |
| AC-4.3 | `quantidade = 0` | PUT /api/carrinho/1 | 400 Bad Request |

### AC-5 — Interface Visual

| # | Cenário | Critério |
|---|---------|----------|
| AC-5.1 | Página carregada | Tabela exibe todos os itens do carrinho com totais corretos |
| AC-5.2 | Clicar "Adicionar Item" | Modal abre com campos limpos |
| AC-5.3 | Submeter modal com campos vazios | Validação client-side bloqueia envio |
| AC-5.4 | Submeter modal válido | Item aparece na tabela, totais atualizados, modal fecha |
| AC-5.5 | Clicar "Excluir" | Linha removida da tabela, totais atualizados |
| AC-5.6 | Alterar quantidade | precoTotal da linha e totais atualizados automaticamente |

---

## 10. Riscos Técnicos

| ID  | Risco | Probabilidade | Impacto | Mitigação |
|-----|-------|---------------|---------|-----------|
| R-1 | **Carrinho sem userId** — o banco terá um único carrinho para todos. Em produção real seria um problema de isolamento. | Alta (por design do teste) | Baixo (aceitável para o teste) | Documentar claramente no README; criar seed do primeiro Carrinho no startup |
| R-2 | **Race condition** em POST/PUT concorrentes sem transação explícita | Baixa (teste de bancada) | Médio | Usar `IDbTransaction` no `AdicionarItemHandler` para INSERT atômico |
| R-3 | **Connection string divergente** entre ambiente local e Docker | Média | Alto (impede rodar) | Usar variável de ambiente `ConnectionStrings__DefaultConnection` no docker-compose |
| R-4 | **TestContainers** pode aumentar significativamente o tempo de CI (pull da imagem SQL Server ~1,5GB) | Média | Médio | Usar `localdb` ou banco in-process alternativo para testes; TestContainers apenas se CI tiver cache de imagem |
| R-5 | **CORS** bloqueando chamadas JS do CarrinhoWeb para CarrinhoApi em Docker | Média | Alto | Configurar `AddCors` na API com policy permissiva para o ambiente de dev |
| R-6 | **PrecoTotal não armazenado** — se calculado apenas em C#, inconsistências na soma de ponto flutuante | Baixa | Baixo | Usar `decimal` em todo o pipeline (C# + SQL `DECIMAL(18,2)`); nunca `double` ou `float` |
