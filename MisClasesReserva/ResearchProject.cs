using MisClasesReserva;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MisClasesReserva
{
}
internal class ResearchProject
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime StartDate { get; set; } 
    public DateTime FinishDate { get; set; } 
    public List<Researcher> Researchers { get; set; }
    public List<Species> Species { get; set; }
    public List<Observation> Observations { get; set; }

    public List<Observation> AddObservation
    {
        //

    }

}