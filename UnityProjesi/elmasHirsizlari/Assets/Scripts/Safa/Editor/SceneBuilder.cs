using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

public static class SceneBuilder
{
    const string ScenePath = "Assets/Scenes/Main.unity", DataFolder = "Assets/Settings/Oyun";
    static readonly LayerMask Obstacles = 1 << MapParts.ObstacleLayer;

    static Transform game, points;
    static InputActionAsset controls;
    static PlayerController player;
    static Companion companion;

    [MenuItem("Elmas Hırsızları/Sahneyi Kur")]
    static void BuildFromMenu()
    {
        if (EditorUtility.DisplayDialog("Sahneyi Kur", "\"Harita\" ve \"Oyun\" nesneleri silinip yeniden kurulacak. Sahnede elle yaptığın değişiklikler gider.", "Yeniden kur", "Vazgeç"))
            Build();
    }

    public static void Build()
    {
        if (EditorSceneManager.GetActiveScene().path != ScenePath) EditorSceneManager.OpenScene(ScenePath);
        ModelLibrary.EnsureFolder(DataFolder);
        ProjectSetup.Apply();
        controls = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Input/Controls.inputactions");

        Transform map = MapBuilder.Build();
        BakeNavMesh(map);

        GameObject old = GameObject.Find("Oyun");
        if (old != null) Object.DestroyImmediate(old);
        game = new GameObject("Oyun").transform;
        points = MapParts.Group("Noktalar", game);

        BuildPlayer();
        BuildCompanion();
        Quest[] quests = { BuildWarehouse(), BuildStealth(), BuildChase(), BuildButterflies(), BuildLoadingRamp() };
        FollowCamera followCamera = BuildCamera();
        BuildManager(quests, followCamera);
        BuildLight();
        BuildInterface(((StealthQuest)quests[1]).guards);
        BuildEffects();
        MapBuilder.Lights.gameObject.AddComponent<RoomLights>().player = player.transform;

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    static void BakeNavMesh(Transform map)
    {
        var blocked = map.gameObject.AddComponent<NavMeshModifier>();
        blocked.overrideArea = true;
        blocked.area = NavMesh.GetAreaFromName("Not Walkable");
        foreach (Collider c in map.GetComponentsInChildren<Collider>())
        {
            if (c.gameObject.layer != MapParts.GroundLayer) continue;
            var floor = c.gameObject.AddComponent<NavMeshModifier>();
            floor.overrideArea = true;
            floor.area = 0;
        }

        var surface = map.gameObject.AddComponent<NavMeshSurface>();
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.collectObjects = CollectObjects.Children;
        surface.layerMask = Obstacles | 1 << MapParts.GroundLayer;
        surface.overrideVoxelSize = true;
        surface.voxelSize = 0.1f;
        surface.BuildNavMesh();
        string path = DataFolder + "/NavMesh.asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(surface.navMeshData, path);
    }

    static GameObject Character(string name, string model, Vector3 position, float yaw)
    {
        var character = new GameObject(name) { layer = MapParts.CharacterLayer };
        character.transform.SetParent(game, false);
        character.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        var body = character.AddComponent<CharacterController>();
        body.radius = 0.35f;
        body.height = 1.7f;
        body.center = Vector3.up * 0.9f;
        body.stepOffset = 0.2f;

        var visual = (GameObject)PrefabUtility.InstantiatePrefab(ModelLibrary.Prefab(model), character.transform);
        character.AddComponent<CharacterAnimator>().animator = visual.GetComponent<Animator>();
        return character;
    }

    static void BuildPlayer()
    {
        player = Character("Oyuncu", "Oyuncu", new Vector3(4f, 0f, 56f), 180f).AddComponent<PlayerController>();
        player.controls = controls;
        player.gameObject.AddComponent<PlayerHealth>();
        MapParts.PointLight("Oyuncu Isigi", new Vector3(0f, 3.2f, -0.8f), new Color(1f, 0.9f, 0.75f), 7f, 7f, player.transform);
    }

    static void BuildCompanion()
    {
        GameObject c = Character("Ortak", "Ortak", new Vector3(5.5f, 0f, 56f), 180f);
        c.AddComponent<Vehicle>().maxSpeed = 5.6f;
        c.AddComponent<PathFollower>().areaCosts = new[] { new AreaCost { area = "Islak", cost = 2f } };
        companion = c.AddComponent<Companion>();
        companion.player = player;
        companion.playerHealth = player.GetComponent<PlayerHealth>();
        companion.obstacles = Obstacles;

        Transform marker = MapParts.Group("Isaret Oku", game);
        Transform arrow = MapParts.Group("Ok", marker);
        MapParts.Box("Govde", new Vector3(0f, 0.55f, 0f), new Vector3(0.16f, 0.6f, 0.16f), "Isaret", arrow);
        Transform head = MapParts.Box("Uc", Vector3.zero, new Vector3(0.42f, 0.42f, 0.16f), "Isaret", arrow);
        head.localRotation = Quaternion.Euler(0f, 0f, 45f);
        foreach (Transform t in arrow) GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);
        companion.marker = marker.gameObject.AddComponent<Marker>();
        companion.marker.arrow = arrow;
    }

    static Transform Point(string name, float x, float z, float yaw = 0f)
    {
        Transform point = MapParts.Group(name, points);
        point.SetPositionAndRotation(new Vector3(x, 0f, z), Quaternion.Euler(0f, yaw, 0f));
        return point;
    }

    static T NewQuest<T>(string title, Door exit, Vector2 checkpoint, Vector2 companionOffset, float yaw) where T : Quest
    {
        var quest = new GameObject(title).AddComponent<T>();
        quest.transform.SetParent(game, false);
        quest.title = title;
        quest.exitDoor = exit;
        quest.playerCheckpoint = Point(title + " kayit", checkpoint.x, checkpoint.y, yaw);
        quest.companionCheckpoint = Point(title + " ortak", checkpoint.x + companionOffset.x, checkpoint.y + companionOffset.y, yaw);
        return quest;
    }

    static Quest BuildWarehouse()
    {
        var q = NewQuest<WarehouseQuest>("Bölüm 1: Depo", MapBuilder.K1, new Vector2(4f, 56f), new Vector2(2f, -1f), 90f);
        q.exitPoint = Point("Depo cikisi", 22.4f, 6f);
        q.middleDoor = MapBuilder.WarehouseDoor;
        q.laneA = Point("Yol A", 3f, 30f);
        q.laneB = Point("Yol B", 11.5f, 30f);
        q.laneC = Point("Yol C", 20.5f, 30f);
        return q;
    }

    static Quest BuildStealth()
    {
        var q = NewQuest<StealthQuest>("Bölüm 2: Sergi salonları", MapBuilder.K2, new Vector2(25.6f, 6f), new Vector2(0f, -1.6f), 90f);
        q.guards = new[]
        {
            BuildGuard("Bekci 1", new Vector2(37.8f, 14.5f), new(30f, 14.5f), new(30f, 26.3f), new(26f, 26.3f), new(26f, 3.9f)),
            BuildGuard("Bekci 2", new Vector2(45.5f, 23.8f), new(45.5f, 10.6f), new(35.5f, 10.6f), new(35.5f, 2.6f)),
        };
        q.diamondPoint = Point("Elmasin yeri", 45.5f, 26.9f);
        q.pedestalDiamond = MapBuilder.PedestalDiamond;
        q.hidingObstacles = MapBuilder.Statues.ToArray();
        return q;
    }

    static Guard BuildGuard(string name, params Vector2[] patrol)
    {
        Vector2 first = patrol[0];
        GameObject g = Character(name, "Bekci", new Vector3(first.x, 0f, first.y), 180f);
        g.AddComponent<Vehicle>();
        g.AddComponent<PathFollower>();
        var vision = g.AddComponent<Vision>();
        vision.target = player.transform;
        vision.obstacles = Obstacles;
        g.AddComponent<Hearing>();
        g.AddComponent<SensoryMemory>();
        var guard = g.AddComponent<Guard>();
        guard.player = player;
        guard.patrolPoints = patrol.Select((p, i) => Point($"{name} devriye {i + 1}", p.x, p.y)).ToArray();

        Light torch = MapParts.SpotLight("El Feneri", Vector3.zero, Vector3.forward, new Color(1f, 0.93f, 0.7f), 260f, 62f, true, g.transform);
        torch.transform.localPosition = new Vector3(0f, 1.5f, 0.45f);
        torch.transform.localRotation = Quaternion.Euler(16f, 0f, 0f);
        torch.range = vision.viewDistance + 1.5f;
        return guard;
    }

    static Quest BuildChase()
    {
        var q = NewQuest<ChaseQuest>("Bölüm 3: Ana hol", MapBuilder.K3, new Vector2(46.2f, 15f), new Vector2(0f, -1.6f), 90f);
        GameObject t = Character("Rakip (kacak)", "Rakip", new Vector3(60f, 0f, 9f), 180f);
        var vehicle = t.AddComponent<Vehicle>();
        vehicle.maxForce = 14f;
        t.AddComponent<PathFollower>();
        var thief = t.AddComponent<RunawayThief>();
        thief.player = player;
        thief.companion = companion.GetComponent<Vehicle>();
        thief.hidingObstacles = MapBuilder.Boards.ToArray();
        thief.hallCenter = Point("Ana hol ortasi", 60f, 9f);
        thief.obstacles = Obstacles;
        thief.escapePoints = new Vector2[] { new(50f, 9f), new(50f, 21f), new(54f, 27.5f), new(66f, 27.5f), new(69f, 23f), new(68.8f, 9f), new(66f, 3f), new(54f, 3f), new(60f, 9.5f), new(60f, 23f) }
            .Select((p, i) => Point("Kacis noktasi " + (i + 1), p.x, p.y)).ToArray();
        thief.carriedDiamond = MapBuilder.Diamond("Tasinan Elmas", new Vector3(0f, 2.1f, 0f), 0.2f, t.transform);

        q.thief = thief;
        q.droppedDiamond = MapBuilder.Diamond("Yerdeki Elmas", new Vector3(60f, 0.6f, 9f), 0.32f, game).AddComponent<DiamondPickup>();
        q.pedestalDiamond = MapBuilder.PedestalDiamond;
        q.grabPoint = Point("Elmasin kapildigi yer", 44.6f, 25f);
        q.hallArea = Area("Ana hol alani", new Vector3(60f, 1f, 15f), new Vector3(23.5f, 2f, 29.5f));
        return q;
    }

    static BoxCollider Area(string name, Vector3 center, Vector3 size)
    {
        var area = MapParts.Group(name, game).gameObject.AddComponent<BoxCollider>();
        area.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
        area.isTrigger = true;
        area.transform.position = center;
        area.size = size;
        return area;
    }

    static Quest BuildButterflies()
    {
        var q = NewQuest<ButterflyQuest>("Bölüm 4: Kelebek salonu", MapBuilder.K4, new Vector2(60f, 32.6f), new Vector2(1.6f, 0f), 0f);
        var flock = MapParts.Group("Suru", game).gameObject.AddComponent<Flock>();
        flock.prefab = ButterflyPrefab();
        flock.settings = LoadOrCreate<FlockSettings>(DataFolder + "/SuruAyarlari.asset");
        flock.hallArea = Area("Kelebek salonu alani", new Vector3(60f, 1f, 45f), new Vector3(23.5f, 2f, 29.5f));
        flock.cageArea = Area("Kafes alani", new Vector3(60f, 1f, 45f), new Vector3(6f, 2f, 7.5f));
        flock.threats = new[] { player.transform, companion.transform };
        q.flock = flock;

        var laser = q.gameObject.AddComponent<LaserVisual>();
        laser.quest = q;
        laser.beams = MapBuilder.Lasers.ToArray();
        return q;
    }

    static Butterfly ButterflyPrefab()
    {
        const string path = "Assets/Prefabs/Kelebek.prefab";
        var root = new GameObject("Kelebek");
        var vehicle = root.AddComponent<Vehicle>();
        vehicle.mass = 0.3f;
        vehicle.maxForce = 5f;
        root.AddComponent<Butterfly>();
        var visual = root.AddComponent<ButterflyVisual>();
        visual.body = MapParts.Group("Govde", root.transform);

        var model = Object.Instantiate(ModelLibrary.Prefab("Kelebek"), visual.body);
        model.name = "Model";
        model.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Transform Hinge(string part)
        {
            Transform hinge = MapParts.Group(part + " Mentese", visual.body);
            Transform wing = model.GetComponentsInChildren<Transform>().First(t => t.name == part);
            wing.SetParent(hinge, true);
            return hinge;
        }
        visual.leftWing = Hinge("SolKanat");
        visual.rightWing = Hinge("SagKanat");
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab.GetComponent<Butterfly>();
    }

    static Quest BuildLoadingRamp()
    {
        var q = NewQuest<LoadingRampQuest>("Bölüm 5: Yükleme rampası", null, new Vector2(46f, 45f), new Vector2(0f, -1.6f), -90f);
        GameObject t = Character("Rakip (planli)", "Rakip", new Vector3(36f, 0f, 58.4f), 180f);
        t.AddComponent<Vehicle>();
        t.AddComponent<PathFollower>();
        var vision = t.AddComponent<Vision>();
        vision.target = player.transform;
        vision.obstacles = Obstacles;
        var thief = t.AddComponent<GoapThief>();
        thief.player = player;
        thief.companion = companion;
        thief.obstacles = Obstacles;
        thief.hidingObstacles = MapBuilder.RampObstacles.ToArray();
        thief.entrances = new[] { Point("Rakip girisi 1", 36f, 58.4f), Point("Rakip girisi 2", 25.3f, 32f), Point("Rakip girisi 3", 40.5f, 31.2f) };
        thief.booth = Point("Kulube", 27.6f, 47.4f);
        thief.vanDoor = Point("Minibus kapisi", 40.2f, 44.4f);
        thief.vanWindow = Point("Minibus cami", 35.4f, 41.9f);
        thief.toolBox = Point("Alet kutusu", 45.4f, 51f);
        thief.rampExit = Point("Rampa cikisi", 30f, 58.6f);
        thief.carriedDiamond = MapBuilder.Diamond("Tasinan Elmas", new Vector3(0f, 2.1f, 0f), 0.2f, t.transform);

        Transform props = MapParts.Group("Rampa esyalari", game);
        thief.vanDiamond = MapBuilder.Diamond("Minibusteki Elmas", new Vector3(36f, 4.4f, 44.4f), 0.35f, props);
        Transform key = MapParts.Model("Anahtar", 27.6f, 48.1f, 0f, props, null, 1.4f);
        key.localPosition += Vector3.up * 1.2f;
        thief.keyOnHook = key.gameObject;
        Transform crowbar = MapParts.Model("Levye", 45.4f, 52.4f, 0f, props, null, 0.8f);
        crowbar.localPosition += Vector3.up * 1.75f;
        crowbar.localRotation = Quaternion.Euler(80f, 60f, 0f);
        thief.crowbarOnBox = crowbar.gameObject;

        q.thief = thief;
        q.guardPost = Point("Ortagin nobet yeri", 28.8f, 46.8f, 180f);
        return q;
    }

    static FollowCamera BuildCamera()
    {
        Camera camera = Camera.main;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.02f, 0.028f, 0.05f);
        camera.fieldOfView = 50f;
        camera.farClipPlane = 120f;
        var data = camera.GetUniversalAdditionalCameraData();
        data.renderPostProcessing = true;
        data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

        var follow = GetOrAdd<FollowCamera>(camera.gameObject);
        follow.target = player.transform;
        var hider = GetOrAdd<WallHider>(camera.gameObject);
        hider.player = player.transform;
        hider.obstacles = Obstacles;
        if (camera.TryGetComponent(out AudioListener listener)) Object.DestroyImmediate(listener);
        player.gameObject.AddComponent<AudioListener>();
        return follow;
    }

    static T GetOrAdd<T>(GameObject target) where T : Component => target.TryGetComponent(out T c) ? c : target.AddComponent<T>();

    static void BuildManager(Quest[] quests, FollowCamera followCamera)
    {
        var manager = MapParts.Group("Gorev Yoneticisi", game).gameObject.AddComponent<QuestManager>();
        manager.player = player;
        manager.playerHealth = player.GetComponent<PlayerHealth>();
        manager.companion = companion;
        manager.followCamera = followCamera;
        manager.quests = quests;
        manager.menuCameraPoint = Point("Menu kamerasi", 0f, 0f);
        manager.menuCameraPoint.SetPositionAndRotation(new Vector3(57.5f, 3.2f, 3.4f), Quaternion.Euler(6f, -8f, 0f));
        followCamera.transform.SetPositionAndRotation(manager.menuCameraPoint.position, manager.menuCameraPoint.rotation);
        MapParts.Group("Sesler", game).gameObject.AddComponent<SoundManager>();
    }

    static void BuildLight()
    {
        Light moon = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).First(l => l.type == LightType.Directional);
        moon.name = "Ay Isigi";
        moon.color = new Color(0.55f, 0.68f, 1f);
        moon.intensity = 0.55f;
        moon.shadows = LightShadows.Soft;
        moon.shadowStrength = 0.75f;
        moon.transform.rotation = Quaternion.Euler(58f, -32f, 0f);

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.27f, 0.32f, 0.46f);
        RenderSettings.ambientEquatorColor = new Color(0.24f, 0.24f, 0.30f);
        RenderSettings.ambientGroundColor = new Color(0.10f, 0.08f, 0.08f);
        RenderSettings.reflectionIntensity = 0.35f;
        RenderSettings.fog = false;

        var volume = MapParts.Group("Goruntu Ayarlari", game).gameObject.AddComponent<Volume>();
        string path = DataFolder + "/Goruntu.asset";
        AssetDatabase.DeleteAsset(path);
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, path);
        T Add<T>() where T : VolumeComponent
        {
            var c = profile.Add<T>();
            AssetDatabase.AddObjectToAsset(c, profile);
            return c;
        }
        Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
        var bloom = Add<Bloom>();
        bloom.threshold.Override(1.05f);
        bloom.intensity.Override(0.7f);
        bloom.scatter.Override(0.65f);
        var vignette = Add<Vignette>();
        vignette.intensity.Override(0.28f);
        vignette.smoothness.Override(0.45f);
        var color = Add<ColorAdjustments>();
        color.postExposure.Override(0.7f);
        color.contrast.Override(8f);
        color.saturation.Override(10f);
        volume.sharedProfile = profile;
        EditorUtility.SetDirty(profile);
    }

    static void BuildInterface(Guard[] guards)
    {
        var panel = LoadOrCreate<PanelSettings>(DataFolder + "/Panel.asset");
        panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>("Assets/UI/Tema.tss");
        panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
        panel.referenceResolution = new Vector2Int(1920, 1080);
        panel.match = 0.5f;
        EditorUtility.SetDirty(panel);

        var holder = new GameObject("Arayuz");
        holder.SetActive(false);
        holder.transform.SetParent(game, false);
        var document = holder.AddComponent<UIDocument>();
        document.panelSettings = panel;
        document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/GameUI.uxml");
        var ui = holder.AddComponent<GameUI>();
        ui.controls = controls;
        ui.guards = guards;
        holder.SetActive(true);

        var debug = MapParts.Group("F1 Gorunumu", game).gameObject.AddComponent<AIDebugView>();
        debug.document = document;
        debug.controls = controls;
        debug.costOverlays = new[] { MapBuilder.WetOverlay };
        debug.lineMaterial = LineMaterial();
        debug.coneMaterial = MapMaterials.Overlay("GorusKonisi", new Color(1f, 0.85f, 0.2f, 0.28f));
        MapBuilder.WetOverlay.SetActive(false);
    }

    static Material LineMaterial()
    {
        const string path = "Assets/Materials/F1Cizgi.mat";
        AssetDatabase.DeleteAsset(path);
        var material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static void BuildEffects()
    {
        var effects = MapParts.Group("Efektler", game).gameObject.AddComponent<Effects>();
        var smoke = MapParts.Group("Sis Bombasi", effects.transform).gameObject.AddComponent<ParticleSystem>();
        smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = smoke.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 3f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new Color(0.72f, 0.76f, 0.86f, 0.75f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = smoke.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 45) });
        var shape = smoke.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.4f;
        var limit = smoke.limitVelocityOverLifetime;
        limit.enabled = true;
        limit.dampen = 0.12f;
        limit.limit = 0.4f;
        var fade = smoke.colorOverLifetime;
        fade.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                         new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.7f, 0.4f), new GradientAlphaKey(0f, 1f) });
        fade.color = gradient;
        smoke.GetComponent<ParticleSystemRenderer>().sharedMaterial = SmokeMaterial();
        effects.smoke = smoke;
    }

    static Material SmokeMaterial()
    {
        Material m = MapMaterials.Overlay("Sis", Color.white);
        m.shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Sis.png"));
        return m;
    }

    static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null) return asset;
        asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }
}
