using System.Globalization;
using Homely.Api.Configurations;
using Homely.Api.Development;
using Homely.Api.Common.Exceptions;
using Homely.Api.Hubs;
using Homely.Api.Notifications;
using Homely.Application;
using Homely.Application.Abstractions.Notifications;
using Homely.Infrastructure;
using Microsoft.AspNetCore.SignalR;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication().AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, SubUserIdProvider>();
builder.Services.AddSingleton<IRealtimeNotifier, SignalRRealtimeNotifier>();
builder.Services.AddApiDocumentation();
builder.Services.AddSecurityPolicies(builder.Configuration);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseStatusCodePages();
app.UseRouting();
app.UseCors("NextJsPolicy");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapLocalPropertyPhotos();
app.MapHub<NotificationHub>("/hubs/notifications");
app.MapApiDocumentation();

if (await app.RunPropertyAlertEmailPreviewAsync())
    return;

app.Run();