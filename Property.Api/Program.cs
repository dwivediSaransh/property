using Property.Api;

await using var app = PropertyApplication.Build(args);
await app.RunAsync();
