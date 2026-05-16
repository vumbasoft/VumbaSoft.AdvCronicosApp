using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace VumbaSoft.AdvCronicosApp.Pages;

[Collection(AdvCronicosAppTestConsts.CollectionDefinitionName)]
public class Index_Tests : AdvCronicosAppWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
