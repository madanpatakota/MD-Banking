using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//half-hour kt
//next day -- team leader assign toth e


builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(
//(jwtbeareroptions) =>
//{
//    jwtbeareroptions.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuer = true,
//        ValidIssuer = "MIsard.AuthenticationServer",

//        ValidateAudience = true,
//        ValidAudience = "Misard.Step8",

//        ValidateLifetime = true,
//        ValidateIssuerSigningKey = true,
//        IssuerSigningKey = new SymmetricSecurityKey(
//                  Encoding.UTF8.GetBytes(
//                      "MISARD-Banking-Demo-Secret-Key-2026"))
//    };

//    jwtbeareroptions.Events = new JwtBearerEvents
//    {
//        OnAuthenticationFailed = (context) =>
//        {
//            Console.WriteLine(context.Exception.Message);
//            return Task.CompletedTask;
//        }
//    };
//});




builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(
(jwtbeareroptions) =>
{

    jwtbeareroptions.Authority = "https://login.microsoftonline.com/bf470b17-96de-4ec0-8ff5-905473b30f06";

    jwtbeareroptions.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,

        ValidateAudience = true,
        ValidAudience = "api://ea7077b4-f925-4a7a-905c-5084a02f715e",

        ValidateLifetime = true,
        ValidateIssuerSigningKey = true
    };

    jwtbeareroptions.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = (context) =>
        {
            Console.WriteLine(context.Exception.Message);
            return Task.CompletedTask;
        },

        OnTokenValidated = (context) =>
        {
            Console.WriteLine(context.HttpContext);  // we can see that kestrel server logs in the command promept;


            string? email = context.HttpContext.Request.Headers["Email"].FirstOrDefault();
            string? role = context.HttpContext.Request.Headers["Role"].FirstOrDefault();

            //we need to get the users identity.

            ClaimsIdentity? identity = context.Principal?.Identity as ClaimsIdentity;

            // we need to add the role into the idenity

            //mean here u r ginvign the cliam to the cliamsdientity(colleciton userinfo)
            identity.AddClaim(new Claim(identity.RoleClaimType, role));

            return Task.CompletedTask;

        }
    };
});



var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapOpenApi();

// Enable Swagger JSON document generation.
app.UseSwagger();

// Enable Swagger UI to view and test APIs.
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();

//authenticated user is having the permission to access the resource or not .. you have to configure this
app.UseAuthorization();

app.MapControllers();

app.Run();

