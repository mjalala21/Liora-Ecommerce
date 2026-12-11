
using FluentValidation;
using Liora.API.Middleware;
using Liora.Application.Interfaces;
using Liora.Application.Interfaces.Address;
using Liora.Application.Interfaces.Admin;
using Liora.Application.Interfaces.Auth;
using Liora.Application.Interfaces.Cart;
using Liora.Application.Interfaces.Dashboard;
using Liora.Application.Interfaces.Orders;
using Liora.Application.Interfaces.Payment;
using Liora.Application.Interfaces.Products;
using Liora.Application.Interfaces.Profile;
using Liora.Application.Interfaces.Users;
using Liora.Application.Interfaces.Wishlist;
using Liora.Application.Services.Address;
using Liora.Application.Services.Admin;
using Liora.Application.Services.Auth;
using Liora.Application.Services.Cart;
using Liora.Application.Services.Orders;
using Liora.Application.Services.Payment;
using Liora.Application.Services.Products;
using Liora.Application.Services.Profile;
using Liora.Application.Services.Wishlist;
using Liora.Application.Validators.Auth;
using Liora.Application.Validators.Products;
using Liora.Infrastructure.Data;
using Liora.Infrastructure.Data.Seed;
using Liora.Infrastructure.Payment;
using Liora.Infrastructure.Repositories.Address;
using Liora.Infrastructure.Repositories.Cart;
using Liora.Infrastructure.Repositories.Dashboard;
using Liora.Infrastructure.Repositories.Orders;
using Liora.Infrastructure.Repositories.Payment;
using Liora.Infrastructure.Repositories.Products;
using Liora.Infrastructure.Repositories.Profile;
using Liora.Infrastructure.Repositories.Users;
using Liora.Infrastructure.Repositories.Wishlist;
using Liora.Infrastructure.Services.Auth;
using Liora.Infrastructure.Services.Dashboard;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;



var builder = WebApplication.CreateBuilder(args);

// jwt authentication 

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key is missing.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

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

        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)
        ),

        ClockSkew = TimeSpan.Zero
    };
});

//database configuration 

var ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<LioraDbContext>(options =>
options.UseSqlServer(ConnectionString));

// Add services to the container.
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<AdminSeeder>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
//admin service
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
builder.Services.AddScoped<IWishlistService, WishlistService>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IProfileService, ProfileService>();
// Address
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IRazorpayService, RazorpayService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
// Dashboard
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>(); 


builder.Services.AddScoped<ITransactionManager, TransactionManager>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateProductDtoValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateProductDtoValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LoginDtoValidator>();

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Enter your JWT token here."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});
//Razorpay registration
builder.Services.Configure<RazorpaySettings>(
    builder.Configuration.GetSection("RazorpaySettings"));

var app = builder.Build();

// Seed initial Admin account
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider
        .GetRequiredService<AdminSeeder>();

    await seeder.SeedAsync();
}   

app.UseMiddleware<ExceptionHandlingMiddleware>(); 

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();


app.UseAuthorization();

app.MapControllers();

app.Run();
