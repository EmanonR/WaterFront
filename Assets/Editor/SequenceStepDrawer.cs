using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(SequenceStep))]
public class SequenceStepDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        base.OnGUI(position, property, label);
        EditorGUI.EndProperty();
    }
}
