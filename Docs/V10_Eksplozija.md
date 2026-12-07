# V10 — Realistična eksplozija u VFX Graphu

Scena: `Assets/Vjezbe/V10_Eksplozija/VFX_Lab_V10.unity`
Graf: `Assets/Vjezbe/V10_Eksplozija/Eksplozija.vfx` *(radi se na vježbama, vidi dolje)*

Realističnost dolazi iz timinga i boje, ne iz broja čestica. Ista čestica je na
početku vatra (HDR boja + Bloom), a na kraju dim (tamna boja, alpha pada).

## Faze

| Faza | Vrijeme | Izgled |
|---|---|---|
| Bljesak | prvih 0.1 s | gotovo bijelo, najsvjetlije |
| Akcija | do ~0.6 s | vatrena kugla raste, iskre lete |
| Rezidual | sekunde | dim se diže i rasplinjava |

Boje prate temperaturu: bijela → žuta → narančasta → siva.

## Izrada grafa

`Create → Visual Effects → Visual Effect Graph → Simple Burst`, naziv `Eksplozija`.
Sva tri sustava su u **jednom** grafu; jedan Event pali sva tri Spawna.

Predložak Simple Burst već daje sustav 1 u grubo: kontekste `Spawn system`,
`Initialize Particles`, `Update Particles` i `Render Quad`. Sustav 1 je dakle
mijenjanje vrijednosti u tim kontekstima, a sustavi 2 i 3 su `Ctrl+D` kopije.

### Sustav 1 — vatra i dim

| Kontekst | Postavke |
|---|---|
| Spawn | Single Burst, Count 20 |
| Initialize | Capacity 100 · Bounds Manual · Center (0, 2, 0) · Size (6, 6, 6) |
| | Set Position — Shape Sphere, Radius 0.5, Surface |
| | Velocity blok iz predloška → obriši; dodaj Set Velocity Random (Uniform) A (-2, 1, -2) B (2, 4, 2) |
| | Set Lifetime Random 1 – 1.5 · Set Size 1.5 · Set Angle.Z Random 0 – 360 |
| Update | Gravity Force (0, 0.5, 0) — dim se diže · Linear Drag 2 · Flipbook Player Frame Rate 40 |
| Output | Blend **Alpha** · Main Texture `T_Dim_Real_8x8` |
| | Inspector: UV Mode **Flipbook**, Flip Book Size 8 × 8 |
| | Size over Life 0.3 → 1 (prvih 20 %) → 1.4 |
| | Color over Life HDR bijelo-žuta → narančasta → tamnosiva, alpha → 0 |

> Frame Rate × Lifetime ≤ 64, inače se animacija vrti ispočetka (40 × 1.5 = 60).

### Sustav 2 — iskre

Označi sva 4 konteksta sustava 1 → `Ctrl+D` → novi sustav pomakni udesno.

| Kontekst | Postavke |
|---|---|
| Spawn | Single Burst Count 300 · Inspector: Delay Before Loop Constant **0.03** |
| Initialize | Capacity 400 · Set Position Shape Sphere, Radius 0.1, Volume |
| | Set Velocity → obriši; dodaj Set Velocity from Direction & Speed (Random Direction), Min 8 / Max 15 |
| | Set Lifetime Random 0.4 – 0.8 · Set Size 0.05 · Set Color HDR (2, 0.9, 0.25) |
| Update | Gravity (0, -9.81, 0) · Linear Drag 2 · Flipbook Player → obriši |
| | Collision Shape: Plane (y = 0), Bounce 0.3 |
| Output | Blend **Additive** · `T_SoftDot` · UV Mode Default |
| | Orient: Along Velocity · Set Scale (0.03, 0.4, 1) — iskra je crtica |
| | Color over Life alpha 1 → 0 |

### Sustav 3 — udarni val

Ponovno `Ctrl+D` sustava 1.

| Kontekst | Postavke |
|---|---|
| Spawn | Single Burst Count 1 |
| Initialize | Capacity 4 · Set Position i Set Velocity → obriši (rodi se u središtu) |
| | Set Lifetime 0.5 · Set Size 1 |
| Update | Gravity, Linear Drag, Flipbook Player → obriši |
| Output | Blend **Additive** · `T_Prsten` · UV Mode Default · Orient: Face Camera Plane |
| | Size over Life 0.1 → 5 (brzo pa sporo) · Color over Life HDR blijedo-narančasta, alpha 0.8 → 0 |

### Event i timing

Desni klik → `Create Node → Contexts → Event`, Event Name **`Eksplozija`**.
Izlaz Eventa spoji na **Start sva tri Spawna**. Loop Count Constant 1 na svima.

| Sustav | Delay Before Loop |
|---|---|
| vatra i dim | 0 |
| iskre | 0.03 |
| udarni val | 0 |

Zatim u sceni: `Eksplozija → Visual Effect → Asset Template = Eksplozija.vfx`.
`ExplosionTrigger` je već na objektu i polje `vfx` je spojeno.

### Dodatak — odvojeni dim

`Ctrl+D` sustava 1 → četvrti sustav „Dim”.

| Kontekst | Postavke |
|---|---|
| Spawn | Single Burst Count 12 · Delay Before Loop 0.2 |
| Initialize | Set Velocity Random A (-1, 0.5, -1) B (1, 2, 1) · Lifetime Random 3 – 5 · Size 2 |
| Update | Gravity (0, 0.3, 0) · Linear Drag 1 · Turbulence Intensity 0.5 · Flipbook Player Frame Rate 14 |
| Output | Blend Alpha · `T_Dim_Real_8x8` · Size over Life 0.5 → 3 |
| | Color over Life tamnosiva (0.25, 0.24, 0.22), alpha 0 → 0.8 (10 %) → 0 |

Sustav 1 tada postaje samo vatra: Color over Life završava narančasto, alpha → 0 do kraja.

## Provjera s referencom

`Edit → Project Settings → Time → Time Scale 0.2` (na kraju **vrati na 1**).
Gledati s tamne i sa svijetle strane laba, izbliza i izdaleka, Space više puta zaredom.

Referenca: *<link na snimku eksplozije, YouTube 0.25×>*

| Sustav | Kreće (s) | Traje (s) | Blend | Tekstura |
|---|---|---|---|---|
| Vatra i dim | | | Alpha | T_Dim_Real_8x8 |
| Iskre | | | Additive | T_SoftDot |
| Udarni val | | | Additive | T_Prsten |
| Dim (dodatak) | | | Alpha | T_Dim_Real_8x8 |

Usporedi: bljesak · najveća kugla · iskre · kad dim nestane.

**Što bih promijenio:** …

## Tipične greške

| Simptom | Uzrok |
|---|---|
| Space ne radi ništa | ime eventa ≠ `Eksplozija`, Spawn.Start nije spojen, ili graf nije spremljen |
| Eksplozija krene sama na Play | Spawn bez Eventa (pali ga OnPlay) |
| Cijela tekstura na čestici, nema animacije | UV Mode nije Flipbook ili nema Flipbook Player |
| Animacija se vrti ispočetka | Frame Rate × Lifetime > 64 |
| Vatra ne svijetli | gradijent nije HDR (Intensity 2 – 3) ili nema Blooma |
| Dim bijel na svijetloj strani | Additive umjesto Alpha, ili kraj gradijenta još HDR |
| Iskre prolaze kroz pod | nema Collision Shape: Plane |
| Efekt nestane kad okreneš kameru | Bounds premali |
| Prsten je kvadrat | tekstura nije T_Prsten ili Blend nije Additive |
| Iskre nisu crtice | Orient nije Along Velocity ili Scale.Y premali |
