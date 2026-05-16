using VumbaSoft.AdvCronicosApp.Books;
using Xunit;

namespace VumbaSoft.AdvCronicosApp.EntityFrameworkCore.Applications.Books;

[Collection(AdvCronicosAppTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<AdvCronicosAppEntityFrameworkCoreTestModule>
{

}