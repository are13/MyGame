using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 能量条 UI：监听 PowerSystem.onPowerChanged，驱动 Image.fillAmount 和文字。
/// 用法：把这个脚本挂到一个 UI 物体上（自带一个 "powerFill" 的 Image 子物体 + 一个 "powerText" 的 TMP 子物体），
/// fill / text 留空会在子物体里按名字自动找；player 留空会自动找场景里的 Player。
/// </summary>
public class PowerBarUIController : MonoBehaviour
{
    [Header("引用（留空会在子物体里自动找）")]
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

    //********changed********* 解绑时要记住绑的是哪个 PowerSystem，否则 player 被销毁后拿不回引用来 RemoveListener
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

    /// <summary>手动同步一次当前数值。用于"事件已经发过、但本组件还没绑上"的时机（例如 Player.Start 里的 power.init）。</summary>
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
