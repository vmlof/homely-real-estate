namespace Homely.Api.Development;

public static class PropertyAlertEmailPreviewConfiguration
{
    public static async Task<bool> RunPropertyAlertEmailPreviewAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment() || !app.Configuration.GetValue<bool>("Email:SmokeTest"))
            return false;

        await PropertyAlertEmailPreview
            .SendAsync(app.Services, app.Configuration, app.Lifetime.ApplicationStopping);
        return true;
    }
}