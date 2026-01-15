namespace StoreBLL.Services;
using StoreDAL.Data;
using StoreDAL.Interfaces;
using StoreDAL.Repository;

public class OrderWorkflowService
{
    private static readonly Dictionary<int, int[]> AllowedTransactions = new ()
    {
        [1] = new[] { 2, 3, 4 },
        [2] = Array.Empty<int>(),
        [3] = Array.Empty<int>(),
        [4] = new[] { 2, 3, 5 },
        [5] = new[] { 3, 6 },
        [6] = new[] { 3, 7 },
        [7] = new[] { 2, 3, 8 },
        [8] = Array.Empty<int>(),
    };

    private readonly ICustomerOrderRepository repository;

    public OrderWorkflowService(StoreDbContext context)
    {
        this.repository = new CustomerOrderRepository(context);
    }

    public bool TryChangeStatus(int orderId, int newStatusId, out string errorMessage)
    {
        errorMessage = string.Empty;

        var order = this.repository.GetById(orderId);

        if (order == null)
        {
            errorMessage = "Order not found";
            return false;
        }

        int current = order.OrderStateId;

        if (!AllowedTransactions.TryGetValue(current, out var allowed) ||
            !allowed.Contains(newStatusId))
        {
            errorMessage = $"Cannot change status from {current} to {newStatusId}.";
            return false;
        }

        order.OrderStateId = newStatusId;
        this.repository.Update(order);
        return true;
    }

    public int[] GetAllowedNextStatuses(int currentStatusId)
    {
        return AllowedTransactions.TryGetValue(currentStatusId, out var allowed)
            ? allowed
            : Array.Empty<int>();
    }
}
