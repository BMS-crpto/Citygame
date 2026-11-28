using UnityEngine;
using Citygame.Business;

namespace Citygame.World
{
    public static class LagosBlockGenerator
    {
        public static void Build(Transform root)
        {
            Build(root, Vector3.zero, "Central");
        }

        // Build named tiles on a shared road grid so neighbouring districts connect.
        public static void Build(Transform root, Vector3 worldOffset, string districtName)
        {
            if (root == null) return;
            root.position = worldOffset;
            BuildDistrict(root, string.IsNullOrEmpty(districtName) ? "Lagos" : districtName);
        }

        private static void BuildDistrict(Transform root, string districtName)
        {
            ConfigureTropicalSky();
            Material road = MaterialFor(new Color(0.16f, 0.17f, 0.18f));
            Material concrete = MaterialFor(new Color(0.68f, 0.62f, 0.50f));
            Material paint = MaterialFor(new Color(0.85f, 0.42f, 0.12f));
            Material green = MaterialFor(new Color(0.22f, 0.48f, 0.25f));

            CreateCube("Main Road", root, new Vector3(0, -0.08f, 0), new Vector3(90, 0.12f, 12), road);
            CreateCube("Market Street", root, new Vector3(0, -0.07f, 18), new Vector3(90, 0.12f, 9), road);
            // Two north-south connectors turn the block into a small connected
            // street grid, linking the market, main road and southern storefronts.
            CreateCube("Balogun Connector Street", root, new Vector3(-34f, -0.07f, 0f), new Vector3(9f, 0.12f, 54f), road);
            CreateCube("Adeniran Connector Street", root, new Vector3(34f, -0.07f, 0f), new Vector3(9f, 0.12f, 54f), road);
            CreateCube("South District Street", root, new Vector3(0f, -0.07f, -18f), new Vector3(90f, 0.12f, 9f), road);
            Material laneYellow = MaterialFor(new Color(0.96f, 0.72f, 0.12f));
            Material laneWhite = MaterialFor(new Color(0.88f, 0.88f, 0.82f));
            // Pale edge markings make the new junctions legible from the driving camera.
            CreateCube("Balogun Connector edge west", root, new Vector3(-38.45f, 0.012f, 0f), new Vector3(0.12f, 0.025f, 54f), laneWhite);
            CreateCube("Balogun Connector edge east", root, new Vector3(-29.55f, 0.012f, 0f), new Vector3(0.12f, 0.025f, 54f), laneWhite);
            CreateCube("Adeniran Connector edge west", root, new Vector3(29.55f, 0.012f, 0f), new Vector3(0.12f, 0.025f, 54f), laneWhite);
            CreateCube("Adeniran Connector edge east", root, new Vector3(38.45f, 0.012f, 0f), new Vector3(0.12f, 0.025f, 54f), laneWhite);
            // Lagos-style double yellow center lines and pale road-edge markings.
            CreateCube("Double yellow center line A", root, new Vector3(0, 0.012f, -0.12f), new Vector3(90, 0.025f, 0.11f), laneYellow);
            CreateCube("Double yellow center line B", root, new Vector3(0, 0.012f, 0.12f), new Vector3(90, 0.025f, 0.11f), laneYellow);
            CreateCube("Road edge line left", root, new Vector3(0, 0.012f, -5.45f), new Vector3(90, 0.025f, 0.12f), laneWhite);
            CreateCube("Road edge line right", root, new Vector3(0, 0.012f, 5.45f), new Vector3(90, 0.025f, 0.12f), laneWhite);
            for (int i = 0; i < 12; i++)
            {
                float x = (i - 5.5f) * 7.2f;
                CreateCube("Market Street dashed lane marking", root, new Vector3(x, 0.01f, 18), new Vector3(3.2f, 0.025f, 0.16f), laneWhite);
            }
            Material sidewalk = MaterialFor(new Color(0.58f, 0.55f, 0.49f));
            Material curb = MaterialFor(new Color(0.76f, 0.72f, 0.64f));
            CreateCube("Main Road sidewalk north", root, new Vector3(0, 0.04f, 7.2f), new Vector3(90, 0.18f, 2.4f), sidewalk);
            CreateCube("Main Road sidewalk south", root, new Vector3(0, 0.04f, -7.2f), new Vector3(90, 0.18f, 2.4f), sidewalk);
            CreateCube("Main Road curb north", root, new Vector3(0, 0.14f, 6.05f), new Vector3(90, 0.22f, 0.18f), curb);
            CreateCube("Main Road curb south", root, new Vector3(0, 0.14f, -6.05f), new Vector3(90, 0.22f, 0.18f), curb);

            CreateBuilding(root, districtName + " Ikeja Plaza", new Vector3(-20, 0, 13), new Vector3(9, 9, 8), concrete, BusinessCategory.Technology);
            CreateBuilding(root, districtName + " Lekki Fashion House", new Vector3(-7, 0, 13), new Vector3(8, 5, 8), paint, BusinessCategory.FashionStore);
            CreateBuilding(root, districtName + " Yaba Chop House", new Vector3(7, 0, 13), new Vector3(8, 5, 8), concrete, BusinessCategory.Restaurant);
            CreateBuilding(root, districtName + " Surulere Supermart", new Vector3(20, 0, 13), new Vector3(9, 6, 8), green, BusinessCategory.Supermarket);
            CreateBuilding(root, districtName + " Victoria Island Lounge", new Vector3(-20, 0, -13), new Vector3(9, 7, 8), paint, BusinessCategory.Lounge);
            CreateBuilding(root, districtName + " Agege Barbershop", new Vector3(-7, 0, -13), new Vector3(8, 4.5f, 8), green, BusinessCategory.Barbershop);
            CreateBuilding(root, districtName + " Ojota Car Wash", new Vector3(7, 0, -13), new Vector3(8, 4, 8), concrete, BusinessCategory.CarWash);
            CreateBuilding(root, districtName + " Apapa Pharmacy", new Vector3(20, 0, -13), new Vector3(9, 5, 8), paint, BusinessCategory.Pharmacy);

            for (int i = 0; i < 10; i++)
            {
                float x = -32 + i * 7.2f;
                CreateCube("Street tree trunk", root, new Vector3(x, 1.1f, 7), new Vector3(0.5f, 2.2f, 0.5f), concrete);
                CreateCube("Street tree crown", root, new Vector3(x, 3.1f, 7), new Vector3(2.1f, 2.1f, 2.1f), green);
            }

            // Parked vehicles add a usable transport layer to the generated block.
            BuildCar(root, "Lagos Taxi", new Vector3(-28f, 0.65f, -3.2f), paint, VehicleStyle.Taxi);
            BuildCar(root, "City Sedan", new Vector3(-10f, 0.65f, -3.2f), green, VehicleStyle.Sedan);
            BuildCar(root, "Lagos SUV", new Vector3(8f, 0.65f, -3.2f), concrete, VehicleStyle.Suv);
            BuildCar(root, "Lagos Sports Coupe", new Vector3(26f, 0.65f, -3.2f), paint, VehicleStyle.Sports);
            BuildCar(root, "Lagos City Bus", new Vector3(42f, 0.65f, -3.2f), green, VehicleStyle.Bus);

            // Keep network-loaded decorative GLBs to one showcase district;
            // other districts retain lightweight procedural equivalents.
            if (districtName == "Central Lagos")
            {
                AddWorldAsset(root, "Lagos roadside market stall", "prop_stalls", new Vector3(-40f, 0f, 23.5f));
                AddWorldAsset(root, "Lagos corner shopfront model", "environment_shopfront", new Vector3(42f, 0f, 13f));
                AddWorldAsset(root, "Lagos roadside waste container", "prop_dumpster", new Vector3(28f, 0f, -15f));
                AddWorldAsset(root, "Lagos bicycle rack", "prop_bikerack", new Vector3(-24f, 0f, 7.5f));
                AddWorldAsset(root, "Lagos bus stop bench", "prop_bench", new Vector3(31f, 0f, 7.6f));
                AddWorldAsset(root, "Lagos market waste bin", "prop_waste_bin", new Vector3(-36f, 0f, 7.8f));
                AddWorldAsset(root, "Lagos roadside shop sign", "prop_signboard", new Vector3(-39f, 0f, 16f));
            }

            BuildRoadsideDrainage(root);
            BuildRoadsideDetails(root, sidewalk, curb);
            BuildGarage(root, concrete, paint);
            if (districtName == "Central Lagos")
                PlayerHomePortal.Build(root, new Vector3(0f, 0f, -45f));
            BuildPetrolStation(root, concrete, paint);
            BuildAmbientTraffic(root, paint, green);
            BuildStreetLights(root);
            BuildPedestrianCrossings(root);
            BuildPedestrians(root);
        }

        private static void AddWorldAsset(Transform root, string label, string assetId, Vector3 localPosition)
        {
            GameObject anchor = new GameObject(label + " GLB anchor");
            anchor.transform.SetParent(root, false);
            anchor.transform.localPosition = localPosition;
            CitygameWorldAssetBinder binder = anchor.AddComponent<CitygameWorldAssetBinder>();
            binder.Configure(assetId);
        }

        private static void BuildRoadsideDrainage(Transform root)
        {
            Material channel = MaterialFor(new Color(0.20f, 0.21f, 0.20f));
            Material grate = MaterialFor(new Color(0.34f, 0.36f, 0.35f));
            Material concrete = MaterialFor(new Color(0.48f, 0.46f, 0.41f));

            // Open drainage channels run beside the main road sidewalks.
            // Dark channel beds and segmented covers are visual details only.
            foreach (int side in new[] { -1, 1 })
            {
                float z = side * 8.65f;
                CreateCube("Lagos roadside drainage channel", root,
                    new Vector3(0f, 0.015f, z), new Vector3(88f, 0.10f, 0.42f), channel);
                for (int section = 0; section < 22; section++)
                {
                    float x = -42f + section * 4f;
                    CreateCube("Lagos drainage concrete cover", root,
                        new Vector3(x, 0.105f, z), new Vector3(3.45f, 0.12f, 0.48f), concrete);
                    for (int slot = 0; slot < 5; slot++)
                    {
                        CreateCube("Drain cover slot", root,
                            new Vector3(x - 1.25f + slot * 0.62f, 0.17f, z),
                            new Vector3(0.08f, 0.025f, 0.34f), grate);
                    }
                }
            }
        }

        private static void BuildRoadsideDetails(Transform root, Material sidewalk, Material curb)
        {
            Material bollard = MaterialFor(new Color(0.83f, 0.78f, 0.66f));
            Material hazard = MaterialFor(new Color(0.88f, 0.30f, 0.08f));
            Material metal = MaterialFor(new Color(0.25f, 0.27f, 0.28f));

            // Short bollards protect pedestrian edges near the market approaches.
            foreach (int side in new[] { -1, 1 })
            {
                for (int i = 0; i < 10; i++)
                {
                    float x = -31.5f + i * 7f;
                    GameObject post = CreateCube("Lagos pedestrian safety bollard", root,
                        new Vector3(x, 0.48f, side * 6.35f),
                        new Vector3(0.22f, 0.92f, 0.22f), bollard);
                    DisableVisualCollider(post);
                    GameObject band = CreateCube("Bollard reflective band", root,
                        new Vector3(x, 0.72f, side * 6.35f),
                        new Vector3(0.23f, 0.12f, 0.23f), hazard);
                    DisableVisualCollider(band);
                }
            }

            // A few low pedestrian rails visually separate busy market corners.
            foreach (int side in new[] { -1, 1 })
            {
                for (int segment = 0; segment < 3; segment++)
                {
                    float x = -37f + segment * 3.1f;
                    CreateCube("Market pedestrian rail", root,
                        new Vector3(x, 0.62f, side * 9.5f),
                        new Vector3(2.9f, 0.08f, 0.08f), metal);
                    for (int post = -1; post <= 1; post += 2)
                    {
                        CreateCube("Market rail support", root,
                            new Vector3(x + post * 1.35f, 0.32f, side * 9.5f),
                            new Vector3(0.08f, 0.64f, 0.08f), metal);
                    }
                }
            }
        }

        private static void BuildGarage(Transform root, Material wall, Material sign)
        {
            Vector3 centre = new Vector3(0f, 0f, -28f);
            // A recognisable roadside service bay with a wide open vehicle entrance.
            CreateCube("Lagos Motor Works left wall", root, centre + new Vector3(-7.2f, 1.8f, 0f), new Vector3(1f, 3.6f, 9f), wall);
            CreateCube("Lagos Motor Works right wall", root, centre + new Vector3(7.2f, 1.8f, 0f), new Vector3(1f, 3.6f, 9f), wall);
            CreateCube("Lagos Motor Works rear wall", root, centre + new Vector3(0f, 1.8f, 4f), new Vector3(15f, 3.6f, 1f), wall);
            CreateCube("Lagos Motor Works roof", root, centre + new Vector3(0f, 3.8f, 0f), new Vector3(15f, 0.45f, 9f), wall);
            CreateCube("Lagos Motor Works sign", root, centre + new Vector3(0f, 3.15f, -4.65f), new Vector3(8f, 0.65f, 0.2f), sign);
            GameObject servicePoint = new GameObject("Lagos Motor Works service point");
            servicePoint.transform.SetParent(root, false);
            servicePoint.transform.position = centre + root.position + new Vector3(0f, 0f, -5.5f);
            VehicleGarage garage = servicePoint.AddComponent<VehicleGarage>();
            garage.Configure("Lagos Motor Works", new Vector3(18f, 2.8f, 12f));
        }

        private static void BuildPetrolStation(Transform root, Material concrete, Material brand)
        {
            // Roadside forecourt placed at the west end of the main road, clear
            // of the vehicle workshop and the storefront entrances.
            Vector3 centre = new Vector3(0f, 0f, 31f);
            Material canopy = MaterialFor(new Color(0.92f, 0.91f, 0.84f));
            Material red = MaterialFor(new Color(0.78f, 0.055f, 0.035f));
            Material white = MaterialFor(new Color(0.94f, 0.94f, 0.9f));
            Material black = MaterialFor(new Color(0.07f, 0.075f, 0.08f));

            GameObject forecourt = CreateCube("Lagos petrol station forecourt", root,
                centre + new Vector3(0f, 0.035f, 0f), new Vector3(13f, 0.12f, 18f), concrete);
            DisableVisualCollider(forecourt);
            GameObject roof = CreateCube("Petrol station canopy", root,
                centre + new Vector3(0f, 4.1f, 0f), new Vector3(13f, 0.55f, 15f), canopy);
            GameObject fascia = CreateCube("Petrol station red fascia", root,
                centre + new Vector3(0f, 3.82f, -7.2f), new Vector3(13f, 0.5f, 0.35f), red);
            DisableVisualCollider(roof);
            DisableVisualCollider(fascia);

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject column = CreateCube("Petrol station canopy column", root,
                    centre + new Vector3(side * 5.6f, 2.05f, 0f), new Vector3(0.35f, 4.1f, 0.35f), white);
                DisableVisualCollider(column);
            }

            for (int pump = 0; pump < 2; pump++)
            {
                Vector3 pumpPosition = centre + new Vector3(pump == 0 ? -2.7f : 2.7f, 0f, -1.2f);
                GameObject baseBlock = CreateCube("Fuel pump island", root,
                    pumpPosition + new Vector3(0f, 0.18f, 0f), new Vector3(2.1f, 0.36f, 2.1f), black);
                GameObject cabinet = CreateCube("Petrol pump dispenser", root,
                    pumpPosition + new Vector3(0f, 1.25f, 0f), new Vector3(1.05f, 2.1f, 0.8f), white);
                GameObject display = CreateCube("Fuel pump digital display", root,
                    pumpPosition + new Vector3(0f, 1.65f, -0.42f), new Vector3(0.68f, 0.34f, 0.035f), black);
                GameObject nozzle = CreateCube("Fuel pump nozzle", root,
                    pumpPosition + new Vector3(0.58f, 1.15f, 0.05f), new Vector3(0.16f, 0.48f, 0.16f), black);
                DisableVisualCollider(baseBlock);
                DisableVisualCollider(cabinet);
                DisableVisualCollider(display);
                DisableVisualCollider(nozzle);
            }

            GameObject sign = CreateCube("Petrol station roadside sign", root,
                centre + new Vector3(-5.8f, 2.1f, -8.2f), new Vector3(2.2f, 3.8f, 0.35f), red);
            GameObject signFace = CreateCube("Petrol station sign face", root,
                centre + new Vector3(-5.8f, 2.35f, -8.4f), new Vector3(1.85f, 1.25f, 0.08f), white);
            DisableVisualCollider(sign);
            DisableVisualCollider(signFace);

            GameObject servicePoint = new GameObject("Lagos petrol station fuel point");
            servicePoint.transform.SetParent(root, false);
            servicePoint.transform.position = centre + root.position + new Vector3(0f, 0f, 5.4f);
            PetrolStation station = servicePoint.AddComponent<PetrolStation>();
            station.Configure("Lagos Fuel Station", 9f);
        }

        private static void BuildAmbientTraffic(Transform root, Material firstPaint, Material secondPaint)
        {
            // Two lightweight cars circulate on the market street, away from
            // parked cars and storefront entrances.
            GameObject eastbound = CreateCube("Market Street traffic eastbound", root,
                new Vector3(-40f, 0.62f, 18.5f), new Vector3(3.5f, 0.72f, 1.65f), firstPaint);
            eastbound.AddComponent<TrafficCarVisual>();
            TrafficVehicle eastDriver = eastbound.AddComponent<TrafficVehicle>();
            eastDriver.Configure(root.position.x - 42f, root.position.x + 42f, root.position.z + 18.5f, 1, 5.5f);
            GameObject westbound = CreateCube("Market Street traffic westbound", root,
                new Vector3(40f, 0.62f, 21.5f), new Vector3(3.5f, 0.72f, 1.65f), secondPaint);
            westbound.AddComponent<TrafficCarVisual>();
            TrafficVehicle westDriver = westbound.AddComponent<TrafficVehicle>();
            westDriver.Configure(root.position.x - 42f, root.position.x + 42f, root.position.z + 21.5f, -1, 4.8f);
        }

        public static RideableCar SpawnPurchasedVehicle(Vector3 position, string modelName, int styleIndex, Color paintColor)
        {
            GameObject holder = new GameObject("Purchased vehicle container");
            VehicleStyle style = (VehicleStyle)Mathf.Clamp(styleIndex, 0, 4);
            BuildCar(holder.transform, modelName, position, MaterialFor(paintColor), style);
            RideableCar vehicle = holder.GetComponentInChildren<RideableCar>();
            if (vehicle != null) vehicle.transform.SetParent(null, true);
            Object.Destroy(holder);
            return vehicle;
        }

        private static void BuildCar(Transform root, string name, Vector3 position, Material bodyMaterial)
        {
            // The root collider remains the vehicle collision body. All added
            // details are visual-only so they do not snag the player or road.
            BuildCar(root, name, position, bodyMaterial, VehicleStyle.Sedan);
        }

        private enum VehicleStyle { Sedan, Taxi, Suv, Bus, Sports }

        private static void BuildCar(Transform root, string name, Vector3 position, Material bodyMaterial, VehicleStyle style)
        {
            GameObject car = CreateCube(name, root, position, new Vector3(3.7f, 0.72f, 1.82f), bodyMaterial);
            switch (style)
            {
                case VehicleStyle.Suv: car.transform.localScale = new Vector3(1.14f, 1.12f, 1.08f); break;
                case VehicleStyle.Bus: car.transform.localScale = new Vector3(1.55f, 1.42f, 1.25f); break;
                case VehicleStyle.Sports: car.transform.localScale = new Vector3(1.04f, 0.86f, 0.98f); break;
                case VehicleStyle.Taxi: car.transform.localScale = new Vector3(1.02f, 1f, 1.02f); break;
            }
            RideableCar rideable = car.AddComponent<Citygame.World.RideableCar>();
            rideable.ConfigureVehicleClass(style == VehicleStyle.Suv ? "SUV" :
                style == VehicleStyle.Bus ? "BUS" :
                style == VehicleStyle.Sports ? "SPORTS" :
                style == VehicleStyle.Taxi ? "TAXI" : "SEDAN");
            // Prefer repository GLB vehicle models; keep procedural geometry if loading fails.
            if (style != VehicleStyle.Bus)
            {
                CitygameVehicleAssetBinder importedVehicle = car.AddComponent<CitygameVehicleAssetBinder>();
                importedVehicle.Configure(style == VehicleStyle.Suv ? "vehicle_suv" :
                    style == VehicleStyle.Sports ? "vehicle_lamborghini" :
                    style == VehicleStyle.Taxi ? "vehicle_sedan" : "vehicle_bmw");
            }


            Material glass = GlassMaterial();
            Material rubber = MaterialFor(new Color(0.035f, 0.04f, 0.045f));
            Material alloy = MaterialFor(new Color(0.48f, 0.52f, 0.56f));
            Material headlamp = MaterialFor(new Color(0.92f, 0.88f, 0.68f));
            Material tailLamp = MaterialFor(new Color(0.72f, 0.035f, 0.025f));

            Material interior = MaterialFor(new Color(0.075f, 0.068f, 0.058f));
            Material seatFabric = MaterialFor(new Color(0.16f, 0.18f, 0.19f));
            Material metal = MaterialFor(new Color(0.28f, 0.31f, 0.33f));
            Material display = MaterialFor(new Color(0.035f, 0.12f, 0.15f));
            if (display != null && display.HasProperty("_EmissionColor"))
            {
                display.EnableKeyword("_EMISSION");
                display.SetColor("_EmissionColor", new Color(0.04f, 0.42f, 0.52f));
            }

            // Distinct silhouettes for each vehicle class while keeping a shared lightweight base.
            if (style == VehicleStyle.Suv)
            {
                CreateCarPart(name + " SUV raised roof", car.transform, new Vector3(-0.12f, 1.22f, 0f), new Vector3(1.95f, 0.16f, 1.55f), bodyMaterial);
                CreateCarPart(name + " SUV rear spare-wheel cover", car.transform, new Vector3(-1.82f, 0.38f, 0f), new Vector3(0.16f, 0.58f, 0.58f), rubber);
                CreateCarPart(name + " SUV roof rails", car.transform, new Vector3(-0.08f, 1.34f, 0f), new Vector3(1.65f, 0.055f, 1.25f), alloy);
            }
            else if (style == VehicleStyle.Sports)
            {
                CreateCarPart(name + " sports rear spoiler", car.transform, new Vector3(-1.42f, 0.68f, 0f), new Vector3(0.16f, 0.12f, 1.42f), bodyMaterial);
                CreateCarPart(name + " sports front splitter", car.transform, new Vector3(1.82f, -0.22f, 0f), new Vector3(0.3f, 0.055f, 1.62f), metal);
                CreateCarPart(name + " sports side skirt left", car.transform, new Vector3(0f, -0.16f, -0.91f), new Vector3(1.55f, 0.09f, 0.08f), bodyMaterial);
                CreateCarPart(name + " sports side skirt right", car.transform, new Vector3(0f, -0.16f, 0.91f), new Vector3(1.55f, 0.09f, 0.08f), bodyMaterial);
            }
            else if (style == VehicleStyle.Bus)
            {
                for (int row = 0; row < 4; row++)
                for (int side = -1; side <= 1; side += 2)
                    CreateCarPart(name + " bus passenger window", car.transform,
                        new Vector3(0.92f - row * 0.62f, 0.83f, side * 0.91f),
                        new Vector3(0.48f, 0.52f, 0.035f), glass);
                CreateCarPart(name + " bus destination board", car.transform,
                    new Vector3(1.78f, 0.76f, 0f), new Vector3(0.045f, 0.2f, 0.92f), display);
                CreateCarPart(name + " bus roof cap", car.transform,
                    new Vector3(-0.12f, 1.28f, 0f), new Vector3(2.25f, 0.14f, 1.75f), bodyMaterial);
            }

            // Open framed cabin: glass panels leave the dashboard and seats visible.
            CreateCarPart(name + " windshield", car.transform, new Vector3(0.78f, 0.79f, 0f), new Vector3(0.07f, 0.62f, 1.34f), glass);
            CreateCarPart(name + " rear window", car.transform, new Vector3(-1.02f, 0.79f, 0f), new Vector3(0.07f, 0.58f, 1.28f), glass);
            for (int side = -1; side <= 1; side += 2)
            {
                // Four hinged side doors, each with a framed window and interior trim.
                // Side glazing is attached to the animated door panels below.
                CreateCarPart(name + " cabin pillar", car.transform, new Vector3(-0.1f, 0.83f, side * 0.75f), new Vector3(1.7f, 0.08f, 0.09f), bodyMaterial);
                CreateCarPart(name + " door inner trim", car.transform, new Vector3(-0.08f, 0.28f, side * 0.77f), new Vector3(1.62f, 0.42f, 0.1f), interior);
                CreateCarPart(name + " door armrest", car.transform, new Vector3(-0.05f, 0.49f, side * 0.79f), new Vector3(0.62f, 0.07f, 0.12f), metal);
                CreateCarPart(name + " door handle", car.transform, new Vector3(-0.52f, 0.43f, side * 0.85f), new Vector3(0.2f, 0.045f, 0.035f), alloy);
            }
            Transform[] doorHinges = new Transform[4];
            int doorIndex = 0;
            for (int side = -1; side <= 1; side += 2)
            for (int door = 0; door < 2; door++)
            {
                float hingeX = door == 0 ? 0.58f : -0.72f;
                GameObject hinge = new GameObject(name + " animated " + (door == 0 ? "front" : "rear") + " door hinge");
                hinge.transform.SetParent(car.transform, false);
                hinge.transform.localPosition = new Vector3(hingeX, 0.28f, side * 0.79f);
                float panelLength = door == 0 ? 0.92f : 0.78f;
                CreateCarPart(name + " door outer panel", hinge.transform,
                    new Vector3(-panelLength * 0.5f, 0f, side * 0.025f),
                    new Vector3(panelLength, 0.42f, 0.07f), bodyMaterial);
                CreateCarPart(name + " door glass", hinge.transform,
                    new Vector3(-panelLength * 0.5f, 0.36f, side * 0.02f),
                    new Vector3(panelLength * 0.92f, 0.34f, 0.035f), glass);
                CreateCarPart(name + " door handle", hinge.transform,
                    new Vector3(-panelLength * 0.72f, 0.12f, side * 0.07f),
                    new Vector3(0.13f, 0.045f, 0.025f), alloy);
                doorHinges[doorIndex++] = hinge.transform;
            }
            CarDoorController doorController = car.AddComponent<CarDoorController>();
            doorController.Configure(doorHinges);

            CreateCarPart(name + " roof", car.transform, new Vector3(-0.12f, 1.09f, 0f), new Vector3(1.72f, 0.12f, 1.48f), bodyMaterial);
            if (style == VehicleStyle.Taxi)
                CreateCarPart(name + " taxi roof sign", car.transform, new Vector3(0.05f, 1.2f, 0f), new Vector3(0.48f, 0.12f, 0.34f), headlamp);
            // Dashboard, instrument binnacle, digital display and centre console.
            CreateCarPart(name + " dashboard", car.transform, new Vector3(0.62f, 0.48f, 0f), new Vector3(0.38f, 0.28f, 1.42f), interior);
            CreateCarPart(name + " instrument cluster", car.transform, new Vector3(0.79f, 0.67f, -0.39f), new Vector3(0.12f, 0.19f, 0.42f), metal);
            CreateCarPart(name + " instrument display", car.transform, new Vector3(0.855f, 0.68f, -0.39f), new Vector3(0.025f, 0.11f, 0.31f), display);
            CreateCarPart(name + " centre console", car.transform, new Vector3(0.02f, 0.32f, 0f), new Vector3(0.72f, 0.16f, 0.34f), interior);
            CreateCarPart(name + " infotainment screen", car.transform, new Vector3(0.48f, 0.69f, 0.02f), new Vector3(0.035f, 0.2f, 0.34f), display);
            CreateCarPart(name + " gear selector", car.transform, new Vector3(-0.02f, 0.52f, 0.02f), new Vector3(0.13f, 0.28f, 0.13f), metal);
            CreateCarPart(name + " rear view mirror", car.transform, new Vector3(0.63f, 1.0f, 0f), new Vector3(0.08f, 0.07f, 0.34f), metal);
            // Driver and passenger seats, plus rear bench and headrests.
            for (int side = -1; side <= 1; side += 2)
            {
                float seatZ = side * 0.39f;
                CreateCarPart(name + " front seat cushion", car.transform, new Vector3(-0.34f, 0.26f, seatZ), new Vector3(0.62f, 0.18f, 0.5f), seatFabric);
                CreateCarPart(name + " front seat back", car.transform, new Vector3(-0.72f, 0.56f, seatZ), new Vector3(0.18f, 0.64f, 0.5f), seatFabric);
                CreateCarPart(name + " front headrest", car.transform, new Vector3(-0.78f, 0.94f, seatZ), new Vector3(0.2f, 0.2f, 0.34f), seatFabric);
                CreateCarPart(name + " rear seat cushion", car.transform, new Vector3(-0.98f, 0.25f, seatZ * 0.85f), new Vector3(0.38f, 0.16f, 0.54f), seatFabric);
            }
            CreateCarPart(name + " steering column", car.transform, new Vector3(0.54f, 0.58f, -0.39f), new Vector3(0.22f, 0.12f, 0.12f), metal);
            GameObject steeringWheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            steeringWheel.name = name + " steering wheel";
            steeringWheel.transform.SetParent(car.transform, false);
            steeringWheel.transform.localPosition = new Vector3(0.67f, 0.72f, -0.39f);
            steeringWheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            steeringWheel.transform.localScale = new Vector3(0.43f, 0.035f, 0.43f);
            steeringWheel.GetComponent<Renderer>().sharedMaterial = interior;
            DisableVisualCollider(steeringWheel);
            GameObject speedTextObject = new GameObject(name + " digital speedometer text");
            speedTextObject.transform.SetParent(car.transform, false);
            speedTextObject.transform.localPosition = new Vector3(0.88f, 0.69f, -0.39f);
            speedTextObject.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            TextMesh speedText = speedTextObject.AddComponent<TextMesh>();
            speedText.text = "000 km/h";
            speedText.fontSize = 48;
            speedText.characterSize = 0.018f;
            speedText.anchor = TextAnchor.MiddleCenter;
            speedText.color = new Color(0.2f, 0.9f, 1f);

            CreateCarPart(name + " left side mirror", car.transform, new Vector3(0.55f, 0.77f, -0.94f), new Vector3(0.25f, 0.16f, 0.18f), metal);
            CreateCarPart(name + " right side mirror", car.transform, new Vector3(0.55f, 0.77f, 0.94f), new Vector3(0.25f, 0.16f, 0.18f), metal);
            CreateCarPart(name + " footwell", car.transform, new Vector3(0.35f, 0.08f, -0.38f), new Vector3(0.45f, 0.08f, 0.42f), interior);

            GameObject cockpitAnchor = new GameObject(name + " cockpit camera anchor");
            cockpitAnchor.transform.SetParent(car.transform, false);
            cockpitAnchor.transform.localPosition = new Vector3(0.52f, 0.92f, -0.05f);
            cockpitAnchor.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            rideable.ConfigureCockpit(cockpitAnchor.transform);
            Light[] headlamps = new Light[2];
            for (int lampIndex = 0; lampIndex < 2; lampIndex++)
            {
                GameObject lampObject = new GameObject(name + " functional headlight " + (lampIndex + 1));
                lampObject.transform.SetParent(car.transform, false);
                lampObject.transform.localPosition = new Vector3(1.82f, 0.12f, lampIndex == 0 ? -0.48f : 0.48f);
                lampObject.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                Light lamp = lampObject.AddComponent<Light>();
                lamp.type = LightType.Spot;
                lamp.range = 24f;
                lamp.spotAngle = 52f;
                lamp.intensity = 2.1f;
                lamp.shadows = LightShadows.None;
                lamp.enabled = false;
                headlamps[lampIndex] = lamp;
            }
            rideable.ConfigureHeadlights(headlamps);

            Transform[] wheelVisuals = new Transform[4];
            Transform[] suspensionPivots = new Transform[4];
            int wheelIndex = 0;
            for (int side = -1; side <= 1; side += 2)
            {
                for (int axle = -1; axle <= 1; axle += 2)
                {
                    GameObject suspension = new GameObject(name + " suspension pivot");
                    suspension.transform.SetParent(car.transform, false);
                    suspension.transform.localPosition = new Vector3(axle * 1.12f, -0.18f, side * 0.91f);
                    suspensionPivots[wheelIndex] = suspension.transform;
                    GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    wheel.name = name + (axle > 0 ? " front tyre" : " rear tyre");
                    wheel.transform.SetParent(suspension.transform, false);
                    wheel.transform.localPosition = Vector3.zero;
                    wheel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    wheel.transform.localScale = new Vector3(0.68f, 0.16f, 0.68f);
                    wheel.GetComponent<Renderer>().sharedMaterial = rubber;
                    DisableVisualCollider(wheel);
                    wheelVisuals[wheelIndex++] = wheel.transform;

                    GameObject hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    hub.name = name + " alloy wheel hub";
                    hub.transform.SetParent(suspension.transform, false);
                    hub.transform.localPosition = new Vector3(0f, 0f, side * 0.165f);
                    hub.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    hub.transform.localScale = new Vector3(0.34f, 0.17f, 0.34f);
                    hub.GetComponent<Renderer>().sharedMaterial = alloy;
                    DisableVisualCollider(hub);
                }
            }

            rideable.ConfigureDrivingVisuals(steeringWheel.transform, wheelVisuals, speedText, suspensionPivots);

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject front = CreateCube(name + " front headlamp", root,
                    position + new Vector3(1.87f, 0.08f, side * 0.59f),
                    new Vector3(0.06f, 0.22f, 0.42f), headlamp);
                front.transform.SetParent(car.transform, true);
                DisableVisualCollider(front);

                GameObject rear = CreateCube(name + " rear tail lamp", root,
                    position + new Vector3(-1.87f, 0.08f, side * 0.59f),
                    new Vector3(0.06f, 0.22f, 0.42f), tailLamp);
                rear.transform.SetParent(car.transform, true);
                DisableVisualCollider(rear);
            }

            GameObject bumper = CreateCube(name + " front bumper", root,
                position + new Vector3(1.88f, -0.24f, 0f),
                new Vector3(0.16f, 0.16f, 1.72f), alloy);
            bumper.transform.SetParent(car.transform, true);
            DisableVisualCollider(bumper);
        }

        private static GameObject CreateCarPart(string name, Transform parent, Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            DisableVisualCollider(part);
            return part;
        }

        private static Material GlassMaterial()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) return MaterialFor(new Color(0.055f, 0.12f, 0.17f));

            Material material = new Material(shader);
            material.name = "Citygame vehicle glass";
            Color tint = new Color(0.16f, 0.28f, 0.34f, 0.28f);
            material.color = tint;
            if (material.HasProperty("_Surface"))
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_ZWrite", 0f);
                material.renderQueue = 3000;
            }
            else if (material.HasProperty("_Mode"))
            {
                material.SetFloat("_Mode", 3f);
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.DisableKeyword("_ALPHATEST_ON");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.renderQueue = 3000;
            }
            return material;
        }

        private static void DisableVisualCollider(GameObject visual)
        {
            Collider visualCollider = visual.GetComponent<Collider>();
            if (visualCollider != null) visualCollider.enabled = false;
        }

        private static void BuildPedestrianCrossings(Transform root)
        {
            Material paint = MaterialFor(new Color(0.91f, 0.90f, 0.84f));
            // Zebra crossings at the three junctions on each connector.
            float[] connectorX = { -34f, 34f };
            float[] junctionZ = { -18f, 0f, 18f };
            foreach (float x in connectorX)
            {
                foreach (float z in junctionZ)
                {
                    for (int stripe = 0; stripe < 7; stripe++)
                    {
                        float stripeZ = z - 3.0f + stripe * 1.0f;
                        CreateCube("Zebra crossing stripe", root,
                            new Vector3(x, 0.025f, stripeZ),
                            new Vector3(7.2f, 0.035f, 0.42f), paint);
                    }
                }
            }
            // A short crossing on the main avenue near the market entrance.
            for (int stripe = 0; stripe < 7; stripe++)
            {
                float stripeX = -4.2f + stripe * 1.0f;
                CreateCube("Market entrance zebra crossing stripe", root,
                    new Vector3(stripeX, 0.026f, 5.0f),
                    new Vector3(0.42f, 0.035f, 2.2f), paint);
            }
        }

        private static void BuildStreetLights(Transform root)
        {
            Material poleMaterial = MaterialFor(new Color(0.16f, 0.18f, 0.20f));
            Material lampMaterial = MaterialFor(new Color(0.92f, 0.82f, 0.58f));
            // Static emissive-looking lamp heads provide street detail without
            // adding dozens of expensive real-time lights on mobile.
            for (int i = 0; i < 8; i++)
            {
                float x = -31.5f + i * 9f;
                for (int side = -1; side <= 1; side += 2)
                {
                    float z = side * 8.1f;
                    CreateCube("Lagos streetlight pole", root,
                        new Vector3(x, 2.6f, z), new Vector3(0.16f, 5.2f, 0.16f), poleMaterial);
                    CreateCube("Lagos streetlight arm", root,
                        new Vector3(x + 0.55f, 5.05f, z), new Vector3(1.2f, 0.12f, 0.14f), poleMaterial);
                    CreateCube("Lagos streetlight lamp", root,
                        new Vector3(x + 1.08f, 4.96f, z), new Vector3(0.42f, 0.16f, 0.32f), lampMaterial);
                }
            }
        }

        private static void BuildPedestrians(Transform root)
        {
            for (int i = 0; i < 8; i++)
            {
                GameObject pedestrian = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                pedestrian.name = "Lagos Sidewalk Pedestrian " + (i + 1);
                pedestrian.transform.SetParent(root, false);
                pedestrian.transform.position = new Vector3(-34f + i * 9f, 0.9f, i % 2 == 0 ? 7.5f : -7.5f) + root.position;
                pedestrian.transform.localScale = new Vector3(1.2f, 1f, 1.2f);
                pedestrian.AddComponent<ProceduralCitizenVisual>();
                CitygameCharacterAssetBinder importedCharacter =
                    pedestrian.AddComponent<CitygameCharacterAssetBinder>();
                importedCharacter.Configure(i % 2 == 0 ? "character_male" : "character_female");
                SidewalkPedestrian walker = pedestrian.AddComponent<SidewalkPedestrian>();
                walker.Configure(root.position.x - 38f, root.position.x + 38f, root.position.z + (i % 2 == 0 ? 7.5f : -7.5f));
            }
        }

        private static void CreateBuilding(Transform root, string name, Vector3 position, Vector3 size, Material material, BusinessCategory category)
        {
            Material glass = MaterialFor(new Color(0.16f, 0.28f, 0.38f));
            Material trim = MaterialFor(new Color(0.78f, 0.72f, 0.62f));
            Material doorMaterial = MaterialFor(new Color(0.12f, 0.10f, 0.08f));
            Material frameMaterial = MaterialFor(new Color(0.34f, 0.30f, 0.24f));

            // Form a building shell with a visible ground-floor entrance instead of
            // a solid cube. The door opening is aligned with the BusinessSpot.
            float groundFloorHeight = Mathf.Min(1.8f, size.y * 0.42f);
            float frontZ = position.z - size.z * 0.5f;
            float sideWidth = Mathf.Max(0.65f, (size.x - 1.6f) * 0.5f);
            float sideCenterOffset = 0.8f + sideWidth * 0.5f;

            CreateCube(name + " upper building mass", root,
                position + Vector3.up * (groundFloorHeight + (size.y - groundFloorHeight) * 0.5f),
                new Vector3(size.x, Mathf.Max(0.2f, size.y - groundFloorHeight), size.z), material);
            CreateCube(name + " ground floor left frontage", root,
                new Vector3(position.x - sideCenterOffset, position.y + groundFloorHeight * 0.5f, frontZ),
                new Vector3(sideWidth, groundFloorHeight, 0.22f), material);
            CreateCube(name + " ground floor right frontage", root,
                new Vector3(position.x + sideCenterOffset, position.y + groundFloorHeight * 0.5f, frontZ),
                new Vector3(sideWidth, groundFloorHeight, 0.22f), material);
            CreateCube(name + " entrance lintel", root,
                new Vector3(position.x, position.y + groundFloorHeight - 0.12f, frontZ),
                new Vector3(1.6f, 0.24f, 0.22f), trim);
            GameObject entranceDoor = CreateCube(name + " entrance door", root,
                new Vector3(position.x, position.y + groundFloorHeight * 0.48f, frontZ - 0.06f),
                new Vector3(1.15f, groundFloorHeight * 0.88f, 0.08f), doorMaterial);
            // The door is a visual panel: the portal handles entry, so a solid
            // cube collider here would block the player before the trigger fires.
            DisableVisualCollider(entranceDoor);
            GameObject doorHandle = CreateCube(name + " door handle", root,
                new Vector3(position.x + 0.42f, position.y + groundFloorHeight * 0.48f, frontZ - 0.12f),
                new Vector3(0.06f, 0.28f, 0.04f), trim);
            DisableVisualCollider(doorHandle);
            CreateCube(name + " storefront glass left", root,
                new Vector3(position.x - size.x * 0.29f, position.y + groundFloorHeight * 0.52f, frontZ - 0.08f),
                new Vector3(size.x * 0.28f, groundFloorHeight * 0.68f, 0.08f), glass);
            CreateCube(name + " storefront glass right", root,
                new Vector3(position.x + size.x * 0.29f, position.y + groundFloorHeight * 0.52f, frontZ - 0.08f),
                new Vector3(size.x * 0.28f, groundFloorHeight * 0.68f, 0.08f), glass);

            // Side and rear shell details add depth and frame upper-storey windows.
            CreateCube(name + " left exterior wall", root,
                new Vector3(position.x - size.x * 0.5f, position.y + size.y * 0.5f, position.z),
                new Vector3(0.22f, size.y, size.z), material);
            CreateCube(name + " right exterior wall", root,
                new Vector3(position.x + size.x * 0.5f, position.y + size.y * 0.5f, position.z),
                new Vector3(0.22f, size.y, size.z), material);
            CreateCube(name + " rear exterior wall", root,
                new Vector3(position.x, position.y + size.y * 0.5f, position.z + size.z * 0.5f),
                new Vector3(size.x, size.y, 0.22f), material);

            int floors = Mathf.Max(1, Mathf.FloorToInt(size.y / 2.1f));
            int windowsPerFloor = Mathf.Max(2, Mathf.FloorToInt(size.x / 2.1f));
            float windowWidth = Mathf.Min(1.05f, size.x / (windowsPerFloor + 1f));
            for (int floor = 0; floor < floors; floor++)
            {
                float windowY = position.y + groundFloorHeight + 0.7f + floor * (size.y / floors);
                for (int window = 0; window < windowsPerFloor; window++)
                {
                    float windowX = position.x - size.x * 0.5f + (window + 1) * (size.x / (windowsPerFloor + 1f));
                    CreateCube(name + " facade upper window", root,
                        new Vector3(windowX, windowY, frontZ - 0.055f),
                        new Vector3(windowWidth, 0.72f, 0.08f), glass);
                }
                if (floor > 0)
                    CreateCube(name + " facade floor trim", root,
                        new Vector3(position.x, position.y + groundFloorHeight + floor * (size.y / floors), frontZ - 0.07f),
                        new Vector3(size.x * 0.96f, 0.09f, 0.1f), trim);
            }

            GameObject spotObject = new GameObject(name + " business interaction point");
            spotObject.transform.SetParent(root, false);
            spotObject.transform.position = new Vector3(position.x, position.y, frontZ - 1.1f) + root.position;
            BusinessSpot spot = spotObject.AddComponent<BusinessSpot>();
            spot.Configure(name, category);
            BusinessDoorPortal doorway = spotObject.AddComponent<BusinessDoorPortal>();
            doorway.ConfigureEntry(name, category, position);
            Material signMaterial = MaterialFor(new Color(0.12f, 0.16f, 0.2f));
            CreateCube(name + " signboard", root,
                position + new Vector3(0, size.y + 0.45f, frontZ - 0.01f),
                new Vector3(size.x * 0.8f, 0.6f, 0.2f), signMaterial);
            CreateCube(name + " signboard top trim", root,
                position + new Vector3(0, size.y + 0.78f, frontZ - 0.02f),
                new Vector3(size.x * 0.82f, 0.07f, 0.24f), trim);

            // Ground-floor shop awning and slim supports make storefronts read
            // as distinct Lagos businesses from the street camera.
            Material awning = MaterialFor(new Color(0.72f, 0.24f, 0.10f));
            CreateCube(name + " storefront awning", root,
                new Vector3(position.x, position.y + groundFloorHeight + 0.12f, frontZ - 0.62f),
                new Vector3(size.x * 0.92f, 0.16f, 1.25f), awning);
            for (int side = -1; side <= 1; side += 2)
            {
                CreateCube(name + " awning support", root,
                    new Vector3(position.x + side * (size.x * 0.43f), position.y + groundFloorHeight * 0.5f, frontZ - 1.12f),
                    new Vector3(0.09f, groundFloorHeight, 0.09f), trim);
            }

            // Add recognizable Lagos residential/commercial rooftop equipment and
            // facade-mounted cooling units. All details are visual-only.
            Material acBody = MaterialFor(new Color(0.78f, 0.80f, 0.78f));
            Material acGrille = MaterialFor(new Color(0.24f, 0.27f, 0.28f));
            Material roofTrim = MaterialFor(new Color(0.56f, 0.53f, 0.47f));
            float facadeY = position.y + groundFloorHeight + 0.72f;
            for (int unit = -1; unit <= 1; unit += 2)
            {
                Vector3 acPosition = new Vector3(position.x + unit * size.x * 0.31f,
                    facadeY, frontZ - 0.16f);
                GameObject ac = CreateCube(name + " exterior AC condenser", root,
                    acPosition, new Vector3(0.72f, 0.48f, 0.34f), acBody);
                GameObject grille = CreateCube(name + " AC front grille", root,
                    acPosition + new Vector3(0f, 0f, -0.19f),
                    new Vector3(0.43f, 0.30f, 0.035f), acGrille);
                DisableVisualCollider(ac);
                DisableVisualCollider(grille);
            }

            // Low parapet around the roofline gives flat-roof buildings a
            // finished silhouette common to many urban Lagos properties.
            float roofY = position.y + size.y;
            CreateCube(name + " roof parapet front", root,
                new Vector3(position.x, roofY + 0.18f, frontZ),
                new Vector3(size.x, 0.36f, 0.2f), roofTrim);
            CreateCube(name + " roof parapet rear", root,
                new Vector3(position.x, roofY + 0.18f, position.z + size.z * 0.5f),
                new Vector3(size.x, 0.36f, 0.2f), roofTrim);
            for (int side = -1; side <= 1; side += 2)
            {
                CreateCube(name + " roof parapet side", root,
                    new Vector3(position.x + side * size.x * 0.5f, roofY + 0.18f, position.z),
                    new Vector3(0.2f, 0.36f, size.z), roofTrim);
            }

            // A compact rooftop water tank and stand add a distinct local
            // architectural detail without introducing another imported asset.
            if (size.y >= 5f)
            {
                Material tankMaterial = MaterialFor(new Color(0.20f, 0.31f, 0.43f));
                Material standMaterial = MaterialFor(new Color(0.25f, 0.26f, 0.27f));
                Vector3 tankCentre = new Vector3(position.x + size.x * 0.27f,
                    roofY + 1.05f, position.z + size.z * 0.18f);
                GameObject tank = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                tank.name = name + " rooftop water tank";
                tank.transform.SetParent(root, false);
                tank.transform.position = tankCentre + root.position;
                tank.transform.localScale = new Vector3(1.15f, 1.05f, 1.15f);
                tank.GetComponent<Renderer>().sharedMaterial = tankMaterial;
                DisableVisualCollider(tank);
                for (int leg = -1; leg <= 1; leg += 2)
                for (int depth = -1; depth <= 1; depth += 2)
                {
                    GameObject support = CreateCube(name + " water tank stand",
                        root, tankCentre + new Vector3(leg * 0.42f, -0.72f, depth * 0.42f),
                        new Vector3(0.09f, 0.72f, 0.09f), standMaterial);
                    DisableVisualCollider(support);
                }
            }

            // Narrow upper-floor balcony ledges with rails add depth without
            // requiring expensive transparent materials or extra lighting.
            if (size.y >= 5f)
            {
                float balconyY = position.y + groundFloorHeight + 0.18f;
                CreateCube(name + " balcony floor", root,
                    new Vector3(position.x, balconyY, frontZ - 0.42f),
                    new Vector3(size.x * 0.76f, 0.14f, 0.9f), trim);
                CreateCube(name + " balcony front rail", root,
                    new Vector3(position.x, balconyY + 0.52f, frontZ - 0.82f),
                    new Vector3(size.x * 0.76f, 0.08f, 0.08f), frameMaterial);
                for (int rail = -1; rail <= 1; rail++)
                {
                    CreateCube(name + " balcony rail post", root,
                        new Vector3(position.x + rail * size.x * 0.25f, balconyY + 0.28f, frontZ - 0.82f),
                        new Vector3(0.07f, 0.55f, 0.07f), frameMaterial);
                }
            }
        }

        // Keep one procedural sky material across scene rebuilds to avoid leaking
        // duplicate skybox materials when the runtime regenerates the city.
        private static Material tropicalSkyMaterial;

        private static void ConfigureTropicalSky()
        {
            if (tropicalSkyMaterial == null)
            {
                Shader skyShader = Shader.Find("Skybox/Procedural");
                if (skyShader == null) return;

                tropicalSkyMaterial = new Material(skyShader);
                tropicalSkyMaterial.name = "Citygame tropical sky";
                if (tropicalSkyMaterial.HasProperty("_AtmosphereThickness")) tropicalSkyMaterial.SetFloat("_AtmosphereThickness", 1.15f);
                if (tropicalSkyMaterial.HasProperty("_SkyTint")) tropicalSkyMaterial.SetColor("_SkyTint", new Color(0.48f, 0.66f, 0.88f));
                if (tropicalSkyMaterial.HasProperty("_GroundColor")) tropicalSkyMaterial.SetColor("_GroundColor", new Color(0.42f, 0.38f, 0.32f));
                if (tropicalSkyMaterial.HasProperty("_Exposure")) tropicalSkyMaterial.SetFloat("_Exposure", 1.12f);
                if (tropicalSkyMaterial.HasProperty("_SunSize")) tropicalSkyMaterial.SetFloat("_SunSize", 0.035f);
            }

            RenderSettings.skybox = tropicalSkyMaterial;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
            RenderSettings.ambientIntensity = 1.1f;
            DynamicGI.UpdateEnvironment();
        }

        private static GameObject CreateCube(string name, Transform root, Vector3 position, Vector3 scale, Material material)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(root, false);
            obj.transform.position = position + root.position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        // Reuse materials by color instead of allocating a unique material for every
        // window, curb, tree and prop. This keeps the procedural mobile scene lighter.
        private static readonly System.Collections.Generic.Dictionary<Color, Material> MaterialCache =
            new System.Collections.Generic.Dictionary<Color, Material>();

        private sealed class SurfaceTextureSet
        {
            public Texture2D albedo;
            public Texture2D normal;
            public float tiling;
        }

        private static readonly System.Collections.Generic.Dictionary<int, SurfaceTextureSet> SurfaceTextures =
            new System.Collections.Generic.Dictionary<int, SurfaceTextureSet>();

        // Generate compact, tileable surface detail at runtime. These maps are shared
        // by the material cache, so the city gains texture variation without creating
        // a separate texture for every window, curb or building part.
        private static SurfaceTextureSet GetSurfaceTextures(int surfaceType)
        {
            if (SurfaceTextures.TryGetValue(surfaceType, out SurfaceTextureSet existing) &&
                existing != null && existing.albedo != null && existing.normal != null)
                return existing;

            int quality = QualitySettings.GetQualityLevel();
            int size = quality >= 2 ? 256 : quality == 1 ? 128 : 64;
            Texture2D albedo = new Texture2D(size, size, TextureFormat.RGBA32, true, false);
            Texture2D normal = new Texture2D(size, size, TextureFormat.RGBA32, true, true);
            albedo.name = "Citygame shared surface albedo " + surfaceType;
            normal.name = "Citygame shared surface normal " + surfaceType;
            albedo.wrapMode = TextureWrapMode.Repeat;
            normal.wrapMode = TextureWrapMode.Repeat;
            albedo.filterMode = FilterMode.Trilinear;
            normal.filterMode = FilterMode.Trilinear;
            albedo.anisoLevel = 4;
            normal.anisoLevel = 4;

            float[,] heights = new float[size, size];
            Color32[] albedoPixels = new Color32[size * size];
            Color32[] normalPixels = new Color32[size * size];
            float frequency = surfaceType == 0 ? 7.5f : surfaceType == 2 ? 5.5f : 4.2f;
            float detailFrequency = surfaceType == 0 ? 31f : 19f;
            float seed = surfaceType * 17.31f + 4.7f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;
                    float v = (float)y / size;
                    float broad = Mathf.PerlinNoise(u * frequency + seed, v * frequency + seed * 0.37f);
                    float detail = Mathf.PerlinNoise(u * detailFrequency + seed * 1.7f, v * detailFrequency + seed);
                    float grain = (Mathf.PerlinNoise(u * size * 0.42f + seed, v * size * 0.42f + seed * 2f) - 0.5f);
                    float h = broad * 0.62f + detail * 0.28f + grain * 0.10f;
                    heights[x, y] = h;

                    float variation = 0.91f + h * (surfaceType == 0 ? 0.17f : 0.13f);
                    if (surfaceType == 2)
                        variation *= 0.96f + detail * 0.08f;
                    byte shade = (byte)Mathf.Clamp(Mathf.RoundToInt(variation * 255f), 0, 255);
                    int index = y * size + x;
                    albedoPixels[index] = new Color32(shade, shade, shade, 255);
                }
            }

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int left = (x + size - 1) % size;
                    int right = (x + 1) % size;
                    int down = (y + size - 1) % size;
                    int up = (y + 1) % size;
                    float dx = (heights[right, y] - heights[left, y]) * (surfaceType == 0 ? 1.7f : 1.15f);
                    float dy = (heights[x, up] - heights[x, down]) * (surfaceType == 0 ? 1.7f : 1.15f);
                    Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                    normalPixels[y * size + x] = new Color32(
                        (byte)Mathf.Clamp(Mathf.RoundToInt((n.x * 0.5f + 0.5f) * 255f), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt((n.y * 0.5f + 0.5f) * 255f), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt((n.z * 0.5f + 0.5f) * 255f), 0, 255), 255);
                }
            }

            albedo.SetPixels32(albedoPixels);
            normal.SetPixels32(normalPixels);
            albedo.Apply(true, true);
            normal.Apply(true, true);

            SurfaceTextureSet created = new SurfaceTextureSet
            {
                albedo = albedo,
                normal = normal,
                tiling = surfaceType == 0 ? 4f : surfaceType == 2 ? 2.5f : 2f
            };
            SurfaceTextures[surfaceType] = created;
            return created;
        }

        private static int SelectSurfaceType(Color color)
        {
            float max = Mathf.Max(color.r, Mathf.Max(color.g, color.b));
            float min = Mathf.Min(color.r, Mathf.Min(color.g, color.b));
            float brightness = (color.r + color.g + color.b) / 3f;
            float saturation = max <= 0.001f ? 0f : (max - min) / max;

            if (brightness < 0.27f && saturation < 0.42f) return 0; // asphalt / dark paving
            if (color.g > color.r * 1.18f && color.g > color.b * 1.12f) return 2; // planted areas
            if (saturation < 0.18f) return 1; // concrete / stone
            return 3; // painted plaster / masonry
        }

        private static Material MaterialFor(Color color)
        {
            if (MaterialCache.TryGetValue(color, out Material cached) && cached != null)
                return cached;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) return null;

            Material material = new Material(shader);
            material.color = color;
            material.name = "Citygame shared textured material " + color;

            SurfaceTextureSet maps = GetSurfaceTextures(SelectSurfaceType(color));
            if (material.HasProperty("_BaseMap"))
            {
                material.SetTexture("_BaseMap", maps.albedo);
                material.SetTextureScale("_BaseMap", Vector2.one * maps.tiling);
            }
            else if (material.HasProperty("_MainTex"))
            {
                material.SetTexture("_MainTex", maps.albedo);
                material.mainTextureScale = Vector2.one * maps.tiling;
            }

            if (material.HasProperty("_BumpMap"))
            {
                material.SetTexture("_BumpMap", maps.normal);
                material.SetFloat("_BumpScale", 0.28f);
                material.EnableKeyword("_NORMALMAP");
            }
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", SelectSurfaceType(color) == 0 ? 0.08f : 0.02f);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", SelectSurfaceType(color) == 0 ? 0.18f : 0.28f);

            MaterialCache[color] = material;
            return material;
        }
    }
}
