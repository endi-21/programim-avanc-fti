using System.Net.Sockets;
using System.Text;

namespace Lab05_Klient
{
    internal record Skedari(string Emri, long Madhesia)
    {
        public override string ToString() => $"{Emri} ({FormatoMadhesine(Madhesia)})";

        public static string FormatoMadhesine(long bajte)
        {
            const double MB = 1024 * 1024;
            return bajte < MB ? $"{bajte / 1024.0:0.0} KB" : $"{bajte / MB:0.00} MB";
        }
    }

    internal class GabimNgaServeri : Exception
    {
        public GabimNgaServeri(string mesazhi) : base(mesazhi)
        {
        }
    }

    internal class Klienti
    {
        private const int MadhesiaBufferit = 64 * 1024;
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        private readonly string hosti;
        private readonly int porti;

        public Klienti(string hosti, int porti)
        {
            this.hosti = hosti;
            this.porti = porti;
        }

        public async Task<List<Skedari>> MerrListenAsync()
        {
            using TcpClient klienti = new TcpClient();
            await klienti.ConnectAsync(hosti, porti);
            using NetworkStream stream = klienti.GetStream();
            using StreamReader reader = new StreamReader(stream, Utf8);
            using StreamWriter writer = new StreamWriter(stream, Utf8) { NewLine = "\n", AutoFlush = true };

            await writer.WriteLineAsync("LIST");

            List<Skedari> lista = new List<Skedari>();
            while (true)
            {
                string rreshti = await reader.ReadLineAsync() ?? throw new IOException("Serveri e mbylli lidhjen");
                if (rreshti == "")
                    break;

                int ndarja = rreshti.LastIndexOf('|');
                if (ndarja > 0 && long.TryParse(rreshti.Substring(ndarja + 1), out long madhesia))
                    lista.Add(new Skedari(rreshti.Substring(0, ndarja), madhesia));
            }
            return lista;
        }

        public async Task<long> ShkarkoAsync(string emri, string destinacioni, IProgress<long> progresi, CancellationToken token)
        {
            using TcpClient klienti = new TcpClient();
            await klienti.ConnectAsync(hosti, porti, token);
            using NetworkStream stream = klienti.GetStream();

            await stream.WriteAsync(Utf8.GetBytes($"GET {emri}\n"), token);

            string pergjigja = await LexoRreshtinAsync(stream, token);
            if (pergjigja.StartsWith("ERR "))
                throw new GabimNgaServeri(pergjigja.Substring(4));
            if (!pergjigja.StartsWith("OK ") || !long.TryParse(pergjigja.Substring(3), out long madhesia))
                throw new IOException("Pergjigje e panjohur nga serveri");

            FileStream skedari = new FileStream(destinacioni, FileMode.Create, FileAccess.Write, FileShare.None, MadhesiaBufferit, useAsync: true);
            try
            {
                await using (skedari)
                {
                    await KopjoAsync(stream, skedari, madhesia, progresi, token);
                }
            }
            catch
            {
                File.Delete(destinacioni);
                throw;
            }
            return madhesia;
        }

        private static async Task KopjoAsync(NetworkStream nga, FileStream ne, long madhesia, IProgress<long> progresi, CancellationToken token)
        {
            byte[] buffer = new byte[MadhesiaBufferit];
            long marre = 0;

            while (marre < madhesia)
            {
                int sa = (int)Math.Min(buffer.Length, madhesia - marre);
                int lexuar = await nga.ReadAsync(buffer.AsMemory(0, sa), token);
                if (lexuar == 0)
                    throw new IOException("Lidhja u nderpre gjate transferimit");

                await ne.WriteAsync(buffer.AsMemory(0, lexuar), token);
                marre += lexuar;
                progresi.Report(marre);
            }
        }

        private static async Task<string> LexoRreshtinAsync(NetworkStream stream, CancellationToken token)
        {
            List<byte> rreshti = new List<byte>();
            byte[] bajti = new byte[1];
            while (true)
            {
                if (await stream.ReadAsync(bajti, token) == 0)
                    throw new IOException("Serveri e mbylli lidhjen");
                if (bajti[0] == (byte)'\n')
                    break;
                rreshti.Add(bajti[0]);
            }
            return Utf8.GetString(rreshti.ToArray()).TrimEnd('\r');
        }
    }
}
