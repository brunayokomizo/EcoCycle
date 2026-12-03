using EcoCycle.Api.Controllers;
using EcoCycle.Api.Data;
using EcoCycle.Api.Services;
using EcoCycle.Api.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Xunit;

namespace EcoCycle.Api.Tests;

public sealed class ControllerTests
{
    [Fact]
    public void AuthController_Returns200WhenCredentialsAreValid()
    {
        var tokenService = new TokenService(
            Options.Create(new JwtOptions
            {
                Issuer = "EcoCycle",
                Audience = "EcoCycle.Tests",
                Key = "test-signing-key-with-at-least-32-bytes",
                ExpiresMinutes = 30
            }),
            Options.Create(new AuthOptions
            {
                Users = [new AuthUser { Username = "operador", Password = "senha-local", Role = "Operador" }]
            }),
            TimeProvider.System);
        var controller = new AuthController(tokenService);

        var result = controller.CreateToken(new LoginRequest { Username = "operador", Password = "senha-local" });

        AssertHttp200(result.Result);
    }

    [Fact]
    public async Task PontosColetaController_Returns200ForPagedList()
    {
        await using var db = CreateDatabase();
        var controller = new PontosColetaController(new EcoCycleService(db));

        var result = await controller.Get();

        AssertHttp200(result.Result);
    }

    [Fact]
    public async Task TiposResiduoController_Returns200ForPagedList()
    {
        await using var db = CreateDatabase();
        var controller = new TiposResiduoController(new EcoCycleService(db));

        var result = await controller.Get();

        AssertHttp200(result.Result);
    }

    [Fact]
    public async Task RegistrosDescarteController_Returns200ForPagedList()
    {
        await using var db = CreateDatabase();
        var controller = new RegistrosDescarteController(new EcoCycleService(db));

        var result = await controller.Get();

        AssertHttp200(result.Result);
    }

    [Fact]
    public async Task OrdensColetaController_Returns200ForPagedList()
    {
        await using var db = CreateDatabase();
        var controller = new OrdensColetaController(new EcoCycleService(db));

        var result = await controller.Get();

        AssertHttp200(result.Result);
    }

    [Fact]
    public async Task IndicadoresController_Returns200ForSustainabilitySummary()
    {
        await using var db = CreateDatabase();
        var controller = new IndicadoresController(new EcoCycleService(db));

        var result = await controller.GetSustentabilidade();

        AssertHttp200(result.Result);
    }

    private static void AssertHttp200(IActionResult? result)
    {
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, ok.StatusCode ?? StatusCodes.Status200OK);
    }

    private static EcoCycleDbContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<EcoCycleDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new EcoCycleDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }
}
