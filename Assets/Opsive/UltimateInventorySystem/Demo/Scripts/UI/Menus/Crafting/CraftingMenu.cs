/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.Menus.Crafting
{
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.Crafting;
    using Opsive.UltimateInventorySystem.Crafting.Processors;
    using Opsive.UltimateInventorySystem.UI;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// The Crafting menu.
    /// </summary>
    public class CraftingMenu : DisplayMenuPanel
    {
        [Tooltip("The recipes display.")]
        [SerializeField] protected RecipesDisplay m_RecipesDisplay;
        [Tooltip("The selected recipe panel.")]
        [SerializeField] protected RecipePanel m_RecipePanel;
        [Tooltip("The quantity picker panel.")]
        [SerializeField] protected QuantityPickerPanel m_QuantityPickerPanel;
        [Tooltip("The Exit button.")]
        [SerializeField] protected Button m_ExitButton;
        [Tooltip("Use crafting processor callback to remove ingredient items from the inventory.")]
        [SerializeField] protected bool m_RemoveItemsWithCallback = false;

        protected CraftingProcessor m_CraftingProcessor;

        protected CraftingRecipe[] m_Recipes;
        private CraftingRecipe m_SelectedRecipe;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            if (m_IsSetup) { return; }
            base.Setup(manager);

            m_CraftingProcessor = new SimpleCraftingProcessorWithCurrency(m_RemoveItemsWithCallback);
            if (m_ClientInventory == null) {
                m_ClientInventory = GameObject.FindWithTag("Player")?.GetComponent<Inventory>();
            }
            m_RecipePanel.SetInventory(m_ClientInventory);

            m_RecipesDisplay.Grid.OnElementSelected += RecipeSelected;
            m_RecipesDisplay.Grid.OnEmptySelected += (x) => RecipeSelected(null, x);
            m_RecipesDisplay.Grid.OnElementClicked += RecipeClicked;

            m_QuantityPickerPanel.OnAmountChanged += CraftingAmountChanged;
            m_QuantityPickerPanel.ConfirmCancelPanel.OnConfirm += CraftSelectedQuantity;

            m_ExitButton.onClick.AddListener(() => Close(true));
        }

        /// <summary>
        /// Set the inventory.
        /// </summary>
        /// <param name="inventory">The inventory.</param>
        public override void SetClientInventory(Inventory inventory)
        {
            m_ClientInventory = inventory;
            m_RecipePanel.SetInventory(m_ClientInventory);
        }

        /// <summary>
        /// update when the crafting amount changes.
        /// </summary>
        /// <param name="amount">The new amount.</param>
        private void CraftingAmountChanged(int amount)
        {
            var canCraft = m_CraftingProcessor.CanCraft(m_SelectedRecipe, m_ClientInventory, amount);
            if (canCraft == false) {
                m_QuantityPickerPanel.QuantityPicker.MaxQuantity = amount;
                m_QuantityPickerPanel.ConfirmCancelPanel.EnableConfirm(false);
            } else {
                m_QuantityPickerPanel.QuantityPicker.MaxQuantity = amount + 1;
                m_QuantityPickerPanel.ConfirmCancelPanel.EnableConfirm(true);
            }

            m_RecipePanel.SetQuantity(amount);
            m_RecipePanel.Refresh();
        }

        /// <summary>
        /// Open the panel
        /// </summary>
        /// <param name="previousPanel">The previous panel.</param>
        /// <param name="previousSelectable">The previous selectable.</param>
        /// <param name="selectDefault">Select the default selectable.</param>
        public override void Open(DisplayPanel previousPanel = null, Selectable previousSelectable = null,
            bool selectDefault = true)
        {
            base.Open(previousPanel, previousSelectable, selectDefault);

            //m_RecipesDisplay.Open(this,m_ExitButton);
            m_RecipesDisplay.Grid.SelectButton(0);
        }

        /// <summary>
        /// A recipe is selected.
        /// </summary>
        /// <param name="recipe">The recipe.</param>
        /// <param name="index">The index.</param>
        private void RecipeSelected(CraftingRecipe recipe, int index)
        {
            m_RecipePanel.SetRecipe(recipe);

            if (m_QuantityPickerPanel.IsOpen == false) { return; }
            if (m_SelectedRecipe == recipe) { return; }

            m_SelectedRecipe = recipe;
            m_QuantityPickerPanel.SetPreviousSelectable(m_RecipesDisplay.Grid.GetButton(index));
            m_QuantityPickerPanel.QuantityPicker.MinQuantity = 1;
            m_QuantityPickerPanel.QuantityPicker.MaxQuantity = 2;

            m_QuantityPickerPanel.ConfirmCancelPanel.SetConfirmText("Craft");
            m_QuantityPickerPanel.QuantityPicker.SetQuantity(1);
            CraftingAmountChanged(1);
        }

        /// <summary>
        /// Set the recipes in the list.
        /// </summary>
        /// <param name="recipes">The recipes.</param>
        public void SetRecipes(CraftingRecipe[] recipes)
        {
            m_Recipes = recipes;
            m_RecipesDisplay.SetAvailableRecipes(m_Recipes);
        }

        /// <summary>
        /// Recipe is clicked.
        /// </summary>
        /// <param name="recipe">The recipe.</param>
        /// <param name="index">The index.</param>
        private void RecipeClicked(CraftingRecipe recipe, int index)
        {
            m_SelectedRecipe = recipe;

            m_QuantityPickerPanel.Open(this, m_RecipesDisplay.Grid.GetButton(index));

            m_QuantityPickerPanel.QuantityPicker.MinQuantity = 1;
            m_QuantityPickerPanel.QuantityPicker.MaxQuantity = 2;

            m_QuantityPickerPanel.ConfirmCancelPanel.SetConfirmText("Craft");
            m_QuantityPickerPanel.QuantityPicker.SetQuantity(1);
            CraftingAmountChanged(1);
        }

        /// <summary>
        /// Wait for the player to select a quantity.
        /// </summary>
        /// <returns>The task.</returns>
        private void CraftSelectedQuantity()
        {
            var quantity = m_QuantityPickerPanel.QuantityPicker.Quantity;

            if (quantity >= 1) {
                m_CraftingProcessor.Craft(m_SelectedRecipe, m_ClientInventory, quantity);
            }

            m_RecipePanel.SetQuantity(1);
            m_RecipePanel.Refresh();
        }
    }
}
