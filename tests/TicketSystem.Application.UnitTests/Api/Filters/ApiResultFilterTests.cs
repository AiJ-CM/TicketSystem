using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using TicketSystem.Api.Filters;
using TicketSystem.Application.Common.Models;

namespace TicketSystem.Application.UnitTests.Api.Filters;

public class ApiResultFilterTests
{
    [Fact]
    public void OnActionExecuted_Should_Not_Wrap_Generic_ApiResult_Again()
    {
        var response = ApiResult<string>.Success("profile");
        var objectResult = new ObjectResult(response);
        var context = CreateContext(objectResult);

        new ApiResultFilter().OnActionExecuted(context);

        objectResult.Value.Should().BeSameAs(response);
    }

    [Fact]
    public void OnActionExecuted_Should_Wrap_Unwrapped_Ok_Response()
    {
        var objectResult = new ObjectResult("profile");
        var context = CreateContext(objectResult);

        new ApiResultFilter().OnActionExecuted(context);

        objectResult.Value.Should().BeOfType<ApiResult<object>>()
            .Which.Data.Should().Be("profile");
    }

    private static ActionExecutedContext CreateContext(ObjectResult result)
    {
        var actionContext = new ActionContext(
            new DefaultHttpContext(),
            new RouteData(),
            new ActionDescriptor());

        return new ActionExecutedContext(actionContext, [], new object())
        {
            Result = result
        };
    }
}
