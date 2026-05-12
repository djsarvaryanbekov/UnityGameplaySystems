using System;
using System.Collections.Generic;
using System.Text;
using Project.Core;
using Project.Core.Input;
using TMPro;
using UnityEngine;

namespace Project.Systems.Quest.UI
{
    /// <summary>
    /// Text-based quest log. Toggle with Q. Rebuilds when quests start, progress, or complete.
    /// </summary>
    public sealed class QuestLogView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _text;

        private IQuestService _quests;
        private IInputProvider _input;
        private readonly Dictionary<QuestRuntime, Action> _trackedProgress = new();

        // Stored delegates.
        private Action<QuestRuntime> _onQuestStarted;
        private Action<QuestRuntime> _onQuestCompleted;
        private Action<QuestRuntime> _onQuestRewarded;
        private Action _onQuestLogToggled;

        private void Start()
        {
            _quests = ServiceLocator.Get<IQuestService>();
            _input = ServiceLocator.Get<IInputProvider>();

            _onQuestStarted = OnQuestStarted;
            _onQuestCompleted = _ => Refresh();
            _onQuestRewarded = _ => Refresh();
            _onQuestLogToggled = Toggle;

            _quests.OnQuestStarted += _onQuestStarted;
            _quests.OnQuestCompleted += _onQuestCompleted;
            _quests.OnQuestRewarded += _onQuestRewarded;
            _input.QuestLogToggled += _onQuestLogToggled;

            if (_root != null) _root.SetActive(false);
            Refresh();
        }

        private void OnDestroy()
        {
            if (_quests != null)
            {
                _quests.OnQuestStarted -= _onQuestStarted;
                _quests.OnQuestCompleted -= _onQuestCompleted;
                _quests.OnQuestRewarded -= _onQuestRewarded;
            }
            if (_input != null) _input.QuestLogToggled -= _onQuestLogToggled;

            foreach (var kvp in _trackedProgress) kvp.Key.OnProgressChanged -= kvp.Value;
            _trackedProgress.Clear();
        }

        private void OnQuestStarted(QuestRuntime q)
        {
            if (!_trackedProgress.ContainsKey(q))
            {
                Action handler = Refresh;
                q.OnProgressChanged += handler;
                _trackedProgress[q] = handler;
            }
            Refresh();
        }

        private void Toggle()
        {
            if (_root != null) _root.SetActive(!_root.activeSelf);
        }

        private void Refresh()
        {
            if (_text == null) return;
            var sb = new StringBuilder();
            sb.AppendLine("<b>Quests</b>");
            foreach (var q in _quests.ActiveQuests)
            {
                sb.AppendLine();
                sb.Append("- ").Append(q.Definition.Title);
                if (q.State == QuestState.Completed) sb.Append("  <i>(complete!)</i>");
                sb.AppendLine();
                foreach (var o in q.Objectives)
                    sb.Append("    - ").Append(o.Definition.Description)
                      .Append("  ").Append(o.Current).Append('/').AppendLine(o.Target.ToString());
            }
            _text.text = sb.ToString();
        }
    }
}
