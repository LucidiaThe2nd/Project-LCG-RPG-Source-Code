public interface IAttackCard
{
    bool HitCondi1 { get; }
    bool HitCondi2 { get; }
    bool HitCondi3 { get; }
    bool HitCondi4 { get; }
    bool HitCondi5 { get; }

    bool EvadeCondi1 { get; }
    bool EvadeCondi2 { get; }
    bool EvadeCondi3 { get; }
    bool EvadeCondi4 { get; }
    bool EvadeCondi5 { get; }

    int Damage { get; }
}