using drjamesapi.Data;
using drjamesapi.Extensions;
using drjamesapi.Helpers;
using drjamesapi.Model;

using drjamesapi.Services.IServices.Messagings;
using drjamesapi.Services.Messagings;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using drjamesapi.Services.IServices.ProductVerify;
using drjamesapi.Services.ProductVerify;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ConProd"))
);

var jwtTokenConfig = builder.Configuration.GetSection("anvJwtTokenConfig").Get<DrJamesJwtTokenConfig>();
builder.Services.AddSingleton(jwtTokenConfig);
builder.Services.AddSingleton(builder.Configuration.GetSection("EmailSettings").Get<EmailSettings>());
builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
builder.Services.AddHttpContextAccessor(); 
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));


builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

builder.Services.AddHttpClient<IGeoIpService, GeoIpService>();
builder.Services.AddScoped<IProductVerifyService, ProductVerifyService>();

builder.Services.AddScoped<IEMailService, Emails>();



builder.Services.AddCustomSwagger();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAny", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    }); 
});
builder.AddAppAuthentication();

builder.Services.AddAuthorization();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireAuthenticatedUser()
              .AddAuthenticationSchemes("AdminScheme")
              .RequireClaim("UserType", "SWRA"));
    options.AddPolicy("CustomerOnly", policy =>
        policy.RequireAuthenticatedUser()
              .AddAuthenticationSchemes("CustomerScheme")
              .RequireClaim("UserType", "SWRC"));
});



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger(c => c.RouteTemplate = "swagger/{documentName}/swagger.json");
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint($"/swagger/website/swagger.json", "Website APIs");
   
    });
}
else
{
    app.UseSwagger(c => c.RouteTemplate = "swagger/{documentName}/swagger.json");
    app.UseSwaggerUI(c =>
    {
       
        c.SwaggerEndpoint($"/swagger/website/swagger.json", "Website APIs");
     
    });
}

// Not in Development: the website calls http://localhost:5003 and Node rejects the local HTTPS certificate.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseCors("AllowAny");
 

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
