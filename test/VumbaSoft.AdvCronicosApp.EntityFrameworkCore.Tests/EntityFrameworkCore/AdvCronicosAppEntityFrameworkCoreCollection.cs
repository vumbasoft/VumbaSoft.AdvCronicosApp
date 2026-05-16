using Xunit;

namespace VumbaSoft.AdvCronicosApp.EntityFrameworkCore;

[CollectionDefinition(AdvCronicosAppTestConsts.CollectionDefinitionName)]
public class AdvCronicosAppEntityFrameworkCoreCollection : ICollectionFixture<AdvCronicosAppEntityFrameworkCoreFixture>
{

}
