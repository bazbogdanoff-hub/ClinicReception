using System.Text;
using ClinicReception.Core;

Console.OutputEncoding = Encoding.UTF8;

var z = new zapys("A-1001", "Іваненко");
z.Add("SRV-1", 3, 250m);
z.Add("SRV-2", 12, 90m);
Console.WriteLine(z.ProcessData(false));
Console.WriteLine(z.ProcessData(true));
Console.WriteLine(z.Ck());
Console.WriteLine(z.Chg(1));
Console.Write(z.Rep());
