using VumbaSoft.AdvCronicosApp.Samples;
using Xunit;

namespace VumbaSoft.AdvCronicosApp.EntityFrameworkCore.Domains;

[Collection(AdvCronicosAppTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<AdvCronicosAppEntityFrameworkCoreTestModule>
{

}
