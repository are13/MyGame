

using UnityEngine;

public class SpellCardItem : Item, IUsable
{

    public float powerUse = 5;
    public SpellCardItem(string id,GameObject preFab,Sprite sprite = null,string displayName = "untitled" ,string description = "",int maxStackNum = 64 , ItemTypes itemType = ItemTypes.MISC)
    : base(id,preFab,sprite,displayName,description,maxStackNum,ItemTypes.WEAPON){}
    
    public void use(LivingEntity user , ItemStack itemStack)
    {
        
        if (user is Player player)
        {
            // var inventory = player.getIventory();

            // inventory.getItemAsIdx(GetType());
            var power = player.getCurrentPower;
            if(power < powerUse) return;

            
        }
    }
}