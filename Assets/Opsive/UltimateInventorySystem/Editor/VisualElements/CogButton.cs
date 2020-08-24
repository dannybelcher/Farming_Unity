/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Editor.VisualElements
{
    using UnityEditor;
    using UnityEngine;
    using UnityEngine.UIElements;

    /// <summary>
    /// Unity button which looks like a cog.
    /// </summary>
    public class CogButton : Button
    {
        /// <summary>
        /// Default constructor.
        /// </summary>
        public CogButton() : base()
        {
            RemoveFromClassList(ussClassName);
            AddToClassList("cog-button");
            style.backgroundImage = new StyleBackground(Shared.Editor.Utility.InspectorUtility.LoadAsset<Texture2D>(
                EditorGUIUtility.isProSkin ? "8b097a15afc724641b5dfbf342ce4940" : "01d35754fb059ea45b7bd731f4ede1cb"));
        }
    }
}