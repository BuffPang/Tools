// Decompiled with JetBrains decompiler
// Type: Merge_List_Creator.My.Resources.Resources
// Assembly: Merge List Creator, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C6C5C3F4-4462-4F19-8538-9CA350F3EA20
// Assembly location: C:\Users\Sauce\Desktop\Merge_Tool_v2\Merge List Creator.exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Merge_List_Creator.My.Resources
{
  [StandardModule]
  [DebuggerNonUserCode]
  [CompilerGenerated]
  [GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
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
        if (object.ReferenceEquals((object) Merge_List_Creator.My.Resources.Resources.resourceMan, (object) null))
          Merge_List_Creator.My.Resources.Resources.resourceMan = new ResourceManager("Merge_List_Creator.Resources", typeof (Merge_List_Creator.My.Resources.Resources).Assembly);
        return Merge_List_Creator.My.Resources.Resources.resourceMan;
      }
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    internal static CultureInfo Culture
    {
      get
      {
        return Merge_List_Creator.My.Resources.Resources.resourceCulture;
      }
      set
      {
        Merge_List_Creator.My.Resources.Resources.resourceCulture = value;
      }
    }

    internal static byte[] merge2
    {
      get
      {
        return (byte[]) RuntimeHelpers.GetObjectValue(Merge_List_Creator.My.Resources.Resources.ResourceManager.GetObject(nameof (merge2), Merge_List_Creator.My.Resources.Resources.resourceCulture));
      }
    }
  }
}
