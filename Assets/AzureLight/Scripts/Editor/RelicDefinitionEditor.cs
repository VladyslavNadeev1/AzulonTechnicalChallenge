using System;
using AzureLight.Content;
using AzureLight.Core;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace AzureLight.Editor
{
    [CustomEditor(typeof(RelicDefinition))]
    public sealed class RelicDefinitionEditor : UnityEditor.Editor
    {
        private const string EffectsPath = "_effects";
        private const string ScriptPath = "m_Script";

        private VisualElement _effectList;
        private HelpBox _incompleteNotice;

        private SerializedProperty Effects => serializedObject.FindProperty(EffectsPath);

        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            _incompleteNotice = new HelpBox(
                "Fill in the name, icon, affinity, water and every field of the effects. Until then the relic stays out of the game catalog.",
                HelpBoxMessageType.Warning);
            root.Add(_incompleteNotice);

            InspectorElement.FillDefaultInspector(root, serializedObject, this);
            root.Q<PropertyField>($"PropertyField:{ScriptPath}")?.RemoveFromHierarchy();
            root.Q<PropertyField>($"PropertyField:{EffectsPath}")?.RemoveFromHierarchy();

            var header = new Label("Effects");
            header.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.style.marginTop = 12;
            root.Add(header);

            _effectList = new VisualElement();
            root.Add(_effectList);
            root.Add(new Button(ShowEffectMenu) { text = "Add effect" });

            root.TrackSerializedObjectValue(serializedObject, _ => RefreshNotice());
            RebuildEffects();
            RefreshNotice();
            return root;
        }

        private void RefreshNotice()
        {
            var isComplete = ((RelicDefinition)target).IsComplete;
            _incompleteNotice.style.display = isComplete ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private void RebuildEffects()
        {
            serializedObject.Update();
            _effectList.Clear();
            for (var i = 0; i < Effects.arraySize; i++)
            {
                _effectList.Add(CreateEffectBox(i));
            }

            _effectList.Bind(serializedObject);
        }

        private VisualElement CreateEffectBox(int index)
        {
            var effect = Effects.GetArrayElementAtIndex(index);
            var effectType = effect.managedReferenceValue?.GetType();
            var box = new Box();
            box.style.marginTop = 4;
            box.style.paddingLeft = 16;
            box.style.paddingBottom = 4;
            box.Add(new PropertyField(effect, effectType == null ? "Missing effect" : NiceName(effectType)));
            box.Add(new Button(() => RemoveEffect(index)) { text = "Remove" });
            return box;
        }

        private void ShowEffectMenu()
        {
            var menu = new GenericMenu();
            foreach (var type in TypeCache.GetTypesDerivedFrom<IRelicEffect>())
            {
                if (!type.IsAbstract && type.IsSerializable)
                {
                    menu.AddItem(new GUIContent(NiceName(type)), false, () => AddEffect(type));
                }
            }

            menu.ShowAsContext();
        }

        private void AddEffect(Type type)
        {
            serializedObject.Update();
            Effects.arraySize++;
            Effects.GetArrayElementAtIndex(Effects.arraySize - 1).managedReferenceValue = Activator.CreateInstance(type);
            serializedObject.ApplyModifiedProperties();
            RebuildEffects();
        }

        private void RemoveEffect(int index)
        {
            serializedObject.Update();
            Effects.DeleteArrayElementAtIndex(index);
            serializedObject.ApplyModifiedProperties();
            RebuildEffects();
        }

        private static string NiceName(Type type) => ObjectNames.NicifyVariableName(type.Name);
    }
}
