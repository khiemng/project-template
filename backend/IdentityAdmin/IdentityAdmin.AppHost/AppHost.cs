var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.IdentityAdmin_API>(
    "identityadmin-api");

builder.AddProject<Projects.IdentityAdmin_Web>(
    "identityadmin-auth");

builder.AddProject<Projects.IdentityAdmin_EmailWorker>(
    "identityadmin-email-worker");

builder.Build().Run();
