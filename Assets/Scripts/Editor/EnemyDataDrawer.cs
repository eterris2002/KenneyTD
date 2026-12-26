#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(EnemyData))]
public class EnemyDataDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        Rect fieldRect = EditorGUI.PrefixLabel(position, label);
        string currentName = property.objectReferenceValue != null
            ? property.objectReferenceValue.name
            : "None (Select Enemy)";

        if (EditorGUI.DropdownButton(fieldRect, new GUIContent(currentName), FocusType.Keyboard))
        {
            SerializedProperty propCopy = property.Copy();
            GenericMenu menu = new GenericMenu();

            menu.AddItem(new GUIContent("None"), propCopy.objectReferenceValue == null, () =>
            {
                propCopy.objectReferenceValue = null;
                propCopy.serializedObject.ApplyModifiedProperties();
            });

            string[] guids = AssetDatabase.FindAssets("t:EnemyData");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                EnemyData asset = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
                if (asset == null) continue;

                bool isSelected = propCopy.objectReferenceValue == asset;
                menu.AddItem(new GUIContent(asset.name), isSelected, () =>
                {
                    propCopy.objectReferenceValue = asset;
                    propCopy.serializedObject.ApplyModifiedProperties();
                });
            }

            menu.DropDown(fieldRect);
        }

        EditorGUI.EndProperty();
    }
}
#endif