using MisClasesReserva;
using System;
using System.Collections.Generic;
using System.Text;


namespace MisClasesReserva
{
}
public class Tiquet
{
    public int Id { get; set; } = Random.Shared.Next();
    public DateTime PurchaseDate { get; set; } = DateTime.Today;
    public string TypeTiquet { get; private set; }
    public List<TiquetDetails> TiquetDetails { get; set; }
    public double Price { get; set; }
    public Visitor Visitor { get; set; }

    public Tiquet(Visitor visitor)
    {
        // Tiquet Service has to search the visitor in DB
        DetermineTypeTiquet(visitor);
    }

    public double CalculateTiquetPrice(string TypeTiquet)
    {
        double generalPrice = 30.000;
        double studentPrice = 18.000;
        double olderAdultPrice = 15.000;
        string studentT = "StudentTiquet";
        string olderAdultT = "OlderAdultTiquet";


        if (this.TypeTiquet != studentT && this.TypeTiquet != olderAdultT) { this.Price = generalPrice; }

        if (this.TypeTiquet == olderAdultT) { this.Price = olderAdultPrice; }

        else { this.Price = studentPrice; }

        return this.Price;
    }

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

}
