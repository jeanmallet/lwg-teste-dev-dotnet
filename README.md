# LwgCarrinho — Carrinho de Compras

Aplicação de gerenciamento de carrinho de compras desenvolvida como teste prático para vaga de Desenvolvedor .NET. Backend em **ASP.NET Minimal API (.NET 10)** sobre **SQL Server / Dapper**, frontend em **Razor Pages + Bootstrap + JavaScript**, tudo orquestrado por **docker-compose**.

A arquitetura segue **Vertical Slices + REPR** (Request → Endpoint → Pipeline → Response): cada feature (`ObterCarrinho`, `AdicionarItem`, `RemoverItem`, `AtualizarItem`) é um diretório auto-contido com seu handler, DTOs e validador.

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

---

## Pré-requisitos

| Para rodar com Docker | Para rodar localmente (sem container das apps) |
|---|---|
| Docker Desktop (ou Engine) com `docker compose` | .NET 10 SDK (`dotnet --version` ≥ 10.0) |
| Portas livres: **1433, 5000, 8080** | Docker para subir o SQL Server, ou SQL Server local |

> Imagem do SQL Server (`mcr.microsoft.com/mssql/server:2022-latest`) baixa ~700MB no primeiro `up`.

---

## Quick start: `docker compose up`

```bash
docker compose up -d --build
```

Aguarde os serviços ficarem saudáveis (o SQL Server tem `healthcheck` e a API só inicia depois). Em seguida abra:

- **Frontend (carrinho):** http://localhost:8080
- **API REST:** http://localhost:5000/api/carrinho
- **OpenAPI (dev only):** http://localhost:5000/openapi/v1.json (apenas se o env `ASPNETCORE_ENVIRONMENT=Development`)

O `DatabaseInitializer` é executado na subida da API e:
1. Espera o SQL Server responder (30 tentativas × 2s, retry sem crashar).
2. Cria a database `LwgCarrinho` se não existir.
3. Executa todos os scripts em ordem alfabética sob `src/CarrinhoApi/SQL/` (idempotentes).
4. Garante 1 row em `Carrinhos` (o "singleton" do escopo do teste).

Para derrubar tudo (sem perder dados):

```bash
docker compose stop
```

Para limpar completamente (incluindo o volume do SQL Server):

```bash
docker compose down -v
```

---

## Endpoints REST

Base URL: `http://localhost:5000`. Todas as respostas (sucesso e erro) são JSON. Erros sempre incluem o campo `mensagem`.

### `GET /api/carrinho`

Retorna o carrinho atual.

```bash
curl http://localhost:5000/api/carrinho
```

```json
{
  "itens": [
    { "id": 1, "nomeProduto": "Produto A", "quantidade": 2, "precoUnitario": 50.00, "precoTotal": 100.00 }
  ],
  "totalItens": 2,
  "valorTotal": 100.00
}
```

### `POST /api/carrinho`

Adiciona um item.

```bash
curl -X POST http://localhost:5000/api/carrinho \
  -H "Content-Type: application/json" \
  -d '{"nomeProduto":"Produto A","quantidade":2,"precoUnitario":50.00}'
```

**201 Created**

```json
{
  "mensagem": "Item adicionado com sucesso",
  "item": { "id": 1, "nomeProduto": "Produto A", "quantidade": 2, "precoUnitario": 50.00, "precoTotal": 100.00 }
}
```

Validações (retornam **400** com `{ "mensagem": "..." }`):
- `nomeProduto` obrigatório / não vazio
- `quantidade` ≥ 1
- `precoUnitario` > 0

### `PUT /api/carrinho/{id}`

Atualiza a quantidade do item.

```bash
curl -X PUT http://localhost:5000/api/carrinho/1 \
  -H "Content-Type: application/json" \
  -d '{"quantidade":3}'
```

**200 OK** com o item atualizado e `precoTotal` recalculado. **404** se o id não existe. **400** se `quantidade` < 1.

### `DELETE /api/carrinho/{id}`

Remove o item. **200** se removeu, **404** se não existe.

```bash
curl -X DELETE http://localhost:5000/api/carrinho/1
```

---

## Rodando localmente (sem container das apps)

Útil para desenvolvimento com hot reload, profiling etc.

```bash
# 1. Sobe só o SQL Server (a senha está no docker-compose)
docker compose up -d sqlserver

# 2. Em terminais separados:
dotnet run --project src/CarrinhoApi --launch-profile http   # → :5031
dotnet run --project src/CarrinhoWeb --launch-profile http   # → :5047
```

Em dev a API escuta em `http://localhost:5031`. O `CarrinhoWeb` lê `ApiBaseUrl` do `appsettings.Development.json`, que já aponta para essa porta. A política CORS local aceita `localhost:5047` (HTTP) e `localhost:7151` (HTTPS) — adicione mais em `appsettings.Development.json` se necessário.

---

## Rodando os testes

```bash
# 1. SQL Server rodando (compose ou instância local em localhost:1433)
docker compose up -d sqlserver

# 2. Suite completa (13 testes de integração via WebApplicationFactory)
dotnet test
```

A `CarrinhoApiFactory` cria uma database efêmera `LwgCarrinho_Test_<guid>` por execução (mesma instância do SQL Server) e dropa no final via `SET SINGLE_USER WITH ROLLBACK IMMEDIATE`. Os testes rodam sob uma collection xUnit serial para evitar interferência.

| Slice | Critérios cobertos | Testes |
|---|---|---|
| ObterCarrinho | AC-1.1, AC-1.2 | 2 |
| AdicionarItem | AC-2.1 – AC-2.5 (com `[Theory]` para `precoUnitario` 0 e negativo) | 6 |
| RemoverItem | AC-3.1, AC-3.2 | 2 |
| AtualizarItem | AC-4.1 – AC-4.3 | 3 |

---

## Estrutura do projeto

```
.
├── docker-compose.yml          # SQL Server + CarrinhoApi + CarrinhoWeb
├── LwgCarrinho.slnx            # Solution (formato XML, padrão no .NET 10)
├── src/
│   ├── CarrinhoApi/            # Minimal API + Dapper + FluentValidation
│   │   ├── Features/           # Vertical Slices (1 pasta por feature)
│   │   │   ├── Shared/         #   Record ItemCarrinho compartilhado
│   │   │   ├── ObterCarrinho/  #   GET  /api/carrinho
│   │   │   ├── AdicionarItem/  #   POST /api/carrinho
│   │   │   ├── RemoverItem/    #   DELETE /api/carrinho/{id}
│   │   │   ├── AtualizarItem/  #   PUT  /api/carrinho/{id}
│   │   │   └── FeaturesExtensions.cs   # AddCarrinhoFeatures + MapCarrinhoEndpoints
│   │   ├── Infrastructure/
│   │   │   ├── Database/       # SqlConnectionFactory + DatabaseInitializer
│   │   │   ├── Endpoints/      # JsonErrorMiddleware + helpers Mensagem
│   │   │   └── Validation/     # ValidationExtensions (IValidator → 400 JSON)
│   │   ├── SQL/                # Scripts DDL/seed (copiados para output)
│   │   ├── appsettings.json
│   │   ├── Dockerfile
│   │   └── Program.cs
│   └── CarrinhoWeb/            # Razor Pages + Bootstrap + carrinho.js
│       ├── Pages/Carrinho/Index.cshtml(.cs)  # Tabela + modal
│       ├── wwwroot/js/carrinho.js            # fetch + debounce + render
│       ├── appsettings.json    # ApiBaseUrl
│       ├── Dockerfile
│       └── Program.cs
└── tests/
    └── CarrinhoApi.IntegrationTests/
        ├── CarrinhoApiFactory.cs       # WebApplicationFactory + DB efêmera
        ├── CarrinhoDbCollection.cs     # xUnit collection serial
        └── Features/                   # 1 arquivo de teste por slice
```

---

## Scripts SQL (`src/CarrinhoApi/SQL/`)

Todos idempotentes — podem ser re-executados sem efeito colateral. Marcados como `<Content CopyToOutputDirectory="PreserveNewest">` no `.csproj`, então são publicados junto com a app e lidos pelo `DatabaseInitializer` em runtime.

| Arquivo | O que faz |
|---|---|
| `001_create_tables.sql` | Cria `Carrinhos` e `Carrinho_Itens` (com FK, CHECK constraints e índice em `CarrinhoId`) — guardadas por `IF OBJECT_ID IS NULL` |
| `002_seed_carrinho.sql` | `INSERT INTO Carrinhos DEFAULT VALUES` se a tabela está vazia (carrinho singleton) |

Para adicionar novas migrations, basta criar `003_*.sql` no diretório — a ordem alfabética garante a sequência.

---

## Notas de design

- **Singleton de carrinho.** O escopo do teste prevê um único carrinho global (sem auth). Em produção real haveria `userId`/`sessionId`. O `AdicionarItemHandler` amarra o item ao carrinho via subselect `(SELECT TOP 1 Id FROM Carrinhos ORDER BY Id)`, então a transição para multi-usuário é localizada.
- **Preço total nunca persistido.** `PrecoTotal = Quantidade × PrecoUnitario` é uma propriedade computada do record `ItemCarrinho`. Todos os números trafegam como `decimal`/`DECIMAL(18,2)` — nunca `double`/`float` — para evitar erros de ponto flutuante.
- **Erros sempre como JSON.** O middleware `UseJsonErrors` (em `Infrastructure/Endpoints/JsonErrorMiddleware.cs`) intercepta 5xx não tratados e respostas 4xx vazias (rota inexistente, método não permitido) e devolve `{ "mensagem": "..." }`. Erros de validação e 404 de domínio já saem no formato correto direto dos handlers.
- **CORS.** Configurável via `Cors:AllowedOrigins` (lista). Em prod (compose) `Cors__AllowedOrigins__0=http://localhost:8080`. Em dev usa defaults locais.
- **OUTPUT INSERTED em INSERT/UPDATE.** POST e PUT devolvem a linha modificada em uma única ida ao banco, eliminando round-trip extra e race conditions.
