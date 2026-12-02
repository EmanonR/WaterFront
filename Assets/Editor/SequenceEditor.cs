using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[CustomEditor(typeof(Sequence))]
public class SequenceEditor : Editor
{
    ReorderableList list;

    void OnEnable()
    {
        SerializedProperty steps = serializedObject.FindProperty("steps");
        list = new ReorderableList(serializedObject, steps, true, true, true, true);

        list.drawHeaderCallback = rect => EditorGUI.LabelField(rect, "Steps");


        list.drawElementCallback = (rect, index, isActive, isFocused) =>
        {
            SerializedProperty element = steps.GetArrayElementAtIndex(index);
            EditorGUI.PropertyField(rect, element, true);
        };

        list.elementHeightCallback = index =>
    EditorGUI.GetPropertyHeight(steps.GetArrayElementAtIndex(index));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        list.DoLayoutList();
        serializedObject.ApplyModifiedProperties();
    }
}
