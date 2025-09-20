using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Cosmos.Table; // old SDK
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Threading.Tasks;

public static class SaveProfileOld
{
    [FunctionName("SaveProfileOld")]
    public static async Task<IActionResult> Run(
        [Microsoft.Azure.Functions.Worker.HttpTrigger(Microsoft.Azure.Functions.Worker.AuthorizationLevel.Function, "post", Route = "profiles")] HttpRequest req,
        ILogger log)
    {
        log.LogInformation("SaveProfileOld called.");

        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();

        dynamic payload = JsonConvert.DeserializeObject(requestBody);

        if (payload == null || payload.Name == null)
        {
            return new BadRequestObjectResult("Invalid payload");
        }

        // Old style: parse connection string and manage CloudTable manually
        var storageConn = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
        CloudStorageAccount storageAccount = CloudStorageAccount.Parse(storageConn);
        CloudTableClient tableClient = storageAccount.CreateCloudTableClient();
        CloudTable table = tableClient.GetTableReference("Profiles");
        await table.CreateIfNotExistsAsync();

        // Using DynamicTableEntity etc (verbose)
        string pk = (string)(payload.Email ?? "unknown");
        string rk = Guid.NewGuid().ToString();

        var entity = new DynamicTableEntity(pk, rk);
        entity.Properties["Name"] = new EntityProperty((string)payload.Name);
        entity.Properties["Email"] = new EntityProperty((string)payload.Email);
        entity.Properties["Age"] = new EntityProperty((int?)payload.Age ?? 0);

        var insertOp = TableOperation.InsertOrReplace(entity);
        await table.ExecuteAsync(insertOp);

        return new OkObjectResult(new { id = rk });
    }
}

