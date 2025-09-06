using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Microsoft.Azure.WebJobs.Extensions.DurableTask;

namespace DurableFunctionApp
{
    public static class Activity
    {
        [FunctionName("SayHello")]
        public static string SayHello([ActivityTrigger] string name, ILogger logger)
        {
          logger.LogInformation($"Saying hello to {name}.");
          return $"Hello, {name}!";
        }

        [FunctionName("StepOne")]
        public static string StepOne([ActivityTrigger] string input, ILogger log)
        {
            log.LogInformation($"Step 1 processing: {input}");
            return $"Processed({input})";
        }

        [FunctionName("StepTwo")]
        public static string StepTwo([ActivityTrigger] string input, ILogger log)
        {
            log.LogInformation($"Step 2 refining: {input}");
            return $"Refined({input})";
        }

        [FunctionName("StepThree")]
        public static string StepThree([ActivityTrigger] string input, ILogger log)
        {
            log.LogInformation($"Step 3 finalizing: {input}");
            return $"Final({input})";
        }
    }
}
