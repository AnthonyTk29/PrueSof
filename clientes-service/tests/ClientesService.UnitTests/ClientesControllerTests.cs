using Microsoft.AspNetCore.Mvc;
using Moq;
using ClientesService.Api.Controllers;
using ClientesService.Application.DTOs;
using ClientesService.Application.Interfaces;

namespace ClientesService.UnitTests;

public class ClientesControllerTests
{
    [Fact]
    public async Task PostCliente_DeveRetornar201()
    {
        var mockService = new Mock<IClienteService>();
        mockService.Setup(s => s.CreateAsync(It.IsAny<ClienteCreateRequest>()))
            .ReturnsAsync(new ClienteResponse(1, "Juan", "M", 30, "123", "Dir", "Tel", true));

        var controller = new ClientesController(mockService.Object);
        var request = new ClienteCreateRequest("Juan", "M", 30, "123", "Dir", "Tel", "pass", true);

        var actionResult = await controller.Create(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        Assert.Equal("GetById", createdResult.ActionName);
        Assert.Equal(1, ((ClienteResponse)createdResult.Value!).ClienteId);
    }

    [Fact]
    public async Task GetCliente_DeveRetornar200()
    {
        var mockService = new Mock<IClienteService>();
        mockService.Setup(s => s.GetAllAsync())
            .ReturnsAsync(new List<ClienteResponse>
            {
                new ClienteResponse(1, "Juan", "M", 30, "123", "Dir", "Tel", true)
            });

        var controller = new ClientesController(mockService.Object);

        var actionResult = await controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var clientes = Assert.IsAssignableFrom<IEnumerable<ClienteResponse>>(okResult.Value);
        Assert.Single(clientes);
    }
}
