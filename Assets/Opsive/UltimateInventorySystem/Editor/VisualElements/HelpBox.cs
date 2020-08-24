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
    /// Displays a message with a warning icon next to it.
    /// </summary>
    public class HelpBox : VisualElement
    {
        /// <summary>
        /// The HelpBox constructor.
        /// </summary>
        /// <param name="message">The message that should be displayed.</param>
        public HelpBox(string message)
        {
            AddToClassList("unity-box");
            AddToClassList("help-box");

            var container = new VisualElement();
            container.AddToClassList("horizontal-layout");
            var image = new Image() { image = EditorGUIUtility.FindTexture("d_console.warnicon"), scaleMode = ScaleMode.ScaleToFit };
            image.style.flexShrink = 0;
            image.style.marginLeft = image.style.marginRight = 6;
            container.Add(image);
            var label = new Label(message);
            label.style.flexShrink = 1;
            container.Add(label);
            Add(container);
        }
    }
}