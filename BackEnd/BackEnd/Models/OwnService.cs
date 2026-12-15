using Amazon.DynamoDBv2.DataModel;
namespace BackEnd.Models;
[DynamoDBTable("Service")]
public class OwnService
{
    public OwnService(int serviceId, string name, string description, decimal price, string category, string imageUrl)
    {
        ServiceId = serviceId;
        Name = name;
        Description = description;
        Price = price;
        Category = category;
        ImageUrl = imageUrl;
    }

    [DynamoDBHashKey("id")]
    public int ServiceId { get; set; }
    [DynamoDBRangeKey("name")]
    public string Name { get; set; }
    [DynamoDBProperty("description")]
    public string Description { get; set; }
    [DynamoDBProperty("price")]
    public decimal Price { get; set; }
    [DynamoDBProperty("category")]
    public string Category { get; set; }
    [DynamoDBProperty("image_url")]
    public string ImageUrl { get; set; }
}