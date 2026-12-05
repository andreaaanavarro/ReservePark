using System;
using System.Collections.Generic;
using System.Text;

namespace MisClasesReserva;

public class TiquetDetails
{

    public int Id { get; set; }
    public string CitizenId { get; set; }
    public DateTime VisitDate { get; set; }
    public int Age { get; set; }
    public double Price { get; set; }
    public Tour EnrolledTour { get; set; }
    public string TypeTiquet { get; set; }

}
