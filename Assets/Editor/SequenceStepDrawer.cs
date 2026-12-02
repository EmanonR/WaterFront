using UnityEditor;
using UnityEngine;
using static SequenceStep;

[CustomPropertyDrawer(typeof(SequenceStep))]
public class SequenceStepDrawer : PropertyDrawer
{
    const float padding = 4f;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        EditorGUI.DrawRect(new Rect(position.x, position.y + 1, position.width, position.height - 2), new Color(1f, 1f, 1f, 0.04f));

        SerializedProperty stepType = property.FindPropertyRelative("stepType");
        SerializedProperty dialogue = property.FindPropertyRelative("dialogue");
        SerializedProperty quest = property.FindPropertyRelative("quest");
        SerializedProperty waitSeconds = property.FindPropertyRelative("waitSeconds");
        SerializedProperty loadSceneInd = property.FindPropertyRelative("loadSceneInd");

        var type = (StepType)stepType.enumValueIndex;

        Rect line = new Rect(position.x, position.y + padding, position.width, EditorGUIUtility.singleLineHeight);
        float step = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

        EditorGUI.LabelField(line, HeaderText(type, property), EditorStyles.boldLabel);

        EditorGUI.indentLevel++;

        line.y += step;
        EditorGUI.PropertyField(line, stepType);

        line.y += step;
        switch (type)
        {
            case StepType.Dialogue:
                Rect listRect = new Rect(line.x, line.y, line.width, EditorGUI.GetPropertyHeight(dialogue, true));
                EditorGUI.PropertyField(listRect, dialogue, true);
                break;
            case StepType.GiveQuest:
                EditorGUI.PropertyField(line, quest);
                break;
            case StepType.StartClock:
                break;
            case StepType.StopClock:
                break;
            case StepType.Wait:
                EditorGUI.PropertyField(line, waitSeconds);
                break;
            case StepType.LoadScene:
                EditorGUI.PropertyField(line, loadSceneInd);
                break;
            default:
                break;
        }

        EditorGUI.indentLevel--;
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        var type = (StepType)property.FindPropertyRelative("stepType").enumValueIndex;

        float lineHeight = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;

        // header + type dropdown
        float height = lineHeight * 2 + spacing;

        // the field under it, if any
        if (type == StepType.Dialogue)
        {
            SerializedProperty dialogue = property.FindPropertyRelative("dialogue");
            height += spacing + EditorGUI.GetPropertyHeight(dialogue, true);
        }
        else if (HasField(type))
        {
            height += spacing + lineHeight;
        }

        return height + padding * 2;
    }

    string HeaderText(StepType type, SerializedProperty property)
    {
        string text = ObjectNames.NicifyVariableName(type.ToString());

        switch (type)
        {
            case StepType.Dialogue:
                SerializedProperty dialogue = property.FindPropertyRelative("dialogue");
                if (dialogue.arraySize > 0)
                {
                    string firstSpeaker = dialogue.GetArrayElementAtIndex(0).FindPropertyRelative("speakerName").stringValue;
                    text += ": " + firstSpeaker + " (" + dialogue.arraySize + ")";
                }
                break;
            case StepType.GiveQuest:
                var q = property.FindPropertyRelative("quest").objectReferenceValue;
                if (q != null) text += ": " + q.name;
                break;
            case StepType.Wait:
                text += ": " + property.FindPropertyRelative("waitSeconds").floatValue + "s";
                break;
            case StepType.LoadScene:
                text += ": " + property.FindPropertyRelative("loadSceneInd").intValue;
                break;
        }
        return text;
    }
    bool HasField(StepType type)
    {
        return type != StepType.StartClock && type != StepType.StopClock;
    }
}
