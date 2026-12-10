public class HealthRestoreItem : Item
{
    public int hp_restored;

    public HealthRestoreItem (string name, string description, int hp_restored) : base(name, description)
    {
        this.hp_restored = hp_restored;
    }
}