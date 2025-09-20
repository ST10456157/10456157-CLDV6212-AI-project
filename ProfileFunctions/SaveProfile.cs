using System.IO;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

public static class SaveProfile
{
    [FunctionName("SaveProfile")]
    public static async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "profiles")] HttpRequest req,
        ILogger log)
    {
        log.LogInformation("New SaveProfile function triggered.");

        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var data = JsonConvert.DeserializeObject<ProfileEntity>(requestBody);

        if (data == null || string.IsNullOrEmpty(data.PartitionKey) || string.IsNullOrEmpty(data.RowKey))
        {
            return new BadRequestObjectResult("Invalid profile data.");
        }

        string storageConnectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");

        var serviceClient = new TableServiceClient(storageConnectionString);
        var tableClient = serviceClient.GetTableClient("Profiles");

        await tableClient.CreateIfNotExistsAsync();
        await tableClient.UpsertEntityAsync(data);

        return new OkObjectResult($"Profile saved: {data.RowKey}");
    }
}

public class ProfileEntity : ITableEntity
{
    public string PartitionKey { get; set; }   // e.g. "Users"
    public string RowKey { get; set; }         // e.g. email or GUID
    public string Name { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }

    // Metadata for Table Storage
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
}


