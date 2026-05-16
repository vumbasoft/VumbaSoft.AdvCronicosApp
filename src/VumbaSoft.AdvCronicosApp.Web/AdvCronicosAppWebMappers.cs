using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using VumbaSoft.AdvCronicosApp.Books;

namespace VumbaSoft.AdvCronicosApp.Web;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class AdvCronicosAppWebMappers : MapperBase<BookDto, CreateUpdateBookDto>
{
    public override partial CreateUpdateBookDto Map(BookDto source);

    public override partial void Map(BookDto source, CreateUpdateBookDto destination);
}
