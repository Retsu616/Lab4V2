using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Child1 : IParent, IComparable, ICloneable
{
    public string Name { get; set; }
    public double Price { get; set; }
    public string Paper { get; set; } 

    public Child1(string name, string paper)
    {
        Name = name;
        Paper = paper;
    }

    public void Metod()
    {
        if (Paper == "high") Price = 200;
        else Price = 100;
    }

    public string Info()
    {
        return $"Журнал: {Name}, Якість паперу: {Paper}, Ціна: {Price}";
    }

    public int CompareTo(object obj)
    {
        Child1 other = (Child1)obj;
        return this.Price.CompareTo(other.Price);
    }

    public object Clone()
    {
        return new Child1(Name, Paper) { Price = this.Price };
    }
}
