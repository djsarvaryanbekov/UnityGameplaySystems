using UnityEngine;

namespace Project.Systems.Dialogue
{
    [CreateAssetMenu(menuName = "Project/Dialogue/Actions/End Dialogue", fileName = "EndDialogueAction")]
    public sealed class EndDialogueAction : DialogueActionData
    {
        public override void Execute(DialogueActionContext ctx) => ctx.Dialogue?.End();
    }
}
