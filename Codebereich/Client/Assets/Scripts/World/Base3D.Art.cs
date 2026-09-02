using UnityEngine;

namespace GustavosGame.Client
{
    public partial class Base3D
    {
        bool TryBuildBaseSprite(Transform root, int tier)
        {
            var sprite = ApocalypseArt.Character(VisualAssetRules.BaseExteriorPath(tier,
                Mathf.RoundToInt(root.position.x), Mathf.RoundToInt(root.position.z)));
            if (sprite == null) sprite = ApocalypseArt.Character(VisualAssetRules.EnemyPath(tier, true));
            if (sprite == null) return false;
            // The baked base includes its own chipped hardstanding and alpha
            // edge. A second square platform exposes an artificial plinth.
            var child = new GameObject("BaseExteriorSprite"); child.transform.SetParent(root, false);
            child.transform.localPosition = new Vector3(0f, .08f, 0f);
            child.transform.localRotation = Quaternion.Euler(VisualAssetRules.Pitch, VisualAssetRules.FixedYaw, 0f);
            var renderer = child.AddComponent<SpriteRenderer>(); renderer.sprite = sprite;
            var forward = Quaternion.Euler(VisualAssetRules.Pitch, VisualAssetRules.FixedYaw, 0f) * Vector3.forward;
            renderer.sortingOrder = Mathf.RoundToInt(-Vector3.Dot(child.position, forward) * 50f);
            return true;
        }

        static void ApplyTextureToObject(GameObject target, Texture2D texture)
        {
            if (texture == null) return;
            var renderer = target.GetComponent<Renderer>();
            if (renderer == null) return;
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.mainTexture = texture; material.color = Color.white;
            renderer.sharedMaterial = material;
        }

        bool TryBuildZombieSprite(Transform root, int tier)
        {
            var sprite = ApocalypseArt.Character(VisualAssetRules.EnemyPath(tier, false));
            if (sprite == null) return false;
            var patch = Kid(root, new Vector3(0f, .02f, 0f), new Vector3(3.2f, .04f, 3.2f), Hex("34372e"), PrimitiveType.Cube);
            var texture = ApocalypseArt.Terrain("ContaminatedSoil");
            if (texture != null) ApplyTex(patch, texture, .8f, .8f);
            var art = new GameObject("Zombie_T" + VisualAssetRules.ClampTier(tier));
            art.transform.SetParent(root, false);
            art.transform.localPosition = new Vector3(0f, .07f, 0f);
            art.transform.rotation = IsoFacing;
            var renderer = art.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            var forward = Quaternion.Euler(VisualAssetRules.Pitch, VisualAssetRules.FixedYaw, 0f) * Vector3.forward;
            renderer.sortingOrder = Mathf.RoundToInt(-Vector3.Dot(art.transform.position, forward) * 50f);
            return true;
        }
    }
}
