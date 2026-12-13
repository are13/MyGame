using UnityEngine;


public class ItemData : MonoBehaviour
{

    public ItemStack s;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void create(ItemStack s)
    {
        
        this.s = s;
    }
}
