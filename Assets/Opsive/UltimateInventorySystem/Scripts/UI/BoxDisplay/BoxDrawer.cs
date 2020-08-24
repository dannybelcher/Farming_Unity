/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay
{
    using Opsive.Shared.Game;
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// The base class for a box drawer.
    /// </summary>
    public abstract class BoxDrawerBase : MonoBehaviour
    {
        [Tooltip("If use box parent is true the item boxes will each be spawned under the next available box parent under this game object. If false they will spawn under this game object.")]
        [SerializeField] protected bool m_UseBoxParent = true;
        [Tooltip("Disables the parent box image component so that it may be used as to preview the grid in the editor, but not affect the boxes in game.")]
        [SerializeField] protected bool m_DisableBoxParentImageComponent = true;
        [Tooltip("Content Transform where the item boxes or there parents reside.")]
        [SerializeField] protected Transform m_Content;

        protected BoxObjectParent[] m_BoxParents;
        protected bool m_IsInitialized = false;

        /// <summary>
        /// Initialize on start.
        /// </summary>
        private void Start()
        {
            Initialize();
        }

        /// <summary>
        /// Initialize the component.
        /// </summary>
        public void Initialize()
        {
            if (m_IsInitialized) { return; }

            if (m_Content == null) { m_Content = transform; }

            var boxParents = new List<BoxObjectParent>();
            for (int i = 0; i < m_Content.childCount; i++) {
                var childObject = m_Content.GetChild(i).gameObject;
                var childParentBox = childObject.GetComponent<BoxObjectParent>();
                if (childParentBox == null) { continue; }

                if (m_DisableBoxParentImageComponent) {
                    var image = childParentBox.GetComponent<Image>();
                    if (image != null) { image.enabled = false; }
                }

                boxParents.Add(childParentBox);
                RemoveChildrenFromTransform(childParentBox.transform);
            }

            m_BoxParents = boxParents.ToArray();

            m_IsInitialized = true;
        }

        /// <summary>
        /// Remove boxes.
        /// </summary>
        protected virtual void RemoveBoxes()
        {
            if (m_UseBoxParent) {
                RemoveBoxesFromBoxParents();
            } else {
                RemoveChildrenFromTransform(m_Content);
            }
        }

        /// <summary>
        /// Remove boxes from parents.
        /// </summary>
        protected void RemoveBoxesFromBoxParents()
        {
            for (int i = 0; i < m_BoxParents.Length; i++) {
                if (m_BoxParents[i].Child == null) { continue; }

                var obj = m_BoxParents[i].Child.gameObject;
                if (ObjectPool.IsPooledObject(obj)) { ObjectPool.Destroy(obj); } else { Destroy(obj); }
            }
        }

        /// <summary>
        /// Remove children from a transform.
        /// </summary>
        /// <param name="trans">The parent transform.</param>
        protected void RemoveChildrenFromTransform(Transform trans)
        {
            for (int i = trans.childCount - 1; i >= 0; i--) {
                var childObject = trans.GetChild(i).gameObject;
                if (ObjectPool.IsPooledObject(childObject)) { ObjectPool.Destroy(childObject); } else { Destroy(childObject); }
            }
        }
    }

    /// <summary>
    /// The generic base class for item boxes.
    /// </summary>
    /// <typeparam name="T">The box object type.</typeparam>
    public abstract class BoxDrawer<T> : BoxDrawerBase
    {
        public event Action<BoxObject<T>, T> BeforeDrawing;
        public event Action<BoxObject<T>, T> AfterDrawing;

        protected List<BoxObject<T>> m_BoxUIs;

        /// <summary>
        /// Get a prefab for the Object type.
        /// </summary>
        /// <param name="item">The object.</param>
        /// <returns>The prefab.</returns>
        public abstract GameObject GetBoxPrefabFor(T item);

        /// <summary>
        /// Draw the boxes using a set of the elements.
        /// </summary>
        /// <param name="startIndex">The start index of the list.</param>
        /// <param name="endIndex">The end index of the list.</param>
        /// <param name="elements">The list of elements.</param>
        public virtual void DrawBoxes(int startIndex, int endIndex, IReadOnlyList<T> elements)
        {
            if (startIndex < 0) {
                Debug.LogWarning($"The start index is {startIndex}, it should not be negative.");
                startIndex = 0;
            }

            RemoveBoxes();
            if (m_BoxUIs == null) {
                m_BoxUIs = new List<BoxObject<T>>();
            }
            m_BoxUIs.Clear();

            if (startIndex > endIndex) { return; }

            var elementsEnd = Mathf.Min(endIndex, elements.Count);

            for (int i = startIndex; i < endIndex; i++) {

                if (i < elementsEnd) {
                    m_BoxUIs.Add(DrawBox(i - startIndex, i, elements[i]));
                } else {
                    m_BoxUIs.Add(DrawBox(i - startIndex, i, default));
                }
            }

        }

        /// <summary>
        /// Draw the box for an element.
        /// </summary>
        /// <param name="boxIndex">The box index.</param>
        /// <param name="elementIndex">The element index.</param>
        /// <param name="element">The element.</param>
        /// <returns>The box.</returns>
        protected virtual BoxObject<T> DrawBox(int boxIndex, int elementIndex, T element)
        {
            var boxUI = InstantiateBoxUI(boxIndex, elementIndex, element);

            if (boxUI == null) {
                Debug.LogWarning("The Box Drawer BoxUI Prefab does not have a BoxUI component or it is not of the correct Type");
                return null;
            }

            //Clear to remove any previous state of the pooled object.
            boxUI.Clear();

            BeforeDrawingBox(elementIndex, boxUI, element);

            DrawingBox(elementIndex, boxUI, element);

            AfterDrawingBox(elementIndex, boxUI, element);

            return boxUI;
        }

        /// <summary>
        /// Instantiate a box.
        /// </summary>
        /// <param name="boxIndex">The box index.</param>
        /// <param name="elementIndex">The element index.</param>
        /// <param name="element">The element.</param>
        /// <returns>The instantiated box.</returns>
        protected virtual BoxObject<T> InstantiateBoxUI(int boxIndex, int elementIndex, T element)
        {
            var itemBoxUIPrefab = GetBoxPrefabFor(element);
            if (itemBoxUIPrefab == null) {
                Debug.LogWarning("Box Drawer Box UI Prefab is null.");
                return null;
            }

            return m_UseBoxParent
                ? InstantiateBoxUIInBoxParent(itemBoxUIPrefab, boxIndex, elementIndex, element)
                : InstantiateBoxUIInThis(itemBoxUIPrefab, boxIndex, elementIndex, element);
        }

        /// <summary>
        /// Instantiate a box under a parent.
        /// </summary>
        /// <param name="prefab">The box prefab.</param>
        /// <param name="boxIndex">The box index.</param>
        /// <param name="elementIndex">The element index.</param>
        /// <param name="element">The element.</param>
        /// <returns>The box ui.</returns>
        protected virtual BoxObject<T> InstantiateBoxUIInBoxParent(GameObject prefab, int boxIndex, int elementIndex, T element)
        {
            if (boxIndex >= m_BoxParents.Length) {
                Debug.LogWarning("There is no box parent for the index provided. Please make sure there are enough box parents when using them.");
                return InstantiateBoxUIInThis(prefab, boxIndex, elementIndex, element);
            }

            var boxUI = ObjectPool.Instantiate(prefab, m_BoxParents[boxIndex].transform).GetComponent<BoxObject<T>>();
            boxUI.RectTransform.anchoredPosition = Vector2.zero;
            boxUI.RectTransform.anchorMin = new Vector2(0f, 0f);
            boxUI.RectTransform.anchorMax = new Vector2(1f, 1f);
            boxUI.RectTransform.pivot = new Vector2(0.5f, 0.5f);
            boxUI.RectTransform.sizeDelta = Vector2.zero;
            boxUI.RectTransform.offsetMin = Vector2.zero;
            boxUI.RectTransform.offsetMax = Vector2.zero;
            boxUI.RectTransform.localPosition = Vector3.zero;
            boxUI.RectTransform.localScale = Vector3.one;
            m_BoxParents[boxIndex].SetChild(boxUI);
            return boxUI;

        }

        /// <summary>
        /// Instantiate the box Ui within this transform.
        /// </summary>
        /// <param name="prefab">The box prefab.</param>
        /// <param name="boxIndex">The box index.</param>
        /// <param name="elementIndex">The element index.</param>
        /// <param name="element">The element.</param>
        /// <returns>The box ui.</returns>
        protected virtual BoxObject<T> InstantiateBoxUIInThis(GameObject prefab, int boxIndex, int elementIndex, T element)
        {
            return ObjectPool.Instantiate(prefab, m_Content).GetComponent<BoxObject<T>>();
        }

        /// <summary>
        /// Send an event before drawing box.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="boxObject">The box.</param>
        /// <param name="element">The element.</param>
        protected virtual void BeforeDrawingBox(int index, BoxObject<T> boxObject, T element)
        {
            BeforeDrawing?.Invoke(boxObject, element);
        }

        /// <summary>
        /// Draw the box.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="boxObject">The box.</param>
        /// <param name="element">The element.</param>
        protected virtual void DrawingBox(int index, BoxObject<T> boxObject, T element)
        {
            boxObject.SetValue(element);
        }

        /// <summary>
        /// Send an event after drawing the box.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="boxObject">The box.</param>
        /// <param name="element">The element.</param>
        protected virtual void AfterDrawingBox(int index, BoxObject<T> boxObject, T element)
        {
            AfterDrawing?.Invoke(boxObject, element);
        }

        /// <summary>
        /// Select the box at index.
        /// </summary>
        /// <param name="index">The index.</param>
        public void Select(int index)
        {
            for (int i = 0; i < m_BoxUIs.Count; i++) {
                if (m_BoxUIs[i] == null) { continue; }

                if (index == i) {
                    m_BoxUIs[index].Select(true);
                    continue;
                }

                if (m_BoxUIs[i].IsSelected) {
                    m_BoxUIs[i].Select(false);
                }
            }
        }

        /// <summary>
        /// Click a box at index.
        /// </summary>
        /// <param name="index">The index.</param>
        public void Click(int index)
        {
            if (index < 0 || index >= m_BoxUIs.Count) { return; }
            m_BoxUIs[index].Click();
        }
    }
}