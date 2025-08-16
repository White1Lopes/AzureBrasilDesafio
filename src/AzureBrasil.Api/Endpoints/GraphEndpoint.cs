using System.Security.Claims;
using AzureBrasil.Api.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Models.ODataErrors;

namespace AzureBrasil.Api.Endpoints;

public static class GraphEndpoint
{
    public static void MapGraphEndpoints(this IEndpointRouteBuilder app)
    {
        
        app.MapGet("/me", (ClaimsPrincipal user) =>
            {
                var userInfo = new
                {
                    Name = user.FindFirst("name")?.Value,
                    TenantId = user.FindFirst("http://schemas.microsoft.com/identity/claims/tenantid")?.Value
                };

                return Results.Ok(new Response<object>(userInfo));
            })
            .WithName("me")
            .WithTags("Graph")
            .RequireAuthorization();
        
        app.MapGet("/tenant/recent-logins", async (
                GraphServiceClient graphClient,
                [FromQuery] bool? useMock) => 
            {
                if (useMock == true)
                {
                    return Results.Ok(new Response<List<object>>(CreateMockSignInData()));
                }

                try
                {
                    var auditLogs = await graphClient.AuditLogs.SignIns
                        .GetAsync(requestConfiguration =>
                        {
                            requestConfiguration.QueryParameters.Top = 10;
                            requestConfiguration.QueryParameters.Orderby = new[] { "createdDateTime DESC" };
                        });

                    return Results.Ok(new Response<SignInCollectionResponse?>(auditLogs));
                }
                catch (ODataError ex)
                {
                    return Results.Problem(
                        detail: ex.Error?.Message ?? "Erro ao acessar o Graph API.",
                        statusCode: StatusCodes.Status403Forbidden,
                        title: "Acesso Negado à API do Graph");
                }
            })
            .WithName("TenantRecentLogins")
            .WithTags("Graph")
            .RequireAuthorization();
        
        app.MapGet("/tenant/users", async (GraphServiceClient graphClient,ClaimsPrincipal user) =>
            {
                
                var users = await graphClient.Users
                    .GetAsync(requestConfiguration =>
                    {
                        requestConfiguration.QueryParameters.Select =
                            new[] { "displayName", "id", "userPrincipalName" };
                    });

                return Results.Ok(new Response<UserCollectionResponse?>(users));
            })
            .WithName("TenantUsers")
            .WithTags("Graph")
            .RequireAuthorization();
        
        app.MapGet("/tenant/groups", async (GraphServiceClient graphClient,ClaimsPrincipal user) =>
            {
                var groups = await graphClient.Groups
                    .GetAsync(requestConfiguration =>
                    {
                        requestConfiguration.QueryParameters.Select =
                            new[] { "displayName", "id", "userPrincipalName" };
                    });

                return Results.Ok(new Response<GroupCollectionResponse?>(groups));
            })
            .WithName("TenantGroups")
            .WithTags("Graph")
            .RequireAuthorization();
    }
    
    private static List<object> CreateMockSignInData()
    {
        return new List<object>
        {
            new {
                id = Guid.NewGuid().ToString(),
                createdDateTime = DateTime.UtcNow.AddMinutes(-5),
                userPrincipalName = "usuario.sucesso@seu-tenant.com",
                ipAddress = "187.55.123.1",
                status = new { errorCode = 0, failureReason = (string)null }
            },
            new {
                id = Guid.NewGuid().ToString(),
                createdDateTime = DateTime.UtcNow.AddMinutes(-12),
                userPrincipalName = "usuario.falha@seu-tenant.com",
                ipAddress = "201.33.45.2",
                status = new { errorCode = 50126, failureReason = "Invalid username or password." }
            },
            new {
                id = Guid.NewGuid().ToString(),
                createdDateTime = DateTime.UtcNow.AddHours(-1),
                userPrincipalName = "admin@seu-tenant.com",
                ipAddress = "177.10.20.3",
                status = new { errorCode = 0, failureReason = (string)null }
            }
        };
    }
}

