
using UnityEngine;

/// <summary>
/// 符卡弹药（id: spell_bullet）。本身没有行为，只是给"扣子弹"一个明确的类型和以后的配置位
/// （伤害加成 / 弹速加成之类都往这里加）。背包里的统计与扣减靠 ItemStorer.countItem / consumeItem。
/// </summary>
//********changed********* 构造签名必须和 Item 完全一致：ItemDataInitializer 用反射按 7 个参数构造
public class SpellBulletItem : Item
{

    public SpellBulletItem(string id, GameObject preFab, Sprite sprite = null, string displayName = "untitled", string description = "", int maxStackNum = 64, ItemTypes itemType = ItemTypes.MISC)
        : base(id, preFab, sprite, displayName, description, maxStackNum, itemType)
    {
    }
}
