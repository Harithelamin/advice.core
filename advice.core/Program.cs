using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using advice.core.DAL;
using System.Text;
using advice.core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// add logging config
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
//builder.Logging.AddFile("Logs/Log.txt");

//Add database service
//var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<SystemContekst>(options => options.UseInMemoryDatabase("database"));
//builder.Services.AddDbContext<SystemContekst>(options => options.UseInMemoryDatabase(builder.Configuration.GetConnectionString("database")));
//builder.Services.AddDbContext<SystemContekst>(options => options.UseSqlite("Data Source=x.db"));
//builder.Services.AddDbContext<SystemContekst>(options => options.UseSqlServer("Data Source=db2799.public.databaseasp.net,1433;User ID=db2799;Password=bH+4J8k=iN@9;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"));
//builder.Services.AddDbContext<SystemContekst>(options => options.UseSqlServer("Data Source=db2799.public.databaseasp.net,1433;User ID=db2799;Password=bH+4J8k=iN@9;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"));
builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<SystemContekst>()
    .AddDefaultTokenProviders();
//builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IBooksRepository, BooksRepository>();
builder.Services.AddScoped<IArticlesRepository, ArticlesRepository>();
builder.Services.AddScoped<IContactUsRepository, ContactUsRepository>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<IEmailSender, EmailSender>();




builder.Services.AddMvc().AddSessionStateTempDataProvider();
builder.Services.AddSession();

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

// Original for api
//builder.Services.AddSwaggerGen();

//Here for testing api in Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Advice API",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your JWT token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

//Enable CORS
builder.Services.AddCors(option =>
{
    option.AddPolicy("EnableCors", builder =>
    {
        builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod().Build();
    });
});

///file config
builder.Services.Configure<FormOptions>(o =>
{
    o.ValueLengthLimit = int.MaxValue;
    o.MultipartBodyLengthLimit = int.MaxValue;
    o.MemoryBufferThreshold = int.MaxValue;
});

///Add Microsoft.AspNetCore.Authentication.JwtBearer package to be able to use JwtBearer.
builder.Services.AddAuthentication(options =>
{

    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey
        (Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        ValidateIssuerSigningKey = true
    };
});

var app = builder.Build();
app.Use(async (context, next) =>
{
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
    try
    {
        await next.Invoke();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Unhandled exception caught in global middleware");
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("An unexpected error occurred.");
    }
});

app.UseDefaultFiles();

// Configure the HTTP request pipeline.

// Await async DB initialization (assumes your DBInit method is async)
await DBInit.InitializeAsync(app);

app.UseCors("EnableCors");

// Important: Serve static files first
app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), @"Resources")),
    RequestPath = new PathString("/Resources")
});

// Also serve default static files (wwwroot)
app.UseStaticFiles();


//app.UseStaticFiles(new StaticFileOptions
//{
  //  FileProvider = new PhysicalFileProvider(
    //    Path.Combine(builder.Environment.WebRootPath, "books")),
    //RequestPath = "/books"
//});


//app.UseStaticFiles(new StaticFileOptions
//{
  //  FileProvider = new PhysicalFileProvider(
    //    Path.Combine(builder.Environment.WebRootPath, "images")),
    //RequestPath = "/images"
//});

//app.UseStaticFiles(new StaticFileOptions
//{
  //  FileProvider = new PhysicalFileProvider(
    //    Path.Combine(builder.Environment.WebRootPath, "articles")),
    //RequestPath = "/articles"
//});

app.UseAuthentication();
app.UseAuthorization();

// Swagger UI ONLY available on /swagger path
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Advice API v1");
    c.RoutePrefix = "swagger";  // <-- THIS MAKES SWAGGER UI AT /swagger, NOT /
});

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();


// Fallback to Angular index.html on any non-API route
app.MapFallbackToFile("index.html");

app.Run();
