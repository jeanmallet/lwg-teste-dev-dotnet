# Roadmap

## Milestones

### M0 — Setup e Infraestrutura
- [ ] Criar solution `LwgCarrinho.sln` com projetos `CarrinhoApi`, `CarrinhoWeb`, `CarrinhoApi.IntegrationTests`
- [ ] Configurar `docker-compose.yml` com SQL Server e os dois projetos
- [ ] Criar scripts SQL (DDL) em `/SQL` para tabelas `Carrinhos` e `Carrinho_Itens`
- [ ] Configurar `appsettings.json` com connection string via variável de ambiente

### M1 — API: Feature ObterCarrinho
- [ ] `GET /api/carrinho` retorna carrinho com itens e totais calculados
- [ ] Retorna 200 com estrutura correta (itens, totalItens, valorTotal)
- [ ] Retorna lista vazia quando carrinho não tem itens

### M2 — API: Features de Mutação
- [ ] `POST /api/carrinho` adiciona item com validações
- [ ] `DELETE /api/carrinho/{id}` remove item ou retorna 404
- [ ] `PUT /api/carrinho/{id}` atualiza quantidade ou retorna 404

### M3 — Testes de Integração
- [ ] Configurar `WebApplicationFactory` + banco em memória ou TestContainers
- [ ] Testes para cada endpoint (happy path + casos de erro)

### M4 — Frontend: CarrinhoWeb
- [ ] Página Razor com tabela de itens e totais
- [ ] Modal "Adicionar Item" com validações client-side
- [ ] Botão excluir por linha
- [ ] Campo/dropdown de quantidade com PUT automático

### M5 — Polish e Entrega
- [ ] README.md com instruções de setup e execução
- [ ] Validações de borda finais
- [ ] Responsividade Bootstrap verificada
