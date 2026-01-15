namespace StoreBLL.Models;

public class CustomerOrderModel : AbstractModel
{
    public CustomerOrderModel(int id, string operationTime, int userId, int orderStateId, string customerName, string orderStateName)
        : base(id)
    {
        this.OperationTime = operationTime;
        this.UserId = userId;
        this.OrderStateId = orderStateId;
        this.OrderStateName = orderStateName;
        this.UserFullName = customerName;
    }

    public string OperationTime { get; set; }

    public int UserId { get; set; }

    public string UserFullName { get; set; }

    public int OrderStateId { get; set; }

    public string OrderStateName { get; set; }

    public IList<OrderDetailModel> OrderDetailModels { get; set; } = new List<OrderDetailModel>();

    public override string ToString()
    {
        return $"Id:{this.Id} User:{this.UserFullName} Order State:{this.OrderStateName} Operation Time:{this.OperationTime}";
    }
}