using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddDbContext<AuthDbContext>(options => {
    options.UseInMemoryDatabase("AuthDb");
});

builder.Services.AddAuthentication();

builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<AuthDbContext>();

builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
builder.Services.AddAWSService<IAmazonSimpleNotificationService>();




builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen( options => {
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo()
    {
        Title = "Sample",
        Version = "v1"
    });
});

var app = builder.Build();


// POST /notify/sms
// Body: { "phoneNumber": "+61412345678", "message": "Hello from SNS!", "senderId": "MyApp", "smsType": "Transactional" }
app.MapPost("/notify/sms", async (IAmazonSimpleNotificationService sns, IConfiguration cfg, SmsRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.PhoneNumber) || string.IsNullOrWhiteSpace(req.Message))
        return Results.BadRequest("phoneNumber and message are required.");

    var senderId = req.SenderId ?? cfg["Sns:DefaultSenderId"];
    var smsType = req.SmsType ?? cfg["Sns:DefaultSmsType"] ?? "Transactional";

    var publishReq = new PublishRequest
    {
        PhoneNumber = req.PhoneNumber,   // Must be E.164, e.g., +61412345678
        Message = req.Message,
        MessageAttributes = new Dictionary<string, MessageAttributeValue>()
        {
            ["AWS.SNS.SMS.SMSType"] = new MessageAttributeValue
            {
                DataType = "String",
                StringValue = smsType
            }
        }
    };

    if (!string.IsNullOrWhiteSpace(senderId))
    {
        publishReq.MessageAttributes["AWS.SNS.SMS.SenderID"] = new MessageAttributeValue
        {
            DataType = "String",
            StringValue = senderId
        };
    }

    try
    {
        var resp = await sns.PublishAsync(publishReq);
        return Results.Ok(new { messageId = resp.MessageId });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.MapIdentityApi<IdentityUser>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


record SmsRequest(string PhoneNumber, string Message, string? SenderId, string? SmsType);