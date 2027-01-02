namespace ManaChess.Domain
{
    /// <summary>
    /// The card effects used by the normal game; replace a placeholder when its card is made.
    /// 正常游戏使用的卡牌效果清单；做好一张卡，就把它的空白卡换掉。
    /// </summary>
    public static class DefaultCardEffects
    {
        public static CardEffects Create()
        {
            return new CardEffects(
                new PlaceholderEffect("freeze"),
                new PlaceholderEffect("walk_by"),
                new PlaceholderEffect("swap"),
                new TeleportEffect(),
                new PlaceholderEffect("mimic"),
                new PlaceholderEffect("undead"),
                new PlaceholderEffect("stun"),
                new PlaceholderEffect("promote"),
                new PlaceholderEffect("extra_move"),
                new PlaceholderEffect("time_rewind"),

                new PlaceholderEffect("stone_wall"),
                new PlaceholderEffect("mana_rain"),
                new PlaceholderEffect("mana_tax"),
                new PlaceholderEffect("swampland"),
                new PlaceholderEffect("peace_deal"),
                new PlaceholderEffect("meteorite"),
                new PlaceholderEffect("anti_magic"),
                new PlaceholderEffect("free_ability"),
                new PlaceholderEffect("revive"),
                new PlaceholderEffect("arise"));
        }
    }
}