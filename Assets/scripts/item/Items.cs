
public class Items
{

    public static string path_prefab = "sprite/prefabs/items/";
    public static string path_icon = "item/icon/";
    public static string ICED_FROG_ID = "iced_frog";
    public static Item ICED_FROG => ItemDataInitializer.read.TryGetValue(ICED_FROG_ID, out var item) ? item : null;
    public const string SCROLL_SPEED_ID = "speed_scroll";
    public static Item SCROLL_SPEED => ItemDataInitializer.read.TryGetValue(SCROLL_SPEED_ID, out var item) ? item : null;
    public const string LEVEL1_KEY_ID = "level1_key";
    public static Item LEVEL1_KEY => ItemDataInitializer.read.TryGetValue(LEVEL1_KEY_ID, out var item) ? item : null;
    public const string SPELL_BULLET_ID = "spell_bullet";
    public static Item SPELL_BULLET => ItemDataInitializer.read.TryGetValue(SPELL_BULLET_ID, out var item) ? item : null;
    public const string SPELL_CARD_ID = "spell_cards";
    public static Item SPELL_CARD => ItemDataInitializer.read.TryGetValue(SPELL_CARD_ID, out var item) ? item : null;
    public const string RICE_ID = "rice";
    public static Item RICE => ItemDataInitializer.read.TryGetValue(RICE_ID, out var item) ? item : null;
    
}