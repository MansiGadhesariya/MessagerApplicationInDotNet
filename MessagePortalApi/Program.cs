using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Webapipractice2.data;
using Webapipractice2.interfaces;
using Webapipractice2.services;
using System.Text;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please Enter Token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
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
            new string[]{}
        }
    });
});

builder.Services.AddDbContext<Appdbcontext>(options =>
      options.UseSqlServer(builder.Configuration.GetConnectionString("dbConnection")));
builder.Services.AddScoped<IRegisterinterface, Addregister>();
builder.Services.AddScoped<ILoginInterface, UserloginService>();
builder.Services.AddScoped<Iotpnterface, OtpgenService>();
builder.Services.AddSingleton<TokenGenerater, TokenGenerater>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
       .AddJwtBearer(options =>
       {
           options.TokenValidationParameters = new TokenValidationParameters
           {
               ValidateIssuer = true,
               ValidateAudience = true,
               ValidateLifetime = true,
               ValidateIssuerSigningKey = true,
               ValidIssuer = builder.Configuration["Jwt:Issuer"],
               ValidAudience = builder.Configuration["Jwt:Issuer"],
               IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
               ClockSkew = TimeSpan.Zero // Disable default 5-minute clock skew
           };

           // Custom response for authentication failures
           options.Events = new JwtBearerEvents
           {
               OnAuthenticationFailed = async context =>
               {
                   if (!context.Response.HasStarted)
                   {
                       context.Response.StatusCode = 401;
                       context.Response.ContentType = "application/json";

                       var response = new
                       {
                           httpCode = context.Response.StatusCode.ToString(),
                           httpMessage = "Unauthorized",
                           moreInformation = "Invalid token"
                       };

                       var jsonResponse = JsonSerializer.Serialize(response);
                       await context.Response.WriteAsync(jsonResponse);
                   }
               },
               OnChallenge = async context =>
               {
                   if (!context.Response.HasStarted)
                   {
                       context.HandleResponse();

                       context.Response.StatusCode = 401;
                       context.Response.ContentType = "application/json";

                       var response = new
                       {
                           httpCode = context.Response.StatusCode.ToString(),
                           httpMessage = "Unauthorized",
                           moreInformation = "This server could not verify that you are authorized to access the URL"
                       };

                       var jsonResponse = JsonSerializer.Serialize(response);
                       await context.Response.WriteAsync(jsonResponse);
                   }
               }
           };
       });
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:5173", "http://localhost:3000") // React app origin
                                .AllowAnyHeader()
                                .AllowAnyMethod()
                                .AllowCredentials();
                      });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthentication();   // <== add authentication middleware
app.UseAuthorization();

app.MapControllers();

app.Run();
