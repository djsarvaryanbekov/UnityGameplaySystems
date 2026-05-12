using Project.Core;
using Project.Systems.Interaction;
using Project.Systems.Quest.Interactables;
using UnityEngine;

namespace Project.Systems.Dialogue.Interactables
{
    /// <summary>
    /// Inherits NpcInteractable so NpcTalkedEvent still publishes — quest objectives keep working.
    /// Plus triggers a DialogueData. Two slots support a basic "repeat dialogue after completion" flow.
    /// </summary>
    public sealed class DialogueNpcInteractable : NpcInteractable
    {
        [SerializeField] private DialogueData _dialogue;
        [SerializeField] private DialogueData _repeatDialogue;

        public override void Interact(InteractionContext ctx)
        {
            base.Interact(ctx); // publishes NpcTalkedEvent

            if (!ServiceLocator.TryGet<IDialogueService>(out var dialogue)) return;

            var toRun = _dialogue;
            if (_dialogue != null && dialogue.HasCompleted(_dialogue) && _repeatDialogue != null)
                toRun = _repeatDialogue;

            if (toRun != null) dialogue.Begin(toRun, NpcId);
        }
    }
}
