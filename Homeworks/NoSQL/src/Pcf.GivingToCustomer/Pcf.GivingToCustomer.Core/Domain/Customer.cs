using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace Pcf.GivingToCustomer.Core.Domain
{
    [BsonIgnoreExtraElements]
    public class Customer : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        public string Email { get; set; }

        [BsonElement("preferences")]
        public virtual ICollection<CustomerPreference> Preferences { get; set; } = new List<CustomerPreference>();

        [BsonElement("promoCodes")]
        public virtual ICollection<PromoCodeCustomer> PromoCodes { get; set; } = new List<PromoCodeCustomer>();
    }
}