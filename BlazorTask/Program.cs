using BlazorTask.Components;
using BlazorTask.Controller;
using Microsoft.AspNetCore.Mvc;
using BlazorTask.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IEmailService, EmailService>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
//var todoitems = app.MapGroup("/todoitems");
//todoitems.MapGet("/",todoController.GetAllTodos);
//todoitems.MapGet("/{id}", todoController.GetTodo);
//todoitems.MapGet("/complete", todoController.GetCompleteTodos);
//todoitems.MapPost("/", todoController.CreateTodo);
//todoitems.MapPut("/{id}", todoController.UpdateTodo);
//todoitems.MapDelete("/{id}", todoController.DeleteTodo);
app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
