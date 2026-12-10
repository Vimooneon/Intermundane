public class Skill
{
    public string name;
    public string description;
    public double cost;
    public bool instant;

    public Skill (string name, string description, double cost, bool instant)
    {
        this.name = name;
        this.description = description;
        this.cost = cost;
        this.instant = instant;
    }

    public bool ActivateCondition(double currentAdrenaline){
        return currentAdrenaline>cost;
    }
}