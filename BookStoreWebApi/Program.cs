using BookStoreWebApi.DataBase;
using BookStoreWebApi.Helpers;
using BookStoreWebApi.Models;
using BookStoreWebApi.Services.implementation;
using BookStoreWebApi.Services.Interface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(op =>
op.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(op =>
{
    // SignIn settings
    op.SignIn.RequireConfirmedEmail = false; // Important!
    op.SignIn.RequireConfirmedPhoneNumber = false;
}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders(); ;

builder.Services.AddScoped(typeof(IRepositry<>), typeof(Repositry<>));
builder.Services.AddScoped<IBookServices, BookServices>();
builder.Services.AddScoped < ICartService,CartService  > ();
builder.Services.AddHttpClient<IPaymobService, PaymobService>();
// Register strongly typed JWT options
builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var jwtSettings = builder.Configuration.GetSection("JWT").Get<JWT>();

    options.RequireHttpsMetadata = false;
    options.SaveToken = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
    };
});



builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddScoped<IAuthServices, AuthServices>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider;
    await seedAdminAndRoles(service);
}
// Enable Swagger in Development mode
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

async Task seedAdminAndRoles(IServiceProvider servicep)
{
    var roleMager = servicep.GetRequiredService<RoleManager<IdentityRole>>();
    var identitymanger = servicep.GetRequiredService<UserManager<ApplicationUser>>();
    string[] roles = { "Admin", "User", "Writer" };
    foreach (var item in roles)
    {
        if (!await roleMager.RoleExistsAsync(item))
        {
            await roleMager.CreateAsync(new IdentityRole(item));
        }
    }
    var admin = await identitymanger.FindByEmailAsync("Aya@gmail.com");
    if (admin == null)
    {
        var user = new ApplicationUser
        {
            Email = "Aya@gmail.com",
            PhoneNumber = "86986896896",
            FullName = "Aya Omar",
            Address = "Qena",
            UserName = "Aya@gmail.com",


        };
        var res = await identitymanger.CreateAsync(user, "Aa@12345");
        if (res.Succeeded)
        {
            await identitymanger.AddToRoleAsync(user, "Admin");
        }

    }
}