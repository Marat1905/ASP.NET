using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Pcf.GivingToCustomer.Core.Domain
{
    [BsonIgnoreExtraElements]
    public class PromoCodeCustomer : BaseEntity
    {
        public Guid PromoCodeId { get; set; }

        // Встраиваем данные промокода для быстрого доступа без JOIN
        public PromoCode PromoCode { get; set; }

        public Guid CustomerId { get; set; }

        [BsonIgnore]
        public virtual Customer Customer { get; set; }
    }
}
