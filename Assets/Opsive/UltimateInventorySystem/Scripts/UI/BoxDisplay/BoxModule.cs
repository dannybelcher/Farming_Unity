/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay
{
    using UnityEngine;

    /// <summary>
    /// Base class for box UI components.
    /// </summary>
    public abstract class BoxModule : MonoBehaviour
    {
        /// <summary>
        /// Clear the ox component.
        /// </summary>
        public abstract void Clear();
    }

    /// <summary>
    /// Generic base class for box UI components.
    /// </summary>
    /// <typeparam name="T">The box module value type.</typeparam>
    public abstract class BoxModule<T> : BoxModule
    {
        /// <summary>
        /// Set the box value.
        /// </summary>
        /// <param name="info">The new value.</param>
        public abstract void SetValue(T info);
    }
}