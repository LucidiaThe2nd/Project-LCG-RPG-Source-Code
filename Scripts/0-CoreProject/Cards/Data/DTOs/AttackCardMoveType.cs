public readonly struct AttackCardMoveType
{
    public CardMoveMethod MoveMethod { get; }
    public PlayerAttackCardData Card { get; }

    public AttackCardMoveType(CardMoveMethod moveMethod, PlayerAttackCardData card)
    {
        MoveMethod = moveMethod;
        Card = card;
    }
}
