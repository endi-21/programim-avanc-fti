# Lab02 - Komponentet e Windows Forms dhe ngjarjet

**Studenti:** Endi Brahja

## Pershkrimi
Forma "Regjistrimi i studentit" merr emrin, mbiemrin, email-in, moshen, nivelin e studimeve dhe interesat e nje studenti. Nje ProgressBar dhe nje Label tregojne sa e plotesuar eshte forma. Kur gjithcka eshte ne rregull, studenti ruhet si objekt `Studenti` dhe shtohet ne liste.

## Hapat per ekzekutim
1. Hap `Lab02_Endi_Brahja.slnx` ne Visual Studio.
2. Shtyp butonin e gjelber Start (ose `dotnet run` ne kete dosje).

## Si funksionon
Progresi llogaritet nga 7 kushte: Emri, Mbiemri, Email, Mosha, niveli i zgjedhur, te pakten 2 interesa dhe "Pranoj kushtet". Perqindja = kushte te plotesuara * 100 / 7. Ngjyra e label-it: e kuqe nen 50%, portokalli nen 100%, jeshile ne 100%.

| Ngjarja | Ku perdoret | Cfare ben |
|---|---|---|
| `Load` | forma | vendos gjendjen fillestare te label-it (0%, e kuqe) |
| `TextChanged` | 4 textbox-et | therret `PerditesoProgresin()` |
| `CheckedChanged` | radio button-at, checkbox-et | therret `PerditesoProgresin()`; per "Pranoj kushtet" aktivizon/caktivizon Regjistro |
| `KeyPress` | Emri, Mbiemri, Mosha | lejon vetem shkronja (Emri, Mbiemri) ose vetem shifra (Mosha) |
| `Validating` | Emri, Mbiemri, Email, Mosha | kontrollon fushat dhe shfaq gabimin me `ErrorProvider` |
| `Click` | Regjistro, Pastro | Regjistro: `ValidateChildren()` dhe shton studentin. Pastro: pyet Yes/No dhe pastron formen |
| `FormClosing` | forma | nese ka te dhena te paregjistruara, pyet para mbylljes (`e.Cancel`) |

Te 11 kontrollet (textbox, radio, checkbox) perdorin te njejtin handler `Fusha_Changed`. Me `sender` dallohet nese ndryshimi erdhi nga "Pranoj kushtet".

Forma ka `AutoValidate = EnableAllowFocusChange`, qe perdoruesi te mund te dale nga nje fushe e gabuar pa u bllokuar.

Enter = Regjistro (`AcceptButton`), Esc = Pastro (`CancelButton`).

## Screenshots

**Forma ne fillim**

![](screenshots/1.png)

**Gabimet me ErrorProvider**

![](screenshots/2.png)

**Student i regjistruar**

![](screenshots/3.png)

## Shenime
- Te dhenat mbahen vetem ne memorie. Kur mbyllet programi, lista humbet.
- Nese eshte zgjedhur vetem 1 interes dhe asgje tjeter, progresi mbetet 0%, prandaj forma mbyllet pa pyetur.
- Punuar ne macOS: Windows Forms punon vetem ne Windows, prandaj perdora Windows 11 ARM ne UTM me Visual Studio 2026.
