using VumbaSoft.AdvCronicosApp.Samples;
using Xunit;

namespace VumbaSoft.AdvCronicosApp.EntityFrameworkCore.Applications;

[Collection(AdvCronicosAppTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<AdvCronicosAppEntityFrameworkCoreTestModule>
{

}
