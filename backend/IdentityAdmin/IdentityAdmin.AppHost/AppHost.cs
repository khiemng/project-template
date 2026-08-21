var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.IdentityAdmin_API>(
    "identityadmin-api");

builder.AddProject<Projects.IdentityAdmin_Web>(
    "identityadmin-auth");

builder.AddProject<Projects.IdentityAdmin_EmailWorker>(
    "identityadmin-email-worker");

builder
    .AddJavaScriptApp(
        "mf-host",
        "../../../frontend/mf-host")
    .WithRunScript("start");

builder
    .AddJavaScriptApp(
        "client-application",
        "../../../frontend/client-application")
    .WithRunScript("start");

builder
    .AddJavaScriptApp(
        "user-management-app",
        "../../../frontend/user-management-app")
    .WithRunScript("start");

builder.Build().Run();
