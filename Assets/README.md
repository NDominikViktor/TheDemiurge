# The Demiurge

> *A világ nem tudja felfogni, mi vagy. Csak addig valóságos, amihez hozzáérsz.*

Egy rövid, PS2-es hangulatú, első személyű játék Unityben. Te egy felfoghatatlan, sok dimenziós lény vagy egy alacsony felbontású, szögletes világban. Ami a kezedben van, vagy amihez hozzáérsz, részletessé és "valóságossá" válik, amint elfordulsz, visszaesik. A világ lakói nem értik, mi vagy, de segítesz nekik.

**Szerző:** Novák Dominik Viktor
**Motor:** Unity 6.6 (6000.6.4f1), Universal Render Pipeline, új Input System, C#
**Platform:** Windows (asztali)

<!-- Ide jöhetnek a képernyőképek: ![Tutorial](docs/tutorial.png) ![Falu](docs/village.png) -->

## A játékról

A játék három szakaszból áll, egyetlen szabályra építve: **amihez hozzáérsz, az valóságos.**

### 1. Tutorial (három szoba)
- **Kulcs és ajtó:** a kulcs a földön szürke, a kezedben aranyló, igazi kulcs. Csak a kezedben nyitja az ajtót.
- **Levél és három kocka:** a levél a földön firka, a kezedben olvasható. A három azonos szürke kocka színét csak úgy láthatod, ha kézbe veszed őket.
- **Az arctalan NPC:** egy tárgyat kér tőled. A tükör, a harang és a lámpás a földön egyforma kocka, a kezedben válik azzá, ami.

### 2. Zuhanás
A tutorial végén a világ elveszíti az ütközéseit, mint egy rosszul betöltött játék, és a padló eltűnik alólad. A faluba zuhansz.

### 3. A falu (god game)
Dolgozókat jelölsz ki, megfogsz és áthelyezel. Fát vágatsz és bogyót szedetsz velük, fából kunyhót, majd monolitot építenek. A dolgozók esznek: ha elfogy az étel, éhesek és lassúak lesznek. Isteni képességeid: fát és bokrot ültetsz, váltasz nappal és éjszaka között, esőt hívsz (esőben a bokrok gyorsabban nőnek vissza). A játék a monolit felépítésével ér véget.

> A glitch-effektek csak azon jelennek meg, amit **te** csinálsz (felvétel, ajtónyitás, képességek). Amit a dolgozók csinálnak, azon nem, mert az a világ saját dolga.

## Irányítás

| Gomb | Hatás |
|---|---|
| WASD, egér | mozgás, körbenézés |
| E | felvétel / letevés / használat / beszélgetés, a faluban a dolgozó kijelölése és munkára küldése |
| F | dolgozó felvétele és letevése (falu) |
| Q | fa ültetése (falu) |
| B | bokor ültetése (falu) |
| N | nappal / éjszaka (falu) |
| R | eső (falu) |
| Esc | szünet menü (folytatás, hangerő, egér érzékenység, glitch csökkentése, vissza a címre, kilépés) |
| Enter / kattintás | indítás a címképernyőn |
| C | credits a címképernyőn |

## Műszaki megoldások

- **A "megérintés" mechanika (`TouchSwap`, `PickupItem`):** minden objektumnak két kinézete van, egy tompa PS2-es és egy részletes. Az importált modellekből a script automatikusan előállítja a PS2-es változatot. A felvehető tárgyak a földön szürke kockák, a kezedben az igazi modellre váltanak.
- **PS2 shader (`PS2Lit`):** saját HLSL shader URP-hez, csúcspontok rácsra illesztésével (a PS2-re jellemző "remegés"), csúcspontonkénti fénnyel és ködtámogatással.
- **Glitch (`GlitchEffect`, `SceneLoader`):** a világ anyagai pillanatokra hiányzó textúrára váltanak, a kamera remeg, a zuhanós átmenetnél a világ elveszíti az ütközéseit.
- **God game (`WorkerNpc`, `ChoppableTree`, `Stockpile`, `HutBuilder`, `GodPowers`):** NavMesh alapú mozgás, munkafolyamat (odamegy, szed, viszi a raktárba), éhség, visszanövő bokrok, építési célok költséggel, a vég (`EndSequence`).
- **Kódból vezérelt animáció (`WorkerAnimator`):** a dolgozó modelljének nincs animációja, ezért járás, vágás és cipelés látszata programból van megoldva.
- **Modellillesztés (`ModelFitter`):** az importált modelleket automatikusan a megadott magasságúra méretezi, és a talpukat a talajra teszi.
- **Felületek:** minden szöveg és súgó kódból rajzolt (`OnGUI`), a méret a képernyőmagassághoz igazodik.

## Projekt felépítése

```
Assets/
  Scenes/      Title, Main (tutorial), Village (falu)
  Scripts/     a játék scriptjei (lásd fent)
  Shaders/     PS2Lit.shader
  Models/      importált 3D modellek (lásd Credits)
  Materials/   PS2-es és részletes anyagok
  Audio/       hangeffektek és háttérhangok
  Textures/    textúrák
  Prefabs/     Player, Worker, TreePreFab, BushPrefab, PauseMenu stb.
```

## Futtatás

- **Kész játék:** a `TheDemiurge_Build.zip` kicsomagolása után a `TheDemiurge.exe` indítása.
- **Fejlesztéshez:** a projekt megnyitása Unity 6.6-tal (6000.6.4f1), majd a `Title` jelenet indítása.

## Ismert hiányosságok és ötletek

- A dolgozók animációja egyszerű, kódból generált.
- Több dolgozó ugyanarra az erőforrásra is mehet, nincs foglalási rendszer.
- Nincs mentés, a játék egy ülésben végigjátszható (kb. 10-15 perc).
- Ötletek: tűz és víz mint új képesség, több épület és erőforrás, éjszakai események.

## Credits

### 3D modellek ([poly.pizza](https://poly.pizza))

| Modell | Szerző | Licenc | Forrás |
|---|---|---|---|
| Tree | Marc Solà | lásd a forrás oldalt | [link](https://poly.pizza/m/6Yjt8nIwLsD) |
| Bush | Jarlan Perez | CC BY 3.0 | [link](https://poly.pizza/m/d6STyhH76Qe) |
| Cabin | Poly by Google | CC BY 3.0 | [link](https://poly.pizza/m/5xli1AZx7tL) |
| Grave | Zsky | lásd a forrás oldalt | [link](https://poly.pizza/m/LncsMrbixY) |
| Farmer | Quaternius | lásd a forrás oldalt | [link](https://poly.pizza/m/7pn3R6hPvE) |
| Cube Crate | Quaternius | CC0 | [link](https://poly.pizza/m/YAghI6GBls) |
| Key | Poly by Google | CC BY 3.0 | [link](https://poly.pizza/m/0J_HflIStKl) |
| Bell | Poly by Google | CC BY 3.0 | [link](https://poly.pizza/m/efbZhPRsTuD) |
| Mirror | Poly by Google | CC BY 3.0 | [link](https://poly.pizza/m/3Cmxakw58Px) |
| Lantern | Kay Lousberg | lásd a forrás oldalt | [link](https://poly.pizza/m/CtHBJ1ufeW) |
| Scroll | Faith Barnett | lásd a forrás oldalt | [link](https://poly.pizza/m/c3kQWor34kn) |

A CC BY 3.0 licenc: <https://creativecommons.org/licenses/by/3.0/>, a CC0: <https://creativecommons.org/publicdomain/zero/1.0/>.

### Generált elemek
- A hangeffektek (felvétel, leejtés, ajtó, glitch, eső, NPC, háttérzaj) programmal generáltak.
- A padló, fal, ajtó, levél és a hiányzó-textúra kép programmal generált.
- A PS2 shader és a scriptek a projekt forráskódjában találhatók (`Assets/Shaders`, `Assets/Scripts`).
