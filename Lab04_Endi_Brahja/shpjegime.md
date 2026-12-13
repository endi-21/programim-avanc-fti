# Lab04 - Makina llogaritese

**Studenti:** Endi Brahja

## Pershkrimi
Makine llogaritese ne Windows Forms (C#) me shifrat 0-9, presjen dhjetore, veprimet + - * / =, veprimet shtese % +/- sqrt x^2 1/x, butonat C, CE dhe <- (fshin shifren e fundit), memorien MC MR M+ M- dhe historine e llogaritjeve ne nje ListBox.

## Hapat per ekzekutim
1. Hap `Lab04_Endi_Brahja.slnx` ne Visual Studio.
2. Shtyp butonin e gjelber Start.

## Si funksionon

### Klasa Llogaritesi
Te gjitha llogaritjet jane ne klasen `Llogaritesi` (`Shto`, `Zbrit`, `Shumezo`, `Pjesto`, `Perqindja`, `NdryshoShenjen`, `Rrenja`, `Katrori`, `Inversi`, `Llogarit`). Forma vetem i therret keto metoda, keshtu qe klasa mund te testohet pa nderfaqe.

### decimal dhe jo double
`double` e ruan numrin ne baze 2, dhe 0.1 nuk mund te ruhet saktesisht ne baze 2. Prandaj me `double`, 0.1 + 0.2 jep 0.30000000000000004. `decimal` e ruan numrin ne baze 10, keshtu qe 0.1 + 0.2 jep 0.3.

I vetmi vend ku perdoret `double` eshte `Rrenja`, sepse `Math.Sqrt` punon vetem me `double`.

### Rendi i veprimeve
Veprimet e njepasnjeshme llogariten sipas rendit te futjes, si makinat e thjeshta: `5 + 3 * 2 =` jep 16, sepse kur shtypet `*`, llogaritet me pare `5 + 3 = 8`, pastaj `8 * 2 = 16`.

### Gabimet
- Pjesetimi me 0: `Pjesto` kontrollon `b == 0` dhe hedh `DivideByZeroException("Nuk pjesetohet me 0")`.
- Rrenja e numrit negativ: `Rrenja` hedh `ArgumentException("Nuk ka rrenje per numer negativ")`.
- Tejkalimi i vleres: `decimal` vete hedh `OverflowException`.

Metoda `Ekzekuto` ne forme i kap keto me `try/catch`, shfaq mesazhin dhe pastron ekranin. Programi nuk mbyllet.

### Hyrja
- Te 10 butonat e shifrave perdorin te njejtin handler `Shifra_Click`; shifra merret nga `sender`.
- Presja dhjetore merret nga `CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator`.
- Nuk lejohen dy presje ne te njejtin numer dhe zero ne fillim ("007" behet "7").
- Tastiera: shifrat dhe `+ - * /` me `KeyPress` (`KeyPreview = true`). Enter (=), Backspace dhe Esc (C) me `ProcessCmdKey`, qe ekzekutohet para butonit qe ka fokusin.

### Historia dhe memoria
- Cdo llogaritje shtohet ne `lstHistoria`. Klikimi mbi nje rresht e rikthen rezultatin ne ekran.
- Memoria eshte nje fushe `decimal` ne forme: M+ shton, M- zbret, MR e shfaq, MC e ben 0.

## Screenshots

**Pjesetimi me 0**

![](screenshots/1.png)

**Rrenja e nje numri negativ dhe historia**

![](screenshots/2.png)

## Shenime
- Bonuset (prioriteti i operatoreve me kllapa dhe projekti i testeve) nuk jane bere.
