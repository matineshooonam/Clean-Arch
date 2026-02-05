namespace CleanArch.Domain
{
    public class Order
    {

        public Guid Id { get; private set; }
        public Guid ProductId { get; private set; }
        public int Count { get; private set; }
        public int Price { get; private set; }
        public bool IsFinally { get; private set; }
        public DateTime FinallyDate { get; private set; }   
        public int TotalPrice => Count*Price;
        public Order(Guid productId, int count, int price)
        {
            if (count < 1)
                throw new ArgumentOutOfRangeException();
            if (price < 0)
                throw new ArgumentOutOfRangeException();    
            ProductId = Guid.NewGuid();
            Count = count;
            Price = price;
        }
        public void Finally()
        {
            IsFinally = true;
            FinallyDate = DateTime.Now;
        }
        public void IncreaseOrderCount(int count)
        {
            if (count < 1)
                throw new ArgumentOutOfRangeException();    
            Count =+ count;
        }
    }
}
