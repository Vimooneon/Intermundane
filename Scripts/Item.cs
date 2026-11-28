
public class Item
{
    public bool consumable;
    public string name;
    public string description;
    public int effectStrength;
    private int amount;

    public Item (bool consumable, string name, string description, int effectStrength)
    {
        this.consumable = consumable;
        this.name = name;
        this.description = description;
        this.effectStrength = effectStrength;
        this.amount = 0;
    }

    public void setAmount(int amount)
    {
        this.amount = amount;
    }

    public int getAmount()
    {
        return amount;
    }

    public void add()
    {
        amount++;
    }

    public void remove()
    {
        amount--;
    }
}