using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Repositories;



using System.Text.Json.Serialization;
 
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();

// --- REQUIRED FOR SESSION ---
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; // Essential for session to persist
});
builder.Services.AddSwaggerGen(options =>

{

    options.SwaggerDoc("v1", new OpenApiInfo

    {

        Title = "Pharmacy Management",

        Version = "v1"

    });

    options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme

    {

        Name = "Authorization",

        In = ParameterLocation.Header,

        Type = SecuritySchemeType.ApiKey,

        Scheme = JwtBearerDefaults.AuthenticationScheme,

    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement

    {

        {

            new OpenApiSecurityScheme

            {

                Reference = new OpenApiReference

                {

                    Id = JwtBearerDefaults.AuthenticationScheme,

                    Type = ReferenceType.SecurityScheme

                },

                Scheme = "oauth2",

                Name = JwtBearerDefaults.AuthenticationScheme,

                In = ParameterLocation.Header

            },

            new List<string>()

        }

    });

});

// Add services to the container.

builder.Services.AddDbContext<PharmacyDbContext>(options =>

    options.UseSqlServer(builder.Configuration.GetConnectionString("MyPharmacyDB")));

builder.Services.AddDbContext<PharmacyAuthDbContext>(options =>

    options.UseSqlServer(builder.Configuration.GetConnectionString("MyPharmacyAuthDB")));

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

//builder.Services.AddIdentity<IdentityUser, IdentityRole>()

//.AddEntityFrameworkStores<PharmacyAuthDbContext>()

//.AddDefaultTokenProviders();

builder.Services.AddIdentityCore<IdentityUser>()

  .AddRoles<IdentityRole>()

  .AddTokenProvider<DataProtectorTokenProvider<IdentityUser>>("PharmacyManagement")

  .AddEntityFrameworkStores<PharmacyAuthDbContext>()

  .AddDefaultTokenProviders();

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IPharmacistDashbordRepository, PharmacistDashboardRepository>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IBillingRepository, BillingRepository>();

builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped<ITokenRepository, TokenRepository>();

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IMedicineRepository, MedicineRepository>();

builder.Services.AddScoped<ICartRepository, CartRepository>();

builder.Services.AddScoped<IPharmacistRepository, PharmacistRepository>();

builder.Services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();

builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();

builder.Services.AddScoped<ISupportTicketRepository, SupportTicketRepository>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

    .AddJwtBearer(options =>

    {

        options.TokenValidationParameters = new TokenValidationParameters

        {

            ValidateIssuer = true,

            ValidateAudience = true,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["JWT:Issuer"],

            ValidAudience = builder.Configuration["JWT:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"])),

            // This is crucial for Role-based authorization to work

            // RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"

        };

    });

builder.Services.AddControllers()

    .AddJsonOptions(options =>

    {

        options.JsonSerializerOptions.Converters.Add(

            new JsonStringEnumConverter()

        );

    });

builder.Services.AddCors(options => {

    options.AddPolicy("AllowAll", policy => {

        policy.AllowAnyOrigin()

              .AllowAnyHeader()

              .AllowAnyMethod();

    });

});

var app = builder.Build();

var provider = new FileExtensionContentTypeProvider();

provider.Mappings[".webp"] = "image/webp";

app.UseStaticFiles(new StaticFileOptions

{

    ContentTypeProvider = provider

});

// 1. Static files/Swagger first

if (app.Environment.IsDevelopment())

{

    app.UseSwagger();

    app.UseSwaggerUI();

}

app.UseHttpsRedirection();

// 2. Routing MUST come before Authentication/Authorization

app.UseRouting();

app.UseSession();

app.UseCors("AllowAll"); // Must be before UseAuthentication

app.UseAuthentication();

app.UseAuthorization();

// 4. Map the controllers to the routes

app.MapControllers();

app.Run();

