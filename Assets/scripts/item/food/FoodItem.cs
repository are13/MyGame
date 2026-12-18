

using UnityEngine;

public abstract class FoodItem : Item, IUsable
{

    public virtual float healthGive => 10f;
    public virtual float powerGive => 10f;
    public FoodItem(string id, GameObject preFab, Sprite sprite = null, string displayName = "untitled", string description = "", int maxStackNum = 64, ItemTypes itemType = ItemTypes.MISC) : base(id, preFab, sprite, displayName, description, maxStackNum, itemType)
    {
    }

    public virtual void use(LivingEntity user, ItemStack stack)
    {

        if (stack.amount <= 0)
        {
            return;
        }

        if (user is Player player)
        {
            if (player.storer.consumeItem(stack.item, 1))
            {

                player.eatFood(healthGive, powerGive);
            }
        }
    }
}