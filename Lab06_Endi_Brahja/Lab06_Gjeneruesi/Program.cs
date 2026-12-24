using System.Text;

const int NumriSkedareve = 20;
const long Madhesia = 110L * 1024 * 1024;

string dosja = args.Length > 0 ? args[0] : @"C:\test-lab06";
string[] qytetet = { "Tirane", "Durres", "Vlore", "Shkoder", "Elbasan", "Korce", "Fier", "Berat" };
string[] produktet = { "Laptop", "Telefon", "Monitor", "Tastiere", "Mouse", "Printer", "Kufje", "Kamera" };
Random random = new Random(2026);

Directory.CreateDirectory(dosja);
for (int i = 1; i <= NumriSkedareve; i++)
{
    string rruga = Path.Combine(dosja, $"te_dhena_{i:00}.csv");
    using StreamWriter writer = new StreamWriter(rruga, false, new UTF8Encoding(false));
    writer.Write("id,data,qyteti,produkti,sasia,cmimi\n");

    long shkruar = 0;
    for (int id = 1; shkruar < Madhesia; id++)
    {
        string rreshti = $"{id},2026-{random.Next(1, 13):00}-{random.Next(1, 29):00},{qytetet[random.Next(qytetet.Length)]},{produktet[random.Next(produktet.Length)]},{random.Next(1, 100)},{random.Next(10, 2000)}.00\n";
        writer.Write(rreshti);
        shkruar += rreshti.Length;
    }
    Console.WriteLine($"U krijua {rruga}");
}
Console.WriteLine("Perfundoi.");
