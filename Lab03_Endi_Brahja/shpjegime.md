# Lab03 - Levizja e nje Label ne VB.NET dhe C#

**Studenti:** Endi Brahja

## Pershkrimi
I njejti program eshte ndertuar dy here, ne dy projekte brenda te njejtit solution:
- `Lab03_VB` - VB.NET, me `Option Strict On`
- `Lab03_CS` - C#, me `Nullable` aktiv

Forma ka nje Label "FTI" dhe butonat "Leviz X", "Leviz Y" dhe "Rivendos". Hapi i levizjes zgjidhet me nje NumericUpDown (5-100 piksel). Ne cdo klikim, Label-i zhvendoset dhe ngjyra e tekstit ndryshon ne nje ngjyre te rastesishme. Label-i i statusit tregon pozicionin (X, Y) dhe ngjyren ne hex, p.sh. `#2F5597`.

## Hapat per ekzekutim
1. Hap `Lab03_Endi_Brahja.slnx` ne Visual Studio.
2. Ne toolbar, ne listen me ikonen e ingranazhit (majtas butonit Start), zgjidh `Lab03_VB` ose `Lab03_CS`.
3. Shtyp butonin e gjelber Start.

## Si funksionon
- `LlogaritPozicionin(dx, dy)` llogarit pozicionin e ri dhe e kthen si `Point` (`Function` ne VB, metode me tip kthimi ne C#).
- "Leviz X" therret `Leviz(hapi, 0)`, "Leviz Y" therret `Leviz(0, hapi)`.
- `Random` krijohet nje here si fushe e formes, jo ne cdo klikim.
- Ngjyra krijohet me `Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256))`.
- "Rivendos" e kthen Label-in ne qender te `ClientSize`. E njejta gje ndodh ne `Load` dhe `Resize`.

### Pse wrap dhe jo bounce
Zgjodha **wrap**: kur Label-i del nga skaji i djathte, rikthehet ne te majte (x = 0). Njelloj nga poshte lart (y = 0).

Butonat e levizin Label-in vetem djathtas dhe poshte, keshtu qe me wrap nuk ka nevoje te ruhet drejtimi. Me bounce do duhej nje fushe shtese per secilin aks qe te mbaje mend nese po shkon perpara apo mbrapa.

Kontrolli perdor `ClientSize` (pjesa e brendshme e formes, pa titullin dhe kornizen), jo `Size`.

## Dallimet VB.NET - C#

| Cfare | VB.NET | C# |
|---|---|---|
| Lidhja e ngjarjes | `Handles btnLevizX.Click` | `btnLevizX.Click += btnLevizX_Click;` |
| Deklarimi i variablit | `Dim x As Integer = 0` | `int x = 0;` |
| Fushe readonly | `Private ReadOnly rnd As New Random()` | `private readonly Random rnd = new Random();` |
| Funksion me kthim | `Private Function F() As Point ... End Function` | `private Point F() { ... }` |
| Metode pa kthim | `Private Sub F() ... End Sub` | `private void F() { ... }` |
| Kushti | `If x > 0 Then x = 0` | `if (x > 0) x = 0;` |
| Pjesetimi i plote | `a \ 2` | `a / 2` (kur te dyja jane `int`) |
| Konvertimi | `CInt(nudHapi.Value)` | `(int)nudHapi.Value` |
| Forma vete | `Me`, `MyBase.Load` | `this`, `Load` |
| Fundi i rreshtit / blloqet | pa `;`, blloqet mbyllen me `End ...` | `;` dhe `{ }` |
| Forma qe hapet ne fillim | Properties > Application > Startup form | `Application.Run(new FormLevizja())` ne `Program.cs` |

## Screenshots

**VB.NET**

![](screenshots/1.png)

**C#**

![](screenshots/2.png)

## Shenime
- Kur forma ndryshon madhesi, Label-i kthehet ne qender, edhe nese ishte levizur.
- Bonuset (shigjetat e tastieres dhe Timer) nuk jane bere.
