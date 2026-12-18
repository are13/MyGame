

using UnityEngine;

public class Rice : FoodItem
{
    
    public override float healthGive => 20f;
    public override float powerGive => 35f;
    public Rice(string id, GameObject preFab, Sprite sprite = null, string displayName = "untitled", string description = "", int maxStackNum = 64, ItemTypes itemType = ItemTypes.MISC) : base(id, preFab, sprite, displayName, description, maxStackNum, itemType)
    {
    }
}