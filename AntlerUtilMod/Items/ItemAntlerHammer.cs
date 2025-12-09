using AntlerUtilMod.Core;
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

        if (bh == null || byEntity is not EntityPlayer player) {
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

        var wasShed = ForceShedController.ForceShed(bh, entitySel.Entity);

        if (wasShed) {
            api.World.PlaySoundFor("sounds/player/destruct", player.Player, randomizePitch: false);
        }
    }


}
