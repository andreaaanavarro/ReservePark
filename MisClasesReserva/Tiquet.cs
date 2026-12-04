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
    public TiquetDetails TiquetDetails { get; set; }

}
