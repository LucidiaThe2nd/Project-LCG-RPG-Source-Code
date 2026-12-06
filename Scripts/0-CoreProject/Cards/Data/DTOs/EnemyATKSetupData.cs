public readonly struct EnemyATKSetupData
{
    public EnemyAttackData AttackA { get; }    
    public EnemyAttackData AttackB { get; }    
    public EnemyAttackData AttackS { get; }    

    public EnemyATKSetupData(EnemyAttackData[] datas)
    {
        AttackA = datas[0];
        AttackB = datas[1];
        AttackS = datas[2];
    }

    public EnemyATKSetupData(EnemyAttackData data1, EnemyAttackData data2, EnemyAttackData data3)
    {
        AttackA = data1;
        AttackB = data2;
        AttackS = data3;
    }
}
