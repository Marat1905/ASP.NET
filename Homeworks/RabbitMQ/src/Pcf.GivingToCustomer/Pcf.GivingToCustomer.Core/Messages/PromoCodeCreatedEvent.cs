using System;

namespace Pcf.Shared.Messages
{
    public record PromoCodeCreatedEvent(
        Guid PromoCodeId,
        string Code,
        Guid PartnerId,
        Guid PreferenceId,
        DateTime BeginDate,
        DateTime EndDate,
        string ServiceInfo,
        Guid? PartnerManagerId
    );
}