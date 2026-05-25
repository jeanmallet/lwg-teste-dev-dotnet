# Teste Prático - .NET Developer

## Introdução
Este documento descreve os requisitos de negócio e técnicos para o teste prático destinado a Programadores .NET que desejam ingressar na Leanwork Group como desenvolvedores de aplicações Web focadas em Ecommerce. O teste consiste na criação de uma aplicação para gerenciamento de carrinho de compras, tal como é em um Ecommerce onde é possível adicionar, remover e atualizar itens durante a compra.

# Parte #1 - Criar uma API REST de gestão de Carrinho de Compras

## Objetivos
- Desenvolver uma API REST utilizando tecnologias mais recenter do Microsoft .NET (.NET 10, ASP.NET Minimal API).
- Implementar endpoints para gestão de um carrinho de compras.
- Manipular dados utilizando Dapper com SQL Server.
- Aplicar boas práticas de desenvolvimento, incluindo organização de código, clareza e eficiência.
- Criar um arquivo docker-compose.yml com a definição de cada serviço/aplicação utilizado no projeto.

## Requisitos de Negócio

### Endpoints da API REST
1. **Obter Carrinho**
   - **Método HTTP**: GET
   - **URL**: `/api/carrinho`
   - **Descrição**: Retorna o carrinho com seus totais e itens.
   - **Resposta**:
     ```json
     {
       "itens": [
         {
           "id": 1,
           "nomeProduto": "Produto A",
           "quantidade": 2,
           "precoUnitario": 50.00,
           "precoTotal": 100.00
         },
         ...
       ],
       "totalItens": 5,
       "valorTotal": 250.00
     }
     ```

2. **Adicionar Item**
   - **Método HTTP**: POST
   - **URL**: `/api/carrinho`
   - **Descrição**: Adiciona um novo item ao carrinho.
   - **Corpo da Requisição**:
     ```json
     {
       "nomeProduto": "Produto B",
       "quantidade": 1,
       "precoUnitario": 30.00
     }
     ```
   - **Resposta**: 
     ```json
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

3. **Remover Item**
   - **Método HTTP**: DELETE
   - **URL**: `/api/carrinho/{id}`
   - **Descrição**: Remove um item do carrinho pelo ID.
   - **Resposta**:
     ```json
     {
       "mensagem": "Item removido com sucesso"
     }
     ```

4. **Atualizar Quantidade de Item**
   - **Método HTTP**: PUT
   - **URL**: `/api/carrinho/{id}`
   - **Descrição**: Atualiza a quantidade de um item no carrinho.
   - **Corpo da Requisição**:
     ```json
     {
       "quantidade": 3
     }
     ```
   - **Resposta**:
     ```json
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

## Requisitos Técnicos

### Backend
- **ASP.NET Minimal API**: o desenvolvimento da API restful deve utilizar Microsoft .NET Minimal API, utilizando o padrao REPR.
- **Banco de Dados**: SQL Server deve ser utilizado para armazenamento dos dados do carrinho.
  - **Dapper**: Deve ser utilizado a biblioteca Dapper para acesso aos dados, garantindo manipulação direta do SQL.
- **Modelo de Dados**:
   - **Carrinho**
     - Itens (coleção de ItemCarrinho)
     - TotalItens (int, calculado com a com a soma da Quantidade dos Itens)
     - ValorTotal (decimal, calculado com a soma do PrecoTotal dos Itens)
   - **ItemCarrinho**
     - Id (int ou guid)
     - Produto (string)
     - Quantidade (int)
     - PrecoUnitario (decimal)
     - PrecoTotal (decimal, calculado como Quantidade * PreçoUnitario)

### Funcionalidades Específicas
1. **Gerenciamento do Carrinho**:
   - Adicionar itens ao carrinho
   - Remover itens do carrinho
   - Atualizar quantidades de itens no carrinho
2. **Persistência de Dados**: Os dados do carrinho devem ser persistidos no banco de dados SQL Server.

### Estrutura de Tabelas
- Os dados do carrinho devem ser armazenadas em 2 tabelas: Carrinhos e Carrinho_Itens.
- Criar uma pasta chamada 'SQL' e armazenar todos scripts (Tabelas, Procedures, Views, etc) dentro do projeto.
- Pode utilizar um banco de dados local, via docker, em nuvem e etc, desde que não esqueça de versionar os scripts SQL junto com o projeto para criarmos a mesma estrutura para validarmos ao avaliar o teste.

## Resultado Final

## Esperado
- A API REST deve estar completamente funcional, permitindo a gestão de um carrinho de compras através dos endpoints especificados.
- Deve ser realizado todas validações necessários desde a obrigatoriedade das informações ao adicionar um item ao carrinho, excluir um item que não existe, etc.

## Desejável
- Implementar testes unitários e/ou de integração para garantir a qualidade do código e a funcionalidade da API.

# Parte #2 - Criar uma interface visual para manipular o Carrinho de Compras

## Objetivos

O objetivo deste teste é avaliar a capacidade do candidato em:
- Desenvolver uma aplicação web utilizando ASP.NET MVC ou Razor Pages.
- Consumir a API criada na Parte #1 utilizando JavaScript ou uma biblioteca auxiliar (jQuery, Angular, etc).
- Implementar uma interface de usuário dinâmica com HTML, CSS e JavaScript.
- Aplicar boas práticas de desenvolvimento, incluindo organização de código, clareza e eficiência.

## Requisitos de Negócio

### Funcionalidades

1. **Página do Carrinho de Compras**:
   - A página deve exibir uma tabela HTML com os seguintes campos para cada item no carrinho:
     - Nome do Produto
     - Quantidade
     - Preço Unitário
     - Preço Total (Quantidade x Preço Unitário)
     - Botão para Excluir o Item

2. **Adicionar Item ao Carrinho**:
   - Deve haver um botão "Adicionar Item", que ao ser clicado, exibe um modal com os seguintes campos:
     - Nome do Produto
     - Preço Unitário
     - Quantidade
     - Botão para Adicionar o Produto ao Carrinho
   - **Validações**:
     - Nome do Produto não pode estar vazio.
     - Preço Unitário deve ser um valor positivo.
     - Quantidade deve ser um valor inteiro positivo.

3. **Remover Item do Carrinho**:
   - Cada linha do item no carrinho deve ter um botão "Excluir" para remover o item.

4. **Alterar Quantidade de Item**:
   - Cada linha do item no carrinho deve ter um campo ou dropdown para alterar a quantidade do item.

### Integração com a API REST

A integração com a API REST deve ser realizada diretamente pelo Front End usando JavaScript puro ou qualquer biblioteca de preferência que pode auxiliar no desenvolvimento e produtividade (como por exemplo o jQuery). Abaixo estão os endpoints que devem ser consumidos:

- **Obter Carrinho**: `GET /api/carrinho`
- **Adicionar Item**: `POST /api/carrinho`
- **Remover Item**: `DELETE /api/carrinho/{id}`
- **Atualizar Quantidade de Item**: `PUT /api/carrinho/{id}`

## Requisitos Técnicos

### Backend
- Microsoft Minimal API contruída na Parte 1. 

### Frontend
- **ASP.NET MVC ou Razor Pages**: O desenvolvimento deve ser realizado utilizando uma dessas tecnologias.
- **HTML/CSS**: Utilizar Bootstrap para o layout.
- **JavaScript**: Utilizar JavaScript puro ou qualquer biblioteca de preferência (como jQuery) para interação com a API.

## Resultado Final

### Esperado
- A aplicação deve consumir a API REST construída na Parte 1 corretamente.
- Deve ser possível adicionar, remover e atualizar a quantidade dos itens no carrinho.
- A interface deve ser responsiva e intuitiva.

### Desejável
- Implementar a aplicação utilizando uma arquitetura "vertical slices" para cada feature. Detalhes de infraestruta e cross-cutting devem estar separados.
- Implementar testes unitários e/ou de integração para garantir a qualidade do código e a funcionalidade da API.

## Considerações Finais
- Certifique-se de que todos os arquivos necessários para a execução do projeto estão incluídos no repositório.
- Inclua um arquivo `README.md` com instruções detalhadas para configuração do ambiente e execução do projeto.
- Garanta que o código esteja bem organizado e documentado conforme as boas práticas de desenvolvimento.