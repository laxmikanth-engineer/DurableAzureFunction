using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.DurableTask;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace DurableFunctionApp
{
    public static class Orchestrator
    {
        [FunctionName("Orchestrator")]
        public static async Task<List<string>> RunOrchestrator(
            [OrchestrationTrigger] IDurableOrchestrationContext context)
        {
            var outputs = new List<string>();

            // call activity functions in sequence
            outputs.Add(await context.CallActivityAsync<string>("SayHello", "Tokyo"));
            outputs.Add(await context.CallActivityAsync<string>("SayHello", "Seattle"));
            outputs.Add(await context.CallActivityAsync<string>("SayHello", "London"));

            return outputs;
        }

        [FunctionName("ChainedOrchestrator")]
        public static async Task<string> RunChainedOrchestrator(
    [OrchestrationTrigger] IDurableOrchestrationContext context)
        {
            string step1 = await context.CallActivityAsync<string>("StepOne", "Input Data");
            string step2 = await context.CallActivityAsync<string>("StepTwo", step1);
            string step3 = await context.CallActivityAsync<string>("StepThree", step2);

            return step3; // Final result
        }
    }
}
