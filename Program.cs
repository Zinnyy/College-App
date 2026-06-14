using AutoMapper;
using College_App.Configuration;
using College_App.Data.DbContexts;
//using College_App.Data.DbContexts;
using College_App.Data.Repository;
using College_App.MyLogging;
using College_App.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;


using Serilog;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;



var builder = WebApplication.CreateBuilder(args);
//builder.Logging.ClearProviders();
builder.Logging.AddDebug();
builder.Logging.AddConsole();



//serilog settings

//Log.Logger = new LoggerConfiguration()
//    .MinimumLevel.Information()
//    .WriteTo.File("Log/log.txt", rollingInterval: RollingInterval.Minute).CreateLogger();

//use this line to override built in loggers
//builder.Host.UseSerilog();

// use this to align with builtin loggers
//builder.Logging.AddSerilog();

// Add services to the container.


builder.Logging.AddLog4Net();

builder.Services.AddDbContext<StudentDbContext>(options =>

    options.UseSqlServer(builder.Configuration.GetConnectionString("StudentAppConnection")));



//builder.Services.AddControllers(options =>
//{
//    options.ReturnHttpNotAcceptable = false;
//})
//.AddNewtonsoftJson()
//.AddJsonOptions(options =>
//{
//    options.JsonSerializerOptions.PropertyNamingPolicy = null;
//});
builder.Services.AddControllers(options =>
{
    options.ReturnHttpNotAcceptable = false;
})
.AddNewtonsoftJson()
.AddXmlDataContractSerializerFormatters();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the bearer scheme. Enter Bearer [space] then add your token in the text input. Example: Bearer jwttoken4839nei9",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        In = ParameterLocation.Header,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            // ✅ Use the new Reference class instead of the old Reference property
            new OpenApiSecuritySchemeReference("Bearer", document),
            new List<string>()
        }
    });
});


builder.Services.AddAutoMapper(cfg => { }, typeof(Program));

//registering dependency injection
builder.Services.AddScoped<IMyLogger, LogtoDB>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IResultService, ResultService>();
builder.Services.AddScoped<ILecturerService, LecturerService>();
builder.Services.AddTransient<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddTransient(typeof(ICollegeRepository<>), typeof(CollegeRepository<>));
//var mapperConfig = new MapperConfiguration(cfg =>
//{
//    cfg.AddProfile<AutomapperConfig>();
//});

//var config = new MapperConfigurationExpression();
//config.AddProfile<AutomapperConfig>();
//var mapperConfig = new MapperConfiguration(config);

//IMapper mapper = mapperConfig.CreateMapper();
//builder.Services.AddSingleton(mapper);

//using policy

builder.Services.AddCors(options => options.AddPolicy("MyTestCors", policy =>
{

    //example of allow all origins or using the * method
    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();

    //allow only few origins
    //policy.WithOrigins("http://localhost:5000");
}));

builder.Services.AddCors(options => {

    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        //policy.WithOrigins("http://localhost:5000");
    });
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins().AllowAnyHeader().AllowAnyMethod(); ;
    });

    options.AddPolicy("AllowOnlyLocalHost", policy =>
    {
        policy.WithOrigins("http://localhost:5000");
    });
    options.AddPolicy("AllowOnlyGoogle", policy =>
    {
        policy.WithOrigins("http://google.com", "http://gmail.com");
    });
    options.AddPolicy("AllowOnlyMicrosoft", policy =>
    {
        policy.WithOrigins("http://microsoft.com", "http://outlook.com");
    });

});

var key = Encoding.ASCII.GetBytes(builder.Configuration.GetValue<string>("JWTSecret"));
var googleKey = Encoding.ASCII.GetBytes(builder.Configuration.GetValue<string>("JWTSecretGoogle"));
var microsoftKey = Encoding.ASCII.GetBytes(builder.Configuration.GetValue<string>("JWTSecretMicrosoft"));
string GoogleAudience = builder.Configuration.GetValue<string>("GoogleAudience");
string MicrosoftAudience = builder.Configuration.GetValue<string>("MicrosoftAudience");
string LocalAudience = builder.Configuration.GetValue<string>("LocalAudience");
string GoogleIssuer = builder.Configuration.GetValue<string>("GoogleIssuer");
string MicrosoftIssuer = builder.Configuration.GetValue<string>("MicrosoftIssuer");
string LocalIssuer = builder.Configuration.GetValue<string>("LocalIssuer");

//jwt authentication configuration

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer("JwtSecret", options =>
{
    //options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = LocalIssuer,

        ValidateAudience = true,
        ValidAudience = LocalAudience,
    };
}).AddJwtBearer("JwtGoogle", options =>
{
    //options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(googleKey),
        ValidateIssuer = true,
        ValidIssuer = GoogleIssuer,

        ValidateAudience = true,
        ValidAudience = GoogleAudience,
    };
}).AddJwtBearer("JwtMicrosoft", options =>
{
    //options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(microsoftKey),
        ValidateIssuer = true,
        ValidIssuer = MicrosoftIssuer,

        ValidateAudience = true,
        ValidAudience = MicrosoftAudience,
    };
}).AddJwtBearer(options =>
{
    var key = Encoding.ASCII.GetBytes(builder.Configuration["UserSecret"]);

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false

    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
    
}

app.UseHttpsRedirection();
app.UseRouting();

//app.UseCors("MyTestCors");
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{

    endpoints.MapGet("api/testingendpoint",
        context => context.Response.WriteAsync("Test response")).
        RequireCors("AllowOnlyLocalHost");

    endpoints.MapControllers().RequireCors("AllowAll");


    endpoints.MapGet("api/testingendpoint2",
     context => context.Response.WriteAsync(builder.Configuration.GetValue<string>("JWTSecret")));

});

app.MapControllers();

app.Run();
