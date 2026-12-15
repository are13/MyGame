using System;
using TMPro;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUIController : MonoBehaviour
{

    public Image image;
    public Image shadowImage;
    public TextMeshProUGUI text;
    public LivingEntity entity;
    public string format = "{0}/{1}";
    public float smoothSpeed = 12;
    public bool smooth;

    float maxHealth;
    float currentHp;

    float targetRatio;
    float shownRatio;

    void Awake()
    {
        image = transform.Find("healthFill").GetComponent<Image>();
        text = transform.Find("healthText").GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        entity?.onEntityHealthChanged.AddListener(updateBar);
        entity.onEntityDie.AddListener(removeObj);
        gameObject.SetActive(true);
        shownRatio = 1;
    }

    void Update()
    {
        
        if(smooth && shadowImage != null && !Mathf.Approximately(targetRatio, shownRatio))
        {
            // print("aaaaa");
            shownRatio = Mathf.MoveTowards(shownRatio,targetRatio,smoothSpeed * Time.unscaledDeltaTime);
            // print($"target:{targetRatio} ; shown : {shownRatio} ; amount : {shadowImage.fillAmount}");
            shadowImage.fillAmount = shownRatio;
        }
    }

    public void init(float maxHealth , float currentHp)
    {
        
        // print(maxHealth);
        this.maxHealth = maxHealth;
        // this.currentHp = currentHp;

        this.currentHp = -1;
        updateBar(currentHp,0);
    }

    public void updateBar(float newHp, float delta)
    {


        if (currentHp != newHp)
        {

            currentHp = newHp;
            targetRatio = (maxHealth != 0) ? currentHp / maxHealth : 0;
            image.fillAmount = targetRatio;
            text.text = string.Format(format,currentHp,maxHealth);
        }
    }

    public void onSpawn()
    {
        
        gameObject.SetActive(true);
    }

    public void removeObj(LivingEntity entity)
    {
        // print("invoked");
        // if(entity is Player player) return;
        // entity.onEntityHealthChanged.RemoveListener(updateBar);
        // entity.onEntityDie.RemoveListener(removeObj);

        // Destroy(gameObject);

        gameObject.SetActive(false);
    }
}
