using AntlerUtilMod.Core;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace AntlerUtilMod.EntityBehaviors;
public class EntityBehaviorAntlerInfo : EntityBehavior {

    float intervalCount = 0.0f;

    EntityBehaviorAntlerGrowth? growthEBH;
    public int MaxGrowth {
        get => entity.WatchedAttributes.GetInt("maxGrowth", -99);
    }
    public string AntlerInfoText {
        get { return entity.WatchedAttributes.GetString("antlerInfoText"); }
        set { entity.WatchedAttributes.SetString("antlerInfoText", value); }
    }

    public EntityBehaviorAntlerInfo(Entity entity) : base(entity) {
    }

    public override void Initialize(EntityProperties properties, JsonObject attributes) {
        base.Initialize(properties, attributes);

        growthEBH = entity.GetBehavior<EntityBehaviorAntlerGrowth>();
        if (growthEBH == null) {
            entity.World.Logger.Error($"EntityBehaviorAntlerInfo must work with EntityBehaviorAntlerGrowth, but not found!");
            return;
        }
    }

    public override void OnGameTick(float deltaTime) {
        intervalCount += deltaTime;
        if (intervalCount > 3) {
            intervalCount = 0;

            Update();
        }
    }

    public void Update() {
        if (entity.World.Side == EnumAppSide.Client) return;

        if (!entity.Alive) {
            AntlerInfoText = "";
            return;
        }

        var infoTextSB = new StringBuilder();

        if (growthEBH != null) {
            var inv = AntlerGrowthMembers.CreatureInv(growthEBH);
            if (inv != null) {
                if (inv.Empty) {
                    var coolTimeUntilTotalHours = ForceShedProperties.GetAntlerCoolTimeUntilTotalHours(entity);
                    if (coolTimeUntilTotalHours != null && coolTimeUntilTotalHours - entity.World.Calendar.TotalHours >= 0) {
                        infoTextSB.AppendLine($"Antlers were shed manually. Wait until next season.");
                    }
                    else {
                        infoTextSB.AppendLine($"No antlers yet. Wait until the proper season.");
                    }
                }
                else {
                    var isMaxText = GetIsMaxText();
                    infoTextSB.AppendLine(isMaxText);
                }
            }
        }

        AntlerInfoText = infoTextSB.ToString().Trim();
    }

    string GetIsMaxText() {
        var somethingWrong = "Couldn't determine if they're fully grown.";
        if (growthEBH == null) return somethingWrong;
        var variants = AntlerGrowthMembers.Variants(growthEBH);
        var inv = AntlerGrowthMembers.CreatureInv(growthEBH);
        var maxGrowth = MaxGrowth;
        if (maxGrowth < 0 || !(maxGrowth < variants.Length)) return somethingWrong;
        var fullyGrownItem = variants[maxGrowth];
        if (fullyGrownItem == null) return somethingWrong;
        if (inv[0].Empty) return somethingWrong;
        if (inv[0].Itemstack.Item == fullyGrownItem) {
            return "Antlers are fully grown!";
        }
        else {
            return "Antlers are growing.";
        }
    }

    public override void GetInfoText(StringBuilder infotext) {
        var infoText = AntlerInfoText;
        if (infoText == null || infoText == "") return;
        infotext.AppendLine(infoText);
    }

    public override string PropertyName() {
        return "antlerutilmod.antlerinfo";
    }
}
public static class AntlerGrowthMembers {
    public static readonly AccessTools.FieldRef<EntityBehaviorAntlerGrowth, InventoryGeneric> CreatureInv
        = AccessTools.FieldRefAccess<EntityBehaviorAntlerGrowth, InventoryGeneric>("creatureInv");
    public static readonly AccessTools.FieldRef<EntityBehaviorAntlerGrowth, Item[]> Variants
        = AccessTools.FieldRefAccess<EntityBehaviorAntlerGrowth, Item[]>("variants");
    public static readonly AccessTools.FieldRef<EntityBehaviorAntlerGrowth, float> BeginGrowMonth
        = AccessTools.FieldRefAccess<EntityBehaviorAntlerGrowth, float>("beginGrowMonth");
    public static readonly AccessTools.FieldRef<EntityBehaviorAntlerGrowth, float> GrowDurationMonths
        = AccessTools.FieldRefAccess<EntityBehaviorAntlerGrowth, float>("growDurationMonths");
    public static readonly AccessTools.FieldRef<EntityBehaviorAntlerGrowth, float> GrownDurationMonths
        = AccessTools.FieldRefAccess<EntityBehaviorAntlerGrowth, float>("grownDurationMonths");
    public static readonly AccessTools.FieldRef<EntityBehaviorAntlerGrowth, float> ShedDurationMonths
        = AccessTools.FieldRefAccess<EntityBehaviorAntlerGrowth, float>("shedDurationMonths");
    public static readonly AccessTools.FieldRef<EntityBehaviorAntlerGrowth, bool> NoItemDrop
        = AccessTools.FieldRefAccess<EntityBehaviorAntlerGrowth, bool>("noItemDrop");


    public static readonly Action<EntityBehaviorAntlerGrowth, double> LastShedTotalDaysSetter
        = AccessTools.MethodDelegate<Action<EntityBehaviorAntlerGrowth, double>>(AccessTools.PropertySetter(typeof(EntityBehaviorAntlerGrowth), "LastShedTotalDays"));
    public static readonly Action<EntityBehaviorAntlerGrowth, ItemStack> SetCreatureItemStack
        = AccessTools.MethodDelegate<Action<EntityBehaviorAntlerGrowth, ItemStack>>(AccessTools.Method(typeof(EntityBehaviorAntlerGrowth), "SetCreatureItemStack"));
}

