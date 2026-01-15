using eCommerce.ProductService.BusinessLogicLayer;
using eCommerce.ProductService.DataAccessLayer;
using FluentValidation.AspNetCore;
using ProductMicroService.API.Middleware;
using eCommerce.ProductMicroService.API.APIEndpoints;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddDataAcessLayer(builder.Configuration);
builder.Services.AddBusinessLogicLayer();
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
//adding model binder for json converter enum
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod();
    });
});



var app = builder.Build();
app.UseExceptionalHandlingMiddleware();
app.UseRouting();
app.UseCors();

app.UseAuthorization();
app.UseAuthentication();
app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();


app.MapControllers();
app.MapProductAPIEndponits();


app.Run();
