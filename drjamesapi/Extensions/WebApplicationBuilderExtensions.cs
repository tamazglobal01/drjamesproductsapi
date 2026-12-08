using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace drjamesapi.Extensions
{
    public static class WebApplicationBuilderExtensions
    {
        public static WebApplicationBuilder AddAppAuthentication(this WebApplicationBuilder builder)
        {


            var adminANV = builder.Configuration.GetSection("anvJwtTokenConfig");
            var admin_secret = adminANV.GetValue<string>("secret");
            var admin_issuer = adminANV.GetValue<string>("issuer");
            var admin_audience = adminANV.GetValue<string>("audience");

            var customerJWT = builder.Configuration.GetSection("WebsiteJwtTokenConfig");
            var customer_secret = customerJWT.GetValue<string>("secret");
            var customer_issuer = customerJWT.GetValue<string>("issuer");
            var customer_audience = customerJWT.GetValue<string>("audience");

            var reportJWT = builder.Configuration.GetSection("ReportJwtTokenConfig");
            var report_secret = customerJWT.GetValue<string>("secret");
            var report_issuer = customerJWT.GetValue<string>("issuer");
            var report_audience = customerJWT.GetValue<string>("audience");

            var projectJWT = builder.Configuration.GetSection("ProjectJwtTokenConfig");
            var project_secret = customerJWT.GetValue<string>("secret");
            var project_issuer = customerJWT.GetValue<string>("issuer");
            var project_audience = customerJWT.GetValue<string>("audience");

            var projectgJWT = builder.Configuration.GetSection("ProjectgJwtTokenConfig");
            var projectgallery_secret = customerJWT.GetValue<string>("secret");
            var projectg_issuer = customerJWT.GetValue<string>("issuer");
            var projectg_audience = customerJWT.GetValue<string>("audience");

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer("AdminScheme", options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = admin_issuer,  
                    ValidAudience = admin_audience,  
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(admin_secret)) 
                };
                

            })
            .AddJwtBearer("CustomerScheme", options =>
             {
                 options.TokenValidationParameters = new TokenValidationParameters
                 {
                     ValidateIssuer = true,
                     ValidateAudience = true,
                     ValidateLifetime = true,
                     ValidateIssuerSigningKey = true,
                     ValidIssuer = customer_issuer,  // Replace with your issuer
                     ValidAudience = customer_audience,  // Replace with your audience
                     IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(customer_secret)) // Replace with your secret key
                 };

             })
             .AddJwtBearer("ReportScheme", options =>
              {
                  options.TokenValidationParameters = new TokenValidationParameters
                  {
                      ValidateIssuer = true,
                      ValidateAudience = true,
                      ValidateLifetime = true,
                      ValidateIssuerSigningKey = true,
                      ValidIssuer = report_issuer,  // Replace with your issuer
                      ValidAudience = report_audience,  // Replace with your audience
                      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(report_secret)) // Replace with your secret key
                  };

              })
             .AddJwtBearer("ProjectScheme", options =>
              {
                  options.TokenValidationParameters = new TokenValidationParameters
                  {
                      ValidateIssuer = true,
                      ValidateAudience = true,
                      ValidateLifetime = true,
                      ValidateIssuerSigningKey = true,
                      ValidIssuer = project_issuer,  // Replace with your issuer
                      ValidAudience = project_audience,  // Replace with your audience
                      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(project_secret)) // Replace with your secret key
                  };

              })
            .AddJwtBearer("ProjectgalleryScheme", options =>
             {
                 options.TokenValidationParameters = new TokenValidationParameters
                 {
                     ValidateIssuer = true,
                     ValidateAudience = true,
                     ValidateLifetime = true,
                     ValidateIssuerSigningKey = true,
                     ValidIssuer = project_issuer,  // Replace with your issuer
                     ValidAudience = project_audience,  // Replace with your audience
                     IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(projectgallery_secret)) // Replace with your secret key
                 };

             });
            return builder;
        }
    }
}
