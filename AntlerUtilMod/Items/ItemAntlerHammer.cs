using AntlerUtilMod.EntityBehaviors;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace AntlerUtilMod.Items;
public class ItemAntlerHammer : Item {
    public override void OnHeldInteractStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, bool firstEvent, ref EnumHandHandling handling) {
        var bh = entitySel?.Entity.GetBehavior<EntityBehaviorAntlerGrowth>();

        if (bh == null) {
            base.OnHeldInteractStart(slot, byEntity, blockSel, entitySel, firstEvent, ref handling);
            return;
        }

        handling = EnumHandHandling.PreventDefault;
        api.Logger.Event($"Knocking with an antler hammer!:{entitySel!.Entity}");

        if (api.Side.IsClient()) return;

        var beginGrowMonth = AntlerGrowthMembers.BeginGrowMonth(bh);

        // if beginGrowMonth < 0, the antlers won't shed (they're horns)
        if (beginGrowMonth < 0) {
            return;
        }

        ForceShed(bh, entitySel.Entity);
    }

    public void ForceShed(EntityBehaviorAntlerGrowth ebh, Entity entity) {
        var creatureInv = AntlerGrowthMembers.CreatureInv(ebh);
        var noItemDrop = AntlerGrowthMembers.NoItemDrop(ebh);
        if (!creatureInv[0].Empty) {
            if (!noItemDrop) entity.World.SpawnItemEntity(creatureInv[0].Itemstack, entity.Pos.XYZ);
            AntlerGrowthMembers.SetCreatureItemStack(ebh, null!);
            AntlerGrowthMembers.LastShedTotalDaysSetter(ebh, entity.World.Calendar.TotalDays);
        }
    }

    public static double GetSupressAntlerTotalMonths(AntlerParams antlerParams, EnumHemisphere hemi, double currentTotalMonths, double startOfYearTotalMonths) {
        double monthsPerYear = 12.0;

        double calcedBeginGrowMonth = antlerParams.beginGrowMonth;
        if (hemi == EnumHemisphere.South) calcedBeginGrowMonth += 6;
        if (calcedBeginGrowMonth >= 12) calcedBeginGrowMonth -= 12;

        var beginGrowMonthThisYear = startOfYearTotalMonths + calcedBeginGrowMonth;
        // Next beginGrowMonth (for example, August) is this August if it's before August. If August (1st) is over now, it's August in the next year.
        var nextBeginGrowMonth = (currentTotalMonths < beginGrowMonthThisYear ? beginGrowMonthThisYear : (beginGrowMonthThisYear + monthsPerYear));

        return nextBeginGrowMonth;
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

    public record class AntlerParams(
        double beginGrowMonth,
        double growDurationMonths,
        double fullyGrownDurationMonths,
        double shedDurationMonths
    );
}
