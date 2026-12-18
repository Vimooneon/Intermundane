using Godot;

public abstract class Skill
{
    public string name;
    public string description;
    public double cost;
    public bool relativeCost = false;
    public double duration;
    public bool skillActive = false;
    public int damage = 0;
    public float paralysisDuration = 0.4f;

    public Skill (string name, string description)
    {
        this.name = name;
        this.description = description;
    }

    public bool ActivateCondition(double currentEnergy){
        return currentEnergy>=cost;
    }

    public abstract void Activate(Player player);

    public abstract void Deactivate(Player player);

    public void DurationOnEnergy(double energy)
    {
        duration = energy/cost;
    }
}