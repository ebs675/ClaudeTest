using eRecipe.BatchWorker;
using eRecipe.BatchWorker.Extensions;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(new BatchWorkerOptions(args));
builder.Services.AddBatchWorkerServices();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await host.RunAsync();
