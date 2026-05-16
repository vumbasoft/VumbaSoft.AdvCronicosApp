using Microsoft.AspNetCore.Builder;
using VumbaSoft.AdvCronicosApp;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("VumbaSoft.AdvCronicosApp.Web.csproj"); 
await builder.RunAbpModuleAsync<AdvCronicosAppWebTestModule>(applicationName: "VumbaSoft.AdvCronicosApp.Web");

public partial class Program
{
}
