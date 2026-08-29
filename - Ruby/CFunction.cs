using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Ruby___Item_Editor.My;
using System;
using System.IO;
using System.Windows.Forms;

#nullable disable
namespace Ruby___Item_Editor;

[StandardModule]
internal sealed class CFunction
{
  private const string RubyString = "// Created with Ruby - Item List Editor";

  public static int FilterDigit(string str)
  {
    string str1 = (string) null;
    int num = checked (str.Length - 1);
    int startIndex = 0;
    while (startIndex <= num)
    {
      if (char.IsDigit(Conversions.ToChar(str.Substring(startIndex, 1))))
        str1 += str.Substring(startIndex, 1);
      checked { ++startIndex; }
    }
    return Conversions.ToInteger(str1);
  }

  public static void Save()
  {
    string str = (string) null;
    if (ProjectCmn.IsUpdated[3])
    {
      MyProject.Forms.ItemEditor.ToolStripStatusLabel1.Text = "Saving ticket.inc";
      CFunction.SafeDelete("ticket.inc");
      File.AppendAllText("ticket.inc", "// Created with Ruby - Item List Editor\r\n");
      string Left = (string) null;
      int num = checked (ProjectCmn.TicketCount - 1);
      int index = 0;
      while (index <= num)
      {
        if (!Information.IsNothing((object) ResData.Ticket[index]))
        {
          string contents = Conversions.ToString(Operators.ConcatenateObject((object) (Conversions.ToString(Operators.ConcatenateObject((object) (Conversions.ToString(Operators.ConcatenateObject((object) (Conversions.ToString(Operators.ConcatenateObject((object) (Conversions.ToString(Operators.ConcatenateObject((object) Left, ResData.Ticket[index].dwID)) + "\t"), ResData.Ticket[index].dwMapString)) + "\t"), ResData.Ticket[index].posX)) + "\t"), ResData.Ticket[index].posY)) + "\t"), ResData.Ticket[index].posZ)) + "\r\n";
          Application.DoEvents();
          File.AppendAllText("ticket.inc", contents);
          Left = (string) null;
        }
        checked { ++index; }
      }
      Application.DoEvents();
    }
    if (ProjectCmn.IsUpdated[0])
    {
      if (INI.__NeedStringList)
      {
        MyProject.Forms.ItemEditor.ToolStripStatusLabel1.Text = "Saving propItem.txt.txt";
        CFunction.SafeDelete("propItem.txt.txt");
        File.AppendAllText("propItem.txt.txt", "// Created with Ruby - Item List Editor\r\n");
        int num = checked (ResData.Text.ptrStringArray.Count - 2);
        for (int index = 0; index <= num; index = checked (index + 1 + 1))
        {
          if (index % 100 == 0)
          {
            MyProject.Forms.ItemEditor.ToolStripStatusLabel1.Text = $"Saving propItem.txt.txt ({Conversions.ToString(Math.Round((double) index / (double) ResData.Text.ptrStringArray.Count * 100.0))}%)";
            Application.DoEvents();
          }
          File.AppendAllText("propItem.txt.txt", Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(ResData.Text.ptrStringArray[index], (object) "\t"), ResData.Text.ptrStringArray[checked (index + 1)]), (object) "\r\n")));
        }
      }
      Application.DoEvents();
    }
    if (ProjectCmn.IsUpdated[1])
    {
      MyProject.Forms.ItemEditor.ToolStripStatusLabel1.Text = "Saving " + INI.__FileName;
      CFunction.SafeDelete(INI.__FileName);
      File.AppendAllText(INI.__FileName, "// Created with Ruby - Item List Editor\r\n");
      string Left1 = (string) null;
      int num = checked (ProjectCmn.ItemCount - 1);
      int index = 0;
      while (index <= num)
      {
        if (!Information.IsNothing((object) ResData.Item[index]))
        {
          string Left2 = Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Left1, Operators.ConcatenateObject(ResData.Item[index].ver, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwID, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].szName, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwNum, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwPackMax, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemKind1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemKind2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemKind3, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemJob, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].bPermanence, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwUseable, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemSex, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwCost, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwEndurance, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nAbrasion, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nMaxRepair, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwHanded, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwFlag, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwParts, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwPartsub, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].bPartFile, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwExclusive, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwBasePartsIgnore, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemLV, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemRare, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwShopAble, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].bLog, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].bCharged, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwLinkKindBullet, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwLinkKind, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwAbilityMin, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwAbilityMax, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].eItemType, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].wItemEAtk, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwParry, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwBlockRating, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwAddSkillMin, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwAddSkillMax, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwAtkStyle, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwWeaponType, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemAtkOrder1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemAtkOrder2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemAtkOrder3, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemAtkOrder4, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].bContinuousPain, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwShellQuantity, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwRecoil, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwLoadingTime, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nAdjHitRate, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwAttackSpeed, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwDmgShift, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwAttackRange, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwProbability, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwDestParam1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwDestParam2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwDestParam3, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nAdjParamVal1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nAdjParamVal2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nAdjParamVal3, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwChgParamVal1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwChgParamVal2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwChgParamVal3, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwdestData1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwdestData2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwdestData3, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwactiveskill, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwactiveskillLv, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwactiveskillper, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReqMp, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwRepFp, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReqDisLV, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReSkill1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReSkillLevel1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReSkill2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReSkillLevel2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSkillReadyType, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSkillReady, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSkillRange, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSfxElemental, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSfxObj, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSfxObj2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSfxObj3, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSfxObj4, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSfxObj5, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwUseMotion, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwCircleTime, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSkillTime, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwExeTarget, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwUseChance, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSpellRegion, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSpellType, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReferStat1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReferStat2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReferTarget1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReferTarget2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReferValue1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReferValue2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSkillType, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].fItemResistElecricity, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].fItemResistFire, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].fItemResistWind, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].fItemResistWater, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].fItemResistEarth, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nEvildoing, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwExpertLV, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].ExpertMax, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSubDefine, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwExp, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwComboStyle, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].fFlightSpeed, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].fFlightLRAngle, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].fFlightTBAngle, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwFlightLimit, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwFFuelReMax, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwAFuelReMax, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwFuelRe, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwLimitLevel1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwReflect, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSndAttack1, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSndAttack2, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].szIcon, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwQuestID, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].szTextFile, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].szComment, (object) "\t")));
          if (INI.__Version >= 16 /*0x10*/)
            Left2 = Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Left2, Operators.ConcatenateObject(ResData.Item[index].nMinLimitLevel, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nMaxLimitLevel, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nItemGroup, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nUseLimitGroup, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nMaxDuplication, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nEffectValue, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nTargetMinEnchant, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nTargetMaxEnchant, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].bResetBind, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].nBindCondition, (object) "\t")));
          if (INI.__Version >= 17)
            Left2 = Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Left2, Operators.ConcatenateObject(ResData.Item[index].nResetBindCondition, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwHitActiveSkillId, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwHitActiveSkillLv, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwHitActiveSkillProb, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwHitActiveSkillTarget, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwDamageActiveSkillId, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwDamageActiveSkillLv, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwDamageActiveSkillProb, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwDamageActiveSkillTarget, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwEquipActiveSkillId, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwEquipActiveSkillLv, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSmelting, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwAttsmelting, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwGemsmelting, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwPierce, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwUprouse, (object) "\t")));
          if (INI.__Version >= 18)
            Left2 = Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Left2, Operators.ConcatenateObject(ResData.Item[index].bAbsoluteTime, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwItemGrade, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].bCanTrade, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwMainCategory, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwSubCategory, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].bCanHaveServerTransform, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].bCanSavePotion, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].bCanLooksChange, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].blsLooksChangeMaterial, (object) "\t")));
          if (INI.__Version >= 19)
            Left2 = Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Left2, Operators.ConcatenateObject(ResData.Item[index].dwItemUseCountLimitID, (object) "\t"))), Operators.ConcatenateObject(ResData.Item[index].dwWorldID, (object) "\t")));
          string contents = Left2 + "\r\n";
          if (index % 100 == 0)
          {
            MyProject.Forms.ItemEditor.ToolStripStatusLabel1.Text = $"Saving {INI.__FileName} ({Conversions.ToString(Math.Round((double) index / (double) ProjectCmn.ItemCount * 100.0))}%)";
            Application.DoEvents();
          }
          File.AppendAllText(INI.__FileName, contents);
          Left1 = (string) null;
        }
        checked { ++index; }
      }
      Application.DoEvents();
    }
    if (ProjectCmn.IsUpdated[2])
    {
      MyProject.Forms.ItemEditor.ToolStripStatusLabel1.Text = "Saving mdlDyna.inc";
      CFunction.SafeDelete("mdlDyna.inc");
      ulong num = checked ((ulong) (ResData.Text.ptrModelArray.Count - 1));
      ulong index = 0;
      while (index <= num)
      {
        if (Decimal.Compare(Decimal.Remainder(new Decimal(index), 100M), 0M) == 0)
        {
          MyProject.Forms.ItemEditor.ToolStripStatusLabel1.Text = $"Saving mdlDyna.inc ({Conversions.ToString(Math.Round((double) index / (double) ResData.Text.ptrModelArray.Count * 100.0))}%)";
          Application.DoEvents();
        }
        File.AppendAllText("mdlDyna.inc", Conversions.ToString(Operators.ConcatenateObject(ResData.Text.ptrModelArray[checked ((int) index)], (object) "\r\n")));
        checked { ++index; }
      }
      Application.DoEvents();
      str = (string) null;
    }
    if (ProjectCmn.IsUpdated[0] || ProjectCmn.IsUpdated[1] || ProjectCmn.IsUpdated[2] || ProjectCmn.IsUpdated[3])
    {
      int index = 0;
      do
      {
        ProjectCmn.IsUpdated[index] = false;
        checked { ++index; }
      }
      while (index <= 3);
      MyProject.Forms.ItemEditor.ToolStripStatusLabel1.Text = "Saved successfully!";
    }
    else
      MyProject.Forms.ItemEditor.ToolStripStatusLabel1.Text = "Nothing to save!";
  }

  private static void SafeDelete(string lpszFile)
  {
    if (!File.Exists(lpszFile))
      return;
    File.Delete(lpszFile);
  }

  public static void InitBindings()
  {
    MyProject.Forms.ItemEditor.NUD_ATK_MIN.DataBindings.Add("Text", (object) MyProject.Forms.ItemEditor.TB_TICKET_DURABILITY, "Text");
    MyProject.Forms.ItemEditor.TB_TICKET_DURABILITY.DataBindings.Add("Text", (object) MyProject.Forms.ItemEditor.NUD_ATK_MIN, "Text");
  }
}
