using TUNING;
using UnityEngine;

namespace IsolationLockMod
{
    public sealed class IsolationLockConfig : IBuildingConfig
    {
        public const string Id = "IsolationLockBuilding";
        public const string Anim = "isolockx_kanim";
        public const string FilterLayer = "ISOLATIONLOCK";

        public override BuildingDef CreateBuildingDef()
        {
            BuildingDef def = BuildingTemplates.CreateBuildingDef(
                Id,
                1,
                1,
                Anim,
                10,
                0f,
                new[] { 1f },
                MATERIALS.ANY_BUILDABLE,
                9999f,
                BuildLocationRule.Anywhere,
                BUILDINGS.DECOR.NONE,
                NOISE_POLLUTION.NONE);

            def.ObjectLayer = ObjectLayer.FillPlacer;
            def.SceneLayer = Grid.SceneLayer.BuildingFront;
            def.DragBuild = true;
            def.ContinuouslyCheckFoundation = false;
            def.Floodable = false;
            def.Overheatable = false;
            def.Repairable = false;
            def.Disinfectable = false;
            def.Entombable = false;
            def.Invincible = true;
            def.Breakable = false;
            def.PlayConstructionSounds = false;
            def.AudioCategory = "Metal";
            def.AudioSize = "small";
            return def;
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefabTag)
        {
            GeneratedBuildings.MakeBuildingAlwaysOperational(go);
            go.AddOrGet<IsolationLockComponent>();

            AnimTileable tileable = go.AddOrGet<AnimTileable>();
            tileable.objectLayer = ObjectLayer.FillPlacer;

            Deconstructable deconstructable = go.GetComponent<Deconstructable>();
            if (deconstructable != null)
                Object.DestroyImmediate(deconstructable);

            Reconstructable reconstructable = go.GetComponent<Reconstructable>();
            if (reconstructable != null)
                Object.DestroyImmediate(reconstructable);

            go.AddOrGet<InstantIsolationLockDeconstructable>();
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
            KSelectable selectable = go.GetComponent<KSelectable>();
            if (selectable != null)
                selectable.IsSelectable = false;
        }
    }
}
