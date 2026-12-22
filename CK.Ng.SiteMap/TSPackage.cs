using CK.Core;
using CK.TypeScript;
using Microsoft.AspNetCore.Antiforgery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CK.TS.Angular;

namespace CK.Ng.SiteMap;

[NgPackage]
[Requires<CK.Ng.Cris.AspNet.Authentication.NgCrisAuthenticationPackage>]
public sealed class TSPackage : TypeScriptPackage
{
}
