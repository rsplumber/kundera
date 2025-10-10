using Core.Auth.Authorizations;
using FastEndpoints;
using FluentValidation;

namespace Application.Auth.Authorizations.Permission;

file sealed class Endpoint : Endpoint<Request, AuthorizeResponse>
{
    private readonly IPermissionAuthorizationHandler _authorizationHandler;
    private const string UnAuthorizedMessage = "Unauthorized";
    private const string ForbiddenMessage = "Forbidden";
    private const string SessionExpiredMessage = "SessionExpired";

    public Endpoint(IPermissionAuthorizationHandler authorizationHandler)
    {
        _authorizationHandler = authorizationHandler;
    }

    public override void Configure()
    {
        Post("authorize/permission");
        ResponseCache(10, varyByHeader: "Authorization");
        AllowAnonymous();
        Version(1);
    }

    public override async Task HandleAsync(Request req, CancellationToken ct)
    {
        var authorizeResponse = await _authorizationHandler.HandleAsync(req.Authorization,
            req.ServiceSecret,
            req.Actions,
            HttpContext.Request.IpAddress(),
            HttpContext.Request.UserAgent(),
            ct);

        switch (authorizeResponse.Code)
        {
            case 200:
                await Send.OkAsync(authorizeResponse);
                break;
            case 401:
                await Send.ResponseAsync(authorizeResponse, 401);
                break;
            case 403:
                await Send.ResponseAsync(authorizeResponse, 403);
                break;
            case 440:
                await Send.ResponseAsync(authorizeResponse, 440);
                break;
            default:
                await Send.ResponseAsync(authorizeResponse, 401);
                break;
        }
    }
}

file sealed class EndpointSummary : Summary<Endpoint>
{
    public EndpointSummary()
    {
        Summary = "Permission Authorize";
        Description = "Authorize a permission by Token";
        Response<AuthorizeResponse>(200, "Authorized successfully");
        Response(401, "UnAuthorized");
    }
}

file sealed record Request
{
    public string Authorization { get; init; } = default!;

    public string[] Actions { get; init; } = default!;

    [FromHeader("service_secret")] public string ServiceSecret { get; init; } = default!;
}

file sealed class RequestValidator : Validator<Request>
{
    public RequestValidator()
    {
        RuleFor(request => request.Authorization)
            .NotEmpty().WithMessage("Enter valid Authorization")
            .NotNull().WithMessage("Enter valid Authorization");

        RuleFor(request => request.Actions)
            .NotEmpty().WithMessage("Enter valid Action")
            .NotNull().WithMessage("Enter valid Action");

        RuleFor(request => request.ServiceSecret)
            .NotEmpty().WithMessage("Enter valid ServiceSecret")
            .NotNull().WithMessage("Enter valid ServiceSecret");
    }
}