# Sistema de Lanches API

## Integrantes

- Isabela Selbmann Nascimento
- Gabriel Selbmann Nascimento
- Leticia Silva Braz

## Descrição do Sistema

O Sistema de Lanches é uma Web API desenvolvida em C# utilizando Minimal API, Entity Framework Core e SQLite. O sistema permite o gerenciamento de categorias e lanches, realizando operações de cadastro, consulta, atualização e remoção de dados.

O projeto utiliza persistência em banco de dados SQLite, criação de banco por migrations e comunicação através de JSON.

## Tecnologias Utilizadas

* C#
* .NET
* Minimal API
* Entity Framework Core
* SQLite
* JSON

## Entidades

### Categoria
- Id
- Nome

### Lanche
- Id
- Nome
- Preço
- CategoriaId

## Funcionalidades Implementadas

### Categorias

- GET /categorias → Listar categorias
- GET /categorias/{id} → Buscar categoria por ID
- POST /categorias → Cadastrar categoria
- PUT /categorias/{id} → Atualizar categoria
- DELETE /categorias/{id} → Remover categoria

### Lanches

- GET /lanches → Listar lanches
- GET /lanches/{id} → Buscar lanche por ID
- POST /lanches → Cadastrar lanche
- PUT /lanches/{id} → Atualizar lanche
- DELETE /lanches/{id} → Remover lanche

## Regra de Negócio

O preço do lanche deve ser maior que zero.

## Como Executar

1. Abrir o projeto no Visual Studio ou VS Code.
2. Restaurar os pacotes:

dotnet restore

3. Executar a aplicação:

dotnet run

4. Testar os endpoints utilizando Postman ou Swagger.

## Banco de Dados

O sistema utiliza SQLite para armazenamento dos dados e Entity Framework Core para persistência.
