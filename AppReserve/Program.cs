var visitor1 = new Visitor();

visitor1.Name = "Andrea";
visitor1.Institution = "Ud";
visitor1.Age = 59;

var tiquet1 = new Tiquet();
tiquet1.DetermineTypeTiquet(visitor1);

Console.WriteLine(tiquet1.TypeTiquet);
Console.WriteLine(tiquet1.Price);