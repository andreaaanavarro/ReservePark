using MisClasesReserva;
using System;
using System.Collections.Generic;
using System.Text;

namespace MisClasesReserva
{
}
public class Tiquet
{
    public int Id { get; set; } = new Random().Next();
    public DateTime PurchaseDate { get; set; }
    public string TypeTiquet { get; set; }
    public List<TiquetDetails> TiquetDetails { get; set; }
    public double Price { get; set; }


    public string DetermineTypeTiquet(Visitor visitor)
    {
        string studentTiquet = "StudentTiquet";
        string olderAdult = "OlderAdultTiquet";
        int validAgeOlderAdult = 60;

        if (visitor.Institution != null){this.TypeTiquet = studentTiquet;}

        if (visitor.Age >= validAgeOlderAdult){this.TypeTiquet = olderAdult;}

        CalculateTiquetPrice(TypeTiquet);

        return TypeTiquet;

    }

    public double CalculateTiquetPrice(string TypeTiquet)
    {
        double general = 30.000;
        double studentPrice = 18.000;
        double olderAdult = 15.000;

        if (this.TypeTiquet != "studentTiquet" && this.TypeTiquet != "OlderAdultTiquet") {this.Price = general;}

        if (this.TypeTiquet == "OlderAdultTiquet") {this.Price = olderAdult;}

        else { this.Price = studentPrice; }

        return this.Price;

    }

}
