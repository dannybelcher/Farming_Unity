/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.UI.Panels;

    /// <summary>
    /// A recipe display binding abstract class.
    /// </summary>
    public abstract class RecipesDisplayBinding : DisplayBinding
    {
        protected RecipesDisplay m_RecipeDisplay;

        /// <summary>
        /// Initialize the display binding with a recipe display.
        /// </summary>
        /// <param name="display">The recipe display.</param>
        public override void Initialize(DisplayPanel display)
        {
            base.Initialize(display);

            m_RecipeDisplay = display as RecipesDisplay;
        }
    }
}