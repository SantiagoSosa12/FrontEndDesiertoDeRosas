using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using BackEnd.Service;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5548");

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

builder.Services.AddCors(options =>
    options.AddPolicy("web", policy =>
        policy.WithOrigins("https://d1nmyatkzrs2xy.cloudfront.net") // la URL de tu FRONT
            .AllowAnyHeader()
            .AllowAnyMethod()));

builder.Services.AddAWSLambdaHosting(LambdaEventSource.RestApi);
// Enable lanbda functions

var app = builder.Build();

app.Use(async (ctx, next) =>
{
    var h = ctx.Response.Headers;
    h["x-version"] = "cors-2";
    h["Access-Control-Allow-Origin"] = "https://d1nmyatkzrs2xy.cloudfront.net";
    h["Access-Control-Allow-Headers"] = "authorization,content-type";
    h["Access-Control-Allow-Methods"] = "GET,POST,PUT,DELETE,OPTIONS";

    if (HttpMethods.IsOptions(ctx.Request.Method))
    {
        ctx.Response.StatusCode = 204;
        return;
    }

    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();