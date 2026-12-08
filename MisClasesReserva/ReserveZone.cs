using System;
using System.Collections.Generic;
using System.Text;

namespace MisClasesReserva
{
    internal class ReserveZone
    {
        public int Id { get; set; } = Random.Shared.Next();
        public string Name { get; set; }
        public double Hectares { get; set; }
        public int ProtectionLevel { get; set; }
        public int MaxCapacity { get; set; }
        public List<Visitor> EnrolledVisitors { get; set; } = new();
        public List<Species> SpeciesList { get; set; } = new();


    }
}
