using System.Threading.Tasks;
using MassTransit;
using Pcf.Administration.Core.Abstractions.Services;
using Pcf.Shared.Messages;

namespace Pcf.Administration.WebHost.Consumers
{
    public class PromoCodeCreatedEventConsumer : IConsumer<PromoCodeCreatedEvent>
    {
        private readonly IEmployeeService _employeeService;

        public PromoCodeCreatedEventConsumer(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task Consume(ConsumeContext<PromoCodeCreatedEvent> context)
        {
            var message = context.Message;
            if (message.PartnerManagerId.HasValue)
            {
                await _employeeService.UpdateAppliedPromocodesCountAsync(message.PartnerManagerId.Value);
            }
        }
    }
}