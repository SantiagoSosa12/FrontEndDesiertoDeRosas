using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using BackEnd.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var region = builder.Configuration["AWS:Region"];

builder.Services.AddSingleton<IAmazonDynamoDB>(_ =>
{
    return new AmazonDynamoDBClient(
        RegionEndpoint.GetBySystemName(region)
    );
});

// DynamoDB Context
builder.Services.AddSingleton<IDynamoDBContext>(serviceProvider =>
{
    var client = serviceProvider.GetRequiredService<IAmazonDynamoDB>();

    return new DynamoDBContext(client);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<DynamoDbService>();
builder.Services.AddScoped<PresentationsService>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();