

var tiquet1 = new Tiquet(new Visitor {Age = 20, CitizenId = "1213232", Name = "Juana", Email = "Juana@gmail.com" });

Console.WriteLine(tiquet1.Price);
Console.WriteLine(tiquet1.PurchaseDate);
Console.WriteLine(tiquet1.TypeTiquet);