using System.Collections.Generic;
using System.Linq;

namespace UnityGameStarter.EditorUtilities.Creator 
{
    public abstract class CreatorWindow : EditorWindowWithInputs
    {
        protected virtual string CreateButtonName => "Create";

        protected override Dictionary<string, ButtonDefinition> Buttons => new()
        {
            {
                CreateButtonName,
                new ButtonDefinition() 
                { 
                    closeOnClick = true, 
                    onClicked = content => OnCreate(content) 
                }
            }
        };

        protected abstract void OnCreate(Dictionary<string, ContentDefinition> content);
    }
}