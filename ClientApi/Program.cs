using ClientApi;
using ClientApi.Services;

WebApplication BuildApp(string[] args)
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddOpenApi();
    builder.Services.AddPollyServices();
    builder.Services.AddScoped<IEmailService, EmailService>();
    return builder.Build();
}

void RunApp(WebApplication app)
{
    if (app.Environment.IsDevelopment())
        app.MapOpenApi();
    app.UseHttpsRedirection();
    app.UseEndpoints();
    app.Run();
}

RunApp(BuildApp(args));
