using AntlerUtilMod.Core;
using AntlerUtilMod.EntityBehaviors;
using AntlerUtilMod.Items;
using HarmonyLib;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;

namespace AntlerUtilMod {
    public class AntlerUtilModModSystem : ModSystem {
        public static string? ModID { get; private set; }

        Harmony? harmony;

        // Called on server and client
        // Useful for registering block/entity classes on both sides
        public override void Start(ICoreAPI api) {
            ModID = Mod.Info.ModID;
            api.RegisterItemClass(ModID + "." + nameof(ItemAntlerHammer), typeof(ItemAntlerHammer));
            api.RegisterEntityBehaviorClass(ModID + "." + "antlerinfo", typeof(EntityBehaviorAntlerInfo));

            if (!Harmony.HasAnyPatches(ModID)) {
                harmony = new Harmony(ModID);
                harmony.PatchAll();
            }
        }

        public override void StartServerSide(ICoreServerAPI api) {
            var rootCommand = api.ChatCommands
                .Create("antlerutil")
                .RequiresPlayer()
                .RequiresPrivilege(Privilege.chat);

            var subCommand1 = rootCommand
                .BeginSubCommand("test-cool-time")
                .HandleWith(args => {
                    var entitySel = args.Caller.Player?.CurrentEntitySelection;
                    if (entitySel == null) {
                        return TextCommandResult.Error($"You must target an entity");
                    }
                    var coolTimeUntilTotalHoursOrNull = ForceShedProperties.GetAntlerCoolTimeUntilTotalHours(entitySel.Entity);
                    if (coolTimeUntilTotalHoursOrNull == null) {
                        return TextCommandResult.Success($"No cool time found");
                    }
                    var coolTimeUntilTotalHours = coolTimeUntilTotalHoursOrNull.Value;
                    var cal = entitySel.Entity.World.Calendar;

                    var coolTimeHours = coolTimeUntilTotalHours - cal.TotalHours;

                    if (coolTimeHours < 0) {
                        return TextCommandResult.Success($"Antler cool time is already expired");
                    }

                    var coolTimeDays = coolTimeHours / cal.HoursPerDay;

                    var coolTimeMonths = coolTimeDays / cal.DaysPerMonth;

                    return TextCommandResult.Success($"After {coolTimeHours:F2} hours (= {coolTimeDays:F2} days = {coolTimeMonths:F2} months) antler cooltime will expire");
                });
        }

        public override void StartClientSide(ICoreClientAPI api) {
        }

        public override void Dispose() {
            base.Dispose();
            harmony?.UnpatchAll(ModID);
        }

    }
}
