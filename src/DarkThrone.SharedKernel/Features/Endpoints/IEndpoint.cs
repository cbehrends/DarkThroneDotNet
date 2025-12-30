using Microsoft.AspNetCore.Routing;

namespace DarkThrone.SharedKernel.Features.Endpoints;

public interface IEndpoint
{
    IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder builder);
}
