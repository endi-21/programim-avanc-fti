# Lab05 - Transferimi i skedareve me NetworkStream

**Studenti:** Endi Brahja

## Pershkrimi
Dy aplikacione Windows Forms ne C#:
- **Lab05_Server**: zgjedh nje dosje, e ndan ne nje port (parazgjedhje 9000) dhe u dergon klienteve listen e skedareve dhe skedaret.
- **Lab05_Klient**: lidhet me serverin, shfaq listen e skedareve dhe shkarkon nje skedar me progres, shpejtesi dhe mundesi anulimi.

## Hapat per ekzekutim
1. Hap `Lab05_Endi_Brahja.slnx` ne Visual Studio.
2. Kliko me te djathten mbi Solution > Configure Startup Projects > Multiple startup projects, dhe vendos Start per te dy projektet.
3. Shtyp Start.
4. Ne server: Zgjidh dosjen, pastaj Nis serverin.
5. Ne klient: IP `127.0.0.1`, porti `9000`, Lidhu. Zgjidh nje skedar dhe Shkarko.

## Protokolli
TCP eshte rryme bajtesh, prandaj perdoret ky protokoll tekstual (rreshta qe mbarojne me `\n`, ne UTF-8):

| Mesazhi | Drejtimi | Formati |
|---|---|---|
| LIST | Klient > Server | `LIST` |
| Lista | Server > Klient | rreshta `emri\|madhesia`, mbyllur me nje rresht bosh |
| GET | Klient > Server | `GET raport.pdf` |
| Skedari | Server > Klient | `OK <madhesia>` dhe pastaj bajtet, ose `ERR <mesazhi>` |

Shtypja e "Lidhu" dergon `LIST`. Shtypja e "Shkarko" hap nje lidhje te re dhe dergon `GET`.

## Si funksionon

### Serveri (`Serveri.cs`)
- `TcpListener` pret kliente me `AcceptTcpClientAsync`. Cdo klient trajtohet ne nje `Task` me vete (`Task.Run`), keshtu qe disa kliente mund te shkarkojne njekohesisht.
- Komandat lexohen me `StreamReader.ReadLineAsync`.
- Skedari dergohet me copa 64 KB (`FileStream.ReadAsync` dhe `NetworkStream.WriteAsync`). Skedari nuk lexohet kurre i teri ne memorie.
- "Ndalo serverin" anulon nje `CancellationToken` dhe ndalon listener-in.
- Log-u shkruan oren, klientin e lidhur (IP:port), skedarin e kerkuar, transferimin e perfunduar dhe gabimet. Meqe `Log` thirret nga Task-et e klienteve, perdoret `BeginInvoke` qe `ListBox` te ndryshohet vetem nga thread-i i UI-se.

### Klienti (`Klienti.cs`)
- Pergjigja `OK <madhesia>` lexohet bajt pas bajti deri te `\n`. Nje `StreamReader` do te lexonte me shume bajte ne buffer-in e vet, pra edhe pjesen e pare te skedarit, dhe keto bajte do te humbisnin.
- Pastaj lexohen me `NetworkStream.ReadAsync` saktesisht `madhesia` bajte. Nje `Write` i serverit nuk vjen domosdoshmerisht si nje `Read` te klienti, prandaj numerohen bajtet.
- Pas cdo cope thirret `IProgress<long>.Report`. `Progress<long>` e ekzekuton ne thread-in e UI-se, ku perditesohen `ProgressBar` dhe shpejtesia (MB/s = bajte te marra / sekonda nga `Stopwatch`).
- "Anulo" therret `CancellationTokenSource.Cancel()`. `ReadAsync` hedh `OperationCanceledException` dhe skedari i paplote fshihet.
- Ne fund shfaqet `MessageBox` me emrin, madhesine dhe kohen.

### async/await
Te gjitha operacionet e rrjetit dhe te skedareve jane asinkrone (`ConnectAsync`, `ReadAsync`, `WriteAsync`, `ReadLineAsync`). Gjate pritjes, thread-i i UI-se lirohet, prandaj forma nuk ngrin asnjehere, as gjate nje shkarkimi te madh.

### UTF-8
Te dy aplikacionet perdorin `new UTF8Encoding(false)` (UTF-8 pa BOM). Emrat me shkronja shqipe dalin sakte ne liste dhe ne skedarin e shkarkuar.

### Mbrojtja nga path traversal
Metoda `GjejRrugen` ne server:
1. Refuzon emrin nese `Path.GetFileName(emri) != emri`, pra nese ka `\`, `/` ose `..`.
2. Nderton rrugen e plote me `Path.GetFullPath` dhe kontrollon qe dosja e saj eshte pikerisht dosja e ndare.

Keshtu `GET ..\..\Windows\win.ini` merr `ERR Emer skedari i palejuar`.

### using
`TcpClient`, `NetworkStream`, `StreamReader`, `StreamWriter` dhe `FileStream` jane ne `using` / `await using`, keshtu qe mbyllen edhe kur ndodh nje gabim.

## Gabimet

| Rasti | Si kapet | Mesazhi ne klient |
|---|---|---|
| Serveri nuk eshte ndezur | `SocketException` nga `ConnectAsync` | Serveri nuk eshte ndezur ose nuk arrihet. |
| Lidhja nderpritet gjate transferimit | `ReadAsync` kthen 0, ose `IOException` | Lidhja me serverin u nderpre: ... |
| Skedari eshte fshire nga serveri | serveri pergjigjet `ERR Skedari nuk ekziston ne server` | Serveri u pergjigj: Skedari nuk ekziston ne server |
| Disku i klientit eshte plot | `IOException` me HResult `0x80070070` | Disku eshte plot. |
| Skedari ne destinacion eshte i hapur | `IOException` me HResult `0x80070020` | Skedari ne destinacion eshte i hapur nga nje program tjeter. |

Ne cdo gabim gjate shkarkimit, skedari i paplote fshihet. Programi nuk mbyllet.

## Screenshots

**Shkarkim i perfunduar (skedar me shkronje shqipe ne emer)**

![](screenshots/1.png)

**Shkarkim i anuluar me "Anulo"**

![](screenshots/2.png)

**Serveri eshte ndalur dhe klienti shtyp "Lidhu"**

![](screenshots/3.png)

## Shenime
- Bonuset (SHA-256, disa shkarkime njekohesisht nga i njejti klient, upload) nuk jane bere.
