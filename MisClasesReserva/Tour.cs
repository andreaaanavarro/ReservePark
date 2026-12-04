using System;
using System.Collections.Generic;
using System.Text;

namespace MisClasesReserva
{
    internal class Tour
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Dificulty { get; set; } = 3;
        public double Price { get; set; }
        public Guide GuideInCharge { get; set; }
        public List<Visitor> Visitors { get; set; } = new ();


    }
}
