using System.Threading.Tasks;
using MassTransit;
using Pcf.GivingToCustomer.Core.Abstractions.Services;
using Pcf.Shared.Messages;

namespace Pcf.GivingToCustomer.WebHost.Consumers
{
    public class PromoCodeCreatedEventConsumer : IConsumer<PromoCodeCreatedEvent>
    {
        private readonly IPromoCodeService _promoCodeService;

        public PromoCodeCreatedEventConsumer(IPromoCodeService promoCodeService)
        {
            _promoCodeService = promoCodeService;
        }

        public async Task Consume(ConsumeContext<PromoCodeCreatedEvent> context)
        {
            var message = context.Message;
            await _promoCodeService.GivePromoCodesToCustomersWithPreferenceAsync(
                message.PromoCodeId,
                message.Code,
                message.PartnerId,
                message.PreferenceId,
                message.BeginDate,
                message.EndDate,
                message.ServiceInfo);
        }
    }
}