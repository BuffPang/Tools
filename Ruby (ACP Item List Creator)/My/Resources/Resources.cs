// Decompiled with JetBrains decompiler
// Type: Ruby___Item_List_Creator.My.Resources.Resources
// Assembly: Ruby - Item List Creator, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: F9BCA31D-4795-4148-A2FB-342048B28466
// Assembly location: C:\Users\Sauce\Desktop\New folder (2)\HKProject\Resource\Ruby - ACP Item List Creator.exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Ruby___Item_List_Creator.My.Resources
{
  [CompilerGenerated]
  [GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
  [DebuggerNonUserCode]
  [StandardModule]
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
        if (object.ReferenceEquals((object) Ruby___Item_List_Creator.My.Resources.Resources.resourceMan, (object) null))
          Ruby___Item_List_Creator.My.Resources.Resources.resourceMan = new ResourceManager("Ruby___Item_List_Creator.Resources", typeof (Ruby___Item_List_Creator.My.Resources.Resources).Assembly);
        return Ruby___Item_List_Creator.My.Resources.Resources.resourceMan;
      }
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    internal static CultureInfo Culture
    {
      get
      {
        return Ruby___Item_List_Creator.My.Resources.Resources.resourceCulture;
      }
      set
      {
        Ruby___Item_List_Creator.My.Resources.Resources.resourceCulture = value;
      }
    }

    internal static Icon icon
    {
      get
      {
        return (Icon) RuntimeHelpers.GetObjectValue(Ruby___Item_List_Creator.My.Resources.Resources.ResourceManager.GetObject(nameof (icon), Ruby___Item_List_Creator.My.Resources.Resources.resourceCulture));
      }
    }
  }
}
