using System;
using System.Collections.Generic;
using System.Text;

namespace MisClasesReserva;

public class Tour
{
    public int Id { get; set; } = Random.Shared.Next();
    public string Name { get; set; }
    public enum Dificulty;
    public double Price { get; set; }
    public Guide GuideInCharge { get; set; }
    public List<Visitor> Visitors { get; set; } = new ();


}
