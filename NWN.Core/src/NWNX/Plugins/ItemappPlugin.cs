using static NWN.Core.NWScript;

namespace NWN.Core.NWNX
{
  [NWNXPlugin(NWNX_ItemAppearance)]
  public class ItemappPlugin
  {
    /// @addtogroup itemappearance ItemAppearance
    /// Lists the appearances an item can take, with rules to leave some out.
    /// @{
    /// @file nwnx_itemapp.nss
    public const string NWNX_ItemAppearance = "NWNX_ItemAppearance";

    ///&lt; @private
    /// A random weapon appearance: model * 10 + color for each part, -1 if none was found.
    /// Build the appearance lists from the icons in the module and haks, and clear all rules.
    /// @remark Call once on module load, before adding rules.
    public static void CacheAppearances()
    {
      NWNXCall(NWNX_ItemAppearance, "CacheAppearances");
    }

    /// Leave out the appearances matching every given range.
    /// @remark A range is &quot;*&quot; (any), or a comma separated list of &quot;n&quot;, &quot;n-m&quot;, &quot;-m&quot; (up to m) and &quot;n-&quot; (n and up).
    /// @remark Simple items (rings, shields, cloaks, helmets) only use sBot, matched against the model number. A rule
    /// for one of them with any other range is ignored, with a warning in the log.
    /// Weapons match sBot, sMid and sTop against the model and sBotC, sMidC and sTopC against the color.
    /// <param name="nBaseItem">The BASE_ITEM_* the rule is for (it applies to every base item of the same item class).</param>
    /// <param name="sBot">Bottom model range (the model number for simple items).</param>
    /// <param name="sMid">Middle model range.</param>
    /// <param name="sTop">Top model range.</param>
    /// <param name="sBotC">Bottom color range.</param>
    /// <param name="sMidC">Middle color range.</param>
    /// <param name="sTopC">Top color range.</param>
    public static void BlacklistAppearance(int nBaseItem, string sBot = "*", string sMid = "*", string sTop = "*", string sBotC = "*", string sMidC = "*", string sTopC = "*")
    {
      NWNXPushString(sTopC);
      NWNXPushString(sMidC);
      NWNXPushString(sBotC);
      NWNXPushString(sTop);
      NWNXPushString(sMid);
      NWNXPushString(sBot);
      NWNXPushInt(nBaseItem);
      NWNXCall(NWNX_ItemAppearance, "BlacklistAppearance");
    }

    /// The weapon models in sModels may only be used on all three parts together.
    /// <param name="nBaseItem">The BASE_ITEM_* the rule is for.</param>
    /// <param name="sModels">A range, as in NWNX_ItemAppearance_BlacklistAppearance().</param>
    public static void SyncAppearance(int nBaseItem, string sModels)
    {
      NWNXPushString(sModels);
      NWNXPushInt(nBaseItem);
      NWNXCall(NWNX_ItemAppearance, "SyncAppearance");
    }

    /// A random appearance for one part of an item, allowed with its other parts as they are.
    /// @remark A single part never lands on a synced model, since the other parts would no longer match. Use
    /// NWNX_ItemAppearance_GetRandomWeaponAppearance() or NWNX_ItemAppearance_GetNextWeaponAppearance() for those.
    /// <param name="oItem">The item.</param>
    /// <param name="nPart">For weapons, ITEM_APPR_WEAPON_MODEL_*. Ignored for simple items.</param>
    /// <returns>The model number for simple items, model * 10 + color for weapons, -1 if there is none.</returns>
    public static int GetRandomAppearance(uint oItem, int nPart = 0)
    {
      NWNXPushInt(nPart);
      NWNXPushObject(oItem);
      NWNXCall(NWNX_ItemAppearance, "GetRandomAppearance");
      return NWNXPopInt();
    }

    /// A random appearance for all three parts of a weapon.
    /// @remark A synced model picked for the bottom is used for all three parts. The models are picked evenly, not
    /// the model and color together, so a model with many colors isn&apos;t favored. Only returns -1 if no weapon is allowed.
    /// <param name="oItem">The weapon.</param>
    /// <returns>The appearance; all parts are -1 if none was found.</returns>
    public static Weapon GetRandomWeaponAppearance(uint oItem)
    {
      Weapon weapon = default;
      NWNXPushObject(oItem);
      NWNXCall(NWNX_ItemAppearance, "GetRandomWeaponAppearance");
      weapon.nTop = NWNXPopInt();
      weapon.nMiddle = NWNXPopInt();
      weapon.nBottom = NWNXPopInt();
      return weapon;
    }

    /// The next allowed appearance for all three parts of a weapon, by bottom model, wrapping around.
    /// @remark The middle and top parts stay as they are if the rules allow it. Otherwise they take the new bottom model
    /// (all three parts do for a synced model), or failing that the first model that isn&apos;t synced. The current color
    /// is kept where the new model has it.
    /// <param name="oItem">The weapon.</param>
    /// <returns>The appearance, the current one if it is the only one allowed; all parts are -1 if none is.</returns>
    public static Weapon GetNextWeaponAppearance(uint oItem)
    {
      Weapon weapon = default;
      NWNXPushObject(oItem);
      NWNXCall(NWNX_ItemAppearance, "GetNextWeaponAppearance");
      weapon.nTop = NWNXPopInt();
      weapon.nMiddle = NWNXPopInt();
      weapon.nBottom = NWNXPopInt();
      return weapon;
    }

    /// The previous allowed appearance for all three parts of a weapon, by bottom model, wrapping around.
    /// <param name="oItem">The weapon.</param>
    /// <returns>As NWNX_ItemAppearance_GetNextWeaponAppearance(), for the previous model.</returns>
    public static Weapon GetPreviousWeaponAppearance(uint oItem)
    {
      Weapon weapon = default;
      NWNXPushObject(oItem);
      NWNXCall(NWNX_ItemAppearance, "GetPreviousWeaponAppearance");
      weapon.nTop = NWNXPopInt();
      weapon.nMiddle = NWNXPopInt();
      weapon.nBottom = NWNXPopInt();
      return weapon;
    }

    /// The next allowed appearance for one part of an item, wrapping around.
    /// <param name="oItem">The item.</param>
    /// <param name="nPart">For weapons, ITEM_APPR_WEAPON_MODEL_*. Ignored for simple items.</param>
    /// <returns>The model number for simple items. For weapons, model * 10 + color of the next model, keeping the</returns>
    /// current color if the model has it. The current appearance if it is the only one allowed, -1 if none is.
    public static int GetNextAppearance(uint oItem, int nPart = 0)
    {
      NWNXPushInt(nPart);
      NWNXPushObject(oItem);
      NWNXCall(NWNX_ItemAppearance, "GetNextAppearance");
      return NWNXPopInt();
    }

    /// The previous allowed appearance for one part of an item, wrapping around.
    /// <param name="oItem">The item.</param>
    /// <param name="nPart">For weapons, ITEM_APPR_WEAPON_MODEL_*. Ignored for simple items.</param>
    /// <returns>As NWNX_ItemAppearance_GetNextAppearance(), for the previous model.</returns>
    public static int GetPreviousAppearance(uint oItem, int nPart = 0)
    {
      NWNXPushInt(nPart);
      NWNXPushObject(oItem);
      NWNXCall(NWNX_ItemAppearance, "GetPreviousAppearance");
      return NWNXPopInt();
    }

    /// The next allowed color of one weapon part&apos;s current model, wrapping around.
    /// <param name="oItem">The item.</param>
    /// <param name="nPart">ITEM_APPR_WEAPON_COLOR_*.</param>
    /// <returns>The color (0-9), -1 if none is allowed. Simple items return the next appearance.</returns>
    public static int GetNextColor(uint oItem, int nPart = 0)
    {
      NWNXPushInt(nPart);
      NWNXPushObject(oItem);
      NWNXCall(NWNX_ItemAppearance, "GetNextColor");
      return NWNXPopInt();
    }

    /// The previous allowed color of one weapon part&apos;s current model, wrapping around.
    /// <param name="oItem">The item.</param>
    /// <param name="nPart">ITEM_APPR_WEAPON_COLOR_*.</param>
    /// <returns>The color (0-9), -1 if none is allowed. Simple items return the previous appearance.</returns>
    public static int GetPreviousColor(uint oItem, int nPart = 0)
    {
      NWNXPushInt(nPart);
      NWNXPushObject(oItem);
      NWNXCall(NWNX_ItemAppearance, "GetPreviousColor");
      return NWNXPopInt();
    }

    // @}
  }

  public struct Weapon
  {
    public int nBottom;
    public int nMiddle;
    public int nTop;
  }
}
