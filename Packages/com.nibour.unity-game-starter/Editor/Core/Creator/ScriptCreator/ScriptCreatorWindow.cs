using System.Collections.Generic;
using System.Linq;

namespace UnityGameStarter.EditorUtilities.Creator
{
    public abstract class ScriptCreatorWindow<T> : CreatorWindow where T : ScriptCreator, new()
    {
        protected static readonly T Creator = new();

        protected abstract string FilesLabel { get; }
        protected abstract ContentDefinition Files { get; }
        protected virtual Dictionary<string, ContentDefinition> InitialCreatorContent => new();

        protected override Dictionary<string, ContentDefinition> Content
        {
            get 
            {
                Dictionary<string, ContentDefinition> result = new()
                {
                    { FilesLabel, Files }
                };

                foreach (var pair in InitialCreatorContent)
                    result.Add(pair.Key, pair.Value);

                return result;
            }
        }

        protected override void OnCreate(Dictionary<string, ContentDefinition> content)
        {
            List<object> args = new();

            foreach (var definition in content.Values)
                args.Add((string)definition.value);

            var creatorData = new MultipleScriptCreatorData
            {
                primaryFile = new ScriptCreatorData
                {
                    fileName = (string)content[FilesLabel].value,
                    templateArgs = args.ToArray()
                },

                secondaryFiles = GetSecondaryFiles(content)
            };

            Creator.CreateScript(creatorData);
        }

        private ScriptCreatorData[] GetSecondaryFiles(Dictionary<string, ContentDefinition> content)
        {
            List<ScriptCreatorData> result = new();

            object[] sharedArgs = content.Values.Select(x => (string)x.value).ToArray();

            foreach (var definition in content.Values)
            {
                if (definition.secondaryValues == null) continue;

                foreach (var value in definition.secondaryValues)
                {
                    result.Add(new ScriptCreatorData
                    {
                        fileName = (string)value.value,
                        templateArgs = sharedArgs
                    });
                }
            }

            return result.ToArray();
        }
    }
}