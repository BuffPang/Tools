using Microsoft.VisualBasic.CompilerServices;
using Ruby;
using Ruby___Item_Editor.My;
using System;
using System.Collections;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

#nullable disable
namespace Ruby___Item_Editor;

[StandardModule]
internal sealed class ProjectCmn
{
  public static int ItemCount = 0;
  public static int TicketCount = 0;
  public static bool[] IsUpdated = new bool[4]
  {
    false,
    false,
    false,
    false
  };

  [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
  public static void LoadTicket(string lpszFile)
  {
    if (!Scanner.Load(lpszFile))
    {
      int num = (int) MessageBox.Show("Could not find " + lpszFile, "Ruby - Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
      ProjectData.EndApp();
    }
    while (!Scanner.Finished)
    {
      ResData.Ticket[ProjectCmn.TicketCount].dwID = (object) Scanner.GetToken();
      if (Operators.CompareString(Scanner.Token, "", false) == 0)
        break;
      ResData.Ticket[ProjectCmn.TicketCount].dwMapString = (object) Scanner.GetToken();
      ResData.Ticket[ProjectCmn.TicketCount].dwMapID = (object) ProjectCmn.GetID(Scanner.Token, ref ResData.Text.ptrMapArray, "-1");
      ResData.Ticket[ProjectCmn.TicketCount].posX = (object) Scanner.GetToken();
      ResData.Ticket[ProjectCmn.TicketCount].posY = (object) Scanner.GetToken();
      ResData.Ticket[ProjectCmn.TicketCount].posZ = (object) Scanner.GetToken();
      if (Operators.ConditionalCompareObjectEqual(ResData.Ticket[ProjectCmn.TicketCount].dwMapID, (object) -1, false))
      {
        int num = (int) MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject((object) ("Could not find (" + Conversions.ToString(ProjectCmn.TicketCount) + ") "), ResData.Ticket[ProjectCmn.TicketCount].dwMapString)), "Ruby - Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
        ProjectData.EndApp();
      }
      checked { ++ProjectCmn.TicketCount; }
      Scanner.GetLastFull();
      Application.DoEvents();
    }
  }

  [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
  public static void LoadHeader(string lpszFile, ref ArrayList Header, string ntk)
  {
    if (!Scanner.Load(lpszFile))
    {
      int num = (int) MessageBox.Show("Could not find " + lpszFile, "Ruby - Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
      ProjectData.EndApp();
    }
    Header = new ArrayList();
    do
    {
      Scanner.GetToken();
    }
    while (!Scanner.Token.StartsWith(ntk));
    while (!Scanner.Finished)
    {
      if (Operators.CompareString(Scanner.Token, "#define", false) == 0)
        Scanner.GetToken();
      Header.Add((object) Scanner.Token);
      Scanner.GetToken();
      if (Operators.CompareString(Scanner.Token, "#endif", false) == 0)
      {
        Scanner.Finished = true;
        break;
      }
    }
  }

  [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
  public static void LoadInc(string lpszFile)
  {
    if (!Scanner.Load(lpszFile))
    {
      int num = (int) MessageBox.Show("Could not find " + lpszFile, "Ruby - Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
      ProjectData.EndApp();
    }
    while (!Scanner.Finished)
    {
      ResData.Item[ProjectCmn.ItemCount].ver = (object) Scanner.GetToken();
      if (Operators.CompareString(Scanner.Token, "", false) == 0)
        break;
      ResData.Item[ProjectCmn.ItemCount].dwID = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwID_Number = (object) ProjectCmn.GetID(Scanner.Token, ref ResData.Text.ptrIdArray, "-1");
      ResData.Item[ProjectCmn.ItemCount].szName = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwNum = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwPackMax = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwItemKind1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwItemKind2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwItemKind3 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwItemJob = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].bPermanence = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwUseable = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwItemSex = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwCost = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwEndurance = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].nAbrasion = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].nMaxRepair = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwHanded = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwFlag = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwParts = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwPartsub = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].bPartFile = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwExclusive = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwBasePartsIgnore = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwItemLV = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwItemRare = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwShopAble = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].bLog = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].bCharged = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwLinkKindBullet = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwLinkKind = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwAbilityMin = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwAbilityMax = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].eItemType = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].wItemEAtk = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwParry = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwBlockRating = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwAddSkillMin = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwAddSkillMax = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwAtkStyle = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwWeaponType = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwItemAtkOrder1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwItemAtkOrder2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwItemAtkOrder3 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwItemAtkOrder4 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].bContinuousPain = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwShellQuantity = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwRecoil = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwLoadingTime = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].nAdjHitRate = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwAttackSpeed = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwDmgShift = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwAttackRange = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwProbability = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwDestParam1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwDestParam2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwDestParam3 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].nAdjParamVal1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].nAdjParamVal2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].nAdjParamVal3 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwChgParamVal1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwChgParamVal2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwChgParamVal3 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwdestData1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwdestData2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwdestData3 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwactiveskill = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwactiveskillLv = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwactiveskillper = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReqMp = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwRepFp = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReqDisLV = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReSkill1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReSkillLevel1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReSkill2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReSkillLevel2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSkillReadyType = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSkillReady = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSkillRange = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSfxElemental = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSfxObj = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSfxObj2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSfxObj3 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSfxObj4 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSfxObj5 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwUseMotion = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwCircleTime = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSkillTime = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwExeTarget = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwUseChance = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSpellRegion = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSpellType = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReferStat1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReferStat2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReferTarget1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReferTarget2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReferValue1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReferValue2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSkillType = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].fItemResistElecricity = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].fItemResistFire = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].fItemResistWind = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].fItemResistWater = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].fItemResistEarth = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].nEvildoing = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwExpertLV = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].ExpertMax = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSubDefine = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwExp = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwComboStyle = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].fFlightSpeed = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].fFlightLRAngle = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].fFlightTBAngle = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwFlightLimit = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwFFuelReMax = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwAFuelReMax = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwFuelRe = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwLimitLevel1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwReflect = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSndAttack1 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwSndAttack2 = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].szIcon = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].dwQuestID = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].szTextFile = (object) Scanner.GetToken();
      ResData.Item[ProjectCmn.ItemCount].szComment = (object) Scanner.GetToken();
      if (INI.__Version >= 16 /*0x10*/)
      {
        ResData.Item[ProjectCmn.ItemCount].nMinLimitLevel = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].nMaxLimitLevel = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].nItemGroup = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].nUseLimitGroup = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].nMaxDuplication = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].nEffectValue = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].nTargetMinEnchant = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].nTargetMaxEnchant = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].bResetBind = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].nBindCondition = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].nResetBindCondition = (object) Scanner.GetToken();
      }
      if (INI.__Version >= 17)
      {
        ResData.Item[ProjectCmn.ItemCount].dwHitActiveSkillId = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwHitActiveSkillLv = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwHitActiveSkillProb = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwHitActiveSkillTarget = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwDamageActiveSkillId = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwDamageActiveSkillLv = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwDamageActiveSkillProb = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwDamageActiveSkillTarget = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwEquipActiveSkillId = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwEquipActiveSkillLv = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwSmelting = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwAttsmelting = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwGemsmelting = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwPierce = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwUprouse = (object) Scanner.GetToken();
      }
      if (INI.__Version >= 18)
      {
        ResData.Item[ProjectCmn.ItemCount].bAbsoluteTime = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwItemGrade = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].bCanTrade = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwMainCategory = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwSubCategory = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].bCanHaveServerTransform = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].bCanSavePotion = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].bCanLooksChange = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].blsLooksChangeMaterial = (object) Scanner.GetToken();
      }
      if (INI.__Version >= 19)
      {
        ResData.Item[ProjectCmn.ItemCount].dwItemUseCountLimitID = (object) Scanner.GetToken();
        ResData.Item[ProjectCmn.ItemCount].dwWorldID = (object) Scanner.GetToken();
      }
      if (Operators.ConditionalCompareObjectEqual(ResData.Item[ProjectCmn.ItemCount].dwID_Number, (object) -1, false))
      {
        int num = (int) MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject((object) ("Could not find (" + Conversions.ToString(ProjectCmn.ItemCount) + ") "), ResData.Item[ProjectCmn.ItemCount].dwID)), "Ruby - Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
        ProjectData.EndApp();
      }
      checked { ++ProjectCmn.ItemCount; }
      Scanner.GetLastFull();
      Application.DoEvents();
    }
  }

  [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
  public static void LoadString(string lpszFile)
  {
    if (!Scanner.Load(lpszFile))
    {
      int num = (int) MessageBox.Show("Could not find " + lpszFile, "Ruby - Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
      ProjectData.EndApp();
    }
    ResData.Text.ptrStringArray = new ArrayList();
    Scanner.GetToken();
    while (!Scanner.Finished)
    {
      if (Scanner.Token.IndexOf("IDS", 0) != 0)
        Scanner.GetToken();
      ResData.Text.ptrStringArray.Add((object) Scanner.Token);
      Scanner.GetLastFull();
      ResData.Text.ptrStringArray.Add((object) Scanner.Token);
      Scanner.GetToken();
      Application.DoEvents();
    }
  }

  [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
  public static void LoadModel(string lpszFile)
  {
    if (!Scanner.Load(lpszFile))
    {
      int num = (int) MessageBox.Show("Could not find " + lpszFile, "Ruby - Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
      ProjectData.EndApp();
    }
    ResData.Text.ptrModelArray = new ArrayList();
    while (!Scanner.Finished)
    {
      Scanner.GetLastFull();
      ResData.Text.ptrModelArray.Add((object) Scanner.Token);
      Application.DoEvents();
    }
  }

  public static void AddItems()
  {
    int num = checked (ProjectCmn.ItemCount - 1);
    int index = 0;
    while (index <= num)
    {
      string itemString = CItem.GetItemString(Conversions.ToString(ResData.Item[index].szName));
      if (Operators.CompareString(itemString, "", false) != 0)
      {
        MyProject.Forms.ItemEditor.ListView1.Items.Add(itemString);
        ProjectCmn.ParseListItem(ref itemString);
      }
      if (index % 100 == 0)
        Application.DoEvents();
      checked { ++index; }
    }
  }

  private static void ParseListItem(ref string ItemString)
  {
    if (INI.__Clr[0] && ItemString.Contains("Set") && (ItemString.Contains("(M)") || ItemString.Contains("(F)")))
    {
      MyProject.Forms.ItemEditor.ListView1.Items[checked (MyProject.Forms.ItemEditor.ListView1.Items.Count - 1)].ForeColor = Color.White;
      MyProject.Forms.ItemEditor.ListView1.Items[checked (MyProject.Forms.ItemEditor.ListView1.Items.Count - 1)].BackColor = Color.Green;
    }
    else if (INI.__Clr[1] && (ItemString.EndsWith("@") || CItem.IsType(ref ItemString, CItem.eWeaponType.Ultimate)))
    {
      MyProject.Forms.ItemEditor.ListView1.Items[checked (MyProject.Forms.ItemEditor.ListView1.Items.Count - 1)].ForeColor = Color.White;
      MyProject.Forms.ItemEditor.ListView1.Items[checked (MyProject.Forms.ItemEditor.ListView1.Items.Count - 1)].BackColor = Color.DarkViolet;
    }
    else if (INI.__Clr[2] && !ItemString.Contains("Set") && ItemString.Contains("(M)"))
    {
      MyProject.Forms.ItemEditor.ListView1.Items[checked (MyProject.Forms.ItemEditor.ListView1.Items.Count - 1)].ForeColor = Color.White;
      MyProject.Forms.ItemEditor.ListView1.Items[checked (MyProject.Forms.ItemEditor.ListView1.Items.Count - 1)].BackColor = Color.DeepSkyBlue;
    }
    else
    {
      if (!INI.__Clr[3] || ItemString.Contains("Set") || !ItemString.Contains("(F)"))
        return;
      MyProject.Forms.ItemEditor.ListView1.Items[checked (MyProject.Forms.ItemEditor.ListView1.Items.Count - 1)].ForeColor = Color.White;
      MyProject.Forms.ItemEditor.ListView1.Items[checked (MyProject.Forms.ItemEditor.ListView1.Items.Count - 1)].BackColor = Color.DeepPink;
    }
  }

  public static string GetID(string define, ref ArrayList ptrArray, string default_value)
  {
    if (Operators.CompareString(define, "=", false) == 0)
      return default_value;
    int num = checked (ptrArray.Count - 1);
    int index = 0;
    while (index <= num)
    {
      if (Operators.ConditionalCompareObjectEqual((object) define, ptrArray[index], false))
        return Conversions.ToString(CFunction.FilterDigit(Conversions.ToString(ptrArray[checked (index + 1)])));
      checked { ++index; }
    }
    return default_value;
  }

  public static string GetDefine(
    string ID,
    ref ArrayList ptrArray,
    string default_value,
    string StartsWith)
  {
    if (Operators.CompareString(ID, "=", false) == 0)
      return ID;
    int num = checked (ptrArray.Count - 1);
    int index = 0;
    while (index <= num)
    {
      if (Operators.ConditionalCompareObjectEqual((object) ID, ptrArray[index], false) && ptrArray[checked (index - 1)].ToString().StartsWith(StartsWith))
        return Conversions.ToString(ptrArray[checked (index - 1)]);
      checked { ++index; }
    }
    return default_value;
  }

  public static void SetAt(ref ArrayList ptrArray, string IDS, string Text)
  {
    ptrArray[checked (ptrArray.IndexOf((object) IDS) + 1)] = (object) Text;
  }

  public static Array GetTicket(string TicketID)
  {
    string[] ticket1 = new string[6]
    {
      Conversions.ToString(0),
      Conversions.ToString(0),
      Conversions.ToString(0),
      Conversions.ToString(0),
      Conversions.ToString(0),
      Conversions.ToString(0)
    };
    int num = checked (ProjectCmn.TicketCount - 1);
    int index1 = 0;
    while (index1 <= num)
    {
      if (Operators.ConditionalCompareObjectEqual((object) TicketID, ResData.Ticket[index1].dwID, false))
      {
        ResData.xTicket[] ticket2 = ResData.Ticket;
        int index2 = index1;
        ticket1[0] = Conversions.ToString(ticket2[index2].dwID);
        ticket1[1] = Conversions.ToString(ticket2[index2].dwMapID);
        ticket1[2] = Conversions.ToString(ticket2[index2].dwMapString);
        ticket1[3] = Conversions.ToString(ticket2[index2].posX);
        ticket1[4] = Conversions.ToString(ticket2[index2].posY);
        ticket1[5] = Conversions.ToString(ticket2[index2].posZ);
      }
      checked { ++index1; }
    }
    return (Array) ticket1;
  }

  public static void SetTicket(string[] Info)
  {
    int num = checked (ProjectCmn.TicketCount - 1);
    int index1 = 0;
    while (index1 <= num)
    {
      if (Operators.ConditionalCompareObjectEqual((object) Info[0], ResData.Ticket[index1].dwID, false))
      {
        ResData.xTicket[] ticket = ResData.Ticket;
        int index2 = index1;
        ticket[index2].dwID = (object) Info[0];
        ticket[index2].dwMapID = (object) Info[1];
        ticket[index2].dwMapString = (object) Info[2];
        ticket[index2].posX = (object) Info[3];
        ticket[index2].posY = (object) Info[4];
        ticket[index2].posZ = (object) Info[5];
      }
      checked { ++index1; }
    }
  }

  public static int GetItemIndex(string szName)
  {
    string itemIds = CItem.GetItemIDS(szName);
    int num = checked (ProjectCmn.ItemCount - 1);
    int itemIndex = 0;
    while (itemIndex <= num)
    {
      if (Operators.ConditionalCompareObjectEqual(ResData.Item[itemIndex].szName, (object) itemIds, false))
        return itemIndex;
      checked { ++itemIndex; }
    }
    return -1;
  }

  public static int GetTicketIndex(string szName)
  {
    string itemId = CItem.GetItemID(szName);
    int num = checked (ProjectCmn.TicketCount - 1);
    int ticketIndex = 0;
    while (ticketIndex <= num)
    {
      if (Operators.ConditionalCompareObjectEqual(ResData.Ticket[ticketIndex].dwID, (object) itemId, false))
        return ticketIndex;
      checked { ++ticketIndex; }
    }
    return -1;
  }

  private static void EditCheck(int dwIndex, string str1, string str2)
  {
    if (Operators.CompareString(str1, str2, false) == 0)
      return;
    ProjectCmn.IsUpdated[dwIndex] = true;
  }

  public static void GetItem(int Index)
  {
    MyProject.Forms.ItemEditor.TB_ID.Text = Conversions.ToString(ResData.Item[Index].dwID_Number);
    MyProject.Forms.ItemEditor.TB_Name.Text = CItem.GetItemString(Conversions.ToString(ResData.Item[Index].szName));
    MyProject.Forms.ItemEditor.TB_Description.Text = CItem.GetItemString(Conversions.ToString(ResData.Item[Index].szComment));
    MyProject.Forms.ItemEditor.NUD_LEVEL.Value = new Decimal(CItem.GetInteger(Conversions.ToString(ResData.Item[Index].dwLimitLevel1)));
    MyProject.Forms.ItemEditor.NUD_PRICE.Value = new Decimal(CItem.GetInteger(Conversions.ToString(ResData.Item[Index].dwCost)));
    MyProject.Forms.ItemEditor.CB_JOB.SelectedIndex = CItem.SetItemJob(Conversions.ToString(ResData.Item[Index].dwItemJob));
    MyProject.Forms.ItemEditor.CB_GENDER.SelectedIndex = CItem.GetGender(Conversions.ToString(ResData.Item[Index].dwItemSex));
    MyProject.Forms.ItemEditor.CB_SHOPABLE.SelectedIndex = CItem.GetShopAble(Conversions.ToString(ResData.Item[Index].dwShopAble));
    MyProject.Forms.ItemEditor.NUD_RARITY.Value = new Decimal(CItem.GetInteger(Conversions.ToString(ResData.Item[Index].dwItemRare)));
    MyProject.Forms.ItemEditor.NUD_MAXPACK.Value = new Decimal(CItem.GetInteger(Conversions.ToString(ResData.Item[Index].dwPackMax)));
    CItem.GetFlag(Conversions.ToString(ResData.Item[Index].dwFlag), MyProject.Forms.ItemEditor.CB_FLAG);
    MyProject.Forms.ItemEditor.TB_ICON.Text = ResData.Item[Index].szIcon.ToString().Replace("\"", "");
    MyProject.Forms.ItemEditor.TB_MODEL.Text = CItem.GetItemModel(Conversions.ToString(ResData.Item[Index].dwID))[0].ToString().Replace("\"", "");
    MyProject.Forms.ItemEditor.NUD_ATK_MIN.Value = new Decimal(CItem.GetInteger(Conversions.ToString(ResData.Item[Index].dwAbilityMin)));
    MyProject.Forms.ItemEditor.NUD_ATK_MAX.Value = new Decimal(CItem.GetInteger(Conversions.ToString(ResData.Item[Index].dwAbilityMax)));
    MyProject.Forms.ItemEditor.CB_ATKSPEED.SelectedIndex = CItem.GetItemSpeed(Conversions.ToString(ResData.Item[Index].dwAttackSpeed));
    MyProject.Forms.ItemEditor.CB_HANDED.SelectedIndex = CItem.GetHanded(Conversions.ToString(ResData.Item[Index].dwHanded));
    MyProject.Forms.ItemEditor.CB_DST_EFFECT1.SelectedIndex = CItem.GetDST(Conversions.ToString(ResData.Item[Index].dwDestParam1));
    MyProject.Forms.ItemEditor.CB_DST_EFFECT2.SelectedIndex = CItem.GetDST(Conversions.ToString(ResData.Item[Index].dwDestParam2));
    MyProject.Forms.ItemEditor.CB_DST_EFFECT3.SelectedIndex = CItem.GetDST(Conversions.ToString(ResData.Item[Index].dwDestParam3));
    MyProject.Forms.ItemEditor.NUD_DST_VALUE1.Value = new Decimal(CItem.GetInteger(Conversions.ToString(ResData.Item[Index].nAdjParamVal1)));
    MyProject.Forms.ItemEditor.NUD_DST_VALUE2.Value = new Decimal(CItem.GetInteger(Conversions.ToString(ResData.Item[Index].nAdjParamVal2)));
    MyProject.Forms.ItemEditor.NUD_DST_VALUE3.Value = new Decimal(CItem.GetInteger(Conversions.ToString(ResData.Item[Index].nAdjParamVal3)));
    MyProject.Forms.ItemEditor.TB_BLINKWING_ID.Text = ProjectCmn.GetID(Conversions.ToString(ResData.Item[Index].dwWeaponType), ref ResData.Text.ptrMapArray, "=");
    MyProject.Forms.ItemEditor.TB_BLINKWING_X.Text = Conversions.ToString(ResData.Item[Index].dwItemAtkOrder1);
    MyProject.Forms.ItemEditor.TB_BLINKWING_Y.Text = Conversions.ToString(ResData.Item[Index].dwItemAtkOrder2);
    MyProject.Forms.ItemEditor.TB_BLINKWING_Z.Text = Conversions.ToString(ResData.Item[Index].dwItemAtkOrder3);
    MyProject.Forms.ItemEditor.TB_BLINKWING_READY.Text = Conversions.ToString(ResData.Item[Index].dwSkillReadyType);
    MyProject.Forms.ItemEditor.TB_BLINKWING_KEYWORD.Text = ResData.Item[Index].szTextFile.ToString().Replace("\"", "");
    MyProject.Forms.ItemEditor.TB_TICKET_ID.Text = Conversions.ToString(NewLateBinding.LateIndexGet((object) ProjectCmn.GetTicket(Conversions.ToString(ResData.Item[Index].dwID)), new object[1]
    {
      (object) 1
    }, (string[]) null));
    MyProject.Forms.ItemEditor.TB_TICKET_X.Text = Conversions.ToString(NewLateBinding.LateIndexGet((object) ProjectCmn.GetTicket(Conversions.ToString(ResData.Item[Index].dwID)), new object[1]
    {
      (object) 3
    }, (string[]) null));
    MyProject.Forms.ItemEditor.TB_TICKET_Y.Text = Conversions.ToString(NewLateBinding.LateIndexGet((object) ProjectCmn.GetTicket(Conversions.ToString(ResData.Item[Index].dwID)), new object[1]
    {
      (object) 4
    }, (string[]) null));
    MyProject.Forms.ItemEditor.TB_TICKET_Z.Text = Conversions.ToString(NewLateBinding.LateIndexGet((object) ProjectCmn.GetTicket(Conversions.ToString(ResData.Item[Index].dwID)), new object[1]
    {
      (object) 5
    }, (string[]) null));
    MyProject.Forms.ItemEditor.TB_TICKET_DURABILITY.Text = Conversions.ToString(ResData.Item[Index].dwAbilityMin);
  }

  public static void SetItem(int Index)
  {
    if (INI.__NeedStringList)
    {
      ProjectCmn.EditCheck(0, CItem.GetItemString(Conversions.ToString(ResData.Item[Index].szName)), MyProject.Forms.ItemEditor.TB_Name.Text);
      ProjectCmn.EditCheck(0, CItem.GetItemString(Conversions.ToString(ResData.Item[Index].szComment)), MyProject.Forms.ItemEditor.TB_Description.Text);
    }
    else
    {
      ProjectCmn.EditCheck(0, Conversions.ToString(ResData.Item[Index].szName), MyProject.Forms.ItemEditor.TB_Name.Text);
      ProjectCmn.EditCheck(0, Conversions.ToString(ResData.Item[Index].szComment), MyProject.Forms.ItemEditor.TB_Description.Text);
    }
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwLimitLevel1), CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_LEVEL.Value)));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwCost), CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_PRICE.Value)));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwItemJob), CItem.GetItemJob(MyProject.Forms.ItemEditor.CB_JOB.SelectedIndex));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwItemSex), CItem.SetGender(MyProject.Forms.ItemEditor.CB_GENDER.SelectedIndex));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwShopAble), CItem.SetShopAble(MyProject.Forms.ItemEditor.CB_SHOPABLE.SelectedIndex));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwItemRare), CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_RARITY.Value)));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwPackMax), CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_MAXPACK.Value)));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwFlag), CItem.SetFlag(MyProject.Forms.ItemEditor.CB_FLAG));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].szIcon), $"\"\"\"{MyProject.Forms.ItemEditor.TB_ICON.Text}\"\"\"");
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwAbilityMin), CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_ATK_MIN.Value)));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwAbilityMax), CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_ATK_MAX.Value)));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwAttackSpeed), CItem.SetItemSpeed(MyProject.Forms.ItemEditor.CB_ATKSPEED.SelectedIndex));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwHanded), CItem.SetHanded(MyProject.Forms.ItemEditor.CB_HANDED.SelectedIndex));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwDestParam1), CItem.SetDST(MyProject.Forms.ItemEditor.CB_DST_EFFECT1));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwDestParam2), CItem.SetDST(MyProject.Forms.ItemEditor.CB_DST_EFFECT2));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwDestParam3), CItem.SetDST(MyProject.Forms.ItemEditor.CB_DST_EFFECT3));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].nAdjParamVal1), CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_DST_VALUE1.Value)));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].nAdjParamVal2), CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_DST_VALUE2.Value)));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].nAdjParamVal3), CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_DST_VALUE3.Value)));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwWeaponType), ProjectCmn.GetDefine(MyProject.Forms.ItemEditor.TB_BLINKWING_ID.Text, ref ResData.Text.ptrMapArray, ",", "WI_"));
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwItemAtkOrder1), MyProject.Forms.ItemEditor.TB_BLINKWING_X.Text);
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwItemAtkOrder2), MyProject.Forms.ItemEditor.TB_BLINKWING_Y.Text);
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwItemAtkOrder3), MyProject.Forms.ItemEditor.TB_BLINKWING_Z.Text);
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].dwSkillReadyType), MyProject.Forms.ItemEditor.TB_BLINKWING_READY.Text);
    ProjectCmn.EditCheck(1, Conversions.ToString(ResData.Item[Index].szTextFile), $"\"\"\"{MyProject.Forms.ItemEditor.TB_BLINKWING_KEYWORD.Text}\"\"\"");
    ProjectCmn.EditCheck(2, CItem.GetItemModel(Conversions.ToString(ResData.Item[Index].dwID))[0].ToString().Replace("\"", ""), MyProject.Forms.ItemEditor.TB_MODEL.Text);
    ProjectCmn.EditCheck(3, MyProject.Forms.ItemEditor.TB_TICKET_ID.Text, Conversions.ToString(NewLateBinding.LateIndexGet((object) ProjectCmn.GetTicket(Conversions.ToString(ResData.Item[Index].dwID)), new object[1]
    {
      (object) 1
    }, (string[]) null)));
    ProjectCmn.EditCheck(3, MyProject.Forms.ItemEditor.TB_TICKET_X.Text, Conversions.ToString(NewLateBinding.LateIndexGet((object) ProjectCmn.GetTicket(Conversions.ToString(ResData.Item[Index].dwID)), new object[1]
    {
      (object) 3
    }, (string[]) null)));
    ProjectCmn.EditCheck(3, MyProject.Forms.ItemEditor.TB_TICKET_Y.Text, Conversions.ToString(NewLateBinding.LateIndexGet((object) ProjectCmn.GetTicket(Conversions.ToString(ResData.Item[Index].dwID)), new object[1]
    {
      (object) 4
    }, (string[]) null)));
    ProjectCmn.EditCheck(3, MyProject.Forms.ItemEditor.TB_TICKET_Z.Text, Conversions.ToString(NewLateBinding.LateIndexGet((object) ProjectCmn.GetTicket(Conversions.ToString(ResData.Item[Index].dwID)), new object[1]
    {
      (object) 5
    }, (string[]) null)));
    ProjectCmn.EditCheck(3, MyProject.Forms.ItemEditor.TB_TICKET_DURABILITY.Text, Conversions.ToString(ResData.Item[Index].dwAbilityMin));
    if (INI.__NeedStringList)
    {
      ProjectCmn.SetAt(ref ResData.Text.ptrStringArray, Conversions.ToString(ResData.Item[Index].szName), MyProject.Forms.ItemEditor.TB_Name.Text);
      ProjectCmn.SetAt(ref ResData.Text.ptrStringArray, Conversions.ToString(ResData.Item[Index].szComment), MyProject.Forms.ItemEditor.TB_Description.Text);
    }
    else
    {
      ResData.Item[Index].szName = (object) MyProject.Forms.ItemEditor.TB_Name.Text;
      ResData.Item[Index].szComment = (object) MyProject.Forms.ItemEditor.TB_Description.Text;
    }
    ResData.Item[Index].dwLimitLevel1 = (object) CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_LEVEL.Value));
    ResData.Item[Index].dwCost = (object) CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_PRICE.Value));
    ResData.Item[Index].dwItemJob = (object) CItem.GetItemJob(MyProject.Forms.ItemEditor.CB_JOB.SelectedIndex);
    ResData.Item[Index].dwItemSex = (object) CItem.SetGender(MyProject.Forms.ItemEditor.CB_GENDER.SelectedIndex);
    ResData.Item[Index].dwShopAble = (object) CItem.SetShopAble(MyProject.Forms.ItemEditor.CB_SHOPABLE.SelectedIndex);
    ResData.Item[Index].dwItemRare = (object) CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_RARITY.Value));
    ResData.Item[Index].dwPackMax = (object) CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_MAXPACK.Value));
    ResData.Item[Index].dwFlag = (object) CItem.SetFlag(MyProject.Forms.ItemEditor.CB_FLAG);
    ResData.Item[Index].szIcon = (object) $"\"\"\"{MyProject.Forms.ItemEditor.TB_ICON.Text}\"\"\"";
    CItem.SetItemModel(Conversions.ToString(ResData.Item[Index].dwID), $"\"{MyProject.Forms.ItemEditor.TB_MODEL.Text}\"");
    ResData.Item[Index].dwAbilityMin = (object) CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_ATK_MIN.Value));
    ResData.Item[Index].dwAbilityMax = (object) CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_ATK_MAX.Value));
    ResData.Item[Index].dwAttackSpeed = (object) CItem.SetItemSpeed(MyProject.Forms.ItemEditor.CB_ATKSPEED.SelectedIndex);
    ResData.Item[Index].dwHanded = (object) CItem.SetHanded(MyProject.Forms.ItemEditor.CB_HANDED.SelectedIndex);
    ResData.Item[Index].dwDestParam1 = (object) CItem.SetDST(MyProject.Forms.ItemEditor.CB_DST_EFFECT1);
    ResData.Item[Index].dwDestParam2 = (object) CItem.SetDST(MyProject.Forms.ItemEditor.CB_DST_EFFECT2);
    ResData.Item[Index].dwDestParam3 = (object) CItem.SetDST(MyProject.Forms.ItemEditor.CB_DST_EFFECT3);
    ResData.Item[Index].nAdjParamVal1 = (object) CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_DST_VALUE1.Value));
    ResData.Item[Index].nAdjParamVal2 = (object) CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_DST_VALUE2.Value));
    ResData.Item[Index].nAdjParamVal3 = (object) CItem.SetInteger(Convert.ToInt32(MyProject.Forms.ItemEditor.NUD_DST_VALUE3.Value));
    ResData.Item[Index].dwWeaponType = (object) ProjectCmn.GetDefine(MyProject.Forms.ItemEditor.TB_BLINKWING_ID.Text, ref ResData.Text.ptrMapArray, "=", "WI_");
    ResData.Item[Index].dwItemAtkOrder1 = (object) MyProject.Forms.ItemEditor.TB_BLINKWING_X.Text;
    ResData.Item[Index].dwItemAtkOrder2 = (object) MyProject.Forms.ItemEditor.TB_BLINKWING_Y.Text;
    ResData.Item[Index].dwItemAtkOrder3 = (object) MyProject.Forms.ItemEditor.TB_BLINKWING_Z.Text;
    ResData.Item[Index].dwSkillReadyType = (object) MyProject.Forms.ItemEditor.TB_BLINKWING_READY.Text;
    ResData.Item[Index].szTextFile = (object) $"\"\"\"{MyProject.Forms.ItemEditor.TB_BLINKWING_KEYWORD.Text}\"\"\"";
    ProjectCmn.SetTicket(new string[6]
    {
      Conversions.ToString(ResData.Item[Index].dwID),
      MyProject.Forms.ItemEditor.TB_TICKET_ID.Text,
      ProjectCmn.GetDefine(MyProject.Forms.ItemEditor.TB_TICKET_ID.Text, ref ResData.Text.ptrMapArray, "0", "WI_"),
      MyProject.Forms.ItemEditor.TB_TICKET_X.Text,
      MyProject.Forms.ItemEditor.TB_TICKET_Y.Text,
      MyProject.Forms.ItemEditor.TB_TICKET_Z.Text
    });
    if (ProjectCmn.IsUpdated[0] || ProjectCmn.IsUpdated[1] || ProjectCmn.IsUpdated[2] || ProjectCmn.IsUpdated[3])
      MyProject.Forms.ItemEditor.ToolStripStatusLabel1.Text = $"Updated \"{MyProject.Forms.ItemEditor.TB_Name.Text}\"";
    else
      MyProject.Forms.ItemEditor.ToolStripStatusLabel1.Text = "Nothing to update!";
  }
}
