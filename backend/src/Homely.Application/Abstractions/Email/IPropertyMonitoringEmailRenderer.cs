using Homely.Application.UseCases.Properties.Monitoring;

namespace Homely.Application.Abstractions.Email;

public interface IPropertyMonitoringEmailRenderer
{
    EmailMessage Render(PropertyMonitoringReport report);
}
