using Microsoft.AspNetCore.Mvc;
using Newsov.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IDataProvider, FileDataProvider>();
builder.Services.AddSingleton<IVerobrixService, VerobrixService>();
builder.Services.AddSingleton<ParserService>();
builder.Services.AddSingleton<Newsov.Core.Simulation.SimulationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/data", (IDataProvider dataProvider, IVerobrixService verobrixService, [FromQuery] string? source) =>
{
    var dataSource = source ?? "newbill";
    var dataItem = dataProvider.ReadData(dataSource);
    var analysisResult = verobrixService.Analyze(dataItem.Content);
    return analysisResult;
});

app.MapPost("/explain", (ParserService parser, [FromBody] string content, [FromQuery] bool explainMode) =>
{
    var result = parser.Parse(content ?? string.Empty, explainMode);
    return Results.Ok(result);
});

app.MapGet("/scenarios", (Newsov.Core.Simulation.SimulationService sim) =>
{
    var list = sim.ListScenarios();
    return Results.Ok(list);
});

app.MapPost("/simulate", (Newsov.Core.Simulation.SimulationService sim, [FromBody] Newsov.Core.Simulation.SimulationRequest req) =>
{
    var result = sim.Run(req);
    return Results.Ok(result);
});

app.Run();
