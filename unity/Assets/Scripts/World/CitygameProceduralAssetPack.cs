using System;
using UnityEngine;

namespace Citygame.World
{
    /// <summary>
    /// Original, lightweight Unity-generated prop library. These are usable
    /// fallback assets when a matching imported GLB is unavailable; they are
    /// not represented as scanned or photorealistic source models.
    /// </summary>
    public static class CitygameProceduralAssetPack
    {
        private static readonly System.Collections.Generic.Dictionary<string, Material> MaterialCache =
            new System.Collections.Generic.Dictionary<string, Material>();

        private static Material Make(Color color, bool metallic = false)
        {
            string key = ColorUtility.ToHtmlStringRGBA(color) + (metallic ? "_metal" : "_matte");
            if (MaterialCache.TryGetValue(key, out Material cached) && cached != null) return cached;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) return null;
            Material material = new Material(shader);
            material.color = color;
            if (metallic && material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.55f);
            MaterialCache[key] = material;
            return material;
        }

        private static GameObject Part(Transform root, string name, PrimitiveType type,
            Vector3 position, Vector3 scale, Material material, Vector3? rotation = null)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = name;
            item.transform.SetParent(root, false);
            item.transform.localPosition = position;
            item.transform.localScale = scale;
            if (rotation.HasValue) item.transform.localEulerAngles = rotation.Value;
            Renderer renderer = item.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = item.GetComponent<Collider>();
            if (collider != null) UnityEngine.Object.Destroy(collider);
            return item;
        }

        private static void Box(Transform root, string name, Vector3 p, Vector3 s, Material m)
        { Part(root, name, PrimitiveType.Cube, p, s, m); }

        private static void Cylinder(Transform root, string name, Vector3 p, Vector3 s, Material m)
        { Part(root, name, PrimitiveType.Cylinder, p, s, m); }

        private static Color OutfitColor(int index)
        {
            switch (index % 5)
            {
                case 0: return new Color(.12f, .24f, .48f);
                case 1: return new Color(.62f, .12f, .10f);
                case 2: return new Color(.10f, .38f, .22f);
                case 3: return new Color(.82f, .66f, .30f);
                default: return new Color(.78f, .78f, .72f);
            }
        }

        public static bool Build(string id, Transform root)
        {
            if (root == null || string.IsNullOrEmpty(id)) return false;
            string key = id.ToLowerInvariant();
            Material dark = Make(new Color(0.075f, 0.085f, 0.095f), true);
            Material metal = Make(new Color(0.48f, 0.51f, 0.54f), true);
            Material wood = Make(new Color(0.34f, 0.19f, 0.095f));
            Material fabric = Make(new Color(0.20f, 0.28f, 0.34f));
            Material white = Make(new Color(0.83f, 0.84f, 0.80f));
            Material glass = Make(new Color(0.12f, 0.34f, 0.43f));
            Material accent = Make(new Color(0.76f, 0.25f, 0.12f));

            switch (key)
            {
                case "prop_sofa":
                    Box(root, "Sofa base", new Vector3(0, .38f, 0), new Vector3(2.1f, .42f, .82f), fabric);
                    Box(root, "Sofa back", new Vector3(0, .85f, -.34f), new Vector3(2.1f, .72f, .18f), fabric);
                    for (int x = -1; x <= 1; x += 2)
                        Box(root, "Sofa arm", new Vector3(x * 1.02f, .63f, .02f), new Vector3(.18f, .52f, .86f), dark);
                    break;
                case "prop_bed":
                    Box(root, "Bed frame", new Vector3(0, .28f, 0), new Vector3(2.1f, .35f, 2.7f), wood);
                    Box(root, "Mattress", new Vector3(0, .52f, .05f), new Vector3(1.98f, .28f, 2.5f), white);
                    Box(root, "Headboard", new Vector3(0, .92f, -1.25f), new Vector3(2.1f, .85f, .14f), wood);
                    for (int x = -1; x <= 1; x += 2)
                        Box(root, "Pillow", new Vector3(x * .48f, .72f, -.85f), new Vector3(.78f, .16f, .48f), white);
                    break;
                case "prop_dining_table":
                case "prop_table":
                    Box(root, "Table top", new Vector3(0, .78f, 0), new Vector3(1.8f, .12f, 1.15f), wood);
                    for (int x = -1; x <= 1; x += 2)
                        for (int z = -1; z <= 1; z += 2)
                            Box(root, "Table leg", new Vector3(x * .76f, .38f, z * .46f), new Vector3(.09f, .72f, .09f), dark);
                    break;
                case "prop_chair":
                    Box(root, "Chair seat", new Vector3(0, .48f, 0), new Vector3(.62f, .12f, .62f), wood);
                    Box(root, "Chair back", new Vector3(0, .91f, -.25f), new Vector3(.62f, .78f, .1f), wood);
                    for (int x = -1; x <= 1; x += 2)
                        for (int z = -1; z <= 1; z += 2)
                            Box(root, "Chair leg", new Vector3(x * .24f, .23f, z * .24f), new Vector3(.06f, .46f, .06f), dark);
                    break;
                case "prop_fridge":
                    Box(root, "Refrigerator body", new Vector3(0, 1f, 0), new Vector3(1.05f, 2f, .82f), white);
                    Box(root, "Freezer door", new Vector3(0, 1.48f, .43f), new Vector3(.98f, .96f, .035f), glass);
                    Box(root, "Lower door", new Vector3(0, .49f, .43f), new Vector3(.98f, .96f, .035f), white);
                    Box(root, "Fridge handle", new Vector3(.37f, 1f, .48f), new Vector3(.045f, .55f, .06f), metal);
                    break;
                case "prop_stove":
                    Box(root, "Cooker body", new Vector3(0, .48f, 0), new Vector3(1.1f, .9f, .82f), white);
                    Box(root, "Cooker top", new Vector3(0, .96f, 0), new Vector3(1.16f, .08f, .88f), dark);
                    for (int x = -1; x <= 1; x += 2)
                        for (int z = -1; z <= 1; z += 2)
                            Cylinder(root, "Burner", new Vector3(x * .28f, 1.03f, z * .22f), new Vector3(.22f, .035f, .22f), metal);
                    Box(root, "Oven window", new Vector3(0, .43f, .43f), new Vector3(.68f, .38f, .035f), glass);
                    break;
                case "prop_washing_machine":
                    Box(root, "Washer body", new Vector3(0, .65f, 0), new Vector3(.9f, 1.3f, .82f), white);
                    Cylinder(root, "Washer drum", new Vector3(0, .55f, .43f), new Vector3(.52f, .08f, .52f), metal);
                    Cylinder(root, "Washer glass", new Vector3(0, .55f, .48f), new Vector3(.4f, .035f, .4f), glass);
                    break;
                case "prop_toilet":
                    Box(root, "Toilet pedestal", new Vector3(0, .25f, 0), new Vector3(.48f, .5f, .62f), white);
                    Part(root, "Toilet bowl", PrimitiveType.Cylinder, new Vector3(0, .52f, .12f), new Vector3(.62f, .18f, .72f), white);
                    Box(root, "Toilet tank", new Vector3(0, .85f, -.28f), new Vector3(.62f, .72f, .22f), white);
                    break;
                case "prop_sink":
                    Box(root, "Sink cabinet", new Vector3(0, .42f, 0), new Vector3(1.1f, .82f, .68f), wood);
                    Part(root, "Sink basin", PrimitiveType.Cylinder, new Vector3(0, .88f, 0), new Vector3(.82f, .12f, .62f), white);
                    Cylinder(root, "Tap", new Vector3(0, 1.08f, -.23f), new Vector3(.055f, .24f, .055f), metal);
                    break;
                case "prop_lamp":
                    Cylinder(root, "Lamp base", new Vector3(0, .06f, 0), new Vector3(.34f, .12f, .34f), dark);
                    Cylinder(root, "Lamp stem", new Vector3(0, .72f, 0), new Vector3(.055f, 1.25f, .055f), metal);
                    Part(root, "Lamp shade", PrimitiveType.Cylinder, new Vector3(0, 1.42f, 0), new Vector3(.48f, .34f, .48f), accent);
                    break;
                case "prop_plant":
                    Cylinder(root, "Plant pot", new Vector3(0, .22f, 0), new Vector3(.42f, .44f, .42f), wood);
                    Cylinder(root, "Plant stem", new Vector3(0, .85f, 0), new Vector3(.07f, 1.05f, .07f), dark);
                    for (int i = 0; i < 6; i++)
                    {
                        float a = i * 60f * Mathf.Deg2Rad;
                        Part(root, "Plant leaf", PrimitiveType.Sphere,
                            new Vector3(Mathf.Cos(a) * .3f, 1.05f + (i % 2) * .18f, Mathf.Sin(a) * .3f),
                            new Vector3(.24f, .42f, .12f), Make(new Color(.12f, .36f, .18f)),
                            new Vector3(0, i * 60f, 35f));
                    }
                    break;
                case "prop_atm":
                    Box(root, "ATM cabinet", new Vector3(0, 1.05f, 0), new Vector3(.9f, 2.1f, .65f), dark);
                    Box(root, "ATM screen", new Vector3(0, 1.55f, .34f), new Vector3(.58f, .42f, .035f), glass);
                    Box(root, "ATM keypad", new Vector3(0, 1.02f, .35f), new Vector3(.38f, .2f, .035f), metal);
                    Box(root, "ATM cash slot", new Vector3(0, .68f, .35f), new Vector3(.42f, .08f, .035f), accent);
                    break;
                case "prop_generator":
                    Box(root, "Generator chassis", new Vector3(0, .48f, 0), new Vector3(1.25f, .86f, .75f), accent);
                    Box(root, "Generator top", new Vector3(0, .94f, 0), new Vector3(1.3f, .08f, .8f), dark);
                    Cylinder(root, "Generator exhaust", new Vector3(.42f, 1.08f, -.18f), new Vector3(.09f, .28f, .09f), metal);
                    Box(root, "Generator vent", new Vector3(0, .5f, .39f), new Vector3(.68f, .35f, .035f), dark);
                    break;
                case "prop_ac_unit":
                    Box(root, "AC outdoor unit", new Vector3(0, .5f, 0), new Vector3(1.1f, .8f, .42f), white);
                    Cylinder(root, "AC fan grille", new Vector3(0, .5f, .23f), new Vector3(.48f, .05f, .48f), metal);
                    break;
                case "prop_streetlight":
                    Cylinder(root, "Streetlight pole", new Vector3(0, 2.3f, 0), new Vector3(.09f, 4.6f, .09f), metal);
                    Box(root, "Streetlight arm", new Vector3(.48f, 4.45f, 0), new Vector3(1f, .08f, .08f), metal);
                    Box(root, "Streetlight head", new Vector3(.92f, 4.35f, 0), new Vector3(.42f, .16f, .28f), white);
                    break;
                case "prop_traffic_light":
                    Cylinder(root, "Traffic signal pole", new Vector3(0, 2f, 0), new Vector3(.09f, 4f, .09f), metal);
                    Box(root, "Traffic signal housing", new Vector3(.2f, 3.25f, 0), new Vector3(.48f, 1.18f, .35f), dark);
                    for (int i = 0; i < 3; i++)
                        Part(root, "Traffic signal lens", PrimitiveType.Sphere,
                            new Vector3(.2f, 3.62f - i * .36f, .19f), new Vector3(.19f, .19f, .08f),
                            Make(i == 0 ? Color.red : i == 1 ? Color.yellow : Color.green));
                    break;
                case "prop_bus_stop":
                    for (int x = -1; x <= 1; x += 2)
                        Box(root, "Bus shelter post", new Vector3(x * 1.5f, 1.35f, 0), new Vector3(.12f, 2.7f, .12f), metal);
                    Box(root, "Bus shelter roof", new Vector3(0, 2.75f, 0), new Vector3(3.3f, .16f, 1.3f), accent);
                    Box(root, "Bus shelter bench", new Vector3(0, .55f, -.25f), new Vector3(2.6f, .12f, .42f), wood);
                    Box(root, "Bus shelter glass", new Vector3(0, 1.55f, -.55f), new Vector3(3f, 1.8f, .045f), glass);
                    break;
                case "prop_shop_counter":
                    Box(root, "Shop counter body", new Vector3(0, .52f, 0), new Vector3(2.4f, 1.04f, .85f), wood);
                    Box(root, "Shop counter top", new Vector3(0, 1.08f, 0), new Vector3(2.5f, .12f, .92f), dark);
                    break;
                case "prop_shelf":
                    Box(root, "Shelf back", new Vector3(0, 1.2f, -.3f), new Vector3(1.5f, 2.4f, .08f), wood);
                    for (int i = 0; i < 4; i++)
                        Box(root, "Shelf board", new Vector3(0, .35f + i * .58f, 0), new Vector3(1.5f, .07f, .62f), metal);
                    break;
                case "prop_security_desk":
                    Box(root, "Security desk", new Vector3(0, .48f, 0), new Vector3(1.8f, .96f, .78f), dark);
                    for (int i = 0; i < 3; i++)
                        Box(root, "Security monitor", new Vector3(-.55f + i * .55f, 1.15f, -.08f), new Vector3(.48f, .34f, .08f), glass);
                    break;
                case "prop_office_desk":
                    Box(root, "Office desk top", new Vector3(0, .78f, 0), new Vector3(2.1f, .12f, 1.05f), wood);
                    Box(root, "Office desk pedestal left", new Vector3(-.78f, .38f, 0), new Vector3(.42f, .72f, .9f), dark);
                    Box(root, "Office desk pedestal right", new Vector3(.78f, .38f, 0), new Vector3(.42f, .72f, .9f), dark);
                    Box(root, "Office desk modesty panel", new Vector3(0, .48f, -.42f), new Vector3(1.45f, .5f, .08f), wood);
                    break;
                case "prop_cash_register":
                    Box(root, "Cash register base", new Vector3(0, .18f, 0), new Vector3(.62f, .28f, .48f), dark);
                    Box(root, "Cash register display", new Vector3(0, .52f, -.08f), new Vector3(.52f, .34f, .08f), glass);
                    Box(root, "Cash register keypad", new Vector3(0, .34f, .2f), new Vector3(.42f, .05f, .25f), metal);
                    Box(root, "Cash drawer", new Vector3(0, .08f, 0), new Vector3(.58f, .12f, .42f), metal);
                    break;
                case "prop_display_case":
                    Box(root, "Display case base", new Vector3(0, .48f, 0), new Vector3(1.7f, .9f, .72f), wood);
                    Box(root, "Display case glass front", new Vector3(0, 1.12f, .34f), new Vector3(1.68f, .42f, .035f), glass);
                    Box(root, "Display case glass back", new Vector3(0, 1.12f, -.34f), new Vector3(1.68f, .42f, .035f), glass);
                    Box(root, "Display case glass top", new Vector3(0, 1.34f, 0), new Vector3(1.7f, .035f, .72f), glass);
                    break;
                case "prop_bench":
                    Box(root, "Bench seat", new Vector3(0, .52f, 0), new Vector3(2.1f, .14f, .55f), wood);
                    Box(root, "Bench back", new Vector3(0, .92f, -.23f), new Vector3(2.1f, .62f, .12f), wood);
                    for (int x = -1; x <= 1; x += 2)
                        Box(root, "Bench leg", new Vector3(x * .82f, .25f, 0), new Vector3(.1f, .5f, .12f), dark);
                    break;
                case "prop_waste_bin":
                    Part(root, "Waste bin body", PrimitiveType.Cylinder, new Vector3(0, .48f, 0), new Vector3(.72f, .96f, .72f), dark);
                    Part(root, "Waste bin lid", PrimitiveType.Cylinder, new Vector3(0, .98f, 0), new Vector3(.78f, .08f, .78f), metal);
                    break;
                case "prop_wall_clock":
                    Cylinder(root, "Wall clock rim", new Vector3(0, 1.8f, 0), new Vector3(.72f, .09f, .72f), dark);
                    Cylinder(root, "Wall clock face", new Vector3(0, 1.8f, .055f), new Vector3(.62f, .035f, .62f), white);
                    Box(root, "Wall clock hour hand", new Vector3(0, 1.88f, .09f), new Vector3(.035f, .25f, .025f), dark);
                    Box(root, "Wall clock minute hand", new Vector3(.09f, 1.8f, .095f), new Vector3(.2f, .025f, .025f), dark);
                    break;
                case "prop_ceiling_light":
                    Cylinder(root, "Ceiling light mount", new Vector3(0, 2.35f, 0), new Vector3(.16f, .12f, .16f), metal);
                    Part(root, "Ceiling light diffuser", PrimitiveType.Cylinder, new Vector3(0, 2.22f, 0), new Vector3(.72f, .12f, .72f), white);
                    break;
                case "prop_office_chair":
                    Cylinder(root, "Office chair base", new Vector3(0, .12f, 0), new Vector3(.58f, .09f, .58f), dark);
                    Cylinder(root, "Office chair post", new Vector3(0, .42f, 0), new Vector3(.09f, .55f, .09f), metal);
                    Box(root, "Office chair seat", new Vector3(0, .72f, 0), new Vector3(.72f, .16f, .68f), fabric);
                    Box(root, "Office chair back", new Vector3(0, 1.12f, -.25f), new Vector3(.72f, .78f, .14f), fabric);
                    break;
                case "prop_queue_barrier":
                    Cylinder(root, "Queue barrier left post", new Vector3(-.9f, .55f, 0), new Vector3(.12f, 1.1f, .12f), metal);
                    Cylinder(root, "Queue barrier right post", new Vector3(.9f, .55f, 0), new Vector3(.12f, 1.1f, .12f), metal);
                    Cylinder(root, "Queue barrier connecting rail", new Vector3(0, .92f, 0), new Vector3(.045f, 1.8f, .045f), accent);
                    break;
                case "prop_barber_chair":
                    Box(root, "Barber chair seat", new Vector3(0, .72f, 0), new Vector3(.85f, .2f, .9f), dark);
                    Box(root, "Barber chair back", new Vector3(0, 1.18f, -.34f), new Vector3(.85f, .9f, .18f), dark);
                    Box(root, "Barber chair headrest", new Vector3(0, 1.72f, -.34f), new Vector3(.38f, .28f, .16f), fabric);
                    Cylinder(root, "Barber chair column", new Vector3(0, .34f, 0), new Vector3(.16f, .65f, .16f), metal);
                    Cylinder(root, "Barber chair base", new Vector3(0, .06f, 0), new Vector3(.72f, .12f, .72f), metal);
                    for (int side = -1; side <= 1; side += 2)
                        Box(root, "Barber chair armrest", new Vector3(side * .48f, .91f, -.02f), new Vector3(.12f, .12f, .68f), metal);
                    break;
                case "prop_clothing_rack":
                    Cylinder(root, "Clothing rack left post", new Vector3(-1.1f, .95f, 0), new Vector3(.055f, 1.9f, .055f), metal);
                    Cylinder(root, "Clothing rack right post", new Vector3(1.1f, .95f, 0), new Vector3(.055f, 1.9f, .055f), metal);
                    Box(root, "Clothing rack top rail", new Vector3(0, 1.88f, 0), new Vector3(2.3f, .07f, .07f), metal);
                    for (int i = 0; i < 5; i++)
                    {
                        Material garment = Make(OutfitColor(i));
                        Box(root, "Hanging clothing item", new Vector3(-.8f + i * .4f, 1.36f, 0), new Vector3(.29f, .78f, .12f), garment);
                    }
                    break;
                case "prop_grocery_crate":
                    Box(root, "Grocery crate base", new Vector3(0, .22f, 0), new Vector3(.9f, .12f, .72f), accent);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Box(root, "Grocery crate long wall", new Vector3(0, .48f, side * .34f), new Vector3(.9f, .42f, .08f), accent);
                        Box(root, "Grocery crate short wall", new Vector3(side * .42f, .48f, 0), new Vector3(.08f, .42f, .72f), accent);
                    }
                    break;
                case "prop_tool_cart":
                    Box(root, "Tool cart body", new Vector3(0, .62f, 0), new Vector3(1.1f, .72f, .62f), accent);
                    Box(root, "Tool cart top", new Vector3(0, 1.02f, 0), new Vector3(1.16f, .08f, .68f), metal);
                    for (int x = -1; x <= 1; x += 2)
                        for (int z = -1; z <= 1; z += 2)
                            Cylinder(root, "Tool cart wheel", new Vector3(x * .42f, .12f, z * .22f), new Vector3(.13f, .09f, .13f), dark);
                    break;
                case "prop_car_wash_vacuum":
                    Cylinder(root, "Car wash vacuum body", new Vector3(0, .65f, 0), new Vector3(.58f, 1.3f, .58f), accent);
                    Cylinder(root, "Vacuum motor cap", new Vector3(0, 1.34f, 0), new Vector3(.64f, .12f, .64f), dark);
                    Box(root, "Vacuum hose", new Vector3(.43f, .75f, .08f), new Vector3(.55f, .07f, .07f), dark);
                    break;
                case "prop_signboard":
                    Box(root, "Shop signboard face", new Vector3(0, 1.45f, 0), new Vector3(2.8f, .85f, .12f), accent);
                    for (int side = -1; side <= 1; side += 2)
                        Box(root, "Shop signboard support", new Vector3(side * 1.1f, .68f, 0), new Vector3(.08f, 1.4f, .08f), metal);
                    break;
                default:
                    return false;
            }

            root.name = "Procedural asset - " + id;
            return true;
        }
    }
}
