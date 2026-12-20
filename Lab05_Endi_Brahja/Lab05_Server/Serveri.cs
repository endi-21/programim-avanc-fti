using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Lab05_Server
{
    internal class Serveri
    {
        private const int MadhesiaBufferit = 64 * 1024;
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        private readonly string dosja;
        private readonly Action<string> log;
        private TcpListener? listener;
        private CancellationTokenSource? ndalimi;

        public Serveri(string dosja, Action<string> log)
        {
            this.dosja = Path.TrimEndingDirectorySeparator(Path.GetFullPath(dosja));
            this.log = log;
        }

        public void Nis(int porti)
        {
            TcpListener listenerIRi = new TcpListener(IPAddress.Any, porti);
            listenerIRi.Start();

            listener = listenerIRi;
            ndalimi = new CancellationTokenSource();
            _ = PranoKlientetAsync(listenerIRi, ndalimi.Token);
            log($"Serveri u nis ne portin {porti}");
        }

        public void Ndalo()
        {
            ndalimi?.Cancel();
            listener?.Stop();
            listener = null;
            ndalimi = null;
        }

        private async Task PranoKlientetAsync(TcpListener listener, CancellationToken token)
        {
            try
            {
                while (true)
                {
                    TcpClient klienti = await listener.AcceptTcpClientAsync(token);
                    _ = Task.Run(() => TrajtoKlientinAsync(klienti, token));
                }
            }
            catch (Exception ex) when (ex is OperationCanceledException or SocketException or ObjectDisposedException)
            {
                log("Serveri u ndal");
            }
        }

        private async Task TrajtoKlientinAsync(TcpClient klienti, CancellationToken token)
        {
            string adresa = klienti.Client.RemoteEndPoint?.ToString() ?? "i panjohur";
            log($"Klient i lidhur: {adresa}");

            try
            {
                using (klienti)
                {
                    using NetworkStream stream = klienti.GetStream();
                    using StreamReader reader = new StreamReader(stream, Utf8);
                    using StreamWriter writer = new StreamWriter(stream, Utf8) { NewLine = "\n", AutoFlush = true };

                    string? komanda;
                    while ((komanda = await reader.ReadLineAsync(token)) != null)
                    {
                        if (komanda == "LIST")
                            await DergoListenAsync(writer);
                        else if (komanda.StartsWith("GET "))
                            await DergoSkedarinAsync(komanda.Substring(4), stream, writer, adresa, token);
                        else
                            await writer.WriteLineAsync("ERR Komande e panjohur");
                    }
                }
                log($"Klienti {adresa} u shkeput");
            }
            catch (OperationCanceledException)
            {
                log($"Lidhja me {adresa} u mbyll, serveri u ndal");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SocketException)
            {
                log($"Gabim me {adresa}: {ex.Message}");
            }
        }

        private async Task DergoListenAsync(StreamWriter writer)
        {
            foreach (FileInfo skedari in new DirectoryInfo(dosja).GetFiles())
                await writer.WriteLineAsync($"{skedari.Name}|{skedari.Length}");

            await writer.WriteLineAsync();
        }

        private async Task DergoSkedarinAsync(string emri, NetworkStream stream, StreamWriter writer, string adresa, CancellationToken token)
        {
            log($"{adresa} kerkoi: {emri}");

            string? rruga = GjejRrugen(emri);
            if (rruga == null)
            {
                log($"U refuzua emri i palejuar: {emri}");
                await writer.WriteLineAsync("ERR Emer skedari i palejuar");
                return;
            }

            FileStream skedari;
            try
            {
                skedari = new FileStream(rruga, FileMode.Open, FileAccess.Read, FileShare.Read, MadhesiaBufferit, useAsync: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                string mesazhi = ex is FileNotFoundException ? "Skedari nuk ekziston ne server" : "Skedari nuk mund te hapet";
                log($"Gabim per {emri}: {mesazhi}");
                await writer.WriteLineAsync($"ERR {mesazhi}");
                return;
            }

            await using (skedari)
            {
                await writer.WriteLineAsync($"OK {skedari.Length}");

                byte[] buffer = new byte[MadhesiaBufferit];
                int lexuar;
                while ((lexuar = await skedari.ReadAsync(buffer, token)) > 0)
                    await stream.WriteAsync(buffer.AsMemory(0, lexuar), token);
            }
            log($"Transferimi i {emri} te {adresa} perfundoi");
        }

        public string? GjejRrugen(string emri)
        {
            if (emri.Length == 0 || emri != Path.GetFileName(emri))
                return null;

            string rruga = Path.GetFullPath(Path.Combine(dosja, emri));
            return string.Equals(Path.GetDirectoryName(rruga), dosja, StringComparison.OrdinalIgnoreCase) ? rruga : null;
        }
    }
}
