namespace NiniCRM2
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(string filePath) : base(filePath)
        {
            if (_items.Any()) _nextId = _items.Cast<Order>().Max(o => o.Id) + 1;
        }

        public override Order GetById(int id)
        {
            return _items.FirstOrDefault(c => c.Id == id);
        }
    }
}