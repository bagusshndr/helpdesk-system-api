using Helpdesk.Api.Data;
using Helpdesk.Api.Repositories.Implementations;
using Helpdesk.Api.Repositories.Interfaces;
using Helpdesk.Api.Services.Implementations;
using Helpdesk.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    var cs = builder.Configuration.GetConnectionString("MySql");
    opt.UseMySql(cs, ServerVersion.AutoDetect(cs))
       .UseSnakeCaseNamingConvention();
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IUserRoleRepository, UserRoleRepository>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserRoleService, UserRoleService>();

builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<ITicketCommentRepository, TicketCommentRepository>();
builder.Services.AddScoped<ITicketStatusHistoryRepository, TicketStatusHistoryRepository>();
builder.Services.AddScoped<ITicketAssignmentHistoryRepository, TicketAssignmentHistoryRepository>();
builder.Services.AddScoped<ITicketAttachmentRepository, TicketAttachmentRepository>();
builder.Services.AddScoped<ISlaRuleRepository, SlaRuleRepository>();

builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<ISlaRuleService, SlaRuleService>();

builder.Services.AddScoped<ITicketAnalyticsRepository, TicketAnalyticsRepository>();
builder.Services.AddScoped<ITicketAnalyticsService, TicketAnalyticsService>();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var policy = "_ui";
builder.Services.AddCors(o => o.AddPolicy(policy, p =>
    p.WithOrigins("http://localhost:5173")
     .AllowAnyHeader()
     .AllowAnyMethod()));

var app = builder.Build();
app.UseCors(policy);
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
