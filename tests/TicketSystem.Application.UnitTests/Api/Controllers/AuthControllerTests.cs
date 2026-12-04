using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using TicketSystem.Api.Controllers;
using TicketSystem.Application.Auth.Dtos;
using TicketSystem.Application.Auth.Queries.GetUser;
using TicketSystem.Application.Common.Models;

namespace TicketSystem.Application.UnitTests.Api.Controllers;

public class AuthControllerTests
{
    [Fact]
    public async Task GetProfile_Should_Return_Profile_With_Roles_And_Permissions_And_Forward_Cancellation_Token()
    {
        var profile = new UserProfileDto
        {
            Id = 42,
            UserName = "alice",
            Email = "alice@example.com",
            Roles = ["Agent"],
            Permissions = ["ticket:read", "ticket:create"]
        };
        var mediator = new Mock<IMediator>();
        using var cancellationSource = new CancellationTokenSource();
        var cancellationToken = cancellationSource.Token;
        mediator
            .Setup(x => x.Send(It.IsAny<GetUserProfileQuery>(), cancellationToken))
            .ReturnsAsync(profile);
        var controller = new AuthController(mediator.Object);

        var result = await controller.GetProfile(cancellationToken);

        result.Value.Should().BeOfType<ApiResult<UserProfileDto>>()
            .Which.Data.Should().BeSameAs(profile);
        mediator.Verify(
            x => x.Send(It.IsAny<GetUserProfileQuery>(), cancellationToken),
            Times.Once);
    }

    [Fact]
    public void GetProfile_Should_Require_Authorization_And_Use_Profile_Route()
    {
        var method = typeof(AuthController).GetMethod(nameof(AuthController.GetProfile));

        method.Should().NotBeNull();
        method!.GetCustomAttribute<AuthorizeAttribute>().Should().NotBeNull();
        method.GetCustomAttribute<HttpGetAttribute>()!.Template.Should().Be("profile");
    }
}
