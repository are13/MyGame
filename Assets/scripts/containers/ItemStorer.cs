using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ItemStorer
{

    public UnityEvent<int> onContainerChanged = new UnityEvent<int>();

    readonly List<ItemStack> content;

    public int maxCount => content.Count;

    public ItemStorer(int maxCount = 16)
    {
        content = new List<ItemStack>(maxCount);
        for (int i = 0; i < maxCount; i++) content.Add(null);
    }

    public bool isVaildSlot(int idx) => idx >= 0 && idx < content.Count;

    public ItemStack getItem(int idx)
    {

        if (isVaildSlot(idx))
        {

            return content[idx];
        }
        return null;
    }

    public int getItemAsIdx(Type type)
    {
        
        for (int i = 0; i < content.Count; i++)
        {
            if (content[i].GetType() == type)
            {
                return i;
            }
        }

        return -1;
    }

    //********changed********* 按 id 找格，空格子安全（上面那个按 Type 的版本在空格子上会 NRE，这里不动它）
    public int getItemAsIdx(string id)
    {
        if (string.IsNullOrEmpty(id)) return -1;

        for (int i = 0; i < content.Count; i++)
        {
            var slot = content[i];
            if (slot == null || slot.item == null) continue;
            if (slot.item.id == id) return i;
        }

        return -1;
    }

    //********changed********* 统计某种物品的总数量（跨格子累加）
    public int countItem(string id)
    {
        if (string.IsNullOrEmpty(id)) return 0;

        int total = 0;
        for (int i = 0; i < content.Count; i++)
        {
            var slot = content[i];
            if (slot == null || slot.item == null) continue;
            if (slot.item.id == id) total += slot.amount;
        }

        return total;
    }

    public int countItem(Item item) => item == null ? 0 : countItem(item.id);

    //********changed********* 够不够扣（不扣）
    public bool hasItem(string id, int amount) => amount <= 0 || countItem(id) >= amount;

    public bool hasItem(Item item, int amount) => item != null && hasItem(item.id, amount);

    //********changed********* 按 id 扣数量：不够就一点不扣、返回 false；够就扣完返回 true
    public bool consumeItem(string id, int amount)
    {
        if (amount <= 0) return true;
        if (countItem(id) < amount) return false;

        for (int i = 0; i < content.Count && amount > 0; i++)
        {
            var slot = content[i];
            if (slot == null || slot.item == null) continue;
            if (slot.item.id != id) continue;

            int take = Mathf.Min(slot.amount, amount);
            slot.amount -= take;
            amount -= take;

            //********changed********* 扣空就把格子清掉，别留一个 amount = 0 的空 stack（否则 UI 会显示 0 个）
            if (slot.amount <= 0) content[i] = null;

            notify(i);
        }

        return amount <= 0;
    }

    public bool consumeItem(Item item, int amount) => item != null && consumeItem(item.id, amount);

    public void setItem(int idx, ItemStack stack)
    {

        if (!isVaildSlot(idx)) return;

        content[idx] = stack;
        notify(idx);
    }

    public void notify(int idx) => onContainerChanged?.Invoke(idx);

    public bool addItem(ItemStack stack)
    {

        if (stack == null || stack.amount <= 0) return true;

        for (int i = 0; i < content.Count && stack.amount > 0; i++)
        {
            var slot = content[i];
            if (slot == null || !slot.item.Equals(stack.item)) continue;
            if (slot.amount >= slot.item.maxStackNum) continue;

            int move = Mathf.Min(slot.item.maxStackNum - slot.amount, stack.amount);
            slot.amount += move;
            stack.amount -= move;
            notify(i);
        }

        for (int i = 0; i < content.Count && stack.amount > 0; i++)
        {
            if (content[i] != null) continue;

            int move = Mathf.Min(stack.item.maxStackNum, stack.amount);
            content[i] = new ItemStack(stack.item, move);
            stack.amount -= move;
            notify(i);
        }

        return stack.amount <= 0;
    }
}
