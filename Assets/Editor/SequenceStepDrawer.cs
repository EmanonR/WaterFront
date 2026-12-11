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
        SerializedProperty choices = property.FindPropertyRelative("choices");
        SerializedProperty questTurnInSuccess = property.FindPropertyRelative("questTurnInSuccess"); 
        SerializedProperty questTurnInFail = property.FindPropertyRelative("questTurnInFail");
        SerializedProperty quest = property.FindPropertyRelative("quest");
        SerializedProperty waitSeconds = property.FindPropertyRelative("waitSeconds");
        SerializedProperty loadSceneInd = property.FindPropertyRelative("loadSceneInd");
        SerializedProperty item = property.FindPropertyRelative("item");
        SerializedProperty itemSize = property.FindPropertyRelative("itemSize");
        SerializedProperty itemAmount = property.FindPropertyRelative("itemAmount");
        SerializedProperty timeSkipped = property.FindPropertyRelative("timeSkipped");
        SerializedProperty shop = property.FindPropertyRelative("shop");
        SerializedProperty cgSprite = property.FindPropertyRelative("cgSprite");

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
            case StepType.Choice:
                Rect choiceRect = new Rect(line.x, line.y, line.width, EditorGUI.GetPropertyHeight(choices, true));
                EditorGUI.PropertyField(choiceRect, choices, true);
                break;
            case StepType.GiveQuest:
                EditorGUI.PropertyField(line, quest);
                break;
            case StepType.TurnInQuest:
                EditorGUI.PropertyField(line, quest);
                line.y += step;
                EditorGUI.PropertyField(line, questTurnInSuccess);
                line.y += step;
                EditorGUI.PropertyField(line, questTurnInFail);
                break;
            case StepType.StartClock:
                break;
            case StepType.StopClock:
                break;
            case StepType.EndGame:
                break;
            case StepType.Wait:
                EditorGUI.PropertyField(line, waitSeconds);
                break;
            case StepType.LoadScene:
                EditorGUI.PropertyField(line, loadSceneInd);
                break;
            case StepType.AddTime:
                EditorGUI.PropertyField(line, timeSkipped);
                break;
            case StepType.GiveItem:
                EditorGUI.PropertyField(line, item);
                line.y += step;
                EditorGUI.PropertyField(line, itemSize);
                line.y += step;
                EditorGUI.PropertyField(line, itemAmount); 
                break;
            case StepType.TakeItem:
                EditorGUI.PropertyField(line, item);
                line.y += step;
                EditorGUI.PropertyField(line, itemAmount);
                break;
            case StepType.OpenShop:
                EditorGUI.PropertyField(line, shop);
                break;

            case StepType.ShowCG:
                EditorGUI.PropertyField(line, cgSprite);
                break;

            case StepType.HideCG:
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

        float height = lineHeight * 2 + spacing;

        if (type == StepType.Dialogue)
        {
            SerializedProperty dialogue = property.FindPropertyRelative("dialogue");
            height += spacing + EditorGUI.GetPropertyHeight(dialogue, true);
        }
        else if (type == StepType.Choice)
        {
            SerializedProperty choices = property.FindPropertyRelative("choices");
            height += spacing + EditorGUI.GetPropertyHeight(choices, true);
        }
        else if (type == StepType.TurnInQuest)
        {
            height += 3 * (spacing + lineHeight);
        }
        else if (type == StepType.GiveItem)
        {
            height += 3 * (spacing + lineHeight);
        }
        else if (type == StepType.TakeItem)
        {
            height += 2 * (spacing + lineHeight);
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
                    SerializedProperty speaker = dialogue.GetArrayElementAtIndex(0).FindPropertyRelative("speaker");
                    string firstSpeaker = speaker.enumNames[speaker.enumValueIndex];
                    text += ": " + firstSpeaker + " (" + dialogue.arraySize + ")";
                }
                break;
            case StepType.Choice:
                SerializedProperty choices = property.FindPropertyRelative("choices");
                text += ": " + choices.arraySize + " options";
                break;
            case StepType.GiveQuest:
                var q = property.FindPropertyRelative("quest").objectReferenceValue;
                if (q != null) text += ": " + q.name;
                break;
            case StepType.TurnInQuest:
                var qt = property.FindPropertyRelative("quest").objectReferenceValue;
                if (qt != null) text += ": " + qt.name;
                break;
            case StepType.Wait:
                text += ": " + property.FindPropertyRelative("waitSeconds").floatValue + "s";
                break;
            case StepType.LoadScene:
                text += ": " + property.FindPropertyRelative("loadSceneInd").intValue;
                break;
            case StepType.AddTime:
                text += ": " + property.FindPropertyRelative("timeSkipped").floatValue + " minutes";
                break;
            case StepType.GiveItem:
                text += ": " + property.FindPropertyRelative("itemAmount").intValue + " " + property.FindPropertyRelative("item").objectReferenceValue;
                break;
            case StepType.TakeItem:
                text += ": " + property.FindPropertyRelative("itemAmount").intValue + " " + property.FindPropertyRelative("item").objectReferenceValue;
                break;
        }
        return text;
    }
    bool HasField(StepType type)
    {
        return type != StepType.StartClock && type != StepType.StopClock && type != StepType.EndGame && type != StepType.HideCG;
    }
}
