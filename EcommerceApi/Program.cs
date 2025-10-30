using EcommerceApi.JWT;
using EcommerceApi.Models;
using EcommerceApi.Repositorys.Category;
using EcommerceApi.Repositorys.Login;
using EcommerceApi.Repositorys.Products;
using EcommerceApi.Repositorys.Register;
using EcommerceApi.Repositorys.Subcatgoryiees;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var con= builder.Configuration.GetConnectionString("connectionstring");
builder.Services.AddDbContext<AppDbContext>(x => x.UseSqlServer(con));

builder.Services.AddScoped<IReporegister, Reporegister>();
builder.Services.AddScoped<IRepologin, RepoLogin>();
builder.Services.AddScoped<IRepocategory, Repocatgeory>();
builder.Services.AddScoped<IReposubcatgory, Reposubctegory>();
builder.Services.AddScoped<IRepoproducts, Repoproducts>();

builder.Services.AddScoped<jwt>();
// button auth
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Your API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Please insert token",
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});


builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        var config = builder.Configuration.GetSection("JwtSettings");
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = config["Issuer"],
            ValidAudience = config["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Key"]!)
            )
        };
    });

builder.Services.AddAuthorization();


var app = builder.Build();

app.UseStaticFiles();

// Configure the HTTP request pipeline.
 app.UseSwagger();
 app.UseSwaggerUI();
app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger/index.html");
    return Task.CompletedTask;
});

if (app.Environment.IsDevelopment())
{
   
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
