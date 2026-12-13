using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerBarUIController : MonoBehaviour
{
    public Image fill;
    public TextMeshProUGUI text;
    public Player player;
    public bool smooth = true;
    public float smoothSpeed = 12f;
    public string format = "{0} / {1}";
    float targetRatio = 1f;
    float shownRatio = 1f;

    bool bound;
    PowerSystem boundPower;
    float rebindTimer;

    PowerSystem power => player != null ? player.power : null;

    void Awake()
    {
        if (fill == null) fill = findComponent<Image>("fill");
        if (text == null) text = findComponent<TextMeshProUGUI>("text");
    }

    void OnEnable()
    {
        if (player == null) player = findPlayer();

        bind();
        refresh();
    }

    void OnDisable() => unbind();

    public void bind()
    {
        if (bound) return;

        var p = power;
        if (p == null) return;

        boundPower = p;
        p.onPowerChanged.AddListener(updateBar);
        bound = true;
    }

    public void unbind()
    {
        if (!bound) return;

        if (boundPower != null) boundPower.onPowerChanged.RemoveListener(updateBar);

        boundPower = null;
        bound = false;
    }

    public void updateBar(float current, float max)
    {
        targetRatio = max > 0f ? Mathf.Clamp01(current / max) : 0f;

        if (text != null) text.text = string.Format(format, Mathf.CeilToInt(current), Mathf.CeilToInt(max));

        if (!smooth)
        {
            shownRatio = targetRatio;
            if (fill != null) fill.fillAmount = shownRatio;
        }
    }

    public void refresh()
    {
        var p = power;
        if (p == null) return;

        updateBar(p.current, p.max);

        shownRatio = targetRatio;
        if (fill != null) fill.fillAmount = shownRatio;
    }

    void Update()
    {
        if (smooth && fill != null && !Mathf.Approximately(shownRatio, targetRatio))
        {
            shownRatio = Mathf.MoveTowards(shownRatio, targetRatio, smoothSpeed * Time.unscaledDeltaTime);
            fill.fillAmount = shownRatio;
        }

        if (!bound)
        {
            rebindTimer -= Time.unscaledDeltaTime;
            if (rebindTimer > 0f) return;

            rebindTimer = 0.5f;
            if (player == null) player = findPlayer();

            bind();
            if (bound) refresh();
        }
    }

    Player findPlayer()
    {
        var temp = FindAnyObjectByType<Player>();
        if (temp != null) return temp;

        if (GameManager.manager != null) return GameManager.manager.player;

        return null;
    }

    T findComponent<T>(string keyword) where T : Component
    {
        var all = GetComponentsInChildren<T>(true);

        foreach (var c in all)
        {
            if (c.gameObject == gameObject) continue;
            if (c.gameObject.name.ToLower().Contains(keyword)) return c;
        }

        foreach (var c in all)
        {
            if (c.gameObject != gameObject) return c;
        }

        return null;
    }
}
