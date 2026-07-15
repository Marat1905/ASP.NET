using MongoDB.Bson.Serialization.Attributes;

namespace Pcf.GivingToCustomer.Core.Domain
{
    [BsonIgnoreExtraElements]
    public class Preference : BaseEntity
    {
        public string Name { get; set; }
    }
}