using System.Text;
using Domain.Contracts;
using Domain.Entities.Identity_Module;
using E_Commerce.API.CustemExceptionMiddelware;
using E_Commerce.API.Factorings;
using Infrastructure.Profiles;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Persistance.Data;
using Persistance.Repositories;
using Services.Abstructions.Contracts;
using Services.Implementations;
using Services.Mapping_Profiles;
using StackExchange.Redis;
using Swashbuckle.AspNetCore.SwaggerUI;


namespace E_Commerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(op =>
            {
                op.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme()
                {
                    In = ParameterLocation.Header,
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    Description = "enter Bearer followed by space and your token"
                });
                op.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference=new OpenApiReference
                            {
                                Id="Bearer",
                                Type=ReferenceType.SecurityScheme
                            }
                        },
                        new string[]{ }
                    }
                });
            });

            // Database
            builder.Services.AddDbContext<StoreDbContext>(opt =>
                opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddDbContext<StoreIdentityDbContext>(opt =>
                opt.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection")));

            // Identity
            builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<StoreIdentityDbContext>();

            // JWT Authentication
            var jwtSettings = builder.Configuration.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Secret"]);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyHeader();
                    builder.AllowAnyMethod();
                    builder.AllowAnyOrigin();
                });


            });

            // AutoMapper
            //builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            // DI for services & repositories
            builder.Services.AddScoped<IServiceManager, ServiceManager>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IDataSeeding, DataSeeding>();
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddScoped<ICasheService, ICasheService>();
            builder.Services.AddScoped<ICashReposatory, CasheRepository>();
            builder.Services.AddAutoMapper(cfg => { }, typeof(OrderProfile).Assembly);
            builder.Services.AddAutoMapper(cfg => { }, typeof(BasketProfile).Assembly);
            builder.Services.AddAutoMapper(cfg => { }, typeof(ProductProfile).Assembly);




            // Redis
            builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
                ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")));

            // Custom API behavior
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = ApiResponceFactory.GenerateValidationErrorResponse;
            });

            var app = builder.Build();

            // Seed Data
            using (var scope = app.Services.CreateScope())
            {
                var seedingService = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
                await seedingService.SeedDataAsync();
                await seedingService.IdentityDataSeed();
            }

            // Middleware
            app.UseMiddleware<CustemExceptionHandelerMiddelware>();

            // Swagger
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(op =>
                {
                    op.ConfigObject = new Swashbuckle.AspNetCore.SwaggerUI.ConfigObject()
                    {
                        DisplayRequestDuration = true
                    };
                    op.DocumentTitle = $"{Environment.NewLine}";
                    op.JsonSerializerOptions = new System.Text.Json.JsonSerializerOptions()
                    {
                        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                    };
                    op.DocExpansion(DocExpansion.None);
                    op.EnableFilter();
                    op.EnablePersistAuthorization();
                });
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseCors("AllowAll");

            // Authentication & Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.Run();
        }
    }
}



/*
 * MVC
 * ===
 * DAL => DB, Entities, Repo, UnitOfWork, DbContext, Config
 * BLL => Services, MappingProfiles
 * PL => Controllers, Views
 * -------------------------------------------------------------------------------------------------
 * API
 * ===
 * Core => Domain -> Abstructions of DAL, Domain models
 *      => Services -> implementation of BLL
 *      => Services.Abstructions -> Abstructions of BLL
 *      
 * Infrastructure => Persistance -> implementation of DAL
 *                => Presentation -> implementation of api controllers
 * 
 * Web Application -> entry point that starts & configure the app
 * 
 * Shared -> contain common code (DTOs, any shared code)
 * --------------------------------------------------------------------------------------------------
 * Web App ===> Persistance ====> Services ===> Domain
 *                                   ⏬
 *         ===> Presentation ===> Services.Abstructions ===> Shared
 * --------------------------------------------------------------------------------------------------
using E_Commerce.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")] //baseurl/api//Product
    [ApiController] //if model validation fails it returns 400 bad request ((ModelStateIsValid checks))
    public class ProductController : ControllerBase
    {
        //[HttpGet] //baseUrl/api/Product [HttpGet]
        //baseUrl/api/Product?id=100 => default is zero

        [HttpGet("{id}")] //baseUrl/api/Product/100 ->dynamic
        public ActionResult<Product> GetProduct(int id)
        {
            return new Product() { Id = id };
        }
        [HttpGet("GetAllProducts")] //baseUrl/api/Product/GetAllProducts -> static
        public ActionResult<Product> GetAllProducts()
        {
            return new Product() { Id=2025 };
        }
        [HttpPost] //baseUrl/api/Product
        public ActionResult<Product> AddProduct(Product product)
        {
            return new Product() { Id = 2025 };
        }
        [HttpPut]//baseUrl/api/Product
        public ActionResult<Product> UpdateProduct(Product product)
        {
            return new Product() { Id = 2025 };
        }
        [HttpDelete]//baseUrl/api/Product
        public ActionResult<bool> DeleteProduct(int id)
        {
            return id>20?true:false;
        }
    }
}
 * -------------------------------------------------------------------------------------------------
 * Module => entities, models
 * 
 * Product Module     ->core->domain
 * ==============
 * 3 entities [Product, ProductType, ProductBrand]
 * relationships [1:m product->productType, 1:m product->productBrand]
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 */