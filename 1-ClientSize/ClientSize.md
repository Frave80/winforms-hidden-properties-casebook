# 1 - ClientSize

**Control:** `Form` · **Hidden property:** `ClientSize` · **Visible alternative:** `Size` (inner size + border)
**Status in Microsoft:** request [dotnet/winforms#12183](https://github.com/dotnet/winforms/issues/12183),
«Expose ClientSize property for forms», open when read on 2026-12-05

*Versione italiana più sotto.*

---

## Case

You want the inside of a form to be exactly as large as its controls need: for example a text box at
Left 12 with Width 200 and a 12 px margin on the right, so an inner width of 12 + 200 + 12 = **224**.

The property for this is `ClientSize`: the area inside the borders and the title bar, where the controls
are placed. The Windows Forms designer writes it in `InitializeComponent`:

```csharp
this.ClientSize = new System.Drawing.Size(224, 96);
```

But the Properties window **does not show** `ClientSize` for a `Form`: its property descriptor is not
browsable. The only size you can type there is `Size`, the outer size, borders and title bar included.
With `Size` 224 × 135 the inside is only 208 px wide, and the text box (right edge at 12 + 200 = 212)
sticks out by 4 px.

## Description

**Why ClientSize.** The border around the client area is not the same for every form. On the PC of the
verification below it changes with `FormBorderStyle`:

| FormBorderStyle | ClientSize | Size | Border |
|---|---|---|---|
| Sizable | 224 × 96 | 240 × 135 | 16 × 39 |
| Sizable | 450 × 330 | 466 × 369 | 16 × 39 |
| FixedSingle | 450 × 330 | 456 × 359 | 6 × 29 |
| None | 450 × 330 | 450 × 330 | 0 × 0 |

With the same `ClientSize`, the inside stays the same with every border and `Size` follows. With a fixed
`Size`, the inside is `Size` minus the border.

**The fix.** Declare `ClientSize` again in a base form, with `[Browsable(true)]`, and pass every read and
write to the original property. `MainForm` derives from the base form.

```csharp
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ClientSizeDemo
{
    public class ClientSizeForm : Form
    {
        [Browsable(true)]
        [Category("Layout")]
        [Description("The size of the area inside the borders and the title bar.")]
        public new Size ClientSize
        {
            get { return base.ClientSize; }
            set { base.ClientSize = value; }
        }
    }
}
```

```csharp
public partial class MainForm : ClientSizeForm
```

In Visual Studio, the Properties window of `MainForm` shows the type `ClientSizeDemo.ClientSizeForm`
(first picture below): the attribute is read from the base class.

**Procedure in Visual Studio 2022 (.NET Framework project):**

1. Add a class file `ClientSizeForm.cs` to the project and paste the base form above.
2. In `MainForm.cs` change `: Form` into `: ClientSizeForm`.
3. **Build** the project (Build → Build Solution).
4. Open `MainForm` in the designer and select the form. In the Properties window, under **Layout**,
   there is now **ClientSize**.
5. Type the inner size, for example `224; 96`.

## Verification

Only what was actually done, on 2026-12-05: Windows 11 Pro 10.0.26200, display scale 100% (96 DPI),
Visual Studio 2022 Community 17.14.41 (Italian user interface), .NET Framework 4.8,
System.Windows.Forms 4.8.9325.0.

| What | How | Result |
|---|---|---|
| The project builds | MSBuild, `ClientSizeDemo.sln`, Rebuild | exit code 0 |
| ClientSize is shown in the Properties window | `ClientSizeDemo.sln` opened in Visual Studio, `MainForm` selected in the designer | the Properties window reads «MainForm ClientSizeDemo.ClientSizeForm» and shows **ClientSize 224; 96** under Layout, with the description of the base class (picture below) |
| ClientSize changed by hand in the Visual Studio Properties window | done by the author in Visual Studio, on `ClientSizeDemo` | the property can be changed and works |
| A plain Form does not show it | `Checks\DesignerCheck.cs`: a `Form` loaded in a Windows Forms `DesignSurface`, properties with `Browsable` = true | «ClientSize in the Properties window: no» |
| Writing a value through the Properties window path | `Checks\DesignerCheck.cs`: a `ClientSizeForm` in a `DesignSurface`; the `ClientSize` property descriptor is set to 224; 96 | ClientSize 224 × 96, Size 240 × 135 |
| The code the designer writes | same program: the designer serializer (`TypeCodeDomSerializer`) generates the code of the form | one size line only: `this.ClientSize = new System.Drawing.Size(224, 96);` |
| The running program | `Checks\RuntimeCheck.ps1` on `ClientSizeDemo.exe`: Windows API on the real window | GetClientRect **224 × 96**, GetWindowRect **240 × 135**, the label shows «Right margin: 12 px»; exit code 0 |
| A form with only `Size` 224 × 135 | `Checks\RuntimeCheck.ps1` on `Checks\SizeOnly.cs` | GetClientRect **208 × 96**, GetWindowRect **224 × 135**, the label shows «box right 212»; exit code 0 |
| The numbers | `Checks\Sizes.lean` (Lean 4.36.0) | `lean Sizes.lean`: exit code 0 |

![The Properties window of MainForm with ClientSize](images/properties-window-clientsize.png)

![The running program](images/running-demo.png)

**Not tested:** other PCs, other Windows versions, themes or display scales, .NET 5 or later.

## Files

- `ClientSizeDemo\` – the demo project (`ClientSizeForm.cs` is the fix, `MainForm` uses it).
- `Checks\DesignerCheck.cs` – the Properties window path, without Visual Studio.
- `Checks\RuntimeCheck.ps1` – measures the running window.
- `Checks\SizeOnly.cs` – a plain form with only `Size` set, for comparison.
- `Checks\Sizes.lean` – the numbers of this page.
- `images\` – lossless pictures of the verification.

---

# 1 - ClientSize (versione italiana)

**Controllo:** `Form` · **Proprietà nascosta:** `ClientSize` · **Alternativa visibile:** `Size` (interno + bordo)
**Stato in Microsoft:** richiesta [dotnet/winforms#12183](https://github.com/dotnet/winforms/issues/12183),
«Expose ClientSize property for forms», aperta alla lettura del 2026-12-05

## Caso

Si vuole che l'interno di una form sia grande esattamente quanto serve ai controlli: per esempio una
casella di testo con Left 12 e Width 200 e 12 px di margine a destra, quindi una larghezza interna di
12 + 200 + 12 = **224**.

La proprietà per farlo è `ClientSize`: l'area dentro i bordi e la barra del titolo, dove si posizionano i
controlli. Il designer di Windows Forms la scrive in `InitializeComponent`:

```csharp
this.ClientSize = new System.Drawing.Size(224, 96);
```

Ma la finestra Proprietà **non la mostra** per una `Form`: il suo descrittore non è visibile. L'unica misura
che vi si può scrivere è `Size`, la misura esterna, bordi e barra del titolo compresi. Con `Size` 224 × 135
l'interno è largo solo 208 px, e la casella di testo (bordo destro a 12 + 200 = 212) esce di 4 px.

## Descrizione

**Perché ClientSize.** Il bordo attorno all'area interna non è uguale per tutte le form. Sul PC della
verifica cambia con `FormBorderStyle` (tabella della versione inglese: Sizable 16 × 39, FixedSingle 6 × 29,
None 0 × 0). Con lo stesso `ClientSize` l'interno resta uguale con ogni bordo e `Size` si adegua; con `Size`
fissa, l'interno è `Size` meno il bordo.

**La soluzione.** Si dichiara di nuovo `ClientSize` in una form di base, con `[Browsable(true)]`, e ogni
lettura e scrittura passa alla proprietà originale (il codice è quello della versione inglese). `MainForm`
deriva dalla form di base. In Visual Studio la finestra Proprietà di `MainForm` mostra il tipo
`ClientSizeDemo.ClientSizeForm` (prima immagine): l'attributo è letto dalla classe di base.

**Procedura in Visual Studio 2022 (progetto .NET Framework):**

1. Aggiungere al progetto il file di classe `ClientSizeForm.cs` con la form di base.
2. In `MainForm.cs` cambiare `: Form` in `: ClientSizeForm`.
3. **Compilare** il progetto (Compila → Compila soluzione).
4. Aprire `MainForm` nel designer e selezionare la form. Nella finestra Proprietà, in **Layout**, ora c'è **ClientSize**.
5. Scrivere la misura interna, per esempio `224; 96`.

## Verifica

Solo ciò che è stato fatto davvero, il 2026-12-05: Windows 11 Pro 10.0.26200, scala dello schermo 100%
(96 DPI), Visual Studio 2022 Community 17.14.41 (interfaccia in italiano), .NET Framework 4.8,
System.Windows.Forms 4.8.9325.0.

- **Compilazione:** MSBuild su `ClientSizeDemo.sln`, uscita 0.
- **Finestra Proprietà in Visual Studio:** con `MainForm` selezionata compare «MainForm ClientSizeDemo.ClientSizeForm» e **ClientSize 224; 96** in Layout, con la descrizione della classe di base (prima immagine).
- **ClientSize cambiata a mano nella finestra Proprietà di Visual Studio:** prova fatta dall'autore su `ClientSizeDemo`: la proprietà si modifica e funziona.
- **Form normale:** con `Checks\DesignerCheck.cs`, una `Form` caricata in un `DesignSurface` di Windows Forms non ha ClientSize fra le proprietà con `Browsable` vero.
- **Scrittura per la strada della finestra Proprietà:** con lo stesso programma, sulla `ClientSizeForm` il descrittore di `ClientSize` è stato impostato a 224; 96: ClientSize 224 × 96, Size 240 × 135.
- **Codice scritto dal designer:** il serializzatore del designer (`TypeCodeDomSerializer`) genera una sola riga di misura, `this.ClientSize = new System.Drawing.Size(224, 96);`.
- **Programma in esecuzione:** `Checks\RuntimeCheck.ps1` su `ClientSizeDemo.exe`, con le API di Windows sulla finestra vera: GetClientRect **224 × 96**, GetWindowRect **240 × 135**, l'etichetta mostra «Right margin: 12 px»; uscita 0.
- **Form con la sola `Size` 224 × 135:** `Checks\RuntimeCheck.ps1` su `Checks\SizeOnly.cs`: GetClientRect **208 × 96**, GetWindowRect **224 × 135**, l'etichetta mostra «box right 212»; uscita 0.
- **Numeri:** `Checks\Sizes.lean` (Lean 4.36.0), `lean Sizes.lean` con uscita 0.

**Non provato:** altri PC, altre versioni di Windows, altri temi o altre scale dello schermo, .NET 5 e successivi.
