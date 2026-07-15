using MongoDB.Driver;
using Pcf.GivingToCustomer.Core.Domain;

namespace Pcf.GivingToCustomer.DataAccess.Data
{
    public class MongoDbInitializer : IDbInitializer
    {
        private readonly IMongoDatabase _database;

        public MongoDbInitializer(IMongoDatabase database)
        {
            _database = database;
        }

        public void InitializeDb()
        {
            // Очищаем и создаем коллекции заново для чистоты тестовых данных (аналог EnsureDeleted + EnsureCreated)
            _database.DropCollection("preference");
            _database.DropCollection("customer");
            _database.DropCollection("promocode");

            var preferencesCollection = _database.GetCollection<Preference>("preference");
            var customersCollection = _database.GetCollection<Customer>("customer");

            preferencesCollection.InsertMany(FakeDataFactory.Preferences);
            customersCollection.InsertMany(FakeDataFactory.Customers);
        }
    }
}