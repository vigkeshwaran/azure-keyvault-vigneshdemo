using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.AspNetCore.Builder;
using System; // Needed for Uri
using Microsoft.AspNetCore.Http; // Needed for HttpResponse.WriteAsync


var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", async context =>
{
    var keyVaultUrl = "https://kv-vignesh-boa.vault.azure.net/";
    var credential = new DefaultAzureCredential();
    var client = new SecretClient(new Uri(keyVaultUrl), credential);

    KeyVaultSecret secret = await client.GetSecretAsync("card-encryption-key");

    await context.Response.WriteAsync($"Card Encryption Key: {secret.Value}");
});

app.Run();
