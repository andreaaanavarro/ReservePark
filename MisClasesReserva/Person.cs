using System.Net.Cache;

namespace MisClasesReserva;
public abstract class Person
{
    public int Id { get; set; } = Random.Shared.Next();
    public string Name { get; set; }
    public string CitizenId { get; set; }
    public int Age { get; set; } 
    public string Phone { get; set; }
    public string Email { get; set; }

}

