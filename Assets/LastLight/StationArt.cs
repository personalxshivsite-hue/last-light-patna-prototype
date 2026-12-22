using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LastLight
{
    public sealed partial class StationPrototype
    {
        private readonly Dictionary<string, Material> palette = new Dictionary<string, Material>();
        private Transform world;
        private void CreatePalette()
        {
            Add("concrete", "#b9ada0"); Add("soot", "#3b3d3e"); Add("asphalt", "#3a4146", .20f);
            Add("puddle", "#4a5961", .87f, .36f); Add("paint", "#ded3b0", .27f);
            Add("ochre", "#dfa351"); Add("stucco", "#c5a98b"); Add("brick", "#9c6454");
            Add("algae", "#66816a"); Add("leaf", "#526b46"); Add("leaf2", "#677f54"); Add("wood", "#63534a");
            Add("steel", "#54747b", .50f, .24f); Add("glass", "#445e6b", .66f, .33f); Add("warm", "#d9a568", .24f, 0, "#513610");
            Add("board", "#24383d"); Add("seat", "#435f72"); Add("cream", "#d4c9b5");
            Add("skin", "#915d47"); Add("hair", "#282528"); Add("shirt", "#245d61"); Add("denim", "#444c55");
            Add("shoe", "#373236"); Add("strap", "#372d28"); Add("bag", "#724b32");
        }
        private void Add(string name, string html, float rough = .18f, float metallic = 0f, string emission = null)
        {
            var anchor = Resources.Load<Material>("LastLightStandardAnchor");
            var shader = anchor != null ? anchor.shader : Shader.Find("Standard") ?? Shader.Find("Diffuse");
            var mat = new Material(shader) { name = "LL " + name };
            if (ColorUtility.TryParseHtmlString(html, out Color color)) mat.color = color;
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", rough);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (emission != null && ColorUtility.TryParseHtmlString(emission, out Color glow) && mat.HasProperty("_EmissionColor"))
            { mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", glow); }
            palette.Add(name, mat);
        }
        private Transform Group(string label, Transform parent, Vector3 p)
        {
            var o = new GameObject(label).transform; o.SetParent(parent, false); o.localPosition = p; return o;
        }
        private Transform Mesh(string name, PrimitiveType shape, Transform parent, Vector3 p, Vector3 size, string mat, bool collision = false, bool shade = true)
        {
            var o = GameObject.CreatePrimitive(shape); o.name = name; o.transform.SetParent(parent, false);
            o.transform.localPosition = p; o.transform.localScale = size;
            var r = o.GetComponent<Renderer>();
            r.sharedMaterial = palette[mat];
            r.shadowCastingMode = shade ? ShadowCastingMode.On : ShadowCastingMode.Off;
            var c = o.GetComponent<Collider>();
            if (!collision && c != null) { c.enabled = false; Destroy(c); }
            if (collision) o.layer = 8; // camera/level geometry without avatar
            return o.transform;
        }
        private Transform Box(string name, Transform parent, float x, float y, float z, float w, float h, float d, string mat, bool coll = false, bool shade = true) =>
            Mesh(name, PrimitiveType.Cube, parent, new Vector3(x, y, z), new Vector3(w, h, d), mat, coll, shade);
        private static void Label(string label, Transform parent, Vector3 position, Color ink, float size = .12f)
        {
            var o = new GameObject("Sign - " + label);
            o.transform.SetParent(parent, false); o.transform.localPosition = position;
            var t = o.AddComponent<TextMesh>(); t.text = label; t.color = ink; t.characterSize = size;
            try
            {
                var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (font != null) { t.font = font; t.GetComponent<MeshRenderer>().sharedMaterial = font.material; }
            }
            catch (System.ArgumentException) { /* Keep Unity's default font. */ }
            t.fontSize = 32; t.anchor = TextAnchor.MiddleCenter; t.alignment = TextAlignment.Center;
        }
        private void BuildWorld()
        {
            world = Group("Patna Junction - fictional approach", transform, Vector3.zero);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.64f, .68f, .75f);
            RenderSettings.ambientEquatorColor = new Color(.37f, .39f, .45f);
            RenderSettings.ambientGroundColor = new Color(.31f, .28f, .27f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(.62f, .67f, .70f); RenderSettings.fogStartDistance = 27; RenderSettings.fogEndDistance = 65;
            var key = new GameObject("Cloud break - late afternoon").AddComponent<Light>();
            key.type = LightType.Directional; key.intensity = 1.18f; key.color = new Color(1f, .94f, .83f);
            key.shadows = LightShadows.Soft; key.shadowStrength = .53f;
            key.transform.SetParent(world, false); key.transform.rotation = Quaternion.Euler(36, -42, 0);
            QualitySettings.shadowDistance = 26;
            Box("Solid colony base", world, 0, -.20f, 5, 105, .4f, 105, "asphalt", true, false);
            Box("Station arrival concourse", world, 0, -.015f, 10.5f, 24, .08f, 8.5f, "concrete", true, false);
            Box("Low platform apron", world, 0, .015f, 15.8f, 35, .11f, 1.4f, "concrete", true, false);
            Box("Tactile boarding band", world, 0, .078f, 16.32f, 35, .018f, .38f, "ochre", false, false);
            Box("Underpass approach entry", world, 0, .011f, -9, 4.4f, .04f, 5.6f, "concrete", false, false);

            for (int i = -3; i <= 3; ++i)
            {
                Box("Wet zebra stripe - west lane", world, i * .63f, .006f, -2.7f, .34f, .011f, 2.9f, "paint", false, false);
                Box("Wet zebra stripe - east lane", world, i * .63f, .006f, 4.7f, .34f, .011f, 2.35f, "paint", false, false);
            }
            var seeded = new System.Random(1723);
            for (int i = 0; i < 13; ++i)
            {
                float x = (float)(seeded.NextDouble() * 13.5 - 6.75), z = (float)(seeded.NextDouble() * 14 - 7.75);
                float spread = .31f + (float)seeded.NextDouble() * 1.15f;
                Mesh("Wet asphalt highlight", PrimitiveType.Cylinder, world, new Vector3(x, .01f, z), new Vector3(spread * 1.35f, .001f, spread), "puddle", false, false);
            }
            Box("Track 1 painted boarding marker", world, 0, .075f, 15.85f, 1.74f, .016f, .91f, "ochre", false, false);
            Box("Station roof", world, 0, 4.45f, 12.9f, 17, .27f, 6.8f, "steel", true);
            Box("Warm platform soffit", world, 0, 4.30f, 12.8f, 12.8f, .03f, .29f, "warm", false, false);
            for (int i = -2; i <= 2; ++i)
            {
                if (i != 0) Box("Roof column", world, i * 3.65f, 2.14f, 9.56f, .32f, 4.28f, .32f, "steel", true);
                float x = i * 6f;
                Box("Ribbed track bed", world, x, -.02f, TrainZ, 6, .095f, 2.9f, "soot", false, false);
            }
            Box("Track inner rail", world, 0, .08f, TrainZ - .74f, 90, .125f, .085f, "steel");
            Box("Track outer rail", world, 0, .08f, TrainZ + .74f, 90, .125f, .085f, "steel");

            Box("Station entrance fascia", world, 0f, 3.65f, 9.65f, 8.6f, .71f, .28f, "board");
            // Use unscaled parent for text geometry.
            var signs = Group("Printed station signage", world, new Vector3(0, 3.65f, 9.49f));
            Label("PATNA JUNCTION / TRACK 1", signs, Vector3.zero, new Color(1, .94f, .75f), .135f);
            var board = Group("Direction board", world, new Vector3(4.14f, 2.49f, 12.25f));
            Box("Back", board, 0, 0, 0, 3.1f, .55f, .10f, "board");
            Label("RIVERLINER  /  14A", board, new Vector3(0, 0, -.06f), new Color(1, .91f, .67f), .098f);

            for (int i = 0; i < 4; ++i)
            {
                int side = i % 2 == 0 ? -1 : 1, away = i / 2;
                float x = side * (6.65f + away * 2.80f), z = -2.2f + away * 15.6f;
                var shop = Group("Original local storefront", world, new Vector3(x, 0f, z));
                shop.rotation = Quaternion.Euler(0, side * 36f, 0);
                Box("Masonry", shop, 0, 1.3f, 0, 3.5f, 2.6f, 3.2f, i < 2 ? "brick" : "stucco", true);
                Box("Warm opening", shop, 0, 1.04f, -1.62f, 1.74f, 1.4f, .13f, "warm", false, false);
                Box("Awnings", shop, 0, 2.09f, -1.96f, 3.2f, .13f, .85f, i == 0 ? "ochre" : "steel");
                Box("Nameplate", shop, 0, 2.31f, -1.65f, 2.44f, .36f, .08f, "board");
                Label(i == 0 ? "SHAAM CHAI" : i == 1 ? "RAIL KIOSK" : "SAANJH MARKET", shop,
                    new Vector3(0, 2.31f, -1.71f), new Color(.99f, .90f, .67f), .079f);
            }
            for (int i = 0; i < 6; ++i)
            {
                float x = (i % 2 == 0 ? -1 : 1) * (6f + ((i / 2) % 2) * 2f);
                float z = -8 + (i / 2) * 19.8f;
                Mesh("Tree stem", PrimitiveType.Cylinder, world, new Vector3(x, 1.15f, z), new Vector3(.28f, 1.16f, .28f), "wood");
                Mesh("Cloudlit canopy", PrimitiveType.Sphere, world, new Vector3(x, 2.85f, z), new Vector3(2.45f, 2.11f, 2.3f), "leaf");
                Mesh("Secondary canopy", PrimitiveType.Sphere, world, new Vector3(x + .5f, 3.19f, z + .31f), new Vector3(1.61f, 1.5f, 1.8f), "leaf2");
            }

            // A physical stopping barrier behind the passenger clearway, not an invisible boarding teleport gate.
            Box("Boarding edge - west", world, -12.1f, .11f, 16.63f, 21, .21f, .16f, "steel", true);
            Box("Boarding edge - east", world, 12.1f, .11f, 16.63f, 21, .21f, .16f, "steel", true);
            Box("Closing physical threshold", world, 0f, 1.14f, 16.70f, 3.1f, 2.28f, .16f, "glass", true)
                .GetComponent<Renderer>().enabled = false;
        }

        private void BuildCoach()
        {
            train = Group("Saanjh Riverliner - experimental coach", transform, Vector3.zero);
            Box("Coach floor and stepped sill", train, 0, .095f, 0, 13.1f, .21f, 3.21f, "steel");
            Box("Roof shell", train, 0, 2.56f, 0, 13.28f, .24f, 3.36f, "cream");
            Box("Far side carriage", train, 0, 1.29f, 1.61f, 13.14f, 2.34f, .16f, "steel");
            Box("Near carriage below window", train, -3.67f, .70f, -1.62f, 5.68f, 1.06f, .15f, "steel");
            Box("Near carriage below window", train, 3.67f, .70f, -1.62f, 5.68f, 1.06f, .15f, "steel");
            Box("Near header", train, 0, 2.32f, -1.62f, 13.17f, .38f, .14f, "steel");
            for (int i = -4; i <= 4; ++i)
            {
                if (i != 0) Box("Window mullion", train, i * 1.35f, 1.70f, -1.65f, .16f, 1.01f, .14f, "cream");
                if (i == 0) continue;
                Box("Warm coach aisle strip", train, i * 1.22f, 2.41f, .18f, 1.02f, .028f, .13f, "warm", false, false);
            }
            doorL = Box("Sliding near door panel L", train, -.40f, 1.17f, -1.65f, .72f, 2.10f, .11f, "glass");
            doorR = Box("Sliding near door panel R", train, .40f, 1.17f, -1.65f, .72f, 2.10f, .11f, "glass");
            for (int i = 0; i < 5; ++i)
            {
                float x = -3.75f + i * 1.52f;
                if (Mathf.Abs(x) < .75f) continue;
                for (int side = -1; side <= 1; side += 2)
                {
                    Box("Blue upholstered seat", train, x, .57f, side * .88f, .82f, .20f, .59f, "seat");
                    Box("Upholstered seat back", train, x, 1.02f, side * 1.19f, .82f, .76f, .14f, "seat");
                }
            }
            for (int x = -5; x <= 5; x += 10)
            {
                var wheel = Mesh("Rail wheel", PrimitiveType.Cylinder, train, new Vector3(x, .1f, -1.39f),
                                 new Vector3(.57f, .09f, .57f), "soot");
                wheel.localRotation = Quaternion.Euler(90, 0, 0);
            }
        }

        private void BuildAuto()
        {
            auto = Group("Original green curb auto-rickshaw", transform, Vector3.zero);
            Box("Lower chassis", auto, 0, .34f, 0, 2.85f, .28f, 1.24f, "leaf");
            Box("Yellow rain canopy", auto, -.31f, 1.75f, 0, 2.24f, .16f, 1.30f, "ochre");
            Box("Rear bench", auto, -.95f, .62f, 0, .66f, .25f, 1.05f, "seat");
            Box("Bench back", auto, -1.18f, .87f, 0, .18f, .56f, 1.10f, "seat");
            Box("Driver's back", auto, .40f, .78f, 0, .16f, .53f, .72f, "cream");
            Box("Front apron", auto, 1.19f, .74f, 0, .16f, .72f, .73f, "leaf");
            Box("Headlamp", auto, 1.30f, .78f, 0, .08f, .22f, .27f, "warm");
            foreach (float x in new[] {-1.02f, 1.10f})
                foreach (float z in x < 0 ? new[] { -.63f, .63f } : new[] { 0f })
                    Mesh("Auto wheel", PrimitiveType.Cylinder, auto, new Vector3(x, .21f, z),
                        new Vector3(.45f, .075f, .45f), "soot").localRotation = Quaternion.Euler(90, 0, 0);
            foreach (float x in new[] {-1.19f, .60f})
                foreach (float z in new[] { -.58f, .58f })
                    Box("Canopy stanchion", auto, x, 1.15f, z, .055f, 1.13f, .055f, "steel");
            var driver = Group("Seated local driver wearing a work shirt",auto,new Vector3(.48f,0f,0));
            Mesh("Shoulders",PrimitiveType.Sphere,driver,new Vector3(0,1.02f,0),new Vector3(.28f,.40f,.39f),"shirt");
            Mesh("Head",PrimitiveType.Sphere,driver,new Vector3(.04f,1.32f,0),new Vector3(.24f,.28f,.23f),"skin");
            Mesh("Hair",PrimitiveType.Sphere,driver,new Vector3(.035f,1.41f,0),new Vector3(.243f,.14f,.235f),"hair");
            foreach(float z in new[]{-.16f,.16f}) {
                var arm=Mesh("Forward sleeve",PrimitiveType.Capsule,driver,new Vector3(.12f,1f,z),new Vector3(.085f,.147f,.08f),"shirt");
                arm.localRotation=Quaternion.Euler(0,0,-65);
                Mesh("Hand on bar",PrimitiveType.Sphere,driver,new Vector3(.27f,.99f,z),new Vector3(.09f,.08f,.075f),"skin");
            }
            BuildPassengerRoad();
            Box("Curb auto pickup marker", world, 0f, .012f, 5.35f, 1.45f, .022f, .43f, "ochre", false, false);
        }

        private void UpdateAuto()
        {
            auto.gameObject.SetActive(autoMode);
            if (!autoMode) return;
            if(runTime<=RideSchedule.AutoDeparture){
                auto.position=new Vector3(RideSchedule.AutoX(runTime),.03f,6.35f);auto.rotation=Quaternion.identity;
            } else {
                float t=Mathf.InverseLerp(RideSchedule.AutoDeparture,RideSchedule.AutoDropoff,runTime);
                var p=PassengerLane.Sample(Mathf.SmoothStep(0f,1f,t),out float heading);
                auto.position=LanePoint(p);
                // At low frame rates clamp turn, never snap on a road corner.
                auto.rotation=Quaternion.RotateTowards(auto.rotation,Quaternion.Euler(0,heading,0),Mathf.Min(10,Time.unscaledDeltaTime*160));
                if(previousTime==runTime) auto.rotation=Quaternion.Euler(0,heading,0);
            }
            if (previousTime < RideSchedule.AutoArrival && runTime >= RideSchedule.AutoArrival) Chime(1.27f);
        }

        private void BuildCamera()
        {
            var cam = new GameObject("Patna human-eye follow camera").AddComponent<Camera>();
            cam.transform.SetParent(transform, false); cam.fieldOfView = 58f;
            cam.nearClipPlane = .055f; cam.farClipPlane = 72f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = RenderSettings.fogColor;
            cam.gameObject.AddComponent<AudioListener>();
            cameraRig = cam.transform;
        }
    }
}
