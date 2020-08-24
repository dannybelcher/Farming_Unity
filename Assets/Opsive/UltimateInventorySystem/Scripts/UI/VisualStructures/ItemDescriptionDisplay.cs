/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.VisualStructures
{
    using Opsive.Shared.Game;
    using Opsive.UltimateInventorySystem.UI.DataContainers;
    using Opsive.UltimateInventorySystem.UI.VisualStructures.AttributeUIs;
    using UnityEngine;

    /// <summary>
    /// The Item description UI.
    /// </summary>
    public class ItemDescriptionDisplay : ItemDescriptionDisplayBase
    {
        [Tooltip("The attribute name for the description.")]
        [SerializeField] protected string m_DescriptionAttributeName = "Description";
        [Tooltip("The item name.")]
        [SerializeField] protected Text m_ItemNameText;
        [Tooltip("The description text.")]
        [SerializeField] protected Text m_DescriptionText;
        [Tooltip("The categories attribute UIs.")]
        [SerializeField] internal CategoryAttributeBoxSet m_CategoryAttributeBoxSet;
        [Tooltip("The attribute UIs parent.")]
        [SerializeField] protected RectTransform m_AttributeUIParent;
        [Tooltip("The text displayed when no item is not selected.")]
        [SerializeField] protected string m_NoItemSelectedMessage = "No Item selected";
        [Tooltip("The text displayed when the item does not have a description.")]
        [SerializeField] protected string m_NoDescriptionMessage = "The item does not have a description";

        /// <summary>
        /// Initialize.
        /// </summary>
        public override void Initialize()
        {
            base.Initialize();

            if (m_CategoryAttributeBoxSet == null) { return; }

            var categoriesAttributeUIs = m_CategoryAttributeBoxSet.CategoriesAttributeBoxArray;

            for (int i = 0; i < categoriesAttributeUIs.Length; i++) {

                var categoryAttributeUIs = categoriesAttributeUIs[i];

                if (categoryAttributeUIs.Category == null || categoryAttributeUIs.Category.IsInitialized == false) {
                    Debug.LogError($"ERROR: The item description has a category attribute box set {m_CategoryAttributeBoxSet.name} with null categories and or categories from another database at index {i}.");
                }
            }
        }

        /// <summary>
        /// Draw the description
        /// </summary>
        protected override void DrawInternal()
        {
            m_ItemNameText.text = m_ItemInfo.Item.name;

            if (m_ItemInfo.Item.TryGetAttributeValue<string>(m_DescriptionAttributeName,
                out var descriptionValue)) {
                m_DescriptionText.text = descriptionValue;
            } else {
                m_DescriptionText.text = m_NoDescriptionMessage;
            }

            UpdateAttributeUIs();
        }

        /// <summary>
        /// Draw an empty description.
        /// </summary>
        protected override void DrawEmptyInternal()
        {
            m_ItemNameText.text = m_NoItemSelectedMessage;

            m_DescriptionText.text = "";

            RemoveAttributeUIs();
        }

        /// <summary>
        /// Update the attribute ui.
        /// </summary>
        protected virtual void UpdateAttributeUIs()
        {
            RemoveAttributeUIs();
            if (m_CategoryAttributeBoxSet == null) { return; }

            var categoriesAttributeUIs = m_CategoryAttributeBoxSet.CategoriesAttributeBoxArray;

            for (int i = 0; i < categoriesAttributeUIs.Length; i++) {

                var categoryAttributeUIs = categoriesAttributeUIs[i];
                if (categoryAttributeUIs.Category.InherentlyContains(m_ItemInfo.Item) == false) { continue; }

                for (int j = 0; j < categoryAttributeUIs.AttributeBoxes.Length; j++) {

                    var attributeNameObject = categoryAttributeUIs.AttributeBoxes[j];
                    if (!m_ItemInfo.Item.TryGetAttribute(attributeNameObject.Name, out var attribute)) {
                        continue;
                    }

                    var attributeUIGameObject = ObjectPool.Instantiate(attributeNameObject.Object, m_AttributeUIParent, false);
                    attributeUIGameObject.transform.localScale = Vector3.one;

                    var attributeUI = attributeUIGameObject.GetComponent<AttributeBoxObject>();

                    attributeUI.SetValue((attribute, m_ItemInfo));
                }
            }
        }

        /// <summary>
        /// Remove the attribute ui.
        /// </summary>
        protected void RemoveAttributeUIs()
        {
            for (int i = m_AttributeUIParent.childCount - 1; i >= 0; i--) {
                var childObject = m_AttributeUIParent.GetChild(i).gameObject;
                if (ObjectPool.IsPooledObject(childObject)) {
                    ObjectPool.Destroy(childObject);
                } else {
                    Destroy(childObject);
                }
            }
        }
    }
}
