using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

#nullable disable
namespace dyoManager.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
[CompilerGenerated]
[DebuggerNonUserCode]
internal class Resources
{
  private static ResourceManager resourceMan;
  private static CultureInfo resourceCulture;

  internal Resources()
  {
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  internal static ResourceManager ResourceManager
  {
    get
    {
      if (object.ReferenceEquals((object) dyoManager.Properties.Resources.resourceMan, (object) null))
        dyoManager.Properties.Resources.resourceMan = new ResourceManager("dyoManager.Properties.Resources", typeof (dyoManager.Properties.Resources).Assembly);
      return dyoManager.Properties.Resources.resourceMan;
    }
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  internal static CultureInfo Culture
  {
    get => dyoManager.Properties.Resources.resourceCulture;
    set => dyoManager.Properties.Resources.resourceCulture = value;
  }
}
