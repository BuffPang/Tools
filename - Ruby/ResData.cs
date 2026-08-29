using Microsoft.VisualBasic.CompilerServices;
using System.Collections;

#nullable disable
namespace Ruby___Item_Editor;

[StandardModule]
internal sealed class ResData
{
  private const int MAX_ITEM = 10240;
  private const int MAX_STRING = 40000;
  private const int MAX_TICKET = 100;
  public static ResData.xTicket[] Ticket = new ResData.xTicket[101];
  public static ResData.xItem[] Item = new ResData.xItem[10241];
  public static ResData.xText Text;

  public struct xItem
  {
    public object ver;
    public object dwID;
    public object dwID_Number;
    public object szName;
    public object dwNum;
    public object dwPackMax;
    public object dwItemKind1;
    public object dwItemKind2;
    public object dwItemKind3;
    public object dwItemJob;
    public object bPermanence;
    public object dwUseable;
    public object dwItemSex;
    public object dwCost;
    public object dwEndurance;
    public object nAbrasion;
    public object nMaxRepair;
    public object dwHanded;
    public object dwFlag;
    public object dwParts;
    public object dwPartsub;
    public object bPartFile;
    public object dwExclusive;
    public object dwBasePartsIgnore;
    public object dwItemLV;
    public object dwItemRare;
    public object dwShopAble;
    public object bLog;
    public object bCharged;
    public object dwLinkKindBullet;
    public object dwLinkKind;
    public object dwAbilityMin;
    public object dwAbilityMax;
    public object eItemType;
    public object wItemEAtk;
    public object dwParry;
    public object dwBlockRating;
    public object dwAddSkillMin;
    public object dwAddSkillMax;
    public object dwAtkStyle;
    public object dwWeaponType;
    public object dwItemAtkOrder1;
    public object dwItemAtkOrder2;
    public object dwItemAtkOrder3;
    public object dwItemAtkOrder4;
    public object bContinuousPain;
    public object dwShellQuantity;
    public object dwRecoil;
    public object dwLoadingTime;
    public object nAdjHitRate;
    public object dwAttackSpeed;
    public object dwDmgShift;
    public object dwAttackRange;
    public object dwProbability;
    public object dwDestParam1;
    public object dwDestParam2;
    public object dwDestParam3;
    public object nAdjParamVal1;
    public object nAdjParamVal2;
    public object nAdjParamVal3;
    public object dwChgParamVal1;
    public object dwChgParamVal2;
    public object dwChgParamVal3;
    public object dwdestData1;
    public object dwdestData2;
    public object dwdestData3;
    public object dwactiveskill;
    public object dwactiveskillLv;
    public object dwactiveskillper;
    public object dwReqMp;
    public object dwRepFp;
    public object dwReqDisLV;
    public object dwReSkill1;
    public object dwReSkillLevel1;
    public object dwReSkill2;
    public object dwReSkillLevel2;
    public object dwSkillReadyType;
    public object dwSkillReady;
    public object dwSkillRange;
    public object dwSfxElemental;
    public object dwSfxObj;
    public object dwSfxObj2;
    public object dwSfxObj3;
    public object dwSfxObj4;
    public object dwSfxObj5;
    public object dwUseMotion;
    public object dwCircleTime;
    public object dwSkillTime;
    public object dwExeTarget;
    public object dwUseChance;
    public object dwSpellRegion;
    public object dwSpellType;
    public object dwReferStat1;
    public object dwReferStat2;
    public object dwReferTarget1;
    public object dwReferTarget2;
    public object dwReferValue1;
    public object dwReferValue2;
    public object dwSkillType;
    public object fItemResistElecricity;
    public object fItemResistFire;
    public object fItemResistWind;
    public object fItemResistWater;
    public object fItemResistEarth;
    public object nEvildoing;
    public object dwExpertLV;
    public object ExpertMax;
    public object dwSubDefine;
    public object dwExp;
    public object dwComboStyle;
    public object fFlightSpeed;
    public object fFlightLRAngle;
    public object fFlightTBAngle;
    public object dwFlightLimit;
    public object dwFFuelReMax;
    public object dwAFuelReMax;
    public object dwFuelRe;
    public object dwLimitLevel1;
    public object dwReflect;
    public object dwSndAttack1;
    public object dwSndAttack2;
    public object szIcon;
    public object dwQuestID;
    public object szTextFile;
    public object szComment;
    public object nMinLimitLevel;
    public object nMaxLimitLevel;
    public object nItemGroup;
    public object nUseLimitGroup;
    public object nMaxDuplication;
    public object nEffectValue;
    public object nTargetMinEnchant;
    public object nTargetMaxEnchant;
    public object bResetBind;
    public object nBindCondition;
    public object nResetBindCondition;
    public object dwHitActiveSkillId;
    public object dwHitActiveSkillLv;
    public object dwHitActiveSkillProb;
    public object dwHitActiveSkillTarget;
    public object dwDamageActiveSkillId;
    public object dwDamageActiveSkillLv;
    public object dwDamageActiveSkillProb;
    public object dwDamageActiveSkillTarget;
    public object dwEquipActiveSkillId;
    public object dwEquipActiveSkillLv;
    public object dwSmelting;
    public object dwAttsmelting;
    public object dwGemsmelting;
    public object dwPierce;
    public object dwUprouse;
    public object bAbsoluteTime;
    public object dwItemGrade;
    public object bCanTrade;
    public object dwMainCategory;
    public object dwSubCategory;
    public object bCanHaveServerTransform;
    public object bCanSavePotion;
    public object bCanLooksChange;
    public object blsLooksChangeMaterial;
    public object dwItemUseCountLimitID;
    public object dwWorldID;
  }

  public struct xTicket
  {
    public object dwID;
    public object dwMapString;
    public object dwMapID;
    public object posX;
    public object posY;
    public object posZ;
  }

  public struct xText
  {
    public ArrayList ptrItemKindArray;
    public ArrayList ptrStringArray;
    public ArrayList ptrModelArray;
    public ArrayList ptrMapArray;
    public ArrayList ptrJobArray;
    public ArrayList ptrDstArray;
    public ArrayList ptrIdArray;
  }

  public struct xModel
  {
    public object m_dwType;
    public object m_dwIndex;
    public object m_szName;
    public object m_nMax;
    public object m_apszMotion;
    public object m_dwModelType;
    public object m_szPart;
    public object m_fScale;
    public object m_pTexture;
    public object m_nTextureEx;
    public object m_bMarkm;
    public object m_bFly;
    public object m_dwDistant;
    public object m_bPick;
    public object m_bUsed;
    public object m_bTrans;
    public object m_bShadow;
    public object m_bReserved;
    public object m_bRenderFlag;
  }
}
