
public class Prop: Entity
{
    protected override bool ReduceToughness(Damage damage)
    {
        return false;
    }

    protected override void OnDeath()
    {
        throw new System.NotImplementedException();
    }
}
