# Tasks: Gerenciamento de Carrinho

> Derivado de spec.md — Plano de Implementação (seção 8)

## Status

| Fase | Status | Notas |
|------|--------|-------|
| F0 — Setup | ✅ done | Solution `.slnx`, 3 projetos, docker-compose, Dockerfiles, appsettings |
| F1 — SQL + Infra | ✅ done | DDL idempotente, `SqlConnectionFactory`, `DatabaseInitializer` (create DB + scripts + retry), seed do carrinho singleton |
| F2 — ObterCarrinho | ✅ done | Endpoint+handler+response Dapper-only; 2 testes AC-1.x verdes |
| F3 — AdicionarItem | ✅ done | FluentValidation + INSERT com OUTPUT INSERTED; 6 testes AC-2.x verdes |
| F4 — RemoverItem | ✅ done | DELETE com `affected rows` → 200/404; 2 testes AC-3.x verdes |
| F5 — AtualizarItem | ✅ done | UPDATE com OUTPUT INSERTED → 200/404; 3 testes AC-4.x verdes |
| F6 — CarrinhoWeb | ✅ done | Razor Pages + Bootstrap, modal de add com validação client-side, debounce 400ms no PUT, CORS configurável na API |
| F7 — Polish | ✅ done | README completo, middleware JSON de erro global, encoder JSON UTF-8, mobile-friendly, `docker compose up` zero-touch |

---

## F0 — Setup da Solution

**Objetivo:** Criar estrutura de projetos, docker-compose e configurações base.

**Tarefas:**
- [x] `dotnet new sln -n LwgCarrinho` (gerou `LwgCarrinho.slnx` — formato XML padrão no .NET 10)
- [x] `dotnet new webapi -n CarrinhoApi` em `src/CarrinhoApi` (minimal APIs é o default no .NET 10; flag `--use-minimal-apis` foi removida)
- [x] `dotnet new razor -n CarrinhoWeb` em `src/CarrinhoWeb`
- [x] `dotnet new xunit -n CarrinhoApi.IntegrationTests` em `tests/`
- [x] Adicionar projetos à solution
- [x] Adicionar ProjectReference `IntegrationTests → CarrinhoApi`
- [x] Adicionar NuGet packages:
  - `CarrinhoApi`: Dapper 2.1.79, Microsoft.Data.SqlClient 7.0.1, FluentValidation.AspNetCore 11.3.1
  - `CarrinhoApi.IntegrationTests`: Microsoft.AspNetCore.Mvc.Testing
- [x] Criar `docker-compose.yml` com serviços: sqlserver (2022), carrinho-api, carrinho-web
- [x] Criar `Dockerfile` para `CarrinhoApi` e `CarrinhoWeb` + `.dockerignore`
- [x] Criar `appsettings.json` e `appsettings.Development.json`:
  - API: `ConnectionStrings:DefaultConnection` (vazio em Prod — vem por env var `ConnectionStrings__DefaultConnection`)
  - Web: `ApiBaseUrl` (vazio em Prod — vem por env var no compose)

**Done when:** `dotnet build LwgCarrinho.slnx` compila sem erros. ✅ 4 projects, 0 errors, 0 warnings; teste-exemplo do xunit passa.

---

## F1 — SQL e Infraestrutura

**Objetivo:** Scripts DDL + factory de conexão Dapper + seed do carrinho.

**Tarefas:**
- [x] `src/CarrinhoApi/SQL/001_create_tables.sql` — DDL idempotente (`IF OBJECT_ID IS NULL`) com FK e CHECK constraints
- [x] `src/CarrinhoApi/SQL/002_seed_carrinho.sql` — `INSERT INTO Carrinhos DEFAULT VALUES` se vazio
- [x] `Infrastructure/Database/ISqlConnectionFactory.cs` + `SqlConnectionFactory.cs` (lê `ConnectionStrings:DefaultConnection`)
- [x] `Infrastructure/Database/DatabaseInitializer.cs` — espera SQL Server (30 × 2s), cria a database via `master`, roda scripts em ordem alfabética
- [x] `Infrastructure/Database/DatabaseExtensions.cs` — `AddDatabase()` registra factory + initializer no DI
- [x] `Program.cs` — chama `AddDatabase()`, executa `InitializeAsync` em scope antes de `app.Run()`
- [x] `CarrinhoApi.csproj` — `<Content Include="SQL\*.sql" CopyToOutputDirectory="PreserveNewest" />`
- [x] Senha do `appsettings.Development.json` sincronizada com docker-compose (`P4s5w0rd123`)

**Done when:** API inicia, seed cria Carrinho se não existe, sem erros de conexão. ✅ Verificado end-to-end contra container `mssql/server:2022-latest`: 1ª execução criou DB+tabelas+seed (carrinhos=1, itens=0); 2ª execução manteve carrinhos=1 (idempotente).

---

## F2 — Feature: ObterCarrinho

**Objetivo:** Implementar `GET /api/carrinho` completo com teste.

**Tarefas:**
- [x] `Features/Shared/ItemCarrinho.cs` — record compartilhado com `PrecoTotal` computado
- [x] `ObterCarrinhoEndpoint.cs` — `MapGet("/api/carrinho", handler)`
- [x] `ObterCarrinhoHandler.cs` — `SELECT … FROM dbo.Carrinho_Itens ORDER BY Id`; soma `Quantidade` e `PrecoTotal` em C#
- [x] `ObterCarrinhoResponse.cs` — `{ Itens, TotalItens, ValorTotal }`
- [x] `ObterCarrinhoTests.cs` — AC-1.1 (2 itens → totais corretos) + AC-1.2 (vazio → 200 com listas/zeros)

**Done when:** Todos os testes AC-1.1 e AC-1.2 passam. ✅ 2/2 verdes.

---

## F3 — Feature: AdicionarItem

**Objetivo:** Implementar `POST /api/carrinho` com validações e teste.

**Tarefas:**
- [x] `AdicionarItemRequest.cs` (campos `string?/int?/decimal?` para detectar ausência) + `AdicionarItemRequestValidator.cs` (FluentValidation)
- [x] `AdicionarItemEndpoint.cs` — `MapPost("/api/carrinho", …)`, 201 Created com `Location`
- [x] `AdicionarItemHandler.cs` — `INSERT … OUTPUT INSERTED.*` (item criado em 1 roundtrip; FK ligada ao carrinho singleton)
- [x] `AdicionarItemResponse.cs`
- [x] `AdicionarItemTests.cs` — AC-2.1 a AC-2.5 (incluindo `[Theory]` cobrindo `precoUnitario` 0 e negativo)

**Done when:** Todos os testes AC-2.x passam. ✅ 6/6 verdes.

---

## F4 — Feature: RemoverItem

**Objetivo:** Implementar `DELETE /api/carrinho/{id}` com 404 e teste.

**Tarefas:**
- [x] `RemoverItemEndpoint.cs` — `MapDelete("/api/carrinho/{id:int}", …)`
- [x] `RemoverItemHandler.cs` — DELETE único; verifica `affected rows == 0` → 404 (sem SELECT prévio)
- [x] `RemoverItemTests.cs` — AC-3.1 (DELETE + GET subsequente sem o item) + AC-3.2 (404)

**Done when:** Todos os testes AC-3.x passam. ✅ 2/2 verdes.

---

## F5 — Feature: AtualizarItem

**Objetivo:** Implementar `PUT /api/carrinho/{id}` com validação e teste.

**Tarefas:**
- [x] `AtualizarItemRequest.cs` (`int?` Quantidade) + `AtualizarItemRequestValidator.cs` (`>= 1`)
- [x] `AtualizarItemEndpoint.cs` — `MapPut("/api/carrinho/{id:int}", …)`
- [x] `AtualizarItemHandler.cs` — `UPDATE … OUTPUT INSERTED.*` em 1 roundtrip; `QuerySingleOrDefault → null` ⇒ 404
- [x] `AtualizarItemResponse.cs`
- [x] `AtualizarItemTests.cs` — AC-4.1 (precoTotal recalculado) + AC-4.2 (404) + AC-4.3 (quantidade 0 → 400)

**Done when:** Todos os testes AC-4.x passam. ✅ 3/3 verdes.

---

## Infra de testes (suporta F2–F5)

- `CarrinhoApiFactory : WebApplicationFactory<Program>, IAsyncLifetime` — gera DB efêmera `LwgCarrinho_Test_<guid>` por execução, deixa o `DatabaseInitializer` rodar normalmente sobre ela e dropa a base no dispose (`SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE`).
- `[CollectionDefinition("CarrinhoDb")]` — todas as classes compartilham um único factory e rodam sequencialmente sobre o mesmo DB; `ResetItensAsync()` limpa `Carrinho_Itens` no `InitializeAsync` de cada teste.
- Pré-requisito para rodar `dotnet test`: `docker compose up -d sqlserver` (a connection string aponta para `localhost,1433`).

---

## F6 — Frontend: CarrinhoWeb

**Objetivo:** Razor Pages consumindo a API com Bootstrap e JS.

**Tarefas:**
- [x] `Pages/Carrinho/Index.cshtml` + `Index.cshtml.cs` — tabela Bootstrap (cabeçalho + corpo + footer com totais), modal `#modalAdicionarItem`, `<script>window.__apiBase = "…"</script>` injetado pelo servidor
- [x] `Pages/Index.cshtml` agora redireciona para `/Carrinho`; navbar atualizada (brand + link "Carrinho")
- [x] `wwwroot/js/carrinho.js` — IIFE vanilla com `carregarCarrinho`, `adicionarItem`, `removerItem`, `atualizarQuantidade`; tratamento de erro via banner `#alerta`; formatação BRL via `Intl.NumberFormat`
- [x] Validação client-side via HTML5 (`required`, `min`, `step`) + Bootstrap `was-validated` no submit do modal; campos resetam ao fechar
- [x] Campo quantidade `<input type=number>` por linha com `setTimeout(400ms)` para debounce no PUT; após sucesso, atualiza `precoTotal` da linha e re-busca totais do servidor (consistência > otimismo local)
- [x] `appsettings.json` do CarrinhoWeb com chave `ApiBaseUrl` (vazio em Prod — vem por env var); `appsettings.Development.json` aponta para `http://localhost:5031`
- [x] CORS na CarrinhoApi via `AddCors` + `UseCors`, política configurável em `Cors:AllowedOrigins` (defaults: localhost:5047, localhost:7151, localhost:8080)
- [x] docker-compose: `carrinho-web` recebe `ApiBaseUrl=http://localhost:5000` (browser-reachable, não DNS interno)

**Done when:** AC-5.1 a AC-5.6 validados manualmente no browser. ✅ Smoke test programático (build clean + Web 200 com markup esperado + CORS preflight 204 com headers corretos + ciclo POST→GET→PUT→DELETE retornando totais corretos). Validação visual final fica a cargo do usuário.

---

## F7 — Polish e Entrega

**Objetivo:** Documentação, README e ajustes finais.

**Tarefas:**
- [x] `README.md` na raiz — diagrama, pré-requisitos, quick start docker, endpoints com curl, rodar localmente, rodar testes, estrutura do projeto, catálogo SQL, notas de design
- [x] Responsividade — colunas do modal viram `col-12 col-sm-7/5` (empilham em xs), `inputmode=decimal/numeric` para teclado mobile; tabela já em `.table-responsive`
- [x] `Infrastructure/Endpoints/JsonErrorMiddleware.cs` (`UseJsonErrors`) — middleware global com `UseExceptionHandler` (500) + `UseStatusCodePages` (404 de roteamento, 405, 415) emitindo `{ "mensagem": "..." }`. Garante RNF-10 nos buracos não cobertos pelos handlers
- [x] `ConfigureHttpJsonOptions` com `JavaScriptEncoder.Create(BasicLatin, Latin1Supplement)` — acentos viajam como UTF-8 cru no JSON em vez de `\uXXXX`
- [x] `Directory.Build.props` na raiz com `<CodePage>65001</CodePage>` — força o C# compiler a ler `.cs` como UTF-8 mesmo em containers sem locale UTF-8 definido
- [x] Dockerfiles copiam `Directory.Build.props` antes do `dotnet restore` (senão MSBuild não acha walk-up dentro do `/src`)
- [x] Scripts SQL — `001_create_tables.sql` e `002_seed_carrinho.sql` em `src/CarrinhoApi/SQL/`, marcados como `Content CopyToOutputDirectory="PreserveNewest"`, referenciados na seção "Scripts SQL" do README

**Done when:** Projeto roda com `docker-compose up` sem intervenção manual; README completo. ✅ Validado:
- `docker compose down -v && docker compose up -d --build` sobe SQL → API (com seed + DDL) → Web sem nenhum comando extra
- Ciclo `POST → PUT → GET → DELETE` via `http://localhost:5000` retorna JSON com totais corretos
- Erros JSON com mensagem em UTF-8 cru (bytes `c3 a9` para `é`, `c3 b3` para `ó`, `c3 a3` para `ã` confirmados via `curl | xxd`)
- CORS preflight para `Origin: http://localhost:8080` retorna 204 com headers corretos
- `http://localhost:8080/` redireciona para `/Carrinho` e renderiza tabela + modal + `carrinho.js`
- Banco persiste em `sqlserver-data` volume (limpo só com `down -v`)
