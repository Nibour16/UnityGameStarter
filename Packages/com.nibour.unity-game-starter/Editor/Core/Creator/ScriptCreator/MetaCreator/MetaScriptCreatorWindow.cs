using System;
using System.Collections.Generic;
using UnityEditor;

namespace UnityGameStarter.EditorUtilities.Creator
{
    public sealed class MetaScriptCreatorWindow : ScriptCreatorWindow<MetaScriptCreator>
    {
        protected override bool MakeSecondaryFileValuesEditable => true;
        protected override string Title => "Meta Script Creator";
        protected override string FilesLabel => "Creator Files";

        protected override ContentDefinition Files => new() 
        {
            value = "NewScriptCreator",
            secondaryValues = new[] { new ValueTuple<object, Type>("NewScriptCreatorWindow", typeof(string) )}
        };

        protected override Dictionary<string, ContentDefinition> InitialCreatorContent => new()
        {
            { "Creator Window", new() { value = "NewCreatorWindow" } },
            { "Target Script", new() { value = "DefaultScript"} },
            { "Creator Window Title", new() { value = "New Creator Window"} }
        };


        [MenuItem("Assets/Create/Scripting/ScriptCreator")]
        private static void CreateCreator()
        {
            ShowWindow<MetaScriptCreatorWindow>();
        }
    }
}