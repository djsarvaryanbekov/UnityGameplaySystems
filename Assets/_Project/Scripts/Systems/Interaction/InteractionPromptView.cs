using TMPro;
using UnityEngine;

namespace Project.Systems.Interaction
{
    /// <summary>
    /// Thin view over the prompt UI. Separated from PlayerInteractor so the UI can be swapped
    /// without touching interaction logic.
    /// </summary>
    public sealed class InteractionPromptView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _label;

        private void Awake()
        {
            if (_root == null) _root = gameObject;
            Hide();
        }

        public void Show(string text)
        {
            if (_label != null) _label.text = text;
            if (!_root.activeSelf) _root.SetActive(true);
        }

        public void Hide()
        {
            if (_root.activeSelf) _root.SetActive(false);
        }
    }
}
