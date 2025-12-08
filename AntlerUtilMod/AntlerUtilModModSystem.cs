using AntlerUtilMod.EntityBehaviors;
using AntlerUtilMod.Items;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;

namespace AntlerUtilMod {
    public class AntlerUtilModModSystem : ModSystem {
        public static string? ModID { get; private set; }

        // Called on server and client
        // Useful for registering block/entity classes on both sides
        public override void Start(ICoreAPI api) {
            ModID = Mod.Info.ModID;
            api.RegisterItemClass(ModID + "." + nameof(ItemAntlerHammer), typeof(ItemAntlerHammer));
            api.RegisterEntityBehaviorClass(ModID + "." + "antlerinfo", typeof(EntityBehaviorAntlerInfo));
        }

        public override void StartServerSide(ICoreServerAPI api) {
        }

        public override void StartClientSide(ICoreClientAPI api) {
        }

    }
}
