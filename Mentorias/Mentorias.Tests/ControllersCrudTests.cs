using Mentorias.API.Controllers;
using Mentorias.API.Data;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Mentorias.Tests;

public class ControllersCrudTests
{
    [Fact]
    public async Task EscuelaController_GetAll_ReturnsOkWithItems()
    {
        using var context = TestDbContextFactory.Create();
        context.Escuelas.AddRange(
            new Escuela { Nombre = "Ingeniería", Estado = true },
            new Escuela { Nombre = "Negocios", Estado = true }
        );
        await context.SaveChangesAsync();

        var controller = new EscuelaController(context);
        var result = await controller.GetAll();

        var okResult = Assert.IsType<ActionResult<IEnumerable<Escuela>>>(result);
        var items = Assert.IsAssignableFrom<IEnumerable<Escuela>>(okResult.Value);
        Assert.Equal(2, items.Count());
    }

    [Fact]
    public async Task EscuelaController_GetById_WhenNotFound_ReturnsNotFound()
    {
        using var context = TestDbContextFactory.Create();
        var controller = new EscuelaController(context);

        var result = await controller.GetById(9999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task EscuelaController_CreateAndGetById_ReturnsCreatedAndPersists()
    {
        using var context = TestDbContextFactory.Create();
        var controller = new EscuelaController(context);
        var nuevaEscuela = new Escuela { Nombre = "TI y Negocios", Estado = true };

        var createResult = await controller.Create(nuevaEscuela);

        var createdAt = Assert.IsType<CreatedAtActionResult>(createResult.Result);
        var createdEntity = Assert.IsType<Escuela>(createdAt.Value);
        Assert.Equal("TI y Negocios", createdEntity.Nombre);
        Assert.True(createdEntity.IdEscuela > 0);

        var getResult = await controller.GetById(createdEntity.IdEscuela);
        var fetchedEntity = Assert.IsType<Escuela>(getResult.Value);
        Assert.Equal(createdEntity.IdEscuela, fetchedEntity.IdEscuela);
    }

    [Fact]
    public async Task EscuelaController_Update_WithMismatchedId_ReturnsBadRequest()
    {
        using var context = TestDbContextFactory.Create();
        var escuela = new Escuela { Nombre = "Original", Estado = true };
        context.Escuelas.Add(escuela);
        await context.SaveChangesAsync();

        var controller = new EscuelaController(context);
        escuela.Nombre = "Modificada";

        var result = await controller.Update(escuela.IdEscuela + 100, escuela);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task EscuelaController_Delete_ExistingItem_ReturnsNoContent()
    {
        using var context = TestDbContextFactory.Create();
        var escuela = new Escuela { Nombre = "Temporal", Estado = true };
        context.Escuelas.Add(escuela);
        await context.SaveChangesAsync();

        var controller = new EscuelaController(context);
        var deleteResult = await controller.Delete(escuela.IdEscuela);

        Assert.IsType<NoContentResult>(deleteResult);
        Assert.Empty(context.Escuelas);
    }

    [Fact]
    public async Task SemaforoController_PostAndGetAll_WorksAsExpected()
    {
        using var context = TestDbContextFactory.Create();
        var controller = new SemaforoController(context);
        var semaforo = new Semaforo
        {
            NombreSemaforo = "Verde",
            Descripcion = "En tiempo",
            Color = "00FF00"
        };

        var createResult = await controller.PostSemaforo(semaforo);
        var createdAt = Assert.IsType<CreatedAtActionResult>(createResult.Result);
        Assert.IsType<Semaforo>(createdAt.Value);

        var listResult = await controller.GetSemaforos();
        var items = Assert.IsAssignableFrom<IEnumerable<Semaforo>>(listResult.Value);
        Assert.Single(items);
    }

    [Fact]
    public async Task EstadoMentoriaController_GetById_WhenMissing_ReturnsNotFound()
    {
        using var context = TestDbContextFactory.Create();
        var controller = new EstadoMentoriaController(context);

        var result = await controller.GetById(12345);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task MentorController_PostAndDelete_WorksAsExpected()
    {
        using var context = TestDbContextFactory.Create();
        var controller = new MentorController(context);
        var mentor = new Mentor
        {
            IdMentor = "M001",
            Nombre = "Ana",
            ApellidoPaterno = "López",
            ApellidoMaterno = "Ruiz",
            CorreoInstitucional = "ana@uav.edu.mx",
            Telefono = "2711234567",
            Estado = true
        };

        var createResult = await controller.PostMentor(mentor);
        var createdAt = Assert.IsType<CreatedAtActionResult>(createResult.Result);
        var createdMentor = Assert.IsType<Mentor>(createdAt.Value);
        Assert.Equal("M001", createdMentor.IdMentor);

        var deleteResult = await controller.DeleteMentor("M001");
        Assert.IsType<NoContentResult>(deleteResult);
    }

    [Fact]
    public async Task CarreraController_Create_ReturnsCreated()
    {
        using var context = TestDbContextFactory.Create();
        var escuela = new Escuela
        {
            Nombre = "Ingeniería",
            Estado = true
        };
        context.Escuelas.Add(escuela);
        await context.SaveChangesAsync();

        var controller = new CarreraController(context);
        var carrera = new Carrera
        {
            Nombre = "Ing. en TI y Negocios Digitales",
            Estado = true,
            IdEscuela = escuela.IdEscuela
        };

        var createResult = await controller.Create(carrera);
        var createdAt = Assert.IsType<CreatedAtActionResult>(createResult.Result);
        var createdCarrera = Assert.IsType<Carrera>(createdAt.Value);
        Assert.Equal("Ing. en TI y Negocios Digitales", createdCarrera.Nombre);
    }
}