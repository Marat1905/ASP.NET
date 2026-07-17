using System;
using System.Threading.Tasks;

namespace Pcf.GivingToCustomer.Core.Abstractions.Services
{
    public interface IPromoCodeService
    {
        Task GivePromoCodesToCustomersWithPreferenceAsync(
            Guid promoCodeId,
            string code,
            Guid partnerId,
            Guid preferenceId,
            DateTime beginDate,
            DateTime endDate,
            string serviceInfo);
    }
}