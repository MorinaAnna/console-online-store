namespace StoreBLL.Models;

public class OrderDetailModel : AbstractModel
{
    public OrderDetailModel(int id, int orderId, int productId, decimal price, int productAmount)
        : base(id)
    {
        this.OrderId = orderId;
        this.ProductId = productId;
        this.Price = price;
        this.ProductAmount = productAmount;
    }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public decimal Price { get; set; }

    public int ProductAmount { get; set; }

    public override string ToString()
    {
        return $"Id:{this.Id} Order:{this.OrderId} Product:{this.ProductId} Price:{this.Price} Amount:{this.ProductAmount}";
    }
}