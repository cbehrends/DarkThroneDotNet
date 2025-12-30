using DarkThrone.BFF.Features.Users.Queries.GetCurrentUser;
using DarkThrone.SharedKernel.Features.Endpoints;
using DarkThrone.SharedKernel.Features.Mediator;

namespace DarkThrone.BFF.Features.Users.Endpoints;

internal class GetUserEndpoint : IEndpoint
{
    public IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder builder)
    {
        builder.MapGet("/user", async (IMediator mediator) =>
        {
            var user = await mediator.Send(new GetCurrentUserQuery());
            return TypedResults.Ok(user);
        });

        return builder;
    }
}
