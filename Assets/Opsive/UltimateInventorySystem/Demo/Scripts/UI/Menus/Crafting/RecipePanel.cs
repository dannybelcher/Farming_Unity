/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.Menus.Crafting
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.Crafting;
    using Opsive.UltimateInventorySystem.Crafting.IngredientsTypes;
    using Opsive.UltimateInventorySystem.Demo.UI.VisualStructures;
    using Opsive.UltimateInventorySystem.Exchange;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid.ItemBoxes;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using Opsive.UltimateInventorySystem.UI.VisualStructures;
    using UnityEngine;
    using EventHandler = Opsive.Shared.Events.EventHandler;

    /// <summary>
    /// The recipe panel.
    /// </summary>
    public class RecipePanel : DisplayPanel
    {
        [Tooltip("The result item box.")]
        [SerializeField] protected ItemBoxObject m_ResultItem;
        [Tooltip("The ingredients item boxes.")]
        [SerializeField] protected ItemBoxObject[] m_IngredientItems;

        [Tooltip("The currency UI.")]
        [SerializeField] protected CurrencyDisplay m_CurrencyDisplay;
        [Tooltip("The result item description panel.")]
        [SerializeField] protected ItemDescriptionPanel m_ResultItemDescriptionPanel;
        [Tooltip("The ingredients item description panel.")]
        [SerializeField] protected MultiItemDescriptionPanel m_IngredientDescriptionPanel;

        private CraftingRecipe m_Recipe;
        protected int m_Quantity = 1;
        protected CurrencyCollection m_TemporaryCurrencyCollection;
        protected Inventory m_Inventory;
        protected Color m_CurrencyTextBaseColor;

        /// <summary>
        /// Setup the component.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            base.Setup(manager);
            m_TemporaryCurrencyCollection = new CurrencyCollection();
            m_CurrencyTextBaseColor = m_CurrencyDisplay.GetTextColor();
        }

        /// <summary>
        /// Set the inventory.
        /// </summary>
        /// <param name="inventory">The inventory.</param>
        public void SetInventory(Inventory inventory)
        {
            if (m_Inventory != inventory) {
                if (m_Inventory != null) {
                    EventHandler.UnregisterEvent(m_Inventory, EventNames.c_Inventory_OnUpdate, Refresh);
                }
                m_Inventory = inventory;
                if (m_Inventory != null) {
                    EventHandler.RegisterEvent(m_Inventory, EventNames.c_Inventory_OnUpdate, Refresh);
                }
            }


            if (m_ResultItemDescriptionPanel.ItemDescriptionDisplay is FullItemDescriptionDisplay fullItemDescriptionUI) {
                fullItemDescriptionUI.SetInventory(m_Inventory);
            }
            for (int i = 0; i < m_IngredientItems.Length; i++) {
                for (int j = 0; j < m_IngredientItems[i].Modules.Length; j++) {
                    var component = m_IngredientItems[i].Modules[j];
                    if (component is IInventoryDependent inventoryDependentComponent) {
                        inventoryDependentComponent.Inventory = m_Inventory;
                    }
                }
            }
        }

        /// <summary>
        /// Set the recipe to craft.
        /// </summary>
        /// <param name="recipe">The recipe.</param>
        public void SetRecipe(CraftingRecipe recipe)
        {
            m_Recipe = recipe;
            Refresh();
        }

        /// <summary>
        /// Set the Quantity to craft.
        /// </summary>
        /// <param name="amount">The amount.</param>
        public void SetQuantity(int amount)
        {
            m_Quantity = amount;
        }

        /// <summary>
        /// Refresh the view.
        /// </summary>
        public void Refresh()
        {
            DrawRecipeOutput();
            DrawRecipeIngredients();
        }

        /// <summary>
        /// Draw the recipe output.
        /// </summary>
        protected virtual void DrawRecipeOutput()
        {
            if (m_Recipe == null) {
                ClearMainOutput();
                return;
            }
            var itemAmount = m_Recipe.MainItemAmountOutput;
            if (itemAmount == null) {
                ClearMainOutput();
                return;
            }

            m_ResultItemDescriptionPanel.Open();

            var itemAmountWithQuantity = new ItemAmount(itemAmount.Value.Item, itemAmount.Value.Amount * m_Quantity);
            SetMainOutput(itemAmountWithQuantity);
        }

        /// <summary>
        /// Clear the main output.
        /// </summary>
        protected virtual void ClearMainOutput()
        {
            m_ResultItem.Clear();
            m_ResultItemDescriptionPanel.Close();
        }

        /// <summary>
        /// Set the main output.
        /// </summary>
        /// <param name="itemAmount">The main output.</param>
        protected virtual void SetMainOutput(ItemAmount itemAmount)
        {
            m_ResultItemDescriptionPanel.Open();
            m_ResultItem.SetValue((itemAmount, null));
            m_ResultItemDescriptionPanel.ItemDescriptionDisplay.SetItem((ItemInfo)itemAmount);
        }

        /// <summary>
        /// Draw the recipes ingredients.
        /// </summary>
        protected virtual void DrawRecipeIngredients()
        {
            DrawItemIngredients();
            DrawCurrencyIngredients();
        }

        /// <summary>
        /// Draw the ingredients.
        /// </summary>
        protected void DrawItemIngredients()
        {
            if (m_Recipe == null) {
                for (int i = 0; i < m_IngredientItems.Length; i++) {
                    m_IngredientItems[i].Clear();
                }
                m_IngredientDescriptionPanel.Close();
                return;
            }

            m_IngredientDescriptionPanel.Open();

            var ingredientCount = 0;
            for (int i = 0; i < m_Recipe.Ingredients.ItemAmounts.Count; i++) {
                var itemIngredient = m_Recipe.Ingredients.ItemAmounts[i];
                if (itemIngredient.Item == null) { continue; }

                var itemAmount = new ItemAmount(itemIngredient.Item, itemIngredient.Amount * m_Quantity);
                SetItemIngredient(itemAmount, ingredientCount);
                ingredientCount++;
            }

            for (int i = 0; i < m_Recipe.Ingredients.ItemDefinitionAmounts.Count; i++) {
                var itemDefinitionIngredient = m_Recipe.Ingredients.ItemDefinitionAmounts[i];
                if (itemDefinitionIngredient.ItemDefinition == null) { continue; }

                var itemAmount = new ItemAmount(itemDefinitionIngredient.ItemDefinition.DefaultItem,
                    itemDefinitionIngredient.Amount * m_Quantity);
                SetItemIngredient(itemAmount, ingredientCount);
                ingredientCount++;
            }

            for (int i = ingredientCount; i < m_IngredientItems.Length; i++) { ClearItemIngredient(i); }
        }

        /// <summary>
        /// Clear the item ingredients.
        /// </summary>
        /// <param name="i">The index.</param>
        private void ClearItemIngredient(int i)
        {
            m_IngredientItems[i].Clear();
            m_IngredientDescriptionPanel.ItemDescriptionUIs[i].Clear();
            m_IngredientDescriptionPanel.ItemDescriptionUIs[i].Hide(true);
        }

        /// <summary>
        /// Set the item ingredients.
        /// </summary>
        /// <param name="itemAmount">The item amount.</param>
        /// <param name="i">The index.</param>
        private void SetItemIngredient(ItemAmount itemAmount, int i)
        {
            m_IngredientItems[i].SetValue((itemAmount, null));
            m_IngredientDescriptionPanel.ItemDescriptionUIs[i].Hide(false);
            m_IngredientDescriptionPanel.ItemDescriptionUIs[i].SetItem((ItemInfo)itemAmount);
        }

        /// <summary>
        /// Draw the currency ingredients.
        /// </summary>
        protected void DrawCurrencyIngredients()
        {
            m_CurrencyDisplay.SetTextColor(m_CurrencyTextBaseColor);

            if (m_Recipe != null && m_Recipe.Ingredients is CraftingIngredientsWithCurrency ingredientsWithCurrency) {
                m_TemporaryCurrencyCollection.SetCurrency(ingredientsWithCurrency.CurrencyAmounts, m_Quantity);
                if (!m_Inventory.GetCurrencyComponent<CurrencyCollection>()?.
                        CurrencyAmount.HasCurrency(m_TemporaryCurrencyCollection) ?? false) {
                    m_CurrencyDisplay.SetTextColor(Color.red);
                }
            } else {
                m_TemporaryCurrencyCollection.RemoveAll();
            }

            m_CurrencyDisplay.DrawCurrency(m_TemporaryCurrencyCollection);
        }

        /// <summary>
        /// Remove event listeners on disable.
        /// </summary>
        private void OnDisable()
        {
            if (m_Inventory == null) { return; }
            EventHandler.UnregisterEvent(m_Inventory, EventNames.c_Inventory_OnUpdate, Refresh);
            m_Inventory = null;
        }
    }
}
