using AntlerUtilMod.Core;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.GameContent;
using Vintagestory.API.Common.Entities;

namespace AntlerUtilMod.Patches;

[HarmonyPatch(typeof(EntityBehaviorAntlerGrowth), "updateAntlerStateYearly")]
public class Patcher1 {
    public static bool Prefix(Entity ___entity) {
        var currentTotalHours = ___entity.World.Calendar.TotalHours;
        var coolTimeUntilOrNull = ForceShedProperties.GetAntlerCoolTimeUntilTotalHours(___entity);

        if (coolTimeUntilOrNull == null) return true;

        var coolTime = coolTimeUntilOrNull.Value - currentTotalHours;

        var maxCoolTime = ForceShedController.GetMaxAntlerCoolTimeTotalHours(___entity.World.Calendar);

        if (coolTime > maxCoolTime) {
            // Something strange happened, like DaysPerMonths changed during a run, or entity migrated from another world by worldedit 
            ForceShedProperties.RemoveAntlerCoolTimeUntilTotalHours(___entity);
        }
        else if (coolTime >= 0) {
            return false;
        }
        else {
            // Cool time expired
            ForceShedProperties.RemoveAntlerCoolTimeUntilTotalHours(___entity);
        }

        return true;
    }
}
