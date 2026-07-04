using DemoNeoGovTest.Configurations;
using DemoNeoGovTest.Data;
using DemoNeoGovTest.Data.Repository;
using DemoNeoGovTest.MyLogging;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

const string CorsPolicyName = "_myAllowSpecificOrigins";

var builder = WebApplication.CreateBuilder(args);
var keyG = Encoding.ASCII.GetBytes(builder.Configuration["JWTSecretforGoogle"]);
var keyM = Encoding.ASCII.GetBytes(builder.Configuration["JWTSecretforMircrosoft"]);
var keyL = Encoding.ASCII.GetBytes(builder.Configuration["JWTSecretforLocal"]);
string GoogleAudience = builder.Configuration.GetValue<string>("GoogleAudience");
string MicrosoftAudience = builder.Configuration.GetValue<string>("MicrosoftAudience");
string LocalAudience = builder.Configuration.GetValue<string>("LocalAudience");

string GoogleIssuer = builder.Configuration.GetValue<string>("GoogleIssuer");
string MicrosoftIssuer = builder.Configuration.GetValue<string>("MicrosoftIssuer");
string LocalIssuer = builder.Configuration.GetValue<string>("LocalIssuer");
#region Logging

builder.Logging.ClearProviders();
builder.Logging.AddLog4Net();

#endregion

#region CORS

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName, policy =>
    {
        policy.WithOrigins(
            "http://example.com",
            "http://www.contoso.com");
    });
});

#endregion

#region Database

builder.Services.AddDbContext<CollegeDBContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CollegeAppDBConnection"));
});

#endregion

#region JWT Authentication

builder.Services.AddAuthentication(options =>
{
    // Default schemes must match one of the named schemes registered below.
    // Use the local users scheme as the default so challenges use the configured validation parameters.
    options.DefaultAuthenticateScheme = "LoginForLocalUsers";
    options.DefaultChallengeScheme = "LoginForLocalUsers";
})
.AddJwtBearer("LoginForGoogleUsers",options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            keyG),
        ValidateIssuer = true,
        ValidIssuer = GoogleIssuer,
        ValidateAudience = true,
        ValidAudience = GoogleAudience
    };
})
.AddJwtBearer("LoginForMicroSoftUsers", options =>
 {
     options.RequireHttpsMetadata = false;
     options.SaveToken = true;

     options.TokenValidationParameters = new TokenValidationParameters
     {
         ValidateIssuerSigningKey = true,
         IssuerSigningKey = new SymmetricSecurityKey(
            keyM),
         ValidateIssuer = true,
         ValidIssuer = MicrosoftIssuer,
         ValidateAudience = true,
         ValidAudience = MicrosoftAudience
     };
 })
.AddJwtBearer("LoginForLocalUsers", options =>
 {
     options.RequireHttpsMetadata = false;
     options.SaveToken = true;

     options.TokenValidationParameters = new TokenValidationParameters
     {
         ValidateIssuerSigningKey = true,
             IssuerSigningKey = new SymmetricSecurityKey(
            keyL),
         ValidateIssuer = true,
         ValidIssuer = LocalIssuer,
         ValidateAudience = true,
         ValidAudience = LocalAudience
     };
 });

builder.Services.AddAuthorization();

#endregion

#region MVC & Swagger

builder.Services
    .AddControllers(options =>
    {
        options.ReturnHttpNotAcceptable = false;
    })
    .AddNewtonsoftJson();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter: Bearer {your token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

#endregion

#region AutoMapper

builder.Services.AddAutoMapper(typeof(AutoMapperConfig));

#endregion

#region Dependency Injection

builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped(typeof(ICollegeRepository<>), typeof(CollegeRepository<>));
builder.Services.AddScoped<IMyLogger, LogToServerMemory>();

#endregion

var app = builder.Build();

#region Middleware Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors(CorsPolicyName);

app.UseAuthentication();
app.UseAuthorization();

#endregion

#region Endpoints

app.MapControllers();

// TEST ONLY - REMOVE IN PRODUCTION
app.MapGet("/api/testingpoint2", (IConfiguration config) =>
{
    return Results.Ok(new
    {
        JWTSecret = config["JWTSecretforLocal"]
    });
});

#endregion

app.Run();