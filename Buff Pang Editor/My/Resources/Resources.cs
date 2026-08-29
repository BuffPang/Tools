using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

#nullable disable
namespace Buff_Pang_Editor.My.Resources;

[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
[StandardModule]
[DebuggerNonUserCode]
[HideModuleName]
internal sealed class Resources
{
  private static ResourceManager resourceMan;
  private static CultureInfo resourceCulture;

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  internal static ResourceManager ResourceManager
  {
    get
    {
      if (object.ReferenceEquals((object) Buff_Pang_Editor.My.Resources.Resources.resourceMan, (object) null))
        Buff_Pang_Editor.My.Resources.Resources.resourceMan = new ResourceManager("Buff_Pang_Editor.Resources", typeof (Buff_Pang_Editor.My.Resources.Resources).Assembly);
      return Buff_Pang_Editor.My.Resources.Resources.resourceMan;
    }
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  internal static CultureInfo Culture
  {
    get => Buff_Pang_Editor.My.Resources.Resources.resourceCulture;
    set => Buff_Pang_Editor.My.Resources.Resources.resourceCulture = value;
  }
}
