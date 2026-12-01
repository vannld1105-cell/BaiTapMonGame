using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace GoblinGame.EditorTools
{
    /// <summary>
    /// Dựng 3 scene MainMenu, Battle, GameOver cùng material và prefab Goblin,
    /// rồi đưa 3 scene vào Build Settings.
    /// Tự chạy một lần nếu chưa có MainMenu.unity. Muốn dựng lại thì vào menu Tools > Goblin Game.
    /// </summary>
    [InitializeOnLoad]
    public static class GoblinSceneBuilder
    {
        const string ScenesDir = "Assets/Scenes";
        const string MaterialsDir = "Assets/Materials";
        const string PrefabsDir = "Assets/Prefabs";
        const string MenuScenePath = ScenesDir + "/MainMenu.unity";
        const string BattleScenePath = ScenesDir + "/Battle.unity";
        const string GameOverScenePath = ScenesDir + "/GameOver.unity";
        const string GoblinPrefabPath = PrefabsDir + "/Goblin.prefab";
        const string AutoBuildKey = "GoblinGame.AutoBuildTried";

        static Font uiFont;

        static GoblinSceneBuilder()
        {
            if (File.Exists(MenuScenePath)) return;
            if (SessionState.GetBool(AutoBuildKey, false)) return;
            SessionState.SetBool(AutoBuildKey, true);
            EditorApplication.delayCall += AutoBuild;
        }

        static void AutoBuild()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += AutoBuild;
                return;
            }
            BuildAll();
        }

        [MenuItem("Tools/Goblin Game/Dựng lại 3 scene")]
        static void BuildAllFromMenu()
        {
            if (!EditorUtility.DisplayDialog("Goblin Game",
                    "Dựng lại MainMenu, Battle, GameOver?\nCác scene này (nếu đã có) sẽ bị ghi đè.",
                    "Dựng", "Hủy")) return;
            BuildAll();
        }

        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            EnsureFolder(ScenesDir);
            EnsureFolder(MaterialsDir);
            EnsureFolder(PrefabsDir);
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var mats = CreateMaterials();
            BuildMainMenu(mats);
            BuildBattle(mats);
            BuildGameOver();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MenuScenePath, true),
                new EditorBuildSettingsScene(BattleScenePath, true),
                new EditorBuildSettingsScene(GameOverScenePath, true),
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(MenuScenePath);
            Debug.Log("[Goblin Game] Đã dựng xong 3 scene: MainMenu, Battle, GameOver. Bấm Play để chơi.");
        }

        // ------------------------------------------------------------------ Materials

        class Mats
        {
            public Material warrior, skin, steel, wood, gold, goblin, cloth, eye, ground, stone, leaves, dirt;
        }

        static Mats CreateMaterials()
        {
            return new Mats
            {
                warrior = Mat("Warrior", new Color(0.2f, 0.4f, 0.9f)),
                skin = Mat("Skin", new Color(1f, 0.8f, 0.62f)),
                steel = Mat("Steel", new Color(0.78f, 0.8f, 0.85f), 0.8f, 0.7f),
                wood = Mat("Wood", new Color(0.45f, 0.3f, 0.15f)),
                gold = Mat("Gold", new Color(1f, 0.78f, 0.2f), 0.9f, 0.6f),
                goblin = Mat("GoblinSkin", new Color(0.35f, 0.7f, 0.25f)),
                cloth = Mat("GoblinCloth", new Color(0.4f, 0.28f, 0.18f)),
                eye = Mat("GoblinEye", new Color(1f, 0.1f, 0.05f)),
                ground = Mat("Ground", new Color(0.36f, 0.55f, 0.3f)),
                stone = Mat("Stone", new Color(0.5f, 0.5f, 0.52f)),
                leaves = Mat("Leaves", new Color(0.16f, 0.45f, 0.18f)),
                dirt = Mat("Dirt", new Color(0.5f, 0.4f, 0.28f)),
            };
        }

        static Material Mat(string name, Color color, float metallic = 0f, float smoothness = 0.3f)
        {
            string path = $"{MaterialsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        // ------------------------------------------------------------------ Nhân vật

        /// <summary>Hình chiến binh dựng từ khối cơ bản. Trả về SwordPivot.</summary>
        static Transform BuildWarriorVisual(Transform root, Mats m)
        {
            var vis = Empty("Visual", root, Vector3.zero);
            Part("Body", PrimitiveType.Capsule, vis, new Vector3(0, -0.25f, 0), new Vector3(0.9f, 0.75f, 0.9f), m.warrior);
            Part("Belt", PrimitiveType.Cylinder, vis, new Vector3(0, -0.3f, 0), new Vector3(0.95f, 0.06f, 0.95f), m.wood);
            Part("Head", PrimitiveType.Sphere, vis, new Vector3(0, 0.75f, 0), Vector3.one * 0.6f, m.skin);
            Part("Helmet", PrimitiveType.Sphere, vis, new Vector3(0, 0.86f, 0), new Vector3(0.66f, 0.45f, 0.66f), m.steel);
            Part("Plume", PrimitiveType.Cube, vis, new Vector3(0, 1.12f, -0.05f), new Vector3(0.08f, 0.2f, 0.45f), m.gold);
            Part("EyeL", PrimitiveType.Sphere, vis, new Vector3(-0.11f, 0.74f, 0.26f), Vector3.one * 0.08f, m.wood);
            Part("EyeR", PrimitiveType.Sphere, vis, new Vector3(0.11f, 0.74f, 0.26f), Vector3.one * 0.08f, m.wood);
            Part("Shield", PrimitiveType.Cube, vis, new Vector3(-0.55f, 0f, 0.15f), new Vector3(0.1f, 0.75f, 0.6f), m.gold);
            Part("ShieldBoss", PrimitiveType.Sphere, vis, new Vector3(-0.61f, 0f, 0.15f), Vector3.one * 0.18f, m.steel);

            var pivot = Empty("SwordPivot", vis, new Vector3(0.55f, 0.05f, 0.1f));
            Part("Handle", PrimitiveType.Cube, pivot, Vector3.zero, new Vector3(0.08f, 0.08f, 0.3f), m.wood);
            Part("Guard", PrimitiveType.Cube, pivot, new Vector3(0, 0, 0.18f), new Vector3(0.4f, 0.08f, 0.08f), m.gold);
            Part("Blade", PrimitiveType.Cube, pivot, new Vector3(0, 0, 0.75f), new Vector3(0.1f, 0.04f, 1.1f), m.steel);
            return pivot;
        }

        /// <summary>Hình goblin dựng từ khối cơ bản. Trả về ClubPivot.</summary>
        static Transform BuildGoblinVisual(Transform root, Mats m)
        {
            var vis = Empty("Visual", root, Vector3.zero);
            Part("Body", PrimitiveType.Capsule, vis, new Vector3(0, -0.2f, 0), new Vector3(0.75f, 0.5f, 0.75f), m.goblin);
            Part("Loincloth", PrimitiveType.Cylinder, vis, new Vector3(0, -0.3f, 0), new Vector3(0.8f, 0.15f, 0.8f), m.cloth);
            Part("Head", PrimitiveType.Sphere, vis, new Vector3(0, 0.45f, 0), Vector3.one * 0.58f, m.goblin);
            Part("EarL", PrimitiveType.Cube, vis, new Vector3(-0.36f, 0.52f, 0), new Vector3(0.35f, 0.07f, 0.14f), m.goblin, new Vector3(0, 0, -25));
            Part("EarR", PrimitiveType.Cube, vis, new Vector3(0.36f, 0.52f, 0), new Vector3(0.35f, 0.07f, 0.14f), m.goblin, new Vector3(0, 0, 25));
            Part("EyeL", PrimitiveType.Sphere, vis, new Vector3(-0.12f, 0.52f, 0.24f), Vector3.one * 0.11f, m.eye);
            Part("EyeR", PrimitiveType.Sphere, vis, new Vector3(0.12f, 0.52f, 0.24f), Vector3.one * 0.11f, m.eye);
            Part("Nose", PrimitiveType.Sphere, vis, new Vector3(0, 0.42f, 0.29f), new Vector3(0.12f, 0.12f, 0.2f), m.goblin);

            var pivot = Empty("ClubPivot", vis, new Vector3(0.45f, -0.05f, 0.1f));
            Part("Club", PrimitiveType.Cylinder, pivot, new Vector3(0, 0.35f, 0), new Vector3(0.1f, 0.35f, 0.1f), m.wood);
            Part("ClubHead", PrimitiveType.Sphere, pivot, new Vector3(0, 0.72f, 0), Vector3.one * 0.26f, m.wood);
            return pivot;
        }

        static GameObject BuildPlayer(Mats m, Vector3 position)
        {
            var root = new GameObject("Warrior");
            root.tag = "Player";
            root.transform.position = position;

            var cc = root.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.45f;
            cc.center = Vector3.zero;

            var health = root.AddComponent<Health>();
            health.team = Team.Player;
            health.maxHealth = 100f;

            var pc = root.AddComponent<PlayerController>();
            pc.swordPivot = BuildWarriorVisual(root.transform, m);
            return root;
        }

        static GoblinAI BuildGoblinPrefab(Mats m)
        {
            var root = new GameObject("Goblin");
            var cc = root.AddComponent<CharacterController>();
            cc.height = 1.4f;
            cc.radius = 0.4f;
            cc.center = Vector3.zero;

            var health = root.AddComponent<Health>();
            health.team = Team.Goblin;
            health.maxHealth = 60f;

            var ai = root.AddComponent<GoblinAI>();
            ai.clubPivot = BuildGoblinVisual(root.transform, m);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, GoblinPrefabPath);
            Object.DestroyImmediate(root);
            return prefab.GetComponent<GoblinAI>();
        }

        // ------------------------------------------------------------------ Scene 1: MainMenu

        static void BuildMainMenu(Mats m)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var cam = Camera.main;
            cam.transform.position = new Vector3(0f, 2.2f, -6.5f);
            cam.transform.LookAt(new Vector3(0f, 1.2f, 0f));

            var ground = Part("Ground", PrimitiveType.Plane, null, Vector3.zero, Vector3.one * 2f, m.ground, default, true);
            ground.isStatic = true;

            var warrior = new GameObject("Warrior (trang trí)");
            warrior.transform.position = new Vector3(-1.4f, 1f, 0.5f);
            warrior.transform.rotation = Quaternion.Euler(0f, 125f, 0f);
            BuildWarriorVisual(warrior.transform, m);

            var goblin = new GameObject("Goblin (trang trí)");
            goblin.transform.position = new Vector3(1.4f, 0.7f, 0.5f);
            goblin.transform.rotation = Quaternion.Euler(0f, -125f, 0f);
            var club = BuildGoblinVisual(goblin.transform, m);
            club.localRotation = Quaternion.Euler(-60f, 0f, 0f);

            AddScenery(m, 6f, 12f, 14, 7);

            var canvas = CreateCanvas("MenuCanvas");
            var ui = canvas.gameObject.AddComponent<MainMenuUI>();

            CreateText(canvas.transform, "Title", "CHIẾN BINH DIỆT GOBLIN", 96,
                new Vector2(0.5f, 1f), new Vector2(0, -90), new Vector2(1600, 130), TextAnchor.MiddleCenter, new Color(1f, 0.82f, 0.25f));
            CreateText(canvas.transform, "Subtitle", "Bảo vệ ngôi làng khỏi lũ goblin!", 40,
                new Vector2(0.5f, 1f), new Vector2(0, -210), new Vector2(1400, 60), TextAnchor.MiddleCenter, Color.white, FontStyle.Normal);

            CreateButton(canvas.transform, "BẮT ĐẦU", new Vector2(0, -230), new Color(0.2f, 0.55f, 0.25f), ui.Play);
            CreateButton(canvas.transform, "THOÁT", new Vector2(0, -330), new Color(0.55f, 0.2f, 0.2f), ui.Quit);

            CreateText(canvas.transform, "Controls", "WASD / Mũi tên: di chuyển   •   Space / J / Chuột trái: chém", 28,
                new Vector2(0.5f, 0f), new Vector2(0, 30), new Vector2(1600, 40), TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.85f), FontStyle.Normal);

            CreateEventSystem();
            EditorSceneManager.SaveScene(scene, MenuScenePath);
        }

        // ------------------------------------------------------------------ Scene 2: Battle

        static void BuildBattle(Mats m)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var goblinPrefab = BuildGoblinPrefab(m);

            // Đấu trường 30x30 có tường bao quanh
            var arena = new GameObject("Arena").transform;
            Part("Ground", PrimitiveType.Plane, arena, Vector3.zero, new Vector3(3f, 1f, 3f), m.ground, default, true).isStatic = true;
            Part("Center", PrimitiveType.Cylinder, arena, new Vector3(0, 0.005f, 0), new Vector3(8f, 0.01f, 8f), m.dirt).isStatic = true;
            const float half = 15f;
            Part("WallN", PrimitiveType.Cube, arena, new Vector3(0, 0.75f, half), new Vector3(31f, 1.5f, 1f), m.stone, default, true).isStatic = true;
            Part("WallS", PrimitiveType.Cube, arena, new Vector3(0, 0.75f, -half), new Vector3(31f, 1.5f, 1f), m.stone, default, true).isStatic = true;
            Part("WallE", PrimitiveType.Cube, arena, new Vector3(half, 0.75f, 0), new Vector3(1f, 1.5f, 31f), m.stone, default, true).isStatic = true;
            Part("WallW", PrimitiveType.Cube, arena, new Vector3(-half, 0.75f, 0), new Vector3(1f, 1.5f, 31f), m.stone, default, true).isStatic = true;
            AddScenery(m, 18f, 24f, 30, 42);

            // Chiến binh
            var player = BuildPlayer(m, new Vector3(0f, 1f, 0f));

            // Điểm xuất hiện goblin
            var spawnRoot = new GameObject("SpawnPoints").transform;
            Vector3[] spawnPositions =
            {
                new Vector3(-12, 0.8f, 12), new Vector3(0, 0.8f, 12), new Vector3(12, 0.8f, 12),
                new Vector3(-12, 0.8f, -12), new Vector3(0, 0.8f, -12), new Vector3(12, 0.8f, -12),
            };
            var spawns = new Transform[spawnPositions.Length];
            for (int i = 0; i < spawnPositions.Length; i++)
            {
                spawns[i] = Empty($"Spawn{i + 1}", spawnRoot, spawnPositions[i]);
                Part("Marker", PrimitiveType.Cylinder, spawns[i], new Vector3(0, -0.79f, 0), new Vector3(1.6f, 0.01f, 1.6f), m.cloth);
            }

            // Camera
            var cam = Camera.main;
            var follow = cam.gameObject.AddComponent<CameraFollow>();
            follow.target = player.transform;
            cam.transform.position = player.transform.position + follow.offset;
            cam.transform.rotation = Quaternion.LookRotation(-follow.offset);

            // HUD
            var canvas = CreateCanvas("HUD");
            var hud = canvas.gameObject.AddComponent<BattleHUD>();

            var barBg = CreatePanel(canvas.transform, "HealthBar", new Vector2(0, 1), new Vector2(40, -40), new Vector2(420, 40), new Color(0, 0, 0, 0.6f));
            var fill = CreatePanel(barBg, "Fill", Vector2.zero, Vector2.zero, Vector2.zero, new Color(0.85f, 0.15f, 0.15f));
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = Vector2.one;
            fill.offsetMin = new Vector2(4, 4);
            fill.offsetMax = new Vector2(-4, -4);
            hud.healthFill = fill;
            hud.healthText = CreateText(barBg, "HealthText", "100 / 100", 24,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400, 40), TextAnchor.MiddleCenter, Color.white);
            CreateText(canvas.transform, "HealthLabel", "MÁU", 22,
                new Vector2(0, 1), new Vector2(40, -84), new Vector2(200, 30), TextAnchor.UpperLeft, Color.white);

            hud.waveText = CreateText(canvas.transform, "WaveText", "Đợt 1/3", 44,
                new Vector2(0.5f, 1f), new Vector2(0, -30), new Vector2(600, 60), TextAnchor.MiddleCenter, Color.white);
            hud.killsText = CreateText(canvas.transform, "KillsText", "Goblin hạ gục: 0", 32,
                new Vector2(1, 1), new Vector2(-40, -40), new Vector2(600, 50), TextAnchor.UpperRight, Color.white);
            hud.bannerText = CreateText(canvas.transform, "Banner", "", 80,
                new Vector2(0.5f, 0.5f), new Vector2(0, 160), new Vector2(1600, 120), TextAnchor.MiddleCenter, new Color(1f, 0.82f, 0.25f));
            CreateText(canvas.transform, "Controls", "WASD: di chuyển   •   Space / J / Chuột trái: chém   •   Esc: về menu", 26,
                new Vector2(0.5f, 0f), new Vector2(0, 25), new Vector2(1600, 40), TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.8f), FontStyle.Normal);

            // Quản lý trận
            var manager = new GameObject("BattleManager").AddComponent<BattleManager>();
            manager.player = player.GetComponent<PlayerController>();
            manager.goblinPrefab = goblinPrefab;
            manager.spawnPoints = spawns;
            manager.hud = hud;

            EditorSceneManager.SaveScene(scene, BattleScenePath);
        }

        // ------------------------------------------------------------------ Scene 3: GameOver

        static void BuildGameOver()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var cam = Camera.main;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.06f, 0.1f);

            var canvas = CreateCanvas("GameOverCanvas");
            var ui = canvas.gameObject.AddComponent<GameOverUI>();

            ui.titleText = CreateText(canvas.transform, "Title", "KẾT QUẢ", 120,
                new Vector2(0.5f, 0.5f), new Vector2(0, 260), new Vector2(1400, 160), TextAnchor.MiddleCenter, new Color(1f, 0.82f, 0.25f));
            ui.statsText = CreateText(canvas.transform, "Stats", "Goblin hạ gục: 0", 40,
                new Vector2(0.5f, 0.5f), new Vector2(0, 60), new Vector2(1000, 200), TextAnchor.MiddleCenter, Color.white, FontStyle.Normal);

            CreateButton(canvas.transform, "CHƠI LẠI", new Vector2(0, -140), new Color(0.2f, 0.55f, 0.25f), ui.PlayAgain);
            CreateButton(canvas.transform, "MENU CHÍNH", new Vector2(0, -240), new Color(0.25f, 0.35f, 0.6f), ui.BackToMenu);

            CreateEventSystem();
            EditorSceneManager.SaveScene(scene, GameOverScenePath);
        }

        // ------------------------------------------------------------------ Cảnh trang trí

        static void AddScenery(Mats m, float minRadius, float maxRadius, int count, int seed)
        {
            var rng = new System.Random(seed);
            var root = new GameObject("Scenery").transform;
            for (int i = 0; i < count; i++)
            {
                float angle = (float)(rng.NextDouble() * Mathf.PI * 2);
                float radius = Mathf.Lerp(minRadius, maxRadius, (float)rng.NextDouble());
                var pos = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                if (rng.NextDouble() < 0.7)
                {
                    float s = Mathf.Lerp(0.8f, 1.4f, (float)rng.NextDouble());
                    var tree = Empty($"Tree{i}", root, pos);
                    tree.localScale = Vector3.one * s;
                    Part("Trunk", PrimitiveType.Cylinder, tree, new Vector3(0, 1f, 0), new Vector3(0.4f, 1f, 0.4f), m.wood).isStatic = true;
                    Part("Leaves", PrimitiveType.Sphere, tree, new Vector3(0, 2.6f, 0), new Vector3(2f, 2.2f, 2f), m.leaves).isStatic = true;
                }
                else
                {
                    float s = Mathf.Lerp(0.6f, 1.5f, (float)rng.NextDouble());
                    Part($"Rock{i}", PrimitiveType.Sphere, root, pos + Vector3.up * 0.2f, new Vector3(s * 1.4f, s * 0.8f, s), m.stone,
                        new Vector3(0, (float)rng.NextDouble() * 360f, 0)).isStatic = true;
                }
            }
        }

        // ------------------------------------------------------------------ UI helpers

        static Canvas CreateCanvas(string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        static RectTransform CreatePanel(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return rt;
        }

        static Text CreateText(Transform parent, string name, string content, int size, Vector2 anchor, Vector2 pos,
            Vector2 sizeDelta, TextAnchor align, Color color, FontStyle style = FontStyle.Bold)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;

            var text = go.GetComponent<Text>();
            text.font = uiFont;
            text.text = content;
            text.fontSize = size;
            text.fontStyle = style;
            text.alignment = align;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.8f);
            outline.effectDistance = new Vector2(2, -2);
            return text;
        }

        static Button CreateButton(Transform parent, string label, Vector2 pos, Color color, UnityAction onClick)
        {
            var go = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(380, 80);
            go.GetComponent<Image>().color = color;

            var button = go.GetComponent<Button>();
            var colors = button.colors;
            colors.highlightedColor = new Color(0.8f, 0.8f, 0.8f);
            colors.pressedColor = new Color(0.6f, 0.6f, 0.6f);
            button.colors = colors;
            UnityEventTools.AddPersistentListener(button.onClick, onClick);

            var text = CreateText(go.transform, "Label", label, 38, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(380, 80), TextAnchor.MiddleCenter, Color.white);
            text.GetComponent<Outline>().effectDistance = new Vector2(1, -1);
            return button;
        }

        static void CreateEventSystem()
        {
            var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            var module = go.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        // ------------------------------------------------------------------ Helpers chung

        static GameObject Part(string name, PrimitiveType type, Transform parent, Vector3 localPos, Vector3 localScale,
            Material mat, Vector3 localEuler = default, bool keepCollider = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = localScale;
            if (mat) go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!keepCollider)
            {
                var col = go.GetComponent<Collider>();
                if (col) Object.DestroyImmediate(col);
            }
            return go;
        }

        static Transform Empty(string name, Transform parent, Vector3 localPos)
        {
            var go = new GameObject(name);
            if (parent) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            return go.transform;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
