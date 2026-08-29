using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Ruby;
using System;
using System.Collections;
using System.Windows.Forms;

#nullable disable
namespace Ruby___Item_Editor;

[StandardModule]
internal sealed class CItem
{
  public static string GetItemID(string szName)
  {
    string itemIds = CItem.GetItemIDS(szName);
    int num = checked (ProjectCmn.ItemCount - 1);
    int index = 0;
    while (index <= num)
    {
      if (Operators.ConditionalCompareObjectEqual(ResData.Item[index].szName, (object) itemIds, false))
        return Conversions.ToString(ResData.Item[index].dwID);
      checked { ++index; }
    }
    return Conversions.ToString(-1);
  }

  public static string GetItemIDS(string Text)
  {
    return Text.StartsWith("\"") && Text.EndsWith("\"") || !INI.__NeedStringList ? Text : Conversions.ToString(ResData.Text.ptrStringArray[checked (ResData.Text.ptrStringArray.IndexOf((object) Text) - 1)]);
  }

  public static string GetItemString(string IDS)
  {
    return IDS.StartsWith("\"") && IDS.EndsWith("\"") || !INI.__NeedStringList ? IDS : Conversions.ToString(ResData.Text.ptrStringArray[checked (ResData.Text.ptrStringArray.IndexOf((object) IDS) + 1)]);
  }

  public static bool IsType(ref string ItemString, CItem.eWeaponType Type)
  {
    int itemIndex = ProjectCmn.GetItemIndex(ItemString);
    if (itemIndex > -1)
    {
      CItem.eWeaponType Left = Type;
      if (Operators.ConditionalCompareObjectEqual((object) Left, !Conversions.ToBoolean((object) CItem.eWeaponType.General) || !Conversions.ToBoolean(Operators.CompareObjectEqual(ResData.Item[itemIndex].dwReferStat1, (object) "WEAPON_GENERAL", false)) ? (object) false : (object) true, false) || Operators.ConditionalCompareObjectEqual((object) Left, !Conversions.ToBoolean((object) CItem.eWeaponType.Unique) || !Conversions.ToBoolean(Operators.CompareObjectEqual(ResData.Item[itemIndex].dwReferStat1, (object) "WEAPON_UNIQUE", false)) ? (object) false : (object) true, false) || Operators.ConditionalCompareObjectEqual((object) Left, !Conversions.ToBoolean((object) CItem.eWeaponType.Ultimate) || !Conversions.ToBoolean(Operators.CompareObjectEqual(ResData.Item[itemIndex].dwReferStat1, (object) "WEAPON_ULTIMATE", false)) ? (object) false : (object) true, false))
        return true;
    }
    return false;
  }

  public static string SetItemSpeed(int Index)
  {
    string str;
    switch (Index)
    {
      case 0:
        str = "=";
        break;
      case 1:
        str = Conversions.ToString(0.03);
        break;
      case 2:
        str = Conversions.ToString(0.035);
        break;
      case 3:
        str = Conversions.ToString(0.06);
        break;
      case 4:
        str = Conversions.ToString(0.07);
        break;
      default:
        str = Conversions.ToString(0.085);
        break;
    }
    return str.ToString().Replace(",", ".");
  }

  public static int GetItemSpeed(string dwSpeed)
  {
    if (Operators.CompareString(dwSpeed, "=", false) == 0)
      return 0;
    double num = Conversions.ToDouble(dwSpeed) / 100.0;
    if (num <= 0.03)
      return 1;
    if (num <= 0.035)
      return 2;
    if (num <= 0.06)
      return 3;
    return num <= 0.07 ? 4 : 5;
  }

  public static int GenItemID()
  {
    int num1 = 0;
    int num2 = checked (ResData.Text.ptrIdArray.Count - 2);
    for (int index = 0; index <= num2; index = checked (index + 1 + 1))
    {
      try
      {
        if (num1 <= CFunction.FilterDigit(Conversions.ToString(ResData.Text.ptrIdArray[checked (index + 1)])))
          num1 = checked (CFunction.FilterDigit(Conversions.ToString(ResData.Text.ptrIdArray[index + 1])) + 1);
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        ProjectData.ClearProjectError();
      }
    }
    return num1;
  }

  public static string GetItemJob(int Index)
  {
    switch (Index)
    {
      case 1:
        return "JOB_VAGRANT";
      case 2:
        return "JOB_MERCENARY";
      case 3:
        return "JOB_ASSIST";
      case 4:
        return "JOB_ACROBAT";
      case 5:
        return "JOB_MAGICIAN";
      case 6:
        return "JOB_KNIGHT";
      case 7:
        return "JOB_BLADE";
      case 8:
        return "JOB_JESTER";
      case 9:
        return "JOB_RANGER";
      case 10:
        return "JOB_RINGMASTER";
      case 11:
        return "JOB_BILLPOSTER";
      case 12:
        return "JOB_PSYCHIKEEPER";
      case 13:
        return "JOB_ELEMENTOR";
      case 14:
        return "JOB_KNIGHT_MASTER";
      case 15:
        return "JOB_BLADE_MASTER";
      case 16 /*0x10*/:
        return "JOB_JESTER_MASTER";
      case 17:
        return "JOB_RANGER_MASTER";
      case 18:
        return "JOB_RINGMASTER_MASTER";
      case 19:
        return "JOB_BILLPOSTER_MASTER";
      case 20:
        return "JOB_PSYCHIKEEPER_MASTER";
      case 21:
        return "JOB_ELEMENTOR_MASTER";
      case 22:
        return "JOB_KNIGHT_HERO";
      case 23:
        return "JOB_BLADE_HERO";
      case 24:
        return "JOB_JESTER_HERO";
      case 25:
        return "JOB_RANGER_HERO";
      case 26:
        return "JOB_RINGMASTER_HERO";
      case 27:
        return "JOB_BILLPOSTER_HERO";
      case 28:
        return "JOB_PSYCHIKEEPER_HERO";
      case 29:
        return "JOB_ELEMENTOR_HERO";
      case 30:
        return "JOB_LORDTEMPLER_HERO";
      case 31 /*0x1F*/:
        return "JOB_STORMBLADE_HERO";
      case 32 /*0x20*/:
        return "JOB_WINDLURKER_HERO";
      case 33:
        return "JOB_CRACKSHOOTER_HERO";
      case 34:
        return "JOB_FLORIST_HERO";
      case 35:
        return "JOB_FORCEMASTER_HERO";
      case 36:
        return "JOB_MENTALIST_HERO";
      case 37:
        return "JOB_ELEMENTORLORD_HERO";
      default:
        return "=";
    }
  }

  public static int SetItemJob(string nJob)
  {
    string Left = nJob;
    if (Operators.CompareString(Left, "JOB_VAGRANT", false) == 0)
      return 1;
    if (Operators.CompareString(Left, "JOB_MERCENARY", false) == 0)
      return 2;
    if (Operators.CompareString(Left, "JOB_ASSIST", false) == 0)
      return 3;
    if (Operators.CompareString(Left, "JOB_ACROBAT", false) == 0)
      return 4;
    if (Operators.CompareString(Left, "JOB_MAGICIAN", false) == 0)
      return 5;
    if (Operators.CompareString(Left, "JOB_KNIGHT", false) == 0)
      return 6;
    if (Operators.CompareString(Left, "JOB_BLADE", false) == 0)
      return 7;
    if (Operators.CompareString(Left, "JOB_JESTER", false) == 0)
      return 8;
    if (Operators.CompareString(Left, "JOB_RANGER", false) == 0)
      return 9;
    if (Operators.CompareString(Left, "JOB_RINGMASTER", false) == 0)
      return 10;
    if (Operators.CompareString(Left, "JOB_BILLPOSTER", false) == 0)
      return 11;
    if (Operators.CompareString(Left, "JOB_PSYCHIKEEPER", false) == 0)
      return 12;
    if (Operators.CompareString(Left, "JOB_ELEMENTOR", false) == 0)
      return 13;
    if (Operators.CompareString(Left, "JOB_KNIGHT_MASTER", false) == 0)
      return 14;
    if (Operators.CompareString(Left, "JOB_BLADE_MASTER", false) == 0)
      return 15;
    if (Operators.CompareString(Left, "JOB_JESTER_MASTER", false) == 0)
      return 16 /*0x10*/;
    if (Operators.CompareString(Left, "JOB_RANGER_MASTER", false) == 0)
      return 17;
    if (Operators.CompareString(Left, "JOB_RINGMASTER_MASTER", false) == 0)
      return 18;
    if (Operators.CompareString(Left, "JOB_BILLPOSTER_MASTER", false) == 0)
      return 19;
    if (Operators.CompareString(Left, "JOB_PSYCHIKEEPER_MASTER", false) == 0)
      return 20;
    if (Operators.CompareString(Left, "JOB_ELEMENTOR_MASTER", false) == 0)
      return 21;
    if (Operators.CompareString(Left, "JOB_KNIGHT_HERO", false) == 0)
      return 22;
    if (Operators.CompareString(Left, "JOB_BLADE_HERO", false) == 0)
      return 23;
    if (Operators.CompareString(Left, "JOB_JESTER_HERO", false) == 0)
      return 24;
    if (Operators.CompareString(Left, "JOB_RANGER_HERO", false) == 0)
      return 25;
    if (Operators.CompareString(Left, "JOB_RINGMASTER_HERO", false) == 0)
      return 26;
    if (Operators.CompareString(Left, "JOB_BILLPOSTER_HERO", false) == 0)
      return 27;
    if (Operators.CompareString(Left, "JOB_PSYCHIKEEPER_HERO", false) == 0)
      return 28;
    if (Operators.CompareString(Left, "JOB_ELEMENTOR_HERO", false) == 0)
      return 29;
    if (Operators.CompareString(Left, "JOB_LORDTEMPLER_HERO", false) == 0)
      return 30;
    if (Operators.CompareString(Left, "JOB_STORMBLADE_HERO", false) == 0)
      return 31 /*0x1F*/;
    if (Operators.CompareString(Left, "JOB_WINDLURKER_HERO", false) == 0)
      return 32 /*0x20*/;
    if (Operators.CompareString(Left, "JOB_CRACKSHOOTER_HERO", false) == 0)
      return 33;
    if (Operators.CompareString(Left, "JOB_FLORIST_HERO", false) == 0)
      return 34;
    if (Operators.CompareString(Left, "JOB_FORCEMASTER_HERO", false) == 0)
      return 35;
    if (Operators.CompareString(Left, "JOB_MENTALIST_HERO", false) == 0)
      return 36;
    return Operators.CompareString(Left, "JOB_ELEMENTORLORD_HERO", false) == 0 ? 37 : 0;
  }

  public static ArrayList GetItemModel(string dwID)
  {
    ArrayList itemModel = new ArrayList();
    string str = (string) null;
    int num = checked (ResData.Text.ptrModelArray.Count - 1);
    int index = 0;
    while (index <= num)
    {
      if (Strings.InStr(Conversions.ToString(ResData.Text.ptrModelArray[index]), dwID) != 0)
      {
        str = Conversions.ToString(ResData.Text.ptrModelArray[index]);
        break;
      }
      checked { ++index; }
    }
    if (Operators.CompareString(str, "", false) != 0 && Scanner.Load2(str))
    {
      while (!Scanner.Finished)
        itemModel.Add((object) Scanner.GetToken());
      Scanner.Unload();
    }
    itemModel.Add((object) "");
    return itemModel;
  }

  public static void SetItemModel(string dwID, string dwModel)
  {
    ulong index1 = 0;
    ArrayList arrayList = new ArrayList();
    string str = (string) null;
    int num1 = checked (ResData.Text.ptrModelArray.Count - 1);
    int index2 = 0;
    while (index2 <= num1)
    {
      if (Strings.InStr(Conversions.ToString(ResData.Text.ptrModelArray[index2]), dwID) != 0)
      {
        str = Conversions.ToString(ResData.Text.ptrModelArray[index2]);
        index1 = checked ((ulong) index2);
        break;
      }
      checked { ++index2; }
    }
    if (Operators.CompareString(str, "", false) == 0 || !Scanner.Load2(str))
      return;
    while (!Scanner.Finished)
      arrayList.Add((object) Scanner.GetToken());
    Scanner.Unload();
    string Left = (string) null;
    if (Operators.CompareString(dwModel, "", false) != 0)
    {
      arrayList[0] = (object) dwModel;
      int num2 = checked (arrayList.Count - 1);
      int index3 = 0;
      while (index3 <= num2)
      {
        Left = Conversions.ToString(Operators.ConcatenateObject((object) Left, Operators.ConcatenateObject(arrayList[index3], (object) "\t")));
        checked { ++index3; }
      }
    }
    ResData.Text.ptrModelArray[checked ((int) index1)] = (object) Left;
  }

  public static int GetGender(string nSex)
  {
    string Left = nSex;
    if (Operators.CompareString(Left, "SEX_MALE", false) == 0)
      return 0;
    return Operators.CompareString(Left, "SEX_FEMALE", false) == 0 ? 1 : 2;
  }

  public static string SetGender(int dwIndex)
  {
    switch (dwIndex)
    {
      case 0:
        return "SEX_MALE";
      case 1:
        return "SEX_FEMALE";
      default:
        return "=";
    }
  }

  public static int GetShopAble(string nShopable)
  {
    return Operators.CompareString(nShopable, Conversions.ToString(1), false) == 0 ? 1 : 0;
  }

  public static string SetShopAble(int dwIndex) => dwIndex == 1 ? Conversions.ToString(1) : "=";

  public static int GetInteger(string dwLevel)
  {
    return Operators.CompareString(dwLevel, "=", false) == 0 ? 0 : Conversions.ToInteger(dwLevel);
  }

  public static string SetInteger(int dwLevel)
  {
    return dwLevel == 0 ? "=" : Conversions.ToString(dwLevel);
  }

  public static void GetFlag(string dwFlag, ComboBox CB)
  {
    string Left = dwFlag;
    if (Operators.CompareString(Left, "=", false) == 0)
    {
      CB.Enabled = true;
      CB.SelectedIndex = 0;
      CB.Text = "=";
    }
    else if (Operators.CompareString(Left, Conversions.ToString(1), false) == 0)
    {
      CB.Enabled = true;
      CB.SelectedIndex = 1;
      CB.Text = Conversions.ToString(1);
    }
    else if (Operators.CompareString(Left, Conversions.ToString(4), false) == 0)
    {
      CB.Enabled = true;
      CB.SelectedIndex = 2;
      CB.Text = Conversions.ToString(4);
    }
    else
    {
      CB.Text = dwFlag;
      CB.Enabled = false;
      CB.SelectedIndex = 0;
    }
  }

  public static string SetFlag(ComboBox CB) => CB.Text;

  public static int GetHanded(string dwHanded)
  {
    string Left = dwHanded;
    if (Operators.CompareString(Left, "HD_ONE", false) == 0)
      return 1;
    return Operators.CompareString(Left, "HD_TWO", false) == 0 ? 2 : 0;
  }

  public static string SetHanded(int dwIndex)
  {
    switch (dwIndex)
    {
      case 1:
        return "HD_ONE";
      case 2:
        return "HD_TWO";
      default:
        return "=";
    }
  }

  public static int GetDST(string nDst)
  {
    string Left = nDst;
    if (Operators.CompareString(Left, "DST_NONE", false) == 0 || Operators.CompareString(Left, "=", false) == 0)
      return 0;
    if (Operators.CompareString(Left, "DST_STR", false) == 0)
      return 1;
    if (Operators.CompareString(Left, "DST_DEX", false) == 0)
      return 2;
    if (Operators.CompareString(Left, "DST_INT", false) == 0)
      return 3;
    if (Operators.CompareString(Left, "DST_STA", false) == 0)
      return 4;
    if (Operators.CompareString(Left, "DST_YOY_DMG", false) == 0)
      return 5;
    if (Operators.CompareString(Left, "DST_BOW_DMG", false) == 0)
      return 6;
    if (Operators.CompareString(Left, "DST_CHR_RANGE", false) == 0)
      return 7;
    if (Operators.CompareString(Left, "DST_BLOCK_RANGE", false) == 0)
      return 8;
    if (Operators.CompareString(Left, "DST_CHR_CHANCECRITICAL", false) == 0)
      return 9;
    if (Operators.CompareString(Left, "DST_CHR_BLEEDING", false) == 0)
      return 10;
    if (Operators.CompareString(Left, "DST_SPEED", false) == 0)
      return 11;
    if (Operators.CompareString(Left, "DST_ABILITY_MIN", false) == 0)
      return 12;
    if (Operators.CompareString(Left, "DST_ABILITY_MAX", false) == 0)
      return 13;
    if (Operators.CompareString(Left, "DST_BLOCK_MELEE", false) == 0)
      return 14;
    if (Operators.CompareString(Left, "DST_MASTRY_EARTH", false) == 0)
      return 15;
    if (Operators.CompareString(Left, "DST_STOP_MOVEMENT", false) == 0)
      return 16 /*0x10*/;
    if (Operators.CompareString(Left, "DST_MASTRY_FIRE", false) == 0)
      return 17;
    if (Operators.CompareString(Left, "DST_MASTRY_WATER", false) == 0)
      return 18;
    if (Operators.CompareString(Left, "DST_MASTRY_ELECTRICITY", false) == 0)
      return 19;
    if (Operators.CompareString(Left, "DST_MASTRY_WIND", false) == 0)
      return 20;
    if (Operators.CompareString(Left, "DST_KNUCKLE_DMG", false) == 0)
      return 21;
    if (Operators.CompareString(Left, "DST_PVP_DMG_RATE", false) == 0)
      return 22;
    if (Operators.CompareString(Left, "DST_ATTACKSPEED", false) == 0)
      return 23;
    if (Operators.CompareString(Left, "DST_SWD_DMG", false) == 0)
      return 24;
    if (Operators.CompareString(Left, "DST_ADJDEF", false) == 0)
      return 25;
    if (Operators.CompareString(Left, "DST_RESIST_MAGIC", false) == 0)
      return 26;
    if (Operators.CompareString(Left, "DST_RESIST_ELECTRICITY", false) == 0)
      return 27;
    if (Operators.CompareString(Left, "DST_REFLECT_DAMAGE", false) == 0)
      return 28;
    if (Operators.CompareString(Left, "DST_RESIST_FIRE", false) == 0)
      return 29;
    if (Operators.CompareString(Left, "DST_RESIST_WIND", false) == 0)
      return 30;
    if (Operators.CompareString(Left, "DST_RESIST_WATER", false) == 0)
      return 31 /*0x1F*/;
    if (Operators.CompareString(Left, "DST_RESIST_EARTH", false) == 0)
      return 32 /*0x20*/;
    if (Operators.CompareString(Left, "DST_AXE_DMG", false) == 0)
      return 33;
    if (Operators.CompareString(Left, "DST_HP_MAX", false) == 0)
      return 34;
    if (Operators.CompareString(Left, "DST_MP_MAX", false) == 0)
      return 35;
    if (Operators.CompareString(Left, "DST_FP_MAX", false) == 0)
      return 36;
    if (Operators.CompareString(Left, "DST_HP", false) == 0)
      return 37;
    if (Operators.CompareString(Left, "DST_MP", false) == 0)
      return 38;
    if (Operators.CompareString(Left, "DST_FP", false) == 0)
      return 39;
    if (Operators.CompareString(Left, "DST_HP_RECOVERY", false) == 0)
      return 40;
    if (Operators.CompareString(Left, "DST_MP_RECOVERY", false) == 0)
      return 41;
    if (Operators.CompareString(Left, "DST_FP_RECOVERY", false) == 0)
      return 42;
    if (Operators.CompareString(Left, "DST_KILL_HP", false) == 0)
      return 43;
    if (Operators.CompareString(Left, "DST_KILL_MP", false) == 0)
      return 44;
    if (Operators.CompareString(Left, "DST_KILL_FP", false) == 0)
      return 45;
    if (Operators.CompareString(Left, "DST_ADJ_HITRATE", false) == 0)
      return 46;
    if (Operators.CompareString(Left, "DST_CLEARBUFF", false) == 0)
      return 47;
    if (Operators.CompareString(Left, "DST_CHR_STEALHP_IMM", false) == 0)
      return 48 /*0x30*/;
    if (Operators.CompareString(Left, "DST_ATTACKSPEED_RATE", false) == 0)
      return 49;
    if (Operators.CompareString(Left, "DST_HP_MAX_RATE", false) == 0)
      return 50;
    if (Operators.CompareString(Left, "DST_MP_MAX_RATE", false) == 0)
      return 51;
    if (Operators.CompareString(Left, "DST_FP_MAX_RATE", false) == 0)
      return 52;
    if (Operators.CompareString(Left, "DST_CHR_WEAEATKCHANGE", false) == 0)
      return 53;
    if (Operators.CompareString(Left, "DST_CHR_STEALHP", false) == 0)
      return 54;
    if (Operators.CompareString(Left, "DST_CHR_CHANCESTUN", false) == 0)
      return 55;
    if (Operators.CompareString(Left, "DST_AUTOHP", false) == 0)
      return 56;
    if (Operators.CompareString(Left, "DST_CHR_CHANCEDARK", false) == 0)
      return 57;
    if (Operators.CompareString(Left, "DST_CHR_CHANCEPOISON", false) == 0)
      return 58;
    if (Operators.CompareString(Left, "DST_IMMUNITY", false) == 0)
      return 59;
    if (Operators.CompareString(Left, "DST_ADDMAGIC", false) == 0)
      return 60;
    if (Operators.CompareString(Left, "DST_CHR_DMG", false) == 0)
      return 61;
    if (Operators.CompareString(Left, "DST_CHRSTATE", false) == 0)
      return 62;
    if (Operators.CompareString(Left, "DST_PARRY", false) == 0)
      return 63 /*0x3F*/;
    if (Operators.CompareString(Left, "DST_ATKPOWER_RATE", false) == 0)
      return 64 /*0x40*/;
    if (Operators.CompareString(Left, "DST_EXPERIENCE", false) == 0)
      return 65;
    if (Operators.CompareString(Left, "DST_JUMPING", false) == 0)
      return 66;
    if (Operators.CompareString(Left, "DST_CHR_CHANCESTEALHP", false) == 0)
      return 67;
    if (Operators.CompareString(Left, "DST_CHR_CHANCEBLEEDING", false) == 0)
      return 68;
    if (Operators.CompareString(Left, "DST_RECOVERY_EXP", false) == 0)
      return 69;
    if (Operators.CompareString(Left, "DST_ADJDEF_RATE", false) == 0)
      return 70;
    if (Operators.CompareString(Left, "DST_MP_DEC_RATE", false) == 0)
      return 71;
    if (Operators.CompareString(Left, "DST_FP_DEC_RATE", false) == 0)
      return 72;
    if (Operators.CompareString(Left, "DST_SPELL_RATE", false) == 0)
      return 73;
    if (Operators.CompareString(Left, "DST_CAST_CRITICAL_RATE", false) == 0)
      return 74;
    if (Operators.CompareString(Left, "DST_CRITICAL_BONUS", false) == 0)
      return 75;
    if (Operators.CompareString(Left, "DST_SKILL_LEVEL", false) == 0)
      return 76;
    if (Operators.CompareString(Left, "DST_MONSTER_DMG", false) == 0)
      return 77;
    if (Operators.CompareString(Left, "DST_PVP_DMG", false) == 0)
      return 78;
    if (Operators.CompareString(Left, "DST_MELEE_STEALHP", false) == 0)
      return 79;
    if (Operators.CompareString(Left, "DST_HEAL", false) == 0)
      return 80 /*0x50*/;
    if (Operators.CompareString(Left, "DST_ATKPOWER", false) == 0)
      return 81;
    if (Operators.CompareString(Left, "DST_ONEHANDMASTER_DMG", false) == 0)
      return 82;
    if (Operators.CompareString(Left, "DST_TWOHANDMASTER_DMG", false) == 0)
      return 83;
    if (Operators.CompareString(Left, "DST_YOYOMASTER_DMG", false) == 0)
      return 84;
    if (Operators.CompareString(Left, "DST_BOWMASTER_DMG", false) == 0)
      return 85;
    if (Operators.CompareString(Left, "DST_KNUCKLEMASTER_DMG", false) == 0)
      return 86;
    if (Operators.CompareString(Left, "DST_HAWKEYE_RATE", false) == 0)
      return 87;
    if (Operators.CompareString(Left, "DST_RESIST_MAGIC_RATE", false) == 0)
      return 88;
    if (Operators.CompareString(Left, "DST_GIFTBOX", false) == 0)
      return 89;
    if (Operators.CompareString(Left, "DST_RESTPOINT_RATE", false) == 0)
      return 90;
    if (Operators.CompareString(Left, "DST_IGNORE_DMG_PVP", false) == 0)
      return 91;
    if (Operators.CompareString(Left, "DST_PVE_DMG_RATE", false) == 0)
      return 92;
    if (Operators.CompareString(Left, "MAX_ADJPARAMARY", false) == 0)
      return 93;
    if (Operators.CompareString(Left, "DST_GOLD", false) == 0)
      return 94;
    if (Operators.CompareString(Left, "DST_PXP", false) == 0)
      return 95;
    if (Operators.CompareString(Left, "DST_RESIST_ALL", false) == 0)
      return 96 /*0x60*/;
    if (Operators.CompareString(Left, "DST_STAT_ALLUP", false) == 0)
      return 97;
    if (Operators.CompareString(Left, "DST_HPDMG_UP", false) == 0)
      return 98;
    if (Operators.CompareString(Left, "DST_DEFHITRATE_DOWN", false) == 0)
      return 99;
    if (Operators.CompareString(Left, "DST_CURECHR", false) == 0)
      return 100;
    if (Operators.CompareString(Left, "DST_HP_RECOVERY_RATE", false) == 0)
      return 101;
    if (Operators.CompareString(Left, "DST_MP_RECOVERY_RATE", false) == 0)
      return 102;
    if (Operators.CompareString(Left, "DST_FP_RECOVERY_RATE", false) == 0)
      return 103;
    if (Operators.CompareString(Left, "DST_LOCOMOTION", false) == 0)
      return 104;
    if (Operators.CompareString(Left, "DST_MASTRY_ALL", false) == 0)
      return 105;
    if (Operators.CompareString(Left, "DST_ALL_RECOVERY", false) == 0)
      return 106;
    if (Operators.CompareString(Left, "DST_ALL_RECOVERY_RATE", false) == 0)
      return 107;
    if (Operators.CompareString(Left, "DST_KILL_ALL", false) == 0)
      return 108;
    if (Operators.CompareString(Left, "DST_KILL_HP_RATE", false) == 0)
      return 109;
    if (Operators.CompareString(Left, "DST_KILL_MP_RATE", false) == 0)
      return 110;
    if (Operators.CompareString(Left, "DST_KILL_FP_RATE", false) == 0)
      return 111;
    if (Operators.CompareString(Left, "DST_KILL_ALL_RATE", false) == 0)
      return 112 /*0x70*/;
    if (Operators.CompareString(Left, "DST_ALL_DEC_RATE", false) == 0)
      return 113;
    if (Operators.CompareString(Left, "DST_FORCE_DAMAGE_MAX_HP_RATE", false) == 0)
      return 114;
    if (Operators.CompareString(Left, "DST_FORCE_DAMAGE_SAFE_HP_RATE", false) == 0)
      return 115;
    if (Operators.CompareString(Left, "DST_FORCE_DAMAGE_VALUE", false) == 0)
      return 116;
    if (Operators.CompareString(Left, "DST_HEAL_HP_RATE", false) == 0)
      return 117;
    if (Operators.CompareString(Left, "DST_HEAL_MP_RATE", false) == 0)
      return 118;
    if (Operators.CompareString(Left, "DST_HEAL_FP_RATE", false) == 0)
      return 119;
    if (Operators.CompareString(Left, "DST_HEAL_HP_VALUE", false) == 0)
      return 120;
    if (Operators.CompareString(Left, "DST_HEAL_MP_VALUE", false) == 0)
      return 121;
    if (Operators.CompareString(Left, "DST_HEAL_FP_VALUE", false) == 0)
      return 122;
    int num = (int) MessageBox.Show($"Unknown DST: '{nDst}'. Set '{nDst}' to 'None'.", "Ruby", MessageBoxButtons.OK, MessageBoxIcon.Hand);
    return 0;
  }

  public static string SetDST(ComboBox CB) => CB.SelectedIndex == 0 ? "=" : CB.Text;

  public struct eItemSpeed
  {
    public const double VerySlow = 0.03;
    public const double Slow = 0.035;
    public const double Normal = 0.06;
    public const double Fast = 0.07;
    public const double VeryFast = 0.085;
  }

  public struct eItemFlag
  {
    public const string None = "=";
    public const int Bind = 1;
    public const int Soul = 4;
  }

  public enum eWeaponType
  {
    General,
    Unique,
    Ultimate,
  }
}
