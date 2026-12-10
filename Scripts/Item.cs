public class Item
{
    public string name;
    public string description;
    protected int amount;

    public Item (string name, string description)
    {
        this.name = name;
        this.description = description;
        amount = 0;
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

    public bool remove()
    {
        if (amount>0){
            amount--;
            return true;
        }
        return false;
    }
}