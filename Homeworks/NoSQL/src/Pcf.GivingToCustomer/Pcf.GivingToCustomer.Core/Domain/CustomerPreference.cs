using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Pcf.GivingToCustomer.Core.Domain
{
    [BsonIgnoreExtraElements]
    public class CustomerPreference
    {
        public Guid CustomerId { get; set; }

        [BsonIgnore]
        public virtual Customer Customer { get; set; }

        public Guid PreferenceId { get; set; }

        // Встраиваем данные предпочтения для быстрого доступа без JOIN (NoSQL паттерн)
        // Это обеспечивает работу существующего маппера CustomerResponse, который обращается к x.Preference.Name
        public Preference Preference { get; set; }
    }
}