using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

#nullable disable
namespace Ruby___Item_Editor.My.Resources;

[StandardModule]
[HideModuleName]
[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal sealed class Resources
{
  private static ResourceManager resourceMan;
  private static CultureInfo resourceCulture;

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  internal static ResourceManager ResourceManager
  {
    get
    {
      if (object.ReferenceEquals((object) Ruby___Item_Editor.My.Resources.Resources.resourceMan, (object) null))
        Ruby___Item_Editor.My.Resources.Resources.resourceMan = new ResourceManager("Ruby___Item_Editor.Resources", typeof (Ruby___Item_Editor.My.Resources.Resources).Assembly);
      return Ruby___Item_Editor.My.Resources.Resources.resourceMan;
    }
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  internal static CultureInfo Culture
  {
    get => Ruby___Item_Editor.My.Resources.Resources.resourceCulture;
    set => Ruby___Item_Editor.My.Resources.Resources.resourceCulture = value;
  }

  internal static Icon icon
  {
    get
    {
      return (Icon) RuntimeHelpers.GetObjectValue(Ruby___Item_Editor.My.Resources.Resources.ResourceManager.GetObject(nameof (icon), Ruby___Item_Editor.My.Resources.Resources.resourceCulture));
    }
  }
}
