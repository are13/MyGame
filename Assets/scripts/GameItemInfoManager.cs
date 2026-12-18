
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameItemInfoManager : MonoBehaviour
{
    
    public GameObject infoPanel;
    public Image icon;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI itemDesc;

    public void showItemInfo(ItemStack itemStack)
    {

        if(itemStack == null) return;
        
        infoPanel.SetActive(true);
        // infoPanel.transform.position = position;

        icon.sprite = itemStack.item.icon;
        itemName.text = itemStack.item.displayName;
        itemDesc.text = itemStack.item.description;
    }

    public void closeItemInfo()
    {
        infoPanel.SetActive(false);
    }
}