var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.ProyectoIntegrador_Mensajeria>("proyectointegrador-mensajeria");

builder.Build().Run();
