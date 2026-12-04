

using UnityEngine;

public class LootChestEntity : ChestEntity
{

    public ScriptableObject lootTable;
    protected bool hasOpened = false;

    public override void interact(Player player)
    {
        if (!hasOpened)
        {
            if (lootTable is LootTable table)
            {

                foreach (var loot in table.loots)
                {

                    var stack = GameManager.manager.spawnItem(loot, Vector2.zero, false);
                    itemStorer.addItem(stack);
                }
            }

        }
        hasOpened = true;
        base.interact(player);
    }
}