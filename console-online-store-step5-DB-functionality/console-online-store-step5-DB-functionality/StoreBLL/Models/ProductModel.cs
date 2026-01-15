namespace StoreBLL.Models;

public class ProductModel : AbstractModel
{
    public ProductModel(int id, int titleId, int manufacturerId, string description, decimal unitPrice, string manufacturerName, string titleName)
        : base(id)
    {
       this.TitleId = titleId;
       this.ManufacturerId = manufacturerId;
       this.Description = description;
       this.UnitPrice = unitPrice;
       this.ManufacturerName = manufacturerName;
       this.TitleName = titleName;
    }

    public int TitleId { get; set; }

    public string TitleName { get; set; }

    public string ManufacturerName { get; set; }

    public int ManufacturerId { get; set; }

    public string Description { get; set; }

    public decimal UnitPrice { get; set; }

    public ICollection<OrderDetailModel> OrderDetailModels { get; set; } = new List<OrderDetailModel>();

    public override string ToString()
    {
        return $"Id:{this.Id} Title:{this.TitleName} Manufacturer:{this.ManufacturerName} Price:{this.UnitPrice} Desc:{this.Description}";
    }
}