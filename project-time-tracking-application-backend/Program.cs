using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using project_time_tracking_application_backend.Data;
using project_time_tracking_application_backend.Models;
using project_time_tracking_application_backend.Services;
using System.Linq;
using System.Text;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<UserProfile, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
builder.Services.AddScoped<JwtService>();
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateLifetime = true,
        ClockSkew = System.TimeSpan.Zero
    };
});
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<ApplicationDbContext>();

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<UserProfile>>();
    if (!roleManager.Roles.Any())
    {
        roleManager.CreateAsync(new IdentityRole("Admin")).Wait();
        roleManager.CreateAsync(new IdentityRole("User")).Wait();
    }
    if (!userManager.Users.Any(u => u.Email == "admin@local"))
    {
        var admin = new UserProfile 
        { 
            UserName = "admin@local", 
            Email = "admin@local",
            FirstName = "Admin",
            LastName = "User",
            Phone = "",
            WorkHours = 8.0
        };
        userManager.CreateAsync(admin, "Admin123!").Wait();
        userManager.AddToRoleAsync(admin, "Admin").Wait();
    }
    if (!userManager.Users.Any(u => u.Email == "user@local"))
    {
        var user = new UserProfile 
        { 
            UserName = "user@local", 
            Email = "user@local",
            FirstName = "Regular",
            LastName = "User",
            Phone = "",
            WorkHours = 8.0
        };
        userManager.CreateAsync(user, "User123!").Wait();
        userManager.AddToRoleAsync(user, "User").Wait();
    }
    
    if (!db.Projects.Any())
    {
        var project1 = new Project { Name = "Website Development" };
        var project2 = new Project { Name = "Mobile App" };
        db.Projects.AddRange(project1, project2);
        db.SaveChanges();
        

        db.Activities.AddRange(
            new Activity { Name = "Frontend Development", ProjectId = project1.Id },
            new Activity { Name = "Backend Development", ProjectId = project1.Id },
            new Activity { Name = "Testing", ProjectId = project1.Id },
            new Activity { Name = "UI Design", ProjectId = project2.Id },
            new Activity { Name = "API Integration", ProjectId = project2.Id }
        );
        db.SaveChanges();

        var regularUser = userManager.Users.FirstOrDefault(u => u.Email == "user@local");
        if (regularUser != null)
        {
            db.ProjectUsers.AddRange(
                new ProjectUser { ProjectId = project1.Id, UserId = regularUser.Id },
                new ProjectUser { ProjectId = project2.Id, UserId = regularUser.Id }
            );
            db.SaveChanges();
        }
    }
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
