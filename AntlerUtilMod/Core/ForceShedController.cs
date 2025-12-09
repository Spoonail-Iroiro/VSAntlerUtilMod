using System.Collections.Generic;
using System.Linq;
using AntlerUtilMod.EntityBehaviors;
using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace AntlerUtilMod.Core;
public static class ForceShedProperties {
    public static double? GetAntlerCoolTimeUntilTotalHours(Entity entity) {
        var coolTimeUntilTotalHoursOrNull = entity.WatchedAttributes.TryGetDouble("AntlerCoolTimeUntilTotalHours");
        return coolTimeUntilTotalHoursOrNull;
    }

    public static void SetAntlerCoolTimeUntilTotalHours(Entity entity, double coolTime) {
        entity.WatchedAttributes.SetDouble("AntlerCoolTimeUntilTotalHours", coolTime);
    }

    public static void RemoveAntlerCoolTimeUntilTotalHours(Entity entity) {
        entity.WatchedAttributes.RemoveAttribute("AntlerCoolTimeUntilTotalHours");
    }
}

public class ForceShedController {
    public static bool ForceShed(EntityBehaviorAntlerGrowth ebh, Entity entity) {
        var creatureInv = AntlerGrowthMembers.CreatureInv(ebh);
        var noItemDrop = AntlerGrowthMembers.NoItemDrop(ebh);
        if (noItemDrop) return false;
        if (!creatureInv[0].Empty) {
            entity.World.SpawnItemEntity(creatureInv[0].Itemstack, entity.Pos.XYZ);
            var coolTimeUntil = CalcAntlerCoolTimeUntilTotalHours(AntlerGrowthMembers.BeginGrowMonth(ebh), entity);
            ForceShedProperties.SetAntlerCoolTimeUntilTotalHours(entity, coolTimeUntil);
            AntlerGrowthMembers.LastShedTotalDaysSetter(ebh, entity.World.Calendar.TotalDays);
            AntlerGrowthMembers.SetCreatureItemStack(ebh, null!);
            return true;
        }
        return false;
    }

    public static double CalcAntlerCoolTimeUntilTotalHours(double beginGrowMonth, Entity entity) {
        var cal = entity.World.Calendar;
        var hemi = cal.GetHemisphere(entity.Pos.AsBlockPos);

        var currentTotalMonths = cal.TotalDays / cal.DaysPerMonth;
        double startOfYearTotalMonths = 12.0 * (int)(cal.TotalDays / cal.DaysPerYear);

        var totalMonths = CalcAntlerCoolTimeUntilTotalMonths(beginGrowMonth, hemi, currentTotalMonths, startOfYearTotalMonths);

        return totalMonths * cal.HoursPerDay * cal.DaysPerMonth;
    }

    // No GameCalendar dependant
    public static double CalcAntlerCoolTimeUntilTotalMonths(double beginGrowMonth, EnumHemisphere hemi, double currentTotalMonths, double startOfYearTotalMonths) {
        double monthsPerYear = 12.0;

        double calcedBeginGrowMonth = beginGrowMonth;
        if (hemi == EnumHemisphere.South) calcedBeginGrowMonth += 6;
        if (calcedBeginGrowMonth >= 12) calcedBeginGrowMonth -= 12;

        var beginGrowMonthThisYear = startOfYearTotalMonths + calcedBeginGrowMonth;
        // Next beginGrowMonth (for example, August) is this August if it's before August. If August (1st) is over now, it's August in the next year.
        var nextBeginGrowMonth = (currentTotalMonths < beginGrowMonthThisYear ? beginGrowMonthThisYear : (beginGrowMonthThisYear + monthsPerYear));

        return nextBeginGrowMonth;
    }

    public static double GetMaxAntlerCoolTimeTotalHours(IGameCalendar calendar) {
        // 1 year
        return 12.0 * calendar.DaysPerMonth * calendar.HoursPerDay;
    }

    //public static double GetNextShedTotalMonths(AntlerParams antlerParams, EnumHemisphere hemi, double totalMonths, double startYear) {
    //    double calcedBeginGrowMonth = antlerParams.beginGrowMonth;
    //    if (hemi == EnumHemisphere.South) calcedBeginGrowMonth += 6;
    //    if (calcedBeginGrowMonth >= 12) calcedBeginGrowMonth -= 12;

    //    double midGrowthPoint = calcedBeginGrowMonth + antlerParams.growDurationMonths / 2;

    //    double distanceToMidGrowth = GameMath.CyclicValueDistance(startYear * 12 + midGrowthPoint, totalMonths, 12);

    //    if (distanceToMidGrowth < -antlerParams.growDurationMonths / 2) distanceToMidGrowth += 12;

    //    var distanceToNextShedPoint = antlerParams.growDurationMonths / 2.0 + antlerParams.fullyGrownDurationMonths + antlerParams.shedDurationMonths - distanceToMidGrowth;

    //    return distanceToNextShedPoint;


    //    //if (distanceToMidGrowth > growDurationMonths / 2 + grownDurationMonths + shedDurationMonths) return -1;
    //}

    //public record class AntlerParams(
    //    double beginGrowMonth,
    //    double growDurationMonths,
    //    double fullyGrownDurationMonths,
    //    double shedDurationMonths
    //);
}
