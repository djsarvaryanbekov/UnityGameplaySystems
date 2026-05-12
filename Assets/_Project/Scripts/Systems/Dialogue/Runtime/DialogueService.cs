using System;
using System.Collections.Generic;
using Project.Core.Events;
using Project.Systems.Inventory;
using Project.Systems.Quest;
using Project.Systems.Save;
using UnityEngine;

namespace Project.Systems.Dialogue
{
    /// <summary>
    /// Runs one dialogue at a time. Publishes NpcTalkedEvent on Begin so quest objectives
    /// react without knowing dialogue exists. Persists the set of completed dialogue IDs.
    /// </summary>
    public sealed class DialogueService : IDialogueService, ISaveable
    {
        private readonly IEventBus _bus;
        private readonly IQuestService _quests;
        private readonly IInventory _inventory;

        private readonly HashSet<string> _completed = new();
        private DialogueData _current;
        private int _currentNodeIndex;
        private string _currentNpcId;

        public event Action<DialogueData> OnDialogueStarted;
        public event Action<DialogueNode> OnNodeEntered;
        public event Action OnDialogueEnded;

        public bool IsActive => _current != null;
        public DialogueNode? CurrentNode =>
            _current == null || _currentNodeIndex < 0 || _currentNodeIndex >= _current.Nodes.Length
                ? null
                : _current.Nodes[_currentNodeIndex];

        public string SaveKey => "dialogue";

        public DialogueService(IEventBus bus, IQuestService quests, IInventory inventory)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _quests = quests;
            _inventory = inventory;
        }

        public void Begin(DialogueData dialogue, string npcId)
        {
            if (dialogue == null || dialogue.Nodes == null || dialogue.Nodes.Length == 0) return;
            if (IsActive) End();

            _current = dialogue;
            _currentNpcId = npcId;
            _currentNodeIndex = 0;

            _bus.Publish(new NpcTalkedEvent(npcId));
            _bus.Publish(new DialogueStartedEvent(dialogue));
            OnDialogueStarted?.Invoke(dialogue);
            OnNodeEntered?.Invoke(_current.Nodes[0]);
        }

        public void Choose(int choiceIndex)
        {
            if (!IsActive) return;
            var node = _current.Nodes[_currentNodeIndex];
            if (node.Choices == null || choiceIndex < 0 || choiceIndex >= node.Choices.Length) return;

            var choice = node.Choices[choiceIndex];
            var dialogueRef = _current; // snapshot in case an action changes _current
            var ctx = new DialogueActionContext(this, _quests, _inventory, _currentNpcId);

            if (choice.Actions != null)
                foreach (var action in choice.Actions)
                    if (action != null) action.Execute(ctx);

            if (!IsActive || _current != dialogueRef) return;

            if (choice.NextNodeIndex < 0 || choice.NextNodeIndex >= _current.Nodes.Length)
            {
                End();
                return;
            }

            _currentNodeIndex = choice.NextNodeIndex;
            OnNodeEntered?.Invoke(_current.Nodes[_currentNodeIndex]);
        }

        public void End()
        {
            if (!IsActive) return;
            var finished = _current;
            _completed.Add(finished.Id.ToString());

            _current = null;
            _currentNpcId = null;
            _currentNodeIndex = -1;

            _bus.Publish(new DialogueEndedEvent(finished));
            OnDialogueEnded?.Invoke();
        }

        public bool HasCompleted(DialogueData dialogue) =>
            dialogue != null && _completed.Contains(dialogue.Id.ToString());

        public object CaptureState()
        {
            var dto = new DialogueSaveData { CompletedIds = new string[_completed.Count] };
            int i = 0;
            foreach (var id in _completed) dto.CompletedIds[i++] = id;
            return dto;
        }

        public void RestoreState(object state)
        {
            _completed.Clear();
            if (state is string json && !string.IsNullOrEmpty(json))
            {
                var dto = JsonUtility.FromJson<DialogueSaveData>(json);
                if (dto?.CompletedIds != null)
                    foreach (var id in dto.CompletedIds)
                        if (!string.IsNullOrEmpty(id)) _completed.Add(id);
            }
        }
    }
}
