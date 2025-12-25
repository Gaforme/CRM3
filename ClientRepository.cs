namespace NiniCRM2
{
    public class ClientRepository : BaseRepository<Client>, IClientRepository
    {
        public ClientRepository(string filePath) : base(filePath)
        {
            if (_items.Any()) _nextId = _items.Cast<Client>().Max(c => c.Id) + 1;
        }

        public Client Add(string name, string email)
        {
            var client = new Client(_nextId++, name, email, DateTime.Now);
            _items.Add(client);
            return client;
        }

        public override Client GetById(int id)
        {
            throw new NotImplementedException();
        }
    }
}