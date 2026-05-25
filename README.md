# APICatalogo

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10.0-8C8C8C?logo=microsoftsqlserver&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit-2.9-5A4FCF?logo=xunit&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-UI-85EA2D?logo=swagger&logoColor=black)

API REST de catalogo desenvolvida em ASP.NET Core para gerenciar categorias e produtos. O projeto usa Entity Framework Core com SQL Server, expõe a documentacao via Swagger e possui testes automatizados com xUnit.

## Principais funcionalidades

- Cadastro, consulta, atualizacao e exclusao de categorias.
- Cadastro, consulta, atualizacao e exclusao de produtos.
- Listagem de categorias com seus produtos associados.
- Persistencia com Entity Framework Core e migrations.
- Documentacao interativa com Swagger/OpenAPI.
- Testes unitarios dos endpoints com xUnit e banco em memoria.

## Tecnologias

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- xUnit

## Estrutura do projeto

- [APICatalogo/Program.cs](APICatalogo/Program.cs)
- [APICatalogo/Context/AppDbContext.cs](APICatalogo/Context/AppDbContext.cs)
- [APICatalogo/Controllers/CategoriasController.cs](APICatalogo/Controllers/CategoriasController.cs)
- [APICatalogo/Controllers/ProdutosController.cs](APICatalogo/Controllers/ProdutosController.cs)
- [APICatalogo/Models/Categoria.cs](APICatalogo/Models/Categoria.cs)
- [APICatalogo/Models/Produto.cs](APICatalogo/Models/Produto.cs)
- [APICatalogoXUnitTests/UnitTest1.cs](APICatalogoXUnitTests/UnitTest1.cs)

## Requisitos

- .NET 10 SDK
- SQL Server ou SQL Server Express
- Visual Studio, VS Code ou outro editor compatível com .NET

## Como executar

### 1. Configurar a string de conexao

Edite o arquivo [APICatalogo/appsettings.json](APICatalogo/appsettings.json) e ajuste a conexao para o seu ambiente:

```json
{
	"ConnectionStrings": {
		"DefaultConnection": "Server=SEU_SERVIDOR;Database=APICatalogo;Trusted_Connection=True;TrustServerCertificate=True"
	}
}
```

### 2. Aplicar as migrations

```bash
dotnet ef database update --project APICatalogo/APICatalogo.csproj
```

### 3. Executar a API

```bash
dotnet run --project APICatalogo/APICatalogo.csproj
```

Ao iniciar em ambiente de desenvolvimento, a documentacao Swagger fica disponivel automaticamente.

## Como rodar os testes

```bash
dotnet test APICatalogoXUnitTests/APICatalogoXUnitTests.csproj
```

## Endpoints

### Categorias

- `GET /Categorias`
- `GET /Categorias/{id}`
- `GET /Categorias/produtos`
- `POST /Categorias`
- `PUT /Categorias?id={id}`
- `DELETE /Categorias?id={id}`

### Produtos

- `GET /Produtos`
- `GET /Produtos/{id}`
- `POST /Produtos`
- `PUT /Produtos/{id}`
- `DELETE /Produtos/{id}`

## Exemplo de payload

### Categoria

```json
{
	"nome": "Eletronicos",
	"imagemUrl": "https://exemplo.com/imagem.png"
}
```

### Produto

```json
{
	"nome": "Notebook",
	"descricao": "Notebook para uso profissional",
	"preco": 4999.90,
	"imageUrl": "https://exemplo.com/notebook.png",
	"estoque": 10,
	"dataCadastro": "2026-05-24T12:00:00Z",
	"categoriaId": 1
}
```

## Observacoes

- O projeto de testes usa `EF Core InMemory`, entao nao depende do SQL Server para validar os controllers.
- Alguns endpoints usam tratamento simples de erro com mensagens em portugues para facilitar o consumo da API.

## Licenca

Nenhuma licenca foi definida no repositorio.
