using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Systems.Dialogue
{
    [CreateAssetMenu(menuName = "Project/Dialogue/Actions/Give Item", fileName = "GiveItemAction")]
    public sealed class GiveItemAction : DialogueActionData
    {
        [SerializeField] private ItemData _item;
        [SerializeField, Min(1)] private int _amount = 1;

        public override void Execute(DialogueActionContext ctx)
        {
            if (_item != null && ctx.Inventory != null) ctx.Inventory.TryAdd(_item, _amount);
        }
    }
}
