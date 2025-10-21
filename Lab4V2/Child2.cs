using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Child2 : IParent, IComparable, ICloneable
{
    public string Name { get; set; }
    public double Price { get; set; }
    public string Cover { get; set; }
    public int Pages { get; set; }

    public Child2(string name, string cover, int pages)
    {
        Name = name;
        Cover = cover;
        Pages = pages;
    }

    public void Metod()
    {
        Price = Pages * 0.2;
        if (Cover == "hard") Price += 15;
        else Price += 5;
    }

    public string Info()
    {
        return $"Книга: {Name}, Обкладинка: {Cover}, Сторінки: {Pages}, Ціна: {Price:F2}";
    }

    public int CompareTo(object obj)
    {
        Child2 other = (Child2)obj;
        return this.Pages.CompareTo(other.Pages);
    }

    public object Clone()
    {
        return new Child2(Name, Cover, Pages) { Price = this.Price };
    }
}
