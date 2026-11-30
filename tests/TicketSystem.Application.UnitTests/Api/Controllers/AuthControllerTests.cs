using System.Reflection;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.Api.Controllers;
using TicketSystem.Application.Auth.Queries.GetMyPermissions;

namespace TicketSystem.Application.UnitTests.Api.Controllers;

public class AuthControllerTests
{
    [Fact]
    public async Task GetPermissions_Should_Return_Ok_With_Permissions_And_Forward_Cancellation_Token()
    {
        IReadOnlyCollection<string> permissions = ["ticket:read", "ticket:create"];
        var mediator = new Mock<IMediator>();
        using var cancellationSource = new CancellationTokenSource();
        var cancellationToken = cancellationSource.Token;
        mediator
            .Setup(x => x.Send(It.IsAny<GetMyPermissionsQuery>(), cancellationToken))
            .ReturnsAsync(permissions);
        var controller = new AuthController(mediator.Object);

        var result = await controller.GetPermissions(cancellationToken);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeSameAs(permissions);
        mediator.Verify(
            x => x.Send(It.IsAny<GetMyPermissionsQuery>(), cancellationToken),
            Times.Once);
    }

    [Fact]
    public void GetPermissions_Should_Require_Authorization_And_Use_Permissions_Route()
    {
        var method = typeof(AuthController).GetMethod(nameof(AuthController.GetPermissions));

        method.Should().NotBeNull();
        method!.GetCustomAttribute<AuthorizeAttribute>().Should().NotBeNull();
        method.GetCustomAttribute<HttpGetAttribute>()!.Template.Should().Be("permissions");
    }
}
