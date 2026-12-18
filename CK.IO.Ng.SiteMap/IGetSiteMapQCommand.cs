using CK.Auth;
using CK.Cris;
using CK.TypeScript;

namespace CK.IO.Ng.SiteMap;

/// <summary>
/// Query command for <see cref="ISiteMap"/>.
/// </summary>
[TypeScriptType]
public partial interface IGetSiteMapQCommand : ICommand<ISiteMap>, ICommandAuthNormal
{
}
