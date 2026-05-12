using System;

namespace Project.Systems.Dialogue
{
    public interface IDialogueService
    {
        event Action<DialogueData> OnDialogueStarted;
        event Action<DialogueNode> OnNodeEntered;
        event Action OnDialogueEnded;

        bool IsActive { get; }
        DialogueNode? CurrentNode { get; }

        void Begin(DialogueData dialogue, string npcId);
        void Choose(int choiceIndex);
        void End();

        bool HasCompleted(DialogueData dialogue);
    }
}
