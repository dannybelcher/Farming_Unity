/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Editor.Managers
{
    using Opsive.Shared.Editor.Utility;
    using Opsive.Shared.Game;
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.Editor.Styles;
    using Opsive.UltimateInventorySystem.Editor.Utility;
    using Opsive.UltimateInventorySystem.Editor.VisualElements;
    using Opsive.UltimateInventorySystem.ItemActions;
    using Opsive.UltimateInventorySystem.SaveSystem;
    using Opsive.UltimateInventorySystem.Storage;
    using Opsive.UltimateInventorySystem.UI;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using Opsive.UltimateInventorySystem.UI.DataContainers;
    using Opsive.UltimateInventorySystem.UI.Hotbar;
    using Opsive.UltimateInventorySystem.UI.Interactables;
    using Opsive.UltimateInventorySystem.UI.Monitors;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using System;
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEditor.UIElements;
    using UnityEngine;
    using UnityEngine.Events;
    using UnityEngine.EventSystems;
    using UnityEngine.UIElements;

    /// <summary>
    /// The SetupManager shows any project or scene related setup options.
    /// </summary>
    [OrderedEditorItem("Setup", 1)]
    public class SetupManager : Manager
    {
        private ObjectField m_DatabaseField;

        private ObjectField m_CharacterGameObject;

        private ObjectField m_Inventory;
        private ObjectField m_CurrencyOwner;
        private ObjectField m_InventorySave;
        private ObjectField m_CurrencyOwnerSave;
        private PopupField<string> m_DisplayType;
        private ObjectField m_CategoryItemBoxes;
        private ObjectField m_CategoryAttributeBoxes;
        private ObjectField m_CategoriesItemActions;

        private CategoryItemBoxSet m_DefaultGridItemBoxSet = InspectorUtility.LoadAsset<CategoryItemBoxSet>("b0286cb637ba1a64f81828f2dddf84ad");
        private CategoryItemBoxSet m_DefaultListItemBoxSet = InspectorUtility.LoadAsset<CategoryItemBoxSet>("7487f507b27dcb64dbf767aefde36dfb");

        /// <summary>
        /// Adds the visual elements to the ManagerContentContainer visual element. 
        /// </summary>
        public override void BuildVisualElements()
        {
            // Database Creation.
            var horizontalLayout = new VisualElement();
            horizontalLayout.style.flexDirection = FlexDirection.Row;

            var moreOptions = new CogButton();
            m_DatabaseField = new ObjectField("Database");
            m_DatabaseField.tooltip =
                "The inventory database is used to store all the inventory objects (item category, definition, recipes, ect).";
            m_DatabaseField.style.flexGrow = 1;
            m_DatabaseField.objectType = typeof(InventorySystemDatabase);
            m_DatabaseField.RegisterValueChangedCallback(evt =>
            {
                m_MainManagerWindow.Database = evt.newValue as InventorySystemDatabase;
                moreOptions.SetEnabled(m_MainManagerWindow.Database != null);
            });
            m_DatabaseField.value = m_MainManagerWindow.Database;
            horizontalLayout.Add(m_DatabaseField);

            moreOptions.clicked += () => { ShowDatabaseMoreOptionsMenu(); };
            moreOptions.style.marginTop = 2;
            moreOptions.SetEnabled(m_MainManagerWindow.Database != null);
            horizontalLayout.Add(moreOptions);

            var createDatabaseButton = new Button();
            createDatabaseButton.tooltip = "Creates a new inventory database.";
            createDatabaseButton.text = "New";
            createDatabaseButton.clickable.clicked += CreateDatabase;
            horizontalLayout.Add(createDatabaseButton);

            m_ManagerContentContainer.Add(horizontalLayout);

            CreateMenuBox("Scene Setup", "Adds the singleton components to the scene.", null, "Add Components", () =>
            {
                AddSceneComponents();
                Debug.Log("The components have been added.");
            }, m_ManagerContentContainer);
            CreateMenuBox("Character Setup", "Adds the inventory, item user and hot bar owner on the game object.", AddCharacterOptions, "Add Components", SetupCharacter, m_ManagerContentContainer);
            CreateMenuBox("Inventory Menu Setup", "Sets up the UI for the inventory.", AddInventoryMenuOptions, "Setup Inventory Menu", SetupInventoryMenu, m_ManagerContentContainer);
            CreateMenuBox("Save/Load Setup", "Sets up the scene and UI for saving and loading.", AddSaveMenuOptions, "Setup Save/Load", SetupSaveLoad, m_ManagerContentContainer);
        }

        /// <summary>
        /// Populates and shows the More Options Generic Menu.
        /// </summary>
        private void ShowDatabaseMoreOptionsMenu()
        {
            var moreOptions = new GenericMenu();
            moreOptions.AddItem(new GUIContent("Duplicate"), false, () => { DuplicateDatabase(); });
            moreOptions.AddItem(new GUIContent("Generate C# script"), false, () =>
            {
                var databasePath = m_MainManagerWindow.GetDatabaseDirectory();
                var path = EditorUtility.SaveFolderPanel("Generate Database strings", databasePath, "");
                if (path.Length != 0 && Application.dataPath.Length < path.Length) {

                    path = string.Format("Assets/{0}", path.Substring(Application.dataPath.Length + 1));
                    DatabaseNamesScriptGenerator.GenerateDatabaseNamesScript(path, m_MainManagerWindow.Database);
                }
            });

            moreOptions.ShowAsContext();
        }

        /// <summary>
        /// Creates a new database.
        /// </summary>
        private void CreateDatabase()
        {
            var path = EditorUtility.SaveFilePanel("Create Database", "Assets", "InventoryDatabase", "asset");
            if (path.Length != 0 && Application.dataPath.Length < path.Length) {
                var database = ScriptableObject.CreateInstance<InventorySystemDatabase>();

                // Save the database.
                path = string.Format("Assets/{0}", path.Substring(Application.dataPath.Length + 1));
                path = AssetDatabaseUtility.GetPathForNewDatabase(path, out var newFolderPath);

                AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(database, path);
                AssetDatabase.ImportAsset(path);

                m_DatabaseField.value = database;
            }
        }

        /// <summary>
        /// Duplicates the selected database.
        /// </summary>
        private void DuplicateDatabase()
        {
            if (m_DatabaseField.value == null) {
                Debug.LogWarning("You must select a database to duplicate in the object field.");
                return;
            }

            var path = EditorUtility.SaveFilePanel("Duplicate Database", "Assets", "InventoryDatabase", "asset");
            if (path.Length != 0 && Application.dataPath.Length < path.Length) {

                path = string.Format("Assets/{0}", path.Substring(Application.dataPath.Length + 1));

                var database = DatabaseDuplicator.DuplicateDatabase(m_DatabaseField.value as InventorySystemDatabase, path);

                m_DatabaseField.value = database;
            }
        }

        /// <summary>
        /// Creates a standard box that can be used to show menu content.
        /// </summary>
        /// <param name="title">The title of the box.</param>
        /// <param name="description">The description of the box.</param>
        /// <param name="options">Any additional options (can be null).</param>
        /// <param name="buttonTitle">The title of the action button.</param>
        /// <param name="buttonAction">The action of the button.</param>
        /// <param name="parent">The VisualElement that the box should be added to.</param>
        public static void CreateMenuBox(string title, string description, Action<VisualElement> options, string buttonTitle, Action buttonAction, VisualElement parent)
        {
            var container = new VisualElement();
            container.AddToClassList(ManagerStyles.SubMenu);
            container.style.marginTop = 20f;
            var titleLabel = new Label(title);
            titleLabel.AddToClassList(ManagerStyles.SubMenuTitle);
            container.Add(titleLabel);
            var destriptionLabel = new Label();
            destriptionLabel.text = description;
            container.Add(destriptionLabel);
            if (options != null) {
                destriptionLabel.style.marginBottom = 4;
                options(container);
            }
            var button = new Button();
            button.AddToClassList(ManagerStyles.SubMenuButton);
            button.style.marginTop = 4;
            button.text = buttonTitle;
            button.clicked += buttonAction;
            container.Add(button);
            parent.Add(container);
        }

        /// <summary>
        /// Adds the singleton components to the scene.
        /// </summary>
        private void AddSceneComponents()
        {
            // Create the "Game" components if it doesn't already exists.
            Scheduler scheduler;
            GameObject gameGameObject;
            if ((scheduler = GameObject.FindObjectOfType<Scheduler>()) == null) {
                gameGameObject = new GameObject("Game");
            } else {
                gameGameObject = scheduler.gameObject;
            }

            // Add the Singletons.
            var inventorySystemManager = InspectorUtility.AddComponent<Core.InventorySystemManager>(gameGameObject);
            if (m_MainManagerWindow.Database != null) {
                inventorySystemManager.Database = m_MainManagerWindow.Database;
            }
            InspectorUtility.AddComponent<Scheduler>(gameGameObject);
            InspectorUtility.AddComponent<ObjectPool>(gameGameObject);
        }

        /// <summary>
        /// Adds the options for the inventory menu box.
        /// </summary>
        /// <param name="parent">The VisualElement that the options should be parented to.</param>
        private void AddInventoryMenuOptions(VisualElement parent)
        {
            // The Player tag will be used to attempt to auto populate the objects.
            var player = GameObject.FindWithTag("Player");

            // Show the Inventory options.
            m_Inventory = new ObjectField();
            m_Inventory.tooltip = "The inventory that will be displayed in the inventory menu.";
            m_Inventory.label = "Inventory";
            m_Inventory.objectType = typeof(Core.InventoryCollections.Inventory);
            var inventory = player != null ? player.GetComponentInChildren<Core.InventoryCollections.Inventory>() : null;
            if (inventory == null) {
                inventory = GameObject.FindObjectOfType<Core.InventoryCollections.Inventory>();
            }
            m_Inventory.value = inventory;
            parent.Add(m_Inventory);

            // Show the Currency Owner options.
            m_CurrencyOwner = new ObjectField();
            m_CurrencyOwner.tooltip = "The currency owner that will be displayed in the inventory menu.";
            m_CurrencyOwner.label = "Currency Owner";
            m_CurrencyOwner.objectType = typeof(Exchange.CurrencyOwner);
            var currencyOwner = player != null ? player.GetComponentInChildren<Exchange.CurrencyOwner>() : null;
            if (currencyOwner == null) {
                currencyOwner = GameObject.FindObjectOfType<Exchange.CurrencyOwner>();
            }
            m_CurrencyOwner.value = currencyOwner;
            parent.Add(m_CurrencyOwner);

            // The inventory can be a grid or a list.
            var listOptions = new List<string>();
            listOptions.Add("Grid");
            listOptions.Add("List");
            m_DisplayType = new PopupField<string>("Display Type", listOptions, 0);
            m_DisplayType.tooltip = "Select between a grid or a list inventory menu.";
            m_DisplayType.style.maxWidth = 300f;
            m_DisplayType.RegisterValueChangedCallback(c =>
            {
                var itemBoxesValue = m_CategoryItemBoxes.value;
                if (m_DisplayType.index == 0 && (itemBoxesValue == null || itemBoxesValue == m_DefaultListItemBoxSet)) {
                    m_CategoryItemBoxes.value = m_DefaultGridItemBoxSet;
                } else if (m_DisplayType.index == 1 && (itemBoxesValue == null || itemBoxesValue == m_DefaultGridItemBoxSet)) {
                    m_CategoryItemBoxes.value = m_DefaultListItemBoxSet;
                }
            });
            parent.Add(m_DisplayType);

            // The Item Boxes should the items available in the inventory.
            m_CategoryItemBoxes = CreateObjectFieldContainer<CategoryItemBoxSet>("Category Item Box Set", parent);
            m_CategoryItemBoxes.tooltip =
                "The category item box set is used to display the items differently depending on their item category.";
            m_CategoryItemBoxes.value = m_DefaultGridItemBoxSet; // Grid is selected by default.

            // The Item Boxes should the items available Item Category Attributes in the inventory.
            m_CategoryAttributeBoxes = CreateObjectFieldContainer<CategoryAttributeBoxSet>("Category Attribute Box Set", parent);
            m_CategoryAttributeBoxes.tooltip =
                "The category attribute box set is used to display attribute values in the item description.";

            // Item Actions can perform an action on the Item Boxes.
            m_CategoriesItemActions = CreateObjectFieldContainer<CategoryItemActionSet>("Category Item Action Set", parent);
            m_CategoriesItemActions.tooltip =
                "The category item action set is used to choose which action can be performed on an item from the inventory menu.";
        }

        /// <summary>
        /// Adds the options for the character setup.
        /// </summary>
        /// <param name="parent">The VisualElement that the options should be parented to.</param>
        private void AddCharacterOptions(VisualElement parent)
        {
            // The Player tag will be used to attempt to auto populate the objects.
            var player = GameObject.FindWithTag("Player");

            m_CharacterGameObject = new ObjectField();
            m_CharacterGameObject.tooltip = "The character game object where the inventory components will be added.";
            m_CharacterGameObject.label = "Inventory";
            m_CharacterGameObject.objectType = typeof(GameObject);
            m_CharacterGameObject.value = player;
            parent.Add(m_CharacterGameObject);
        }

        /// <summary>
        /// Adds the options for the save menu box.
        /// </summary>
        /// <param name="parent">The VisualElement that the options should be parented to.</param>
        private void AddSaveMenuOptions(VisualElement parent)
        {
            // The Player tag will be used to attempt to auto populate the objects.
            var player = GameObject.FindWithTag("Player");

            // Show the Inventory options.
            m_InventorySave = new ObjectField();
            m_InventorySave.tooltip = "The inventory that will should be saved.";
            m_InventorySave.label = "Inventory";
            m_InventorySave.objectType = typeof(Core.InventoryCollections.Inventory);
            var inventory = player != null ? player.GetComponentInChildren<Core.InventoryCollections.Inventory>() : null;
            if (inventory == null) {
                inventory = GameObject.FindObjectOfType<Core.InventoryCollections.Inventory>();
            }
            m_InventorySave.value = inventory;
            parent.Add(m_InventorySave);

            // Show the Currency Owner options.
            m_CurrencyOwnerSave = new ObjectField();
            m_CurrencyOwnerSave.tooltip = "The currency owner that should be saved.";
            m_CurrencyOwnerSave.label = "Currency Owner";
            m_CurrencyOwnerSave.objectType = typeof(Exchange.CurrencyOwner);
            var currencyOwner = player != null ? player.GetComponentInChildren<Exchange.CurrencyOwner>() : null;
            if (currencyOwner == null) {
                currencyOwner = GameObject.FindObjectOfType<Exchange.CurrencyOwner>();
            }
            m_CurrencyOwnerSave.value = currencyOwner;
            parent.Add(m_CurrencyOwnerSave);

        }

        /// <summary>
        /// Creates a new visual container for the object fields.
        /// </summary>
        /// <param name="name">The name of the field.</param>
        /// <param name="parent">The parent of the container.</param>
        /// <returns>The created object field.</returns>
        private ObjectField CreateObjectFieldContainer<T>(string name, VisualElement parent) where T : ScriptableObject
        {
            var container = new VisualElement();
            container.style.flexDirection = FlexDirection.Row;
            var objectField = new ObjectField(name);
            objectField.objectType = typeof(T);
            objectField.AddToClassList("flex-grow");
            container.Add(objectField);
            var createCategoryItemBoxes = new Button();
            createCategoryItemBoxes.text = "New";
            createCategoryItemBoxes.clickable.clicked += () =>
            {
                objectField.value = CreateScriptableObject<CategoryItemBoxSet>(name.Replace(" ", ""));
            };
            container.Add(createCategoryItemBoxes);
            parent.Add(container);
            return objectField;
        }

        /// <summary>
        /// Creates a new SciptableObject with the specified name.
        /// </summary>
        /// <param name="name">The name of the ScriptableObject.</param>
        private T CreateScriptableObject<T>(string name) where T : ScriptableObject
        {
            var path = EditorUtility.SaveFilePanel($"Create {typeof(T)}", "Assets", name, "asset");
            if (path.Length == 0 || Application.dataPath.Length >= path.Length) { return null; }
            path = $"Assets/{path.Substring(Application.dataPath.Length + 1)}";

            // Persists the object.
            var obj = ScriptableObject.CreateInstance<T>();
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(obj, path);
            AssetDatabase.ImportAsset(path);
            return obj;
        }

        /// <summary>
        /// Instantiate a prefab.
        /// </summary>
        /// <param name="obj">The prefab to instantiate.</param>
        /// <returns>The instance of the prefab.</returns>
        private GameObject InstantiatePrefab(GameObject obj, Transform parent = null)
        {
            if (parent == null) {
                return GameObject.Instantiate(obj);
            } else {
                return GameObject.Instantiate(obj, parent);
            }

        }

        /// <summary>
        /// Sets up the UI components that are shared between the inventory and save/load menus.
        /// </summary>
        private void SetupCommonMenus()
        {
            // The menu has already been setup if the UIPanelManager component already exists.
            if (GameObject.FindObjectOfType<DisplayPanelManager>() != null) {
                return;
            }

            // The UI requires an EventSystem.
            var eventSystem = GameObject.FindObjectOfType<EventSystem>();
            if (eventSystem == null) {
                var eventSystemGameObject = new GameObject("Event System");
                eventSystemGameObject.AddComponent<EventSystem>();
                eventSystemGameObject.AddComponent<StandaloneInputModule>();
            }

            // The PanelManager is at the root of the UI.
            var uiPanelManager = GameObject.FindObjectOfType<DisplayPanelManager>();
            if (uiPanelManager == null) {
                var prefab = InspectorUtility.LoadAsset<GameObject>("f93adf60a19012a4c9c35fb7595903d0");
                var instance = InstantiatePrefab(prefab) as GameObject;
                uiPanelManager = instance.GetComponent<DisplayPanelManager>();
            }

            if (uiPanelManager == null) {
                Debug.LogError("Unable the find the Panel Manager.");
                return;
            }

            if (m_Inventory.value != null) {
                var inventoryGameObject = (m_Inventory.value as MonoBehaviour)?.gameObject;
                if (inventoryGameObject != null) {
                    uiPanelManager.SetPanelOwner(inventoryGameObject);
                }
            }

            // Add the main components to the UI root.
            var mainMenuInstance = InstantiatePrefab(InspectorUtility.LoadAsset<GameObject>("25eea7b1384f975459f5e67c2b9b0bde"), uiPanelManager.transform) as GameObject;
            var mainMenu = mainMenuInstance.GetComponent<MainMenu>();
            uiPanelManager.MainMenu = mainMenu;
            var gameplayMenuInstance = InstantiatePrefab(InspectorUtility.LoadAsset<GameObject>("90028a5276715cc47ba7d622dcbd9115"), uiPanelManager.transform) as GameObject;
            var gamplayMenu = gameplayMenuInstance.GetComponent<DisplayPanel>();
            uiPanelManager.GameplayPanel = gamplayMenu;
            var openMainMenuButton = gamplayMenu.GetComponentInChildren<UnityEngine.UI.Button>();

            // Setup the Currency Owner.
            var currencyMonitor = gamplayMenu.GetComponentInChildren<CurrencyOwnerMonitor>();
            if (currencyMonitor != null) {
                if (m_CurrencyOwner.value == null) {
                    currencyMonitor.gameObject.SetActive(false);
                } else {
                    currencyMonitor.CurrencyOwnerCurrency = m_CurrencyOwner.value as Exchange.CurrencyOwner;
                }
            }

            var toggleMainMenuMethod = UnityEvent.GetValidMethodInfo(uiPanelManager, "ToggleMainMenu", new Type[0]);
            var unityAction = Delegate.CreateDelegate(typeof(UnityAction), uiPanelManager, toggleMainMenuMethod) as UnityAction;
            UnityEditor.Events.UnityEventTools.AddPersistentListener(openMainMenuButton.onClick, unityAction);
        }

        /// <summary>
        /// Set up the character components.
        /// </summary>
        private void SetupCharacter()
        {
            var character = m_CharacterGameObject.value as GameObject;

            if (character == null) { return; }

            if (character.GetComponent<Inventory>() == null) { character.AddComponent<Inventory>(); }
            if (character.GetComponent<ItemUser>() == null) { character.AddComponent<ItemUser>(); }

            if (character.GetComponent<ItemHotbarOwner>() == null) {
                var itemHotbarOwner = character.AddComponent<ItemHotbarOwner>();
                itemHotbarOwner.ItemHotbar = GameObject.FindObjectOfType<ItemHotbar>();
            }
        }

        /// <summary>
        /// Sets up the inventory menu UI.
        /// </summary>
        private void SetupInventoryMenu()
        {
            if (m_Inventory.value == null) {
                Debug.LogWarning("An Inventory object must be defined to create an inventory menu.");
                return;
            }
            AddSceneComponents();
            SetupCommonMenus();

            // Setup the base inventory menu.
            var uiPanel = GameObject.FindObjectOfType<DisplayPanelManager>();
            var inventoryMonitor = uiPanel.GetComponentInChildren<InventoryMonitor>(true);
            inventoryMonitor.MonitoredInventory = m_Inventory.value as Core.InventoryCollections.Inventory;

            var mainMenu = GameObject.FindObjectOfType<MainMenu>();
            var inventoryMenuPrefab = InspectorUtility.LoadAsset<GameObject>("6d9b3a6fd411daf4685c29dd4a466672");
            var inventoryMenuGameObject = GameObject.Instantiate(inventoryMenuPrefab, mainMenu.Content);
            var inventoryMenu = inventoryMenuGameObject.GetComponent<InventoryMenu>();
            var inventoryMenuTabButtonPrefab = InspectorUtility.LoadAsset<GameObject>("363adc0aa1285f74fb9ca41b5ad8bc3f");
            var inventoryButtonObject = InstantiatePrefab(inventoryMenuTabButtonPrefab, mainMenu.MenuTabs) as GameObject;
            inventoryButtonObject.transform.SetSiblingIndex(0);

            var inventoryButton = inventoryButtonObject.GetComponent<ActionButton>();
            inventoryButton.SetButtonName("Inventory");

            var panelButtons = new List<PanelButton>(mainMenu.Panels);
            panelButtons.Add(new PanelButton() {
                Button = inventoryButton,
                Panel = inventoryMenu
            });
            mainMenu.Panels = panelButtons.ToArray();

            // Setup the Currency Owner.
            var currencyMonitors = mainMenu.GetComponentsInChildren<CurrencyOwnerMonitor>();
            for (int i = 0; i < currencyMonitors.Length; i++) {
                if (m_CurrencyOwner.value == null) {
                    currencyMonitors[i].gameObject.SetActive(false);
                } else {
                    currencyMonitors[i].CurrencyOwnerCurrency = m_CurrencyOwner.value as Exchange.CurrencyOwner;
                }
            }

            // Setup the inventory grid or list.
            var inventoryUI = inventoryMenu.GetComponentInChildren<InventoryGrid>();
            if (m_DisplayType.index == 1) {
                // Replace the Inventory UI with a list.
                var inventoryUIParent = inventoryUI.transform.parent;
                GameObject.DestroyImmediate(inventoryUI.gameObject);

                var listPrefab = InspectorUtility.LoadAsset<GameObject>("1fcbf32317532c644a0ca7fd25358e1b");
                var listInstance = InstantiatePrefab(listPrefab, inventoryUIParent) as GameObject;
                inventoryUI = listInstance.GetComponent<InventoryList>();
                inventoryUI.m_ItemDescriptionPanel = inventoryMenu.GetComponentInChildren<UI.VisualStructures.ItemDescriptionDisplay>();
            }
            inventoryMenu.m_InventoryGrid = inventoryUI;
            inventoryMenu.Inventory = m_Inventory.value as Core.InventoryCollections.Inventory;

            // Setup the Item Category boxes.
            var itemBoxes = m_CategoryItemBoxes.value as CategoryItemBoxSet;
            if (itemBoxes != null) {
                inventoryMenu.GetComponentInChildren<ItemBoxDrawer>().CategoryItemBoxSet = itemBoxes;
            }

            // Setup the Item Category Attribute boxes.
            var attributeBoxes = m_CategoryAttributeBoxes.value as CategoryAttributeBoxSet;
            if (attributeBoxes != null) {
                inventoryMenu.GetComponentInChildren<UI.VisualStructures.ItemDescriptionDisplay>().m_CategoryAttributeBoxSet = attributeBoxes;
            }

            // Setup the Item Category Item Actions.
            var categoryItemActions = m_CategoriesItemActions.value as CategoryItemActionSet;
            if (categoryItemActions != null) {
                if (categoryItemActions.CategoryItemActionsArray == null) {
                    categoryItemActions.CategoryItemActionsArray = new ItemActions.CategoryItemActions[0];
                }

                inventoryMenu.GetComponentInChildren<InventoryGrid>().m_CategoryItemActionSet = categoryItemActions;
            }

            InspectorUtility.SetDirty(mainMenu);
        }

        /// <summary>
        /// Sets up the saving and loading components/UI.
        /// </summary>
        private void SetupSaveLoad()
        {
            // Setup the managers.
            AddSceneComponents();
            var gameGameObject = GameObject.FindObjectOfType<Scheduler>().gameObject;
            InspectorUtility.AddComponent<SaveSystem.SaveSystemManager>(gameGameObject);
            InspectorUtility.AddComponent<SaveSystem.InventorySystemManagerItemSaver>(gameGameObject);

            // Setup the UI.
            SetupCommonMenus();
            var mainMenu = GameObject.FindObjectOfType<MainMenu>();
            var prefab = InspectorUtility.LoadAsset<GameObject>("e8f7f66b079ce1744b570ff6837e6e66");
            var instance = InstantiatePrefab(prefab, mainMenu.Content) as GameObject;
            var saveLoadMenu = instance.GetComponent<DisplayPanel>();

            var saveMenuTabButtonPrefab = InspectorUtility.LoadAsset<GameObject>("363adc0aa1285f74fb9ca41b5ad8bc3f");
            var saveMenuButtonObject = InstantiatePrefab(saveMenuTabButtonPrefab, mainMenu.MenuTabs) as GameObject;
            saveMenuButtonObject.transform.SetSiblingIndex(1);

            var saveMenuButton = saveMenuButtonObject.GetComponent<ActionButton>();
            saveMenuButton.SetButtonName("Save/Load");

            var panelButtons = new List<PanelButton>(mainMenu.Panels);
            panelButtons.Add(new PanelButton() {
                Button = saveMenuButton,
                Panel = saveLoadMenu
            });
            mainMenu.Panels = panelButtons.ToArray();
            InspectorUtility.SetDirty(mainMenu);

            //Add the saver components on the player inventory and currency owner
            var inventory = m_InventorySave.value as Inventory;
            if (inventory != null) {
#if FIRST_PERSON_CONTROLLER || THIRD_PERSON_CONTROLLER
                Debug.Log("The UCC integration character cannot use the default Inventory Saver component. Please add an Inventory Bridge Saver component on your character instead.");
#else
                var saver = inventory.gameObject.GetComponent<Inventory>();
                if (saver == null) { inventory.gameObject.AddComponent<InventorySaver>(); }
#endif

            }

            var currencyOwner = m_CurrencyOwnerSave.value as Inventory;
            if (currencyOwner != null) {
                var saver = currencyOwner.gameObject.GetComponent<CurrencyOwnerSaver>();
                if (saver == null) { currencyOwner.gameObject.AddComponent<CurrencyOwnerSaver>(); }
            }
        }

        /// <summary>
        /// The database has been changed.
        /// </summary>
        public override void Refresh()
        {
            base.Refresh();
            m_DatabaseField.value = m_MainManagerWindow.Database;
        }
    }
}