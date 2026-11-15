# The Demiurge

> *A világ nem tudja felfogni, mi vagy. Csak addig valóságos, amihez hozzáérsz.*

Egy rövid, PS2-es hangulatú, első személyű játék Unityben, ahol te egy felfoghatatlan, sok dimenziós lény vagy egy alacsony felbontású világban. Ami a kezedben van, vagy amit megérintesz, részletessé és "valóságossá" válik, amint elfordulsz, visszaesik. A világ lakói nem értik, mi vagy, de segítesz nekik.

**Szerző:** [név]   **Kurzus:** [kurzus neve]   **Dátum:** 2026. [hónap]
**Motor:** Unity 6.6 (URP), C#, új Input System

## Játékmenet

A játék három szakaszból áll, egyetlen szabályra építve: *amihez hozzáérsz, az valóságos.*

1. **Tutorial szobák.** Három szoba, három fejtörő:
   - kulcs és zárt ajtó (a kulcs csak a kezedben valódi),
   - egy levél, amit csak kézbe véve lehet elolvasni, és három azonos szürke kocka, amelyek színét csak a kezedben látod,
   - egy arctalan NPC, aki egy tárgyat kér tőled.
2. **Zuhanás.** A tutorial végén a világ elveszíti az ütközéseit (mint egy rosszul betöltött játék), és a faluba zuhansz.
3. **A falu (god game).** Dolgozókat jelölsz ki, megfogsz és áthelyezel, fát vágatsz és ételt gyűjtetsz velük. Fából kunyhót, majd monolitot építenek. Isteni képességeid: fát ültetsz, váltasz nappal és éjszaka között, esőt hívsz. A játék a monolit felépítésével ér véget.

A glitch-effektek csak azon jelennek meg, amit **te** csinálsz (tárgyfelvétel, ajtónyitás, képességek), amit a dolgozók csinálnak, azon nem.

## Irányítás

| Gomb | Hatás |
|---|---|
| WASD, egér | mozgás, körbenézés |
| E | felvétel / letevés / használat / beszélgetés / dolgozó kijelölése és munkára küldése |
| F | dolgozó felvétele és letevése (a faluban) |
| Q | fa ültetése (falu) |
| N | nappal / éjszaka (falu) |
| R | eső (falu) |
| Esc | szünet menü |

## Műszaki felépítés

- **Jelenetek:** `Title` (cím), `Main` (tutorial), `Village` (god game).
- **Interakció:** `PlayerController` (mozgás, nézelődés), `PlayerInteraction` (sugár a kamera közepéből, felvétel, ajtók, NPC, dolgozók), `PickupItem`, `Door`, `NpcReceiver`.
- **A "megérintés" mechanika:** `TouchSwap` (a megérintett dolgok anyaga PS2-ről részletesre vált, majd vissza), `PickupItem` (a kézben tartott tárgy).
- **Effektek:** `GlitchEffect` (hiányzó textúra villogás, kamera remegés), `SwapEffect` (villanás), `SceneLoader` (zuhanós átmenet), `EndSequence` (a vég).
- **God game:** `WorkerNpc` (NavMesh alapú mozgás, munka, éhség), `ChoppableTree` (fa és bokor, újranövés), `Stockpile` (raktár), `HutBuilder` (építési célok), `GodPowers` (képességek).
- **Hang és kezelőfelület:** `GameAudio`, `TipOverlay`, `PauseMenu`, `TitleScreen`.
- **Kinézet:** alacsony felbontású (64 px) point-filtered textúrák, köd, és egy saját PS2 stílusú shader (`PS2Lit`: csúcspont-rácsra illesztés, csúcspontonkénti fény).

## Hang és képanyag

A hangok (pickup, ajtó, glitch, eső, NPC) és az összes textúra (padló, fal, ajtó, láda, levél, hiányzó textúra) programmal generált, saját készítésű. [Itt add meg, ha használtál külső forrást, pl. a láda textúráját.]

## Futtatás

A `TheDemiurge_Build` mappában az `.exe` indítása. Fejlesztéshez: Unity 6.6 (6000.6.4f1), a `Title` jelenetet kell indítani.

## Ismert hiányosságok és ötletek

- A modellek egyszerű primitívek (kapszula, kocka, gömb), később cserélhetők.
- A dolgozók egy erőforráson dolgoznak egyszerre, nincs foglalási rendszer.
- Ötletek: tűz, víz, több épület, éjszakai szörnyek.
