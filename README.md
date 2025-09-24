# Bookstore API

Este projeto foi desenvolvido como parte do desafio prático do curso de C# da RocketSeat, nível 3: "Criando uma API com CRUD completo".

## Desenvolvedor
**Willian Carlos Gomes**

## Sobre o Projeto

Esta API REST foi desenvolvida em .NET 8 para gerenciar livros de uma livraria online. O projeto implementa operações CRUD completas (Create, Read, Update, Delete) com validações robustas, documentação via Swagger e uma arquitetura bem estruturada utilizando herança entre classes.

## Abordagem de Desenvolvimento

Durante o desenvolvimento deste projeto, busquei diferentes formas de aperfeiçoar a API, empregando Inteligência Artificial no processo de desenvolvimento. Esta abordagem me permitiu:

- Explorar diferentes padrões de arquitetura e organização de código
- Implementar validações mais robustas e tratamento de erros
- Aprender sobre boas práticas de desenvolvimento em C# e .NET
- Desenvolver uma API mais profissional e escalável
- Aprofundar conhecimentos em documentação de APIs com Swagger

A utilização de IA como ferramenta de desenvolvimento foi uma experiência enriquecedora que me permitiu aprender novas técnicas e abordagens, resultando em um código mais limpo, bem estruturado e seguindo as melhores práticas da indústria.

## Funcionalidades

- ✅ Criação de livros
- ✅ Listagem de todos os livros
- ✅ Busca de livro por ID
- ✅ Atualização de livros
- ✅ Exclusão de livros
- ✅ Validações completas
- ✅ Documentação Swagger
- ✅ Tratamento de erros
- ✅ Logging
- ✅ CORS configurado

## Tecnologias Utilizadas

- .NET 8
- ASP.NET Core Web API
- Swagger/OpenAPI
- Data Annotations para validação
- Dependency Injection
- Logging

## Estrutura do Projeto

```
BookstoreApi/
├── Controllers/
│   └── BooksController.cs
├── DTOs/
│   ├── ApiResponse.cs
│   ├── BookResponseDto.cs
│   ├── CreateBookDto.cs
│   └── UpdateBookDto.cs
├── Models/
│   ├── BaseEntity.cs
│   └── Book.cs
├── Services/
│   ├── IBookService.cs
│   └── BookService.cs
└── Program.cs
```

## Como Executar

1. Clone o repositório
2. Navegue até a pasta do projeto
3. Execute os comandos:
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```
4. Acesse a documentação Swagger em: `https://localhost:7000` (ou a porta configurada)

## Endpoints da API

- `GET /api/books` - Lista todos os livros
- `GET /api/books/{id}` - Busca livro por ID
- `POST /api/books` - Cria um novo livro
- `PUT /api/books/{id}` - Atualiza um livro
- `DELETE /api/books/{id}` - Exclui um livro

## Modelo de Dados

Cada livro possui:
- ID único
- Título
- Autor
- Gênero (enum com opções predefinidas)
- Preço
- Quantidade em estoque
- Data de criação
- Data de atualização

## Status Codes

A API retorna os seguintes status codes:
- 200: Sucesso
- 201: Criado com sucesso
- 400: Dados inválidos
- 404: Não encontrado
- 500: Erro interno do servidor
# bookstore-api
