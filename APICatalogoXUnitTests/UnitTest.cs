using APICatalogo.Context;
using APICatalogo.Controllers;
using APICatalogo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APICatalogoXUnitTests;

public class CategoriasControllerTests
{
    [Fact]
    public void Get_DeveRetornarCategoriasComProdutos()
    {
        using var context = CreateContext();
        context.Categorias.AddRange(
            new Categoria { CategoriaId = 1, Nome = "Eletronicos", ImagemUrl = "img-1" },
            new Categoria { CategoriaId = 2, Nome = "Livros", ImagemUrl = "img-2" });
        context.SaveChanges();

        var controller = new CategoriasController(context);

        var result = controller.Get();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var categorias = Assert.IsAssignableFrom<IEnumerable<Categoria>>(okResult.Value);
        Assert.Equal(2, categorias.Count());
    }

    [Fact]
    public void Get_IdExistente_DeveRetornarCategoria()
    {
        using var context = CreateContext();
        context.Categorias.Add(new Categoria { CategoriaId = 1, Nome = "Eletronicos", ImagemUrl = "img-1" });
        context.SaveChanges();

        var controller = new CategoriasController(context);

        var result = controller.Get(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var categoria = Assert.IsType<Categoria>(okResult.Value);
        Assert.Equal(1, categoria.CategoriaId);
    }

    [Fact]
    public void Get_IdInexistente_DeveRetornarNotFound()
    {
        using var context = CreateContext();
        var controller = new CategoriasController(context);

        var result = controller.Get(99);

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("Categoria não encontrada", notFound.Value);
    }

    [Fact]
    public void Post_DeveCriarCategoria()
    {
        using var context = CreateContext();
        var controller = new CategoriasController(context);
        var categoria = new Categoria { Nome = "Casa", ImagemUrl = "img-casa" };

        var result = controller.Post(categoria);

        var created = Assert.IsType<CreatedAtRouteResult>(result);
        Assert.Equal("ObterCategoria", created.RouteName);
        Assert.Equal(1, context.Categorias.Count());
    }

    [Fact]
    public void Post_Nulo_DeveRetornarBadRequest()
    {
        using var context = CreateContext();
        var controller = new CategoriasController(context);

        var result = controller.Post(null!);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void Put_ComIdCorrespondente_DeveAtualizarCategoria()
    {
        using var context = CreateContext();
        context.Categorias.Add(new Categoria { CategoriaId = 1, Nome = "Original", ImagemUrl = "img-1" });
        context.SaveChanges();
        context.ChangeTracker.Clear();
        var controller = new CategoriasController(context);
        var categoria = new Categoria { CategoriaId = 1, Nome = "Atualizada", ImagemUrl = "img-2" };

        var result = controller.Put(1, categoria);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal("Atualizada", context.Categorias.Single().Nome);
    }

    [Fact]
    public void Put_ComIdDiferente_DeveRetornarBadRequest()
    {
        using var context = CreateContext();
        var controller = new CategoriasController(context);

        var result = controller.Put(1, new Categoria { CategoriaId = 2, Nome = "X", ImagemUrl = "Y" });

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void Delete_IdExistente_DeveRemoverCategoria()
    {
        using var context = CreateContext();
        context.Categorias.Add(new Categoria { CategoriaId = 1, Nome = "Excluir", ImagemUrl = "img" });
        context.SaveChanges();
        var controller = new CategoriasController(context);

        var result = controller.Delete(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var categoria = Assert.IsType<Categoria>(okResult.Value);
        Assert.Equal(0, context.Categorias.Count());
        Assert.Equal(1, categoria.CategoriaId);
    }

    [Fact]
    public void Delete_IdInexistente_DeveRetornarNotFound()
    {
        using var context = CreateContext();
        var controller = new CategoriasController(context);

        var result = controller.Delete(1);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Categoria não localizada", notFound.Value);
    }

    [Fact]
    public void GetCategoriasProdutos_DeveRetornarCategoriaComListaDeProdutos()
    {
        using var context = CreateContext();
        var categoria = new Categoria { CategoriaId = 1, Nome = "Eletronicos", ImagemUrl = "img-1" };
        context.Categorias.Add(categoria);
        context.Produtos.Add(new Produto
        {
            ProdutoId = 1,
            Nome = "Notebook",
            Descricao = "Descricao",
            Preco = 3500,
            CategoriaId = 1,
            DataCadastro = DateTime.UtcNow
        });
        context.SaveChanges();
        var controller = new CategoriasController(context);

        var result = controller.GetCategoriasProdutos();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var categorias = Assert.IsAssignableFrom<IEnumerable<Categoria>>(okResult.Value);
        var categoriaRetornada = Assert.Single(categorias);
        Assert.Single(categoriaRetornada.Produtos!);
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}

public class ProdutosControllerTests
{
    [Fact]
    public void Get_DeveRetornarProdutos()
    {
        using var context = CreateContext();
        context.Produtos.AddRange(
            new Produto { ProdutoId = 1, Nome = "Notebook", Descricao = "Descricao", Preco = 3500, DataCadastro = DateTime.UtcNow },
            new Produto { ProdutoId = 2, Nome = "Mouse", Descricao = "Descricao", Preco = 150, DataCadastro = DateTime.UtcNow });
        context.SaveChanges();

        var controller = new ProdutosController(context);

        var result = controller.Get();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var produtos = Assert.IsAssignableFrom<IEnumerable<Produto>>(okResult.Value);
        Assert.Equal(2, produtos.Count());
    }

    [Fact]
    public void Get_IdExistente_DeveRetornarProduto()
    {
        using var context = CreateContext();
        context.Produtos.Add(new Produto { ProdutoId = 1, Nome = "Notebook", Descricao = "Descricao", Preco = 3500, DataCadastro = DateTime.UtcNow });
        context.SaveChanges();

        var controller = new ProdutosController(context);

        var result = controller.Get(1);

        Assert.Null(result.Result);
        Assert.NotNull(result.Value);
        Assert.Equal(1, result.Value!.ProdutoId);
    }

    [Fact]
    public void Get_IdInexistente_DeveRetornarNotFound()
    {
        using var context = CreateContext();
        var controller = new ProdutosController(context);

        var result = controller.Get(99);

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("Produto não encontrado", notFound.Value);
    }

    [Fact]
    public void Post_DeveCriarProduto()
    {
        using var context = CreateContext();
        var controller = new ProdutosController(context);
        var produto = new Produto
        {
            Nome = "Teclado",
            Descricao = "Descricao",
            Preco = 250,
            DataCadastro = DateTime.UtcNow
        };

        var result = controller.Post(produto);

        var created = Assert.IsType<CreatedAtRouteResult>(result);
        Assert.Equal("ObterProduto", created.RouteName);
        Assert.Equal(1, context.Produtos.Count());
    }

    [Fact]
    public void Post_Nulo_DeveRetornarBadRequest()
    {
        using var context = CreateContext();
        var controller = new ProdutosController(context);

        var result = controller.Post(null!);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void Put_ComIdCorrespondente_DeveAtualizarProduto()
    {
        using var context = CreateContext();
        context.Produtos.Add(new Produto { ProdutoId = 1, Nome = "Original", Descricao = "Descricao", Preco = 100, DataCadastro = DateTime.UtcNow });
        context.SaveChanges();
        context.ChangeTracker.Clear();
        var controller = new ProdutosController(context);
        var produto = new Produto { ProdutoId = 1, Nome = "Atualizado", Descricao = "Descricao 2", Preco = 200, DataCadastro = DateTime.UtcNow };

        var result = controller.Put(1, produto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal("Atualizado", context.Produtos.Single().Nome);
    }

    [Fact]
    public void Put_ComIdDiferente_DeveRetornarBadRequest()
    {
        using var context = CreateContext();
        var controller = new ProdutosController(context);

        var result = controller.Put(1, new Produto { ProdutoId = 2, Nome = "X", Descricao = "Y", Preco = 1, DataCadastro = DateTime.UtcNow });

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void Delete_IdExistente_DeveRemoverProduto()
    {
        using var context = CreateContext();
        context.Produtos.Add(new Produto { ProdutoId = 1, Nome = "Excluir", Descricao = "Descricao", Preco = 100, DataCadastro = DateTime.UtcNow });
        context.SaveChanges();
        var controller = new ProdutosController(context);

        var result = controller.Delete(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var produto = Assert.IsType<Produto>(okResult.Value);
        Assert.Equal(0, context.Produtos.Count());
        Assert.Equal(1, produto.ProdutoId);
    }

    [Fact]
    public void Delete_IdInexistente_DeveRetornarNotFound()
    {
        using var context = CreateContext();
        var controller = new ProdutosController(context);

        var result = controller.Delete(1);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Produto não localizado", notFound.Value);
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}
