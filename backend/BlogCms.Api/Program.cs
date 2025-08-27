using Microsoft.EntityFrameworkCore;
using BlogCms.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Blog CMS API", Version = "v1" });
    var securityScheme = new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer {token}'"
    };
    options.AddSecurityDefinition("Bearer", securityScheme);
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            securityScheme,
            new string[] {}
        }
    });
});
builder.Services.AddControllers();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddDbContext<BlogCms.Api.Data.BlogDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")
        ?? "Server=localhost\\SQLEXPRESS;Database=BlogCmsDb;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=True");
});
builder.Services.AddScoped<BlogCms.Api.Services.JwtTokenService>();
builder.Services.AddScoped<BlogCms.Api.Services.IMediaService, BlogCms.Api.Services.MediaService>();
builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddScoped<BlogCms.Api.Services.SeoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Blog CMS API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// Use CORS before authentication and authorization
app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

// Static files for media
app.UseStaticFiles();

// Minimal root endpoint
app.MapGet("/", () => Results.Ok(new { name = "Blog CMS API" }));

// Map controllers
app.MapControllers();

// Ensure database is created and seeded at startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BlogCms.Api.Data.BlogDbContext>();
    await BlogCms.Api.Data.SeedData.EnsureSeededAsync(db);
}

app.Run();
