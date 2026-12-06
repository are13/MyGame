

using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemDataInitializer : MonoBehaviour
{

    public static Dictionary<String, Item> read = new Dictionary<string, Item>();

    void Awake()
    {

        read.Clear();
        itemLoadData[] itemDatas = Resources.LoadAll<itemLoadData>("items");
        print($"{itemDatas.Length} items loaded");

        foreach (itemLoadData data in itemDatas)
        {
            switch (data.id)
            {

                case "iced_frog":
                    {

                        construt(typeof(IcedFrog), data);
                        break;
                    }

                case "speed_scroll":
                    {

                        construt(typeof(ScrollSpeed), data);
                        break;
                    }

                case "level1_key":
                    {

                        construt(typeof(Level1Key), data);
                        break;
                    }
                case "spell_bullet":
                    {

                        construt(typeof(SpellBulletItem), data);
                        break;
                    }
                case "spell_cards":
                    {

                        construt(typeof(SpellCardItem), data);
                        break;
                    }
            }


        }

        //********changed********* 子弹物品兜底注册：还没建 items/spell_bullet.asset 时，代码先造一个，保证能叠、能扣、能进背包
        // 以后建了正式 asset（带图标 / 掉落 prefab），上面循环会先把同名 id 注册进去，这里自然跳过。
        // 图标和掉落 prefab 按项目的 Resources 约定路径去捞：有就用，没有就是 null（不影响叠/扣，只是暂时没有掉落物）
        // if (!read.ContainsKey(Items.SPELL_BULLET_ID))
        // {

        //     read.Add(Items.SPELL_BULLET_ID, new SpellBulletItem(
        //         Items.SPELL_BULLET_ID,
        //         Resources.Load<GameObject>(Items.path_prefab + Items.SPELL_BULLET_ID),
        //         Resources.Load<Sprite>(Items.path_icon + Items.SPELL_BULLET_ID),
        //         "Spell Bullet", "符卡的弹药，使用符卡时消耗。", 999, ItemTypes.MISC));
        // }
    }
    void construt(Type type, itemLoadData data)
    {

        // print("con");
        read.Add(data.id, (Item)Activator.CreateInstance(type, new System.Object[] { data.id, data.preFab, data.icon, data.displayName, data.description, data.maxStackNum, data.type }));
        // print($"{read[data.id]}");
    }
}