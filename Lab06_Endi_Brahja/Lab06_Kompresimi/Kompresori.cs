using System.IO.Compression;

namespace Lab06_Kompresimi
{
    internal record Skedari(string Emri, long Madhesia);

    internal record Progresi(int Indeksi, string Statusi, long Para, long Pas, long Perpunuar);

    internal record Rezultati(long Para, long Pas);

    internal static class Kompresori
    {
        private const int MadhesiaBufferit = 81920;

        public static async Task<Rezultati> KompresoAsync(List<string> skedaret, string arkivi, int threadet, IProgress<Progresi> progresi, CancellationToken token)
        {
            string dosjaTemp = Directory.CreateTempSubdirectory("Lab06_").FullName;
            long[] para = skedaret.Select(s => new FileInfo(s).Length).ToArray();
            long[] pas = new long[skedaret.Count];
            long perpunuar = 0;

            try
            {
                ParallelOptions opsionet = new ParallelOptions { MaxDegreeOfParallelism = threadet, CancellationToken = token };
                await Parallel.ForEachAsync(Enumerable.Range(0, skedaret.Count), opsionet, async (i, ct) =>
                {
                    progresi.Report(new Progresi(i, "Ne pune", para[i], 0, Interlocked.Read(ref perpunuar)));

                    string gz = Path.Combine(dosjaTemp, $"{i}.gz");
                    await using (FileStream dalja = File.Create(gz))
                    {
                        await KompresoSkedarinAsync(skedaret[i], dalja, ct);
                    }
                    pas[i] = new FileInfo(gz).Length;

                    long gjithsej = Interlocked.Add(ref perpunuar, para[i]);
                    progresi.Report(new Progresi(i, "Perfunduar", para[i], pas[i], gjithsej));
                });

                await using FileStream stream = File.Create(arkivi);
                using BinaryWriter writer = new BinaryWriter(stream);
                writer.Write(skedaret.Count);
                for (int i = 0; i < skedaret.Count; i++)
                {
                    writer.Write(Path.GetFileName(skedaret[i]));
                    writer.Write(para[i]);
                    writer.Write(pas[i]);

                    await using FileStream gz = File.OpenRead(Path.Combine(dosjaTemp, $"{i}.gz"));
                    await gz.CopyToAsync(stream, MadhesiaBufferit, token);
                }
                return new Rezultati(para.Sum(), pas.Sum());
            }
            catch
            {
                File.Delete(arkivi);
                throw;
            }
            finally
            {
                Directory.Delete(dosjaTemp, true);
            }
        }

        public static List<Skedari> LexoPermbajtjen(string arkivi)
        {
            using FileStream stream = File.OpenRead(arkivi);
            using BinaryReader reader = new BinaryReader(stream);

            List<Skedari> lista = new List<Skedari>();
            int numri = reader.ReadInt32();
            for (int i = 0; i < numri; i++)
            {
                string emri = reader.ReadString();
                long para = reader.ReadInt64();
                long pas = reader.ReadInt64();
                stream.Seek(pas, SeekOrigin.Current);
                lista.Add(new Skedari(emri, para));
            }
            return lista;
        }

        public static async Task<Rezultati> DekompresoAsync(string arkivi, string dosja, int threadet, IProgress<Progresi> progresi, CancellationToken token)
        {
            string dosjaTemp = Directory.CreateTempSubdirectory("Lab06_").FullName;
            List<string> emrat = new List<string>();
            List<long> para = new List<long>();
            List<long> pas = new List<long>();
            long perpunuar = 0;

            try
            {
                await using (FileStream stream = File.OpenRead(arkivi))
                using (BinaryReader reader = new BinaryReader(stream))
                {
                    int numri = reader.ReadInt32();
                    for (int i = 0; i < numri; i++)
                    {
                        emrat.Add(Path.GetFileName(reader.ReadString()));
                        para.Add(reader.ReadInt64());
                        pas.Add(reader.ReadInt64());

                        await using FileStream gz = File.Create(Path.Combine(dosjaTemp, $"{i}.gz"));
                        await KopjoAsync(stream, gz, pas[i], token);
                    }
                }

                ParallelOptions opsionet = new ParallelOptions { MaxDegreeOfParallelism = threadet, CancellationToken = token };
                await Parallel.ForEachAsync(Enumerable.Range(0, emrat.Count), opsionet, async (i, ct) =>
                {
                    progresi.Report(new Progresi(i, "Ne pune", para[i], pas[i], Interlocked.Read(ref perpunuar)));

                    string destinacioni = Path.Combine(dosja, emrat[i]);
                    try
                    {
                        await using FileStream gz = File.OpenRead(Path.Combine(dosjaTemp, $"{i}.gz"));
                        await DekompresoSkedarinAsync(gz, destinacioni, ct);
                    }
                    catch
                    {
                        File.Delete(destinacioni);
                        throw;
                    }

                    long gjithsej = Interlocked.Add(ref perpunuar, para[i]);
                    progresi.Report(new Progresi(i, "Perfunduar", para[i], pas[i], gjithsej));
                });
                return new Rezultati(para.Sum(), pas.Sum());
            }
            finally
            {
                Directory.Delete(dosjaTemp, true);
            }
        }

        private static async Task KompresoSkedarinAsync(string burimi, Stream dalja, CancellationToken ct)
        {
            await using FileStream hyrja = File.OpenRead(burimi);
            await using GZipStream gz = new GZipStream(dalja, CompressionLevel.Optimal, leaveOpen: true);
            await hyrja.CopyToAsync(gz, MadhesiaBufferit, ct);
        }

        private static async Task DekompresoSkedarinAsync(Stream hyrja, string destinacioni, CancellationToken ct)
        {
            await using GZipStream gz = new GZipStream(hyrja, CompressionMode.Decompress, leaveOpen: true);
            await using FileStream dalja = File.Create(destinacioni);
            await gz.CopyToAsync(dalja, MadhesiaBufferit, ct);
        }

        private static async Task KopjoAsync(Stream nga, Stream ne, long sa, CancellationToken token)
        {
            byte[] buffer = new byte[MadhesiaBufferit];
            while (sa > 0)
            {
                int lexuar = await nga.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, sa)), token);
                if (lexuar == 0)
                    throw new EndOfStreamException("Arkivi eshte i demtuar");

                await ne.WriteAsync(buffer.AsMemory(0, lexuar), token);
                sa -= lexuar;
            }
        }
    }
}
