using System;
using System.Collections.Generic;
using Project.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Systems.Dialogue.UI
{
    /// <summary>
    /// Dialogue panel. Shows speaker, text, one button per choice. Hidden when no dialogue active.
    /// </summary>
    public sealed class DialogueView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _speakerLabel;
        [SerializeField] private TMP_Text _textLabel;
        [SerializeField] private Transform _choicesParent;
        [SerializeField] private Button _choiceButtonPrefab;

        private IDialogueService _dialogue;
        private readonly List<Button> _activeButtons = new();

        private Action<DialogueData> _onStarted;
        private Action<DialogueNode> _onNodeEntered;
        private Action _onEnded;

        private void Start()
        {
            _dialogue = ServiceLocator.Get<IDialogueService>();

            _onStarted = OnStarted;
            _onNodeEntered = OnNodeEntered;
            _onEnded = OnEnded;

            _dialogue.OnDialogueStarted += _onStarted;
            _dialogue.OnNodeEntered += _onNodeEntered;
            _dialogue.OnDialogueEnded += _onEnded;

            if (_root != null) _root.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_dialogue == null) return;
            _dialogue.OnDialogueStarted -= _onStarted;
            _dialogue.OnNodeEntered -= _onNodeEntered;
            _dialogue.OnDialogueEnded -= _onEnded;
        }

        private void OnStarted(DialogueData _) { if (_root != null) _root.SetActive(true); }

        private void OnEnded()
        {
            if (_root != null) _root.SetActive(false);
            ClearChoices();
        }

        private void OnNodeEntered(DialogueNode node)
        {
            if (_speakerLabel != null) _speakerLabel.text = node.Speaker;
            if (_textLabel != null) _textLabel.text = node.Text;
            BuildChoices(node);
        }

        private void BuildChoices(DialogueNode node)
        {
            ClearChoices();

            // If no choices, give the player an "(End)" button so the dialogue doesn't hang.
            if (node.Choices == null || node.Choices.Length == 0)
            {
                var endBtn = Instantiate(_choiceButtonPrefab, _choicesParent);
                var endLabel = endBtn.GetComponentInChildren<TMP_Text>();
                if (endLabel != null) endLabel.text = "(End)";
                endBtn.onClick.AddListener(_dialogue.End);
                _activeButtons.Add(endBtn);
                return;
            }

            for (int i = 0; i < node.Choices.Length; i++)
            {
                int captured = i;
                var button = Instantiate(_choiceButtonPrefab, _choicesParent);
                var label = button.GetComponentInChildren<TMP_Text>();
                if (label != null) label.text = node.Choices[i].Text;
                button.onClick.AddListener(() => _dialogue.Choose(captured));
                _activeButtons.Add(button);
            }
        }

        private void ClearChoices()
        {
            foreach (var b in _activeButtons) if (b != null) Destroy(b.gameObject);
            _activeButtons.Clear();
        }
    }
}
