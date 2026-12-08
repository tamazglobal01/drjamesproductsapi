using drjamesapi.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.OpenApi.Models;

namespace drjamesapi.Extensions
{
    public static class SwaggerExtensions
    {
        /// <summary>
        /// Adds Swagger configuration to the service collection, including documentation and customization options.
        /// </summary>
        /// <param name="services"></param>
        /// <returns>Swagger Service</returns>
        public static IServiceCollection AddCustomSwagger(this IServiceCollection services)
        {
            var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            string encryptedValue = CommonSettings.Encrypt("DrJames@2025");
            services.AddSwaggerGen(option =>
            {
                option.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

              
                //option.SwaggerDoc("auth_roles", new OpenApiInfo
                //{
                //    Version = "v1",
                //    Title = "Auth & Roles APIs",
                //    Description = "This is the first version (v1) of the backend APIs for authentication and roles management in the \"Dr James Products\" system. These APIs handle user authentication, authorization, and role-based access control to ensure secure and efficient management of user permissions within the platform.",

                //    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                //    {
                //        Name = "Arun Kumar",
                //        Email = "arun@nextwebi.com",
                       
                //    },
                //    License = new Microsoft.OpenApi.Models.OpenApiLicense
                //    {
                //        Name = "Under Nextwebi License",
                //        Url = new Uri("https://www.nextwebi.com"),
                //    }
                //});
                option.SwaggerDoc("website", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "website APIs",
                    Description = "This is the first version (v1) of the backend APIs for authentication and roles management in the \"Dr James Products\" system. These APIs handle user authentication, authorization, and role-based access control to ensure secure and efficient management of user permissions within the platform.",

                    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                    {
                        Name = "Arun Kumar",
                        Email = "arun@nextwebi.com",

                    },
                    License = new Microsoft.OpenApi.Models.OpenApiLicense
                    {
                        Name = "Under Nextwebi License",
                        Url = new Uri("https://www.nextwebi.com"),
                    }
                });
                //option.SwaggerDoc("reports", new OpenApiInfo
                //{
                //    Version = "v1",
                //    Title = "Report APIs",
                //    Description = "This is the first version (v1) of the backend APIs for authentication and roles management in the \"Dr James Products\" system. These APIs handle user authentication, authorization, and role-based access control to ensure secure and efficient management of user permissions within the platform.",

                //    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                //    {
                //        Name = "Arun Kumar",
                //        Email = "arun@nextwebi.com",

                //    },
                //    License = new Microsoft.OpenApi.Models.OpenApiLicense
                //    {
                //        Name = "Under Nextwebi License",
                //        Url = new Uri("https://www.nextwebi.com"),
                //    }
                //});
                //option.SwaggerDoc("project", new OpenApiInfo
                //{
                //    Version = "v1",
                //    Title = "Project APIs",
                //    Description = "This is the first version (v1) of the backend APIs for authentication and roles management in the \"Dr James Products\" system. These APIs handle user authentication, authorization, and role-based access control to ensure secure and efficient management of user permissions within the platform.",

                //    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                //    {
                //        Name = "Arun Kumar",
                //        Email = "arun@nextwebi.com",

                //    },
                //    License = new Microsoft.OpenApi.Models.OpenApiLicense
                //    {
                //        Name = "Under Nextwebi License",
                //        Url = new Uri("https://www.nextwebi.com"),
                //    }
                //});
                //option.SwaggerDoc("projectgallery", new OpenApiInfo
                //{
                //    Version = "v1",
                //    Title = "Project Gallery APIs",
                //    Description = "This is the first version (v1) of the backend APIs for authentication and roles management in the \"Dr James Products\" system. These APIs handle user authentication, authorization, and role-based access control to ensure secure and efficient management of user permissions within the platform.",

                //    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                //    {
                //        Name = "Arun Kumar",
                //        Email = "arun@nextwebi.com",

                //    },
                //    License = new Microsoft.OpenApi.Models.OpenApiLicense
                //    {
                //        Name = "Under Nextwebi License",
                //        Url = new Uri("https://www.nextwebi.com"),
                //    }
                //});

                //option.SwaggerDoc("testimonials", new OpenApiInfo
                //{
                //    Version = "v1",
                //    Title = "Testimonial APIs",
                //    Description = "This is the first version (v1) of the backend APIs for testimonials management in the \"Dr James Products\" system. These APIs provide functionality to add, update, and retrieve testimonials.",

                //    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                //    {
                //        Name = "Arun Kumar",
                //        Email = "arun@nextwebi.com",

                //    },
                //    License = new Microsoft.OpenApi.Models.OpenApiLicense
                //    {
                //        Name = "Under Nextwebi License",
                //        Url = new Uri("https://www.nextwebi.com"),
                //    }
                //});

                //option.SwaggerDoc("clients", new OpenApiInfo
                //{
                //    Version = "v1",
                //    Title = "Clients APIs",
                //    Description = "This is the first version (v1) of the backend APIs for clients management in the \"Dr James Products\" system. These APIs provide functionality to add, update, and retrieve clients.",

                //    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                //    {
                //        Name = "Arun Kumar",
                //        Email = "arun@nextwebi.com",

                //    },
                //    License = new Microsoft.OpenApi.Models.OpenApiLicense
                //    {
                //        Name = "Under Nextwebi License",
                //        Url = new Uri("https://www.nextwebi.com"),
                //    }
                //});

                //option.SwaggerDoc("businessverticalgallery", new OpenApiInfo
                //{
                //    Version = "v1",
                //    Title = "Business Vertical Gallery APIs",
                //    Description = "This is the first version (v1) of the backend APIs for business vertical gallery management in the \"Dr James Products\" system. These APIs provide functionality to add, update, and retrieve business vertical gallery.",

                //    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                //    {
                //        Name = "Arun Kumar",
                //        Email = "arun@nextwebi.com",

                //    },
                //    License = new Microsoft.OpenApi.Models.OpenApiLicense
                //    {
                //        Name = "Under Nextwebi License",
                //        Url = new Uri("https://www.nextwebi.com"),
                //    }
                //});

                //option.SwaggerDoc("aboutus-statistics", new OpenApiInfo
                //{
                //    Version = "v1",
                //    Title = "AboutUs Statitics APIs",
                //    Description = "This is the first version (v1) of the backend APIs for AboutUs Statitics management in the \"Dr James Products\" system. These APIs provide functionality to add, update, and retrieve AboutUs Statitics.",

                //    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                //    {
                //        Name = "Arun Kumar",
                //        Email = "arun@nextwebi.com",

                //    },
                //    License = new Microsoft.OpenApi.Models.OpenApiLicense
                //    {
                //        Name = "Under Nextwebi License",
                //        Url = new Uri("https://www.nextwebi.com"),
                //    }
                //});

                //option.AddSecurityDefinition(name: JwtBearerDefaults.AuthenticationScheme, securityScheme: new OpenApiSecurityScheme
                //{
                //    Name = "Authorization",
                //    Description = "Enter the Bearer Token, eg:`Bearer access-token`",
                //    In = ParameterLocation.Header,
                //    Type = SecuritySchemeType.ApiKey,
                //    Scheme = "Bearer"
                //});
                //option.AddSecurityRequirement(new OpenApiSecurityRequirement
                //{
                //    {
                //        new OpenApiSecurityScheme
                //        {
                //            Reference = new OpenApiReference
                //            {
                //                Type = ReferenceType.SecurityScheme,
                //                Id = JwtBearerDefaults.AuthenticationScheme
                //            }
                //        }, new string[]{}
                //    }
                //});
            });
            return services;
        }
    }
}
