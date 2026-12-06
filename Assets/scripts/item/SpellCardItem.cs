
using UnityEngine;

public class SpellCardItem : Item, ILeftClickUsable
{
    public float powerUse = 30;

    public int bulletCost = 1;
    public string bulletId = Items.SPELL_BULLET_ID;

    public int cardCount = 3;
    public float spreadAngle = 20f;

    public float bulletSpeed = 14f;
    public float bulletDamage = 8f;
    public float muzzleOffset = 1.2f;
    public float bulletLifeTime = 5f;

    public const string CARD_PREFAB_PATH = "sprite/prefabs/pills/spell_card";

    GameObject cardPrefab;
    bool prefabChecked;

    public SpellCardItem(string id, GameObject preFab, Sprite sprite = null, string displayName = "untitled", string description = "", int maxStackNum = 64, ItemTypes itemType = ItemTypes.MISC)
    : base(id, preFab, sprite, displayName, description, maxStackNum, ItemTypes.WEAPON) { }

    public void use(LivingEntity user, ItemStack itemStack)
    {

        if (user is not Player player) return;

        if (!ensureCardPrefab()) return;

        if (!player.power.has(powerUse))
        {

            Debug.Log($"SpellCard: 能量不足（{player.power.current:0}/{powerUse:0}）");
            return;
        }

        var storer = player.storer;
        if (storer == null || !storer.hasItem(bulletId, bulletCost))
        {

            Debug.Log($"SpellCard: 符弹不足（需要 {bulletCost} 个 {bulletId}）");
            return;
        }

        if (!player.power.tryConsume(powerUse)) return;
        storer.consumeItem(bulletId, bulletCost);

        fire(player);
    }

    void fire(Player player)
    {

        float baseAngle = Maths.getAngleRelated(player.getAimDirection());
        var angles = Maths.getSpreadAngles(baseAngle, cardCount, spreadAngle);

        for (int i = 0; i < angles.Length; i++)
        {

            var direction = Maths.getDirection(angles[i]);
            var spawnPos = player.transform.position + (Vector3)(direction * muzzleOffset);

            GameManager.manager.spawnSpellCardBullet(cardPrefab, spawnPos, angles[i], player, bulletSpeed, bulletDamage, bulletLifeTime);
        }
    }

    bool ensureCardPrefab()
    {

        if (cardPrefab != null) return true;
        if (prefabChecked) return false;

        prefabChecked = true;
        cardPrefab = Resources.Load<GameObject>(CARD_PREFAB_PATH);

        if (cardPrefab == null) Debug.LogError($"SpellCard: 找不到弹体 prefab（Resources/{CARD_PREFAB_PATH}）");

        return cardPrefab != null;
    }
}
