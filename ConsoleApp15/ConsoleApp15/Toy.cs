using System;
using System.Xml.Serialization;

[Serializable]
public class Toy
{
    public string Name;
    public int Price;
    public int MinAge;
    public int MaxAge;

    public Toy()
    {
    }

    public Toy(string name, int price, int minAge, int maxAge)
    {
        Name = name;
        Price = price;
        MinAge = minAge;
        MaxAge = maxAge;
    }

    public override string ToString()
    {
        return "Название: " + Name + ", Цена: " + Price + " руб., Возраст: от " + MinAge + " до " + MaxAge + " лет";
    }
}