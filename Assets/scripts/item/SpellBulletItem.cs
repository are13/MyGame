
using UnityEngine;

public class SpellBulletItem : Item
{

    public SpellBulletItem(string id, GameObject preFab, Sprite sprite = null, string displayName = "untitled", string description = "", int maxStackNum = 64, ItemTypes itemType = ItemTypes.MISC)
        : base(id, preFab, sprite, displayName, description, maxStackNum, itemType)
    {
    }
}
