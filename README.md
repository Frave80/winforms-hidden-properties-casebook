# WinForms Hidden Properties Casebook

Verified cases of Windows Forms properties hidden from the Visual Studio Properties window, starting with
`Form.ClientSize`, and how to get the same result using only visible properties. Each case gives the case,
a description, and the verification of what was done: measured on real windows, numbers checked in Lean.

Every case has three parts:

- **Case**: what you want to do and which property stands in the way.
- **Description**: what the hidden property does that the visible one does not, and how to change it from
  the Properties window.
- **Verification**: only what was actually done and measured, with the version of Visual Studio,
  .NET Framework and Windows used.

## Cases

| N. | Property | Control | Folder |
|---|---|---|---|
| 1 | ClientSize | Form | [1-ClientSize](1-ClientSize/ClientSize.md) |

Parts of the code were written with the help of an AI assistant (Claude) and reviewed, tested and verified
by the author.

## License

- **Code** (`.cs`, `.csproj`, `.sln`, `.ps1`, `.lean`): [MIT License](LICENSE).
- **Text and documentation** (`.md` files and images):
  [Creative Commons Attribution 4.0 International (CC BY 4.0)](https://creativecommons.org/licenses/by/4.0/).
  You may share and adapt them, also commercially, as long as you give credit and indicate changes.

---

## Raccolta di casi sulle proprietà nascoste di Windows Forms

Casi verificati di proprietà di Windows Forms nascoste dalla finestra Proprietà di Visual Studio, a
cominciare da `Form.ClientSize`, e come ottenere lo stesso risultato usando solo proprietà visibili. Ogni
caso riporta il caso, una descrizione e la verifica di ciò che si è fatto: misure prese sulle finestre
reali, numeri controllati in Lean.

Ogni caso ha tre parti:

- **Caso**: che cosa si vuole fare e quale proprietà lo impedisce.
- **Descrizione**: che cosa fa la proprietà nascosta che quella visibile non fa, e come cambiarla dalla
  finestra Proprietà.
- **Verifica**: solo ciò che è stato fatto e misurato davvero, con le versioni di Visual Studio,
  .NET Framework e Windows usate.

Parti del codice sono state scritte con l'aiuto di un assistente IA (Claude) e riviste, provate e
verificate dall'autore.

### Licenza

- **Codice** (`.cs`, `.csproj`, `.sln`, `.ps1`, `.lean`): [licenza MIT](LICENSE).
- **Testi e documentazione** (file `.md` e immagini):
  [Creative Commons Attribuzione 4.0 Internazionale (CC BY 4.0)](https://creativecommons.org/licenses/by/4.0/deed.it).
  Si possono condividere e modificare, anche per fini commerciali, citando l'autore e indicando le modifiche.
