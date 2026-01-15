namespace StoreBLL.Models;

public class ProductTitleModel : AbstractModel
{
    public ProductTitleModel(int id, string title, int categoryId)
        : base(id)
    {
        this.Title = title;
        this.CategoryId = categoryId;
    }

    public string Title { get; set; }

    public int CategoryId { get; set; }

    public IList<ProductModel> ProductModels { get; set; } = new List<ProductModel>();

    public override string ToString()
    {
        return $"Id:{this.Id} {this.Title} Category:{this.CategoryId}";
    }
}