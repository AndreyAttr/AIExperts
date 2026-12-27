using AIExperts.BC.Conversations;
using AIExperts.BC.ExpertsCommunication;
using AIExperts.BC.Orchestration;
using AIExperts.BC.StageConfiguration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddStageConfiguration(builder.Configuration);
builder.Services.AddOrchestration();
builder.Services.AddExpertsCommunication();
builder.Services.AddConversations();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapHealthChecks("/health");

app.Run();
