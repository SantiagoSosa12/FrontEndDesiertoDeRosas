using Amazon.DynamoDBv2.DataModel;
namespace BackEnd.Models;

[DynamoDBTable("presentations")]
public class Presentation
{
    public Presentation(int presentationId, string name, DateTime date, string url)
    {
        PresentationId = presentationId;
        Name = name;
        Date = date;
        this.url = url;
    }

    [DynamoDBHashKey("id")]
    public  int PresentationId { get; set; }
    [DynamoDBProperty("name")]
    public  string Name { get; set; }
    [DynamoDBProperty("date")]
    public  DateTime Date { get; set; }
    [DynamoDBProperty("url")]
    public string url { get; set; }
}