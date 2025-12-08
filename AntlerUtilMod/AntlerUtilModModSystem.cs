using AntlerUtilMod.EntityBehaviors;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;

namespace AntlerUtilMod {
    public class AntlerUtilModModSystem : ModSystem {

        // Called on server and client
        // Useful for registering block/entity classes on both sides
        public override void Start(ICoreAPI api) {
            api.RegisterEntityBehaviorClass("antlerinfo", typeof(EntityBehaviorAntlerInfo));
        }

        public override void StartServerSide(ICoreServerAPI api) {
            api.Logger.Notification("Hello from template mod server side: " + Lang.Get("antlerutilmod:hello"));
        }

        public override void StartClientSide(ICoreClientAPI api) {
            api.Logger.Notification("Hello from template mod client side: " + Lang.Get("antlerutilmod:hello"));
        }

    }
}
