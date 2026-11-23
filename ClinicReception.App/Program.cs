using System.Text;
using ClinicReception.Core;

Console.OutputEncoding = Encoding.UTF8;

var visit = new Visit("A-1001", "Іваненко");
visit.AddItem("SRV-1", 3, 250m);
visit.AddItem("SRV-2", 12, 90m);
Console.WriteLine(visit.CalculateTotal(false));
Console.WriteLine(visit.CalculateTotal(true));
Console.WriteLine(visit.IsValid());
Console.WriteLine(visit.TryChangeStatus(1));
Console.Write(visit.BuildReport());
