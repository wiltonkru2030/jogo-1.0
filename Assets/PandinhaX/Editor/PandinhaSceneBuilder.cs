using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PandinhaX.Core;
using PandinhaX.Infrastructure;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PandinhaX.EditorTools
{
    // Gera somente a cena inicial de protótipo. Não sobrescreve cenas existentes.
    public static partial class PandinhaSceneBuilder
    {
        private const string ScenePath = "Assets/PandinhaX/Scenes/Boot.unity";
        private const string Art = "Assets/PandinhaX/Art/";
        private static readonly Color Cream = new Color32(244, 235, 232, 255);
        private static readonly Color Mint = new Color32(103, 203, 197, 255);
        private static readonly Color Dark = new Color32(53, 48, 53, 255);
        private static readonly Color Gold = new Color32(255, 201, 102, 255);
        private static Font font;

        [MenuItem("Pandinha X/Montar cena inicial")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Saia do Play Mode.");
            if (File.Exists(ScenePath))
            {
                Debug.LogWarning("Boot.unity já existe. A cena não será sobrescrita.");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Generate();
        }

        // Também pode ser chamado com -executeMethod em modo batch.
        public static void Generate()
        {
            if (File.Exists(ScenePath)) throw new InvalidOperationException("Boot.unity já existe; preserve a cena anterior.");
            var nav = new NavigationService(GameSave.Create(1800000000));
            var roomAssets = nav.AvailableRooms.Select(room => new RoomSpriteBinding {
                id = room.Id, background = Import(room.BackgroundPath, false), icon = Import(room.IconPath, true)
            }).ToArray();
            Sprite logo = Import(Art + "Logo/logo_pandinha_x.png", true);
            Sprite panda = Import(Art + "Panda/base/frente_bracos_relaxados.png", true);
            var outfits = new ItemCatalog().All.Where(x => x.Kind == ItemKind.Outfit).Select(item =>
                new OutfitSpriteBinding { id = item.Id, sprite = Import(Art + "Panda/roupas/" + item.Id + "/principal.png", true) }).ToArray();
            string[] needIcons = {"pandinha_fome_cutout", "pandinha_sede_cutout", "pandinha_sono_cutout",
                "pandinha_higiene_cutout", "pandinha_alegria_cutout", "pandinha_saude_cutout"};
            var icons = needIcons.Select(x => Import(Art + "Icons/" + x + ".png", true)).ToArray();
            var coinIcon = Import(Art + "Icons/ui_moedas_cutout.png", true);
            var gemIcon = Import(Art + "Icons/ui_diamante_cutout.png", true);
            var giftIcon = Import(Art + "Icons/ui_presente_cutout.png", true);
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) throw new InvalidOperationException("Fonte interna não encontrada.");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camera.tag = "MainCamera";
            camera.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
            camera.GetComponent<Camera>().backgroundColor = Cream;
            camera.GetComponent<Camera>().orthographic = true;
            camera.transform.position = new Vector3(0, 0, -10);
            var save = new GameObject("SaveService").AddComponent<UnitySaveController>();
            var canvasGo = new GameObject("Pandinha X", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var root = canvasGo.transform;
            var controllers = new GameObject("UI Controllers");
            controllers.transform.SetParent(root, false);
            var opening = controllers.AddComponent<UnityOpeningController>();
            var rooms = controllers.AddComponent<UnityRoomController>();
            var modals = controllers.AddComponent<UnityLobbyModalController>();
            var hud = controllers.AddComponent<UnityPandaHud>();
            var audio = controllers.AddComponent<UnityGameAudio>();
            Bind(audio, "saves", save, "opening", opening);

            var splash = Panel(root, "Splash", Cream);
            ImageAt(splash.transform, "Logo", logo, .22f, .24f, .78f, .76f);
            var loading = Panel(root, "Loading", Cream);
            ImageAt(loading.transform, "Logo", logo, .32f, .58f, .68f, .92f);
            ImageAt(loading.transform, "Panda", panda, .40f, .24f, .60f, .62f);
            var progress = Bar(loading.transform, "Progress", .25f, .15f, .75f, .19f);
            var status = Label(loading.transform, "Status", "Preparando sua casa...", .18f, .06f, .82f, .14f, 32, Dark);

            var welcome = Panel(root, "Welcome", Cream);
            ImageAt(welcome.transform, "Panda", panda, .35f, .38f, .65f, .86f);
            Label(welcome.transform, "Title", "Bem-vindo ao Pandinha X!", .12f, .86f, .88f, .97f, 54, Dark);
            Label(welcome.transform, "Description", "Cuide, brinque e descubra a casa do Panda.", .12f, .26f, .88f, .38f, 34, Dark);
            MakeButton(welcome.transform, "Guest", "Continuar como visitante", .28f, .10f, .72f, .23f, opening.ContinueAsGuest);
            var error = Panel(root, "Error", Cream);
            Label(error.transform, "Title", "Não foi possível abrir o jogo", .12f, .66f, .88f, .83f, 48, Dark);
            var errorText = Label(error.transform, "Message", "", .18f, .35f, .82f, .65f, 32, Dark);
            MakeButton(error.transform, "Retry", "Tentar novamente", .30f, .15f, .70f, .27f, opening.Retry);

            var lobby = Panel(root, "Lobby", Dark);
            var background = ImageAt(lobby.transform, "Room", roomAssets[0].background, 0, 0, 1, 1);
            var fade = background.gameObject.AddComponent<CanvasGroup>();
            var safe = Box(lobby.transform, "Safe Area", 0, 0, 1, 1);
            safe.AddComponent<UnitySafeArea>();
            var controls = Box(safe.transform, "Lobby controls", 0, 0, 1, 1);
            var controlsGroup = controls.AddComponent<CanvasGroup>();
            var c = controls.transform;
            var pandaImage = ImageAt(c, "Panda", panda, .31f, .18f, .69f, .78f);
            pandaImage.raycastTarget = true;
            var pet = pandaImage.gameObject.AddComponent<Button>();
            pet.targetGraphic = pandaImage;
            pet.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(pet.onClick, hud.Pet);

            BuildAnimations(controllers, c, pandaImage, panda, outfits, save, opening);

            var top = Box(c, "Top HUD", .02f, .86f, .98f, .98f);
            AddColor(top, new Color32(244,235,232,235));
            ImageAt(top.transform, "Coin icon", coinIcon, .015f, .15f, .085f, .85f);
            var coins = Label(top.transform, "Coins", "200", .09f, .1f, .19f, .90f, 36, Dark);
            ImageAt(top.transform, "Gem icon", gemIcon, .20f, .15f, .27f, .85f);
            var gems = Label(top.transform, "Gems", "10", .275f, .1f, .36f, .90f, 36, Dark);
            var level = Label(top.transform, "Level", "Nível 1", .40f, .38f, .60f, .96f, 34, Dark);
            var xp = Bar(top.transform, "XP", .40f, .14f, .60f, .28f);
            var title = Label(top.transform, "Room title", "Sala", .62f, .1f, .81f, .9f, 32, Dark);
            MakeButton(top.transform, "Settings", "Ajustes", .82f, .12f, .98f, .88f, modals.OpenSettings);

            var stats = Box(c, "Needs", .79f, .25f, .98f, .83f);
            AddColor(stats, new Color32(244,235,232,235));
            string[] names = {"Fome", "Sede", "Energia", "Higiene", "Alegria", "Saúde"};
            var bars = new Slider[6];
            for (int i = 0; i < 6; i++)
            {
                float y = 1f - (i + 1) / 6f;
                ImageAt(stats.transform, names[i] + " icon", icons[i], .03f, y + .01f, .25f, y + .15f);
                Label(stats.transform, names[i], names[i], .27f, y + .08f, .97f, y + .16f, 25, Dark);
                bars[i] = Bar(stats.transform, names[i] + " bar", .29f, y + .025f, .95f, y + .075f);
                bars[i].value = 1;
            }
            MakeButton(c, "Previous", "‹", .025f, .43f, .085f, .55f, rooms.PreviousRoom);
            MakeButton(c, "Next", "›", .71f, .43f, .77f, .55f, rooms.NextRoom);
            var sleep = MakeButton(c, "Sleep", "Dormir", .40f, .17f, .60f, .25f, hud.ToggleSleep);
            var sleepLabel = sleep.GetComponentInChildren<Text>();
            var feedback = Label(c, "Feedback", "", .12f, .105f, .78f, .17f, 28, Dark);
            var bottom = Box(c, "Room navigation", .04f, .015f, .96f, .105f);
            AddColor(bottom, Cream);
            for (int i = 0; i < roomAssets.Length; i++)
            {
                float x = i / 5f;
                var button = MakeButton(bottom.transform, roomAssets[i].id, nav.AvailableRooms[i].Name,
                    x + .008f, .08f, x + .192f, .92f, null);
                var buttonText = button.GetComponentInChildren<Text>();
                SetRect(buttonText.rectTransform, .28f, 0, .98f, 1);
                ImageAt(button.transform, "Icon", roomAssets[i].icon, .02f, .08f, .28f, .92f);
                UnityEventTools.AddStringPersistentListener(button.onClick, rooms.SelectRoom, roomAssets[i].id);
            }

            var itemArt = new ItemCatalog().All.Where(x => ItemPresentation.SpritePath(x) != null)
                .Select(x => new ItemArtBinding { id = x.Id, sprite = Import(ItemPresentation.SpritePath(x), true) }).ToArray();
            MakeButton(c, "Shop", "Loja", .025f, .69f, .19f, .80f, modals.OpenShop);
            MakeButton(c, "Inventory", "Meus itens", .025f, .57f, .19f, .68f, modals.OpenInventory);
            var tutorial = BuildTutorial(controllers, c, save, opening);
            MakeButton(c, "Puzzle", "Puzzle", .025f, .11f, .19f, .185f, modals.OpenPuzzle);
            var puzzlePanel = BuildPuzzle(safe.transform, save, opening, modals);
            var shopPanel = BuildItemPanel(safe.transform, true, save, opening, modals, itemArt);
            var inventoryPanel = BuildItemPanel(safe.transform, false, save, opening, modals, itemArt);

            MakeButton(c, "Missions", "Missões", .025f, .31f, .19f, .42f, modals.OpenMissions);
            MakeButton(c, "Achievements", "Conquistas", .025f, .19f, .19f, .30f, modals.OpenAchievements);
            MakeButton(c, "Gift", "Presente", .70f, .12f, .96f, .22f, modals.OpenDailyGift);
            var settingsPanel = BuildSettings(safe.transform, save, modals);
            var missionsPanel = BuildRewardPanel(safe.transform, false, save, opening, modals);
            var achievementsPanel = BuildRewardPanel(safe.transform, true, save, opening, modals);
            var accountPanel = BuildInfoPanel(safe.transform, "Account", "Minha conta", "Você está jogando como visitante. Seu progresso é salvo neste aparelho. A vinculação de conta e o backup online pelo SuperDB serão disponibilizados em uma etapa futura.", modals);
            var helpPanel = BuildInfoPanel(safe.transform, "Help", "Como jogar", "Toque no Panda para fazer carinho. Use o menu inferior para visitar os cômodos. Na cozinha, alimente e dê bebidas; no banheiro, cuide da higiene; na sala, use brinquedos; no quarto, durma e acorde; no guarda-roupa, equipe trajes. Consulte Meus itens, Loja e Missões.", modals);
            MakeButton(helpPanel.transform.Find("Content"), "Replay tutorial", "Refazer tutorial", .68f, .035f, .94f, .15f, tutorial.Replay);
            var privacyPanel = BuildInfoPanel(safe.transform, "Privacy", "Privacidade", "Versão de desenvolvimento: progresso salvo localmente. Login, microfone e sincronização online ainda não estão ativos. A política de privacidade definitiva será disponibilizada antes da publicação.", modals);

            var gift = Panel(safe.transform, "Daily gift", new Color32(53,48,53,175));
            gift.GetComponent<Image>().raycastTarget = true;
            var giftCard = Box(gift.transform, "Gift card", .16f, .09f, .84f, .91f);
            AddColor(giftCard, Cream);
            Label(giftCard.transform, "Title", "Presente diário!", .12f, .87f, .88f, .98f, 48, Dark);
            ImageAt(giftCard.transform, "Gift icon", giftIcon, .02f, .86f, .12f, .98f);
            var giftDescription = Label(giftCard.transform, "Reward", "", .04f, .76f, .96f, .85f, 28, Dark);
            var giftStatus = Label(giftCard.transform, "Calendar status", "", .04f, .14f, .96f, .22f, 26, Dark);
            var giftFeedback = Label(giftCard.transform, "Gift feedback", "", .04f, .095f, .96f, .14f, 22, Dark);
            var collect = MakeButton(giftCard.transform, "Collect", "Coletar", .10f, .02f, .55f, .095f, modals.CollectGift);
            MakeButton(giftCard.transform, "Close", "Fechar", .59f, .02f, .90f, .095f, modals.Close);
            BuildCalendar(gift, giftCard.transform, save, giftStatus, collect);

            Bind(opening, "saves", save, "rooms", rooms, "splash", splash, "loading", loading,
                "welcome", welcome, "lobby", lobby, "error", error, "progress", progress, "status", status, "errorText", errorText);
            Bind(rooms, "background", background, "roomTitle", title, "backgroundFade", fade, "saves", save);
            BindRooms(rooms, roomAssets);
            Bind(hud, "saves", save, "opening", opening,
                "coins", coins, "gems", gems, "level", level, "feedback", feedback, "xp", xp,
                "sleepButton", sleep, "petButton", pet, "sleepLabel", sleepLabel);
            var hs = new SerializedObject(hud);
            var list = hs.FindProperty("needs");
            list.arraySize = bars.Length;
            for (int i = 0; i < bars.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = bars[i];
            hs.ApplyModifiedPropertiesWithoutUndo();
            Bind(modals, "opening", opening, "saves", save, "lobbyControls", controlsGroup,
                "giftDescription", giftDescription, "feedback", feedback, "giftFeedback", giftFeedback, "collectGiftButton", collect);
            var ms = new SerializedObject(modals);
            list = ms.FindProperty("panels"); list.arraySize = 10;
            list.GetArrayElementAtIndex(0).FindPropertyRelative("id").intValue = (int)LobbyModal.DailyGift;
            list.GetArrayElementAtIndex(0).FindPropertyRelative("panel").objectReferenceValue = gift;
            list.GetArrayElementAtIndex(1).FindPropertyRelative("id").intValue = (int)LobbyModal.Shop;
            list.GetArrayElementAtIndex(1).FindPropertyRelative("panel").objectReferenceValue = shopPanel;
            list.GetArrayElementAtIndex(2).FindPropertyRelative("id").intValue = (int)LobbyModal.Inventory;
            list.GetArrayElementAtIndex(2).FindPropertyRelative("panel").objectReferenceValue = inventoryPanel;
            var extraPanels = new[] { settingsPanel, missionsPanel, achievementsPanel, accountPanel, helpPanel, privacyPanel };
            var extraIds = new[] { LobbyModal.Settings, LobbyModal.Missions, LobbyModal.Achievements, LobbyModal.Account, LobbyModal.Help, LobbyModal.Privacy };
            for (int i = 0; i < extraPanels.Length; i++)
            {
                list.GetArrayElementAtIndex(i + 3).FindPropertyRelative("id").intValue = (int)extraIds[i];
                list.GetArrayElementAtIndex(i + 3).FindPropertyRelative("panel").objectReferenceValue = extraPanels[i];
            }
            list.GetArrayElementAtIndex(9).FindPropertyRelative("id").intValue = (int)LobbyModal.Puzzle;
            list.GetArrayElementAtIndex(9).FindPropertyRelative("panel").objectReferenceValue = puzzlePanel;
            ms.ApplyModifiedPropertiesWithoutUndo();
            shopPanel.SetActive(false); inventoryPanel.SetActive(false);
            loading.SetActive(false); welcome.SetActive(false); error.SetActive(false); lobby.SetActive(false); gift.SetActive(false);

            PlayerSettings.productName = "Pandinha X";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "br.com.pandinhax.game");
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            AssetDatabase.Refresh();
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("Não foi possível salvar Boot.unity.");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("Pandinha X: cena inicial gerada. Valide no Play Mode e no Android.");
        }

        private static GameObject BuildItemPanel(Transform parent, bool shop, UnitySaveController saves,
            UnityOpeningController opening, UnityLobbyModalController modals, ItemArtBinding[] art)
        {
            var overlay = Panel(parent, shop ? "Shop panel" : "Inventory panel", new Color32(53,48,53,190));
            overlay.GetComponent<Image>().raycastTarget = true;
            var panel = Box(overlay.transform, "Content", .075f, .06f, .925f, .94f);
            AddColor(panel, Cream);
            var controller = overlay.AddComponent<UnityItemPanel>();
            var t = Label(panel.transform, "Title", shop ? "Loja" : "Inventário", .025f, .88f, .43f, .99f, 48, Dark);
            var wallet = Label(panel.transform, "Wallet", "", .43f, .88f, .85f, .99f, 30, Dark);
            MakeButton(panel.transform, "Close", "Fechar", .86f, .90f, .98f, .98f, modals.Close);
            string[] tabs = {"Todos", "Alimentos", "Bebidas", "Higiene", "Brinquedos", "Roupas"};
            UnityAction[] actions = {controller.FilterAll, controller.FilterFood, controller.FilterDrink,
                controller.FilterHygiene, controller.FilterToy, controller.FilterOutfit};
            for (int i = 0; i < tabs.Length; i++)
            {
                float x = .025f + i * .16f;
                MakeButton(panel.transform, tabs[i], tabs[i], x, .795f, x + .15f, .875f, actions[i]);
            }
            var cards = new ItemCardBinding[6];
            for (int i = 0; i < cards.Length; i++)
            {
                float x = .025f + i % 3 * .32f;
                float y = .16f + (1 - i / 3) * .31f;
                var card = Box(panel.transform, "Item " + i, x, y, x + .30f, y + .295f);
                AddColor(card, Color.white);
                var image = ImageAt(card.transform, "Art", null, .02f, .23f, .42f, .92f);
                var name = Label(card.transform, "Name", "", .43f, .70f, .98f, .98f, 32, Dark);
                var details = Label(card.transform, "Details", "", .43f, .30f, .98f, .69f, 25, Dark);
                var action = MakeButton(card.transform, "Action", "", .05f, .04f, .95f, .25f, null);
                cards[i] = new ItemCardBinding { root = card, image = image, title = name, details = details,
                    action = action, actionLabel = action.GetComponentInChildren<Text>() };
            }
            var previous = MakeButton(panel.transform, "Previous", "‹", .025f, .035f, .10f, .125f, controller.Previous);
            var next = MakeButton(panel.transform, "Next", "›", .32f, .035f, .395f, .125f, controller.Next);
            var pageLabel = Label(panel.transform, "Page", "", .105f, .035f, .315f, .125f, 26, Dark);
            var feedback = Label(panel.transform, "Feedback", "", .41f, .025f, shop ? .98f : .76f, .14f, 26, Dark);
            if (!shop)
                MakeButton(panel.transform, "Default outfit", "Sem traje", .77f, .035f, .98f, .125f, controller.RemoveOutfit);
            Bind(controller, "saves", saves, "opening", opening, "title", t, "wallet", wallet,
                "pageLabel", pageLabel, "feedback", feedback, "previous", previous, "next", next);
            var so = new SerializedObject(controller);
            so.FindProperty("shop").boolValue = shop;
            var list = so.FindProperty("art");
            list.arraySize = art.Length;
            for (int i = 0; i < art.Length; i++)
            {
                var entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("id").stringValue = art[i].id;
                entry.FindPropertyRelative("sprite").objectReferenceValue = art[i].sprite;
            }
            list = so.FindProperty("cards"); list.arraySize = cards.Length;
            for (int i = 0; i < cards.Length; i++)
            {
                var entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("root").objectReferenceValue = cards[i].root;
                entry.FindPropertyRelative("image").objectReferenceValue = cards[i].image;
                entry.FindPropertyRelative("title").objectReferenceValue = cards[i].title;
                entry.FindPropertyRelative("details").objectReferenceValue = cards[i].details;
                entry.FindPropertyRelative("action").objectReferenceValue = cards[i].action;
                entry.FindPropertyRelative("actionLabel").objectReferenceValue = cards[i].actionLabel;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return overlay;
        }

        private static Sprite Import(string path, bool alpha)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new FileNotFoundException("Arte obrigatória ausente", path);
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single ||
                importer.alphaIsTransparency != alpha || importer.mipmapEnabled || importer.maxTextureSize != 2048)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = alpha;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
            }
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new IOException("Sprite não importado: " + path);
            return sprite;
        }

        private static void BindRooms(UnityRoomController controller, RoomSpriteBinding[] rooms)
        {
            var so = new SerializedObject(controller);
            var list = so.FindProperty("bindings"); list.arraySize = rooms.Length;
            for (int i = 0; i < rooms.Length; i++)
            {
                var entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("id").stringValue = rooms[i].id;
                entry.FindPropertyRelative("background").objectReferenceValue = rooms[i].background;
                entry.FindPropertyRelative("icon").objectReferenceValue = rooms[i].icon;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Bind(UnityEngine.Object target, params object[] pairs)
        {
            var so = new SerializedObject(target);
            for (int i = 0; i < pairs.Length; i += 2)
            {
                var p = so.FindProperty((string)pairs[i]);
                if (p == null) throw new InvalidOperationException("Campo ausente: " + pairs[i]);
                p.objectReferenceValue = (UnityEngine.Object)pairs[i + 1];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetRect(RectTransform r, float x0, float y0, float x1, float y1)
        {
            r.anchorMin = new Vector2(x0, y0); r.anchorMax = new Vector2(x1, y1);
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        }
        private static GameObject Box(Transform parent, string name, float x0, float y0, float x1, float y1)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            SetRect((RectTransform)go.transform, x0, y0, x1, y1);
            return go;
        }
        private static Image AddColor(GameObject go, Color color)
        {
            var image = go.AddComponent<Image>(); image.color = color; image.raycastTarget = false; return image;
        }
        private static GameObject Panel(Transform parent, string name, Color color)
        {
            var go = Box(parent, name, 0, 0, 1, 1); AddColor(go, color); return go;
        }
        private static Image ImageAt(Transform parent, string name, Sprite sprite, float x0, float y0, float x1, float y1)
        {
            var image = AddColor(Box(parent, name, x0, y0, x1, y1), Color.white);
            image.sprite = sprite; image.preserveAspect = true; return image;
        }
        private static Text Label(Transform parent, string name, string value, float x0, float y0, float x1, float y1, int size, Color color)
        {
            var text = Box(parent, name, x0, y0, x1, y1).AddComponent<Text>();
            text.font = font; text.text = value; text.fontSize = size; text.color = color;
            text.alignment = TextAnchor.MiddleCenter; text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 16; text.resizeTextMaxSize = size; text.raycastTarget = false;
            return text;
        }
        private static Button MakeButton(Transform parent, string name, string value, float x0, float y0, float x1, float y1, UnityAction action)
        {
            var go = Box(parent, name, x0, y0, x1, y1);
            var image = AddColor(go, Mint); image.raycastTarget = true;
            var b = go.AddComponent<Button>(); b.targetGraphic = image;
            Label(go.transform, "Label", value, .03f, .02f, .97f, .98f, 32, Dark);
            if (action != null) UnityEventTools.AddPersistentListener(b.onClick, action);
            return b;
        }
        private static Slider Bar(Transform parent, string name, float x0, float y0, float x1, float y1)
        {
            var go = Box(parent, name, x0, y0, x1, y1);
            AddColor(go, new Color32(220,220,215,255));
            var fill = Box(go.transform, "Fill", 0, 0, 1, 1);
            AddColor(fill, Gold);
            var bar = go.AddComponent<Slider>(); bar.minValue = 0; bar.maxValue = 1;
            bar.fillRect = (RectTransform)fill.transform; bar.interactable = false; bar.value = 0;
            return bar;
        }
    }
}
