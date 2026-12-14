# V11 — Stanje chunkova i glatko učitavanje

Nastavak V10 streaminga: `Assets/Scenes/Core.unity` + `Assets/Scenes/Chunks/Chunk_x_z.unity`.
Skripte: `Assets/Scripts/Streaming/State/`, alati: `Assets/Scripts/Streaming/Editor/`.

Chunk se uvijek učita iz datoteke — dakle u originalnom stanju. Zato stanje mora
živjeti **izvan** chunka, u core sceni, a chunk pri učitavanju samo primijeni
zapamćeno. Chunk ne zna za core, core ne zna za pojedine objekte — samo za ID-jeve.

## Postavljanje (Tools izbornik)

| Stavka | Što napravi |
|---|---|
| `Tools/V11/1. Skrinje + WorldState` | `GameBootstrap` u Core, `ChestInteractor` na Playeru, škrinja u `Chunk_1_2`, `Chunk_2_2`, `Chunk_3_2` |
| `Tools/V11/2. Teski chunk (500 objekata)` | `CubePool` u Core, `HeavyChunkSpawner` u `Chunk_4_2` |
| `Tools/V11/3. Proxy plohe (napredno)` | 25 proxy ploha u Core sceni |
| `Tools/V11/Provjeri ID-jeve` | traži duplikate i prazne `PersistentId`-jeve po svim scenama |

Alat je idempotentan: ako škrinja već postoji, **ID se ne generira ponovno** (stari
`save.json` ostaje važeći).

## Tipke

| Tipka | Radnja |
|---|---|
| WASD / Shift | kretanje (Shift = brzo, preko više chunkova) |
| F | otvori najbližu škrinju (domet 4 m) |
| F5 / F9 | spremi / učitaj `save.json` |
| T | teleport na nasumičnu ćeliju |
| 1–4, U, E | V10: loading priority, unload assets, baci loot |

## Dijelovi

| Skripta | Uloga |
|---|---|
| `PersistentId` | GUID u sceni; `Reset()` ga generira pri dodavanju u Editoru |
| `WorldState` | čisti C# `HashSet<string>` u core sceni: `IsDone`, `MarkDone`, `ToList`, `Load` |
| `IChunkObject` | `Init(WorldState)` — streamer zove nakon učitavanja chunka |
| `Chest` | izgled iz `WorldStatea` (`Init`), `Open()` javlja `MarkDone(id)` |
| `GameBootstrap` | composition root: stvara `WorldState` i predaje ga streameru |
| `SaveSystem` | `save.json` = lista ID-jeva + pozicija igrača |
| `CubePool` | pool u core sceni — instance prežive unload chunka |
| `HeavyChunkSpawner` | 500 objekata, `Sliced` + `BudgetMs` |
| `ChunkProxy` | jeftina silueta chunka; skriva se kad je chunk učitan |

`ChunkStreamer` je dobio `Construct(WorldState)` i `InitChunk` u `op.completed`:

```csharp
op.completed += _ =>
{
    InitChunk(SceneName(c));   // objekti chunka dobiju stanje svijeta
    Refresh();
};
```

Isto i u `ChunkStreamerAddressables`. `InitLoadedChunks()` služi nakon `F9` — već
učitani chunkovi ne prolaze kroz `op.completed`.

## Test odlaska i povratka

1. Play, `F` na škrinji u `Chunk_2_2` → postane zelena, HUD broji promjenu
2. Hod desno do kraja reda (`Chunk_4_2`) i par koraka dalje → u Consoleu `Unload Chunk_2_2`
3. Povratak → škrinja je **i dalje otvorena**, druga (`Chunk_1_2`, `Chunk_3_2`) zatvorena

Isto i preko savea: `F5` → Stop → Play → `F9`.

## Mjerenje trzaja

`Chunk_4_2` je teški chunk. Na `HeavyChunkSpawner`:

| Postavka | Očekivano |
|---|---|
| `Sliced` isključen | sve u jednom frameu — spike pri ulasku u ćeliju |
| `Sliced` uključen, `BudgetMs` 2 | posao kroz nekoliko frameova, Console ispiše broj frameova |

Profiler → frame u kojem se chunk pojavi; moduli Asset Loading i File Access.
Prvi ulazak plaća stvaranje objekata, svaki sljedeći ih uzima iz poola.

Ostali izvori trzaja: aktivacija scene (Awake/OnEnable/Start u istom frameu),
upload tekstura (`QualitySettings.asyncUploadTimeSlice`), kompilacija shadera
(`ShaderVariantCollection`), GC alokacije.

## Tipične greške

| Simptom | Uzrok |
|---|---|
| Sve instance dijele stanje | `PersistentId` na prefabu, ne na objektu u sceni |
| Dva objekta dijele stanje | `Ctrl+D` kopirao i ID → desni klik na komponentu → Novi ID |
| Stanje se ne primijeni | čitano u `Start`, a `WorldState` još nije predan — čitaj u `Init` |
| Stanje nestane s chunkom | `WorldState` u chunk sceni umjesto u core |
| Promjena se izgubi pri unloadu | objekt mijenja samo sebe, ne zove `MarkDone` |
| Zombiji bez chunka | instance iz poola nisu vraćene u `OnDestroy` |
| Time slicing bez efekta / chunk se puni sekundama | budžet prevelik / premalen |
| ID nije spremljen | scena nije spremljena nakon dodavanja ID-jeva (ID je u `.unity`) |

## Prije odlaska

- Branch `ime-prezime`, `git status` čist
- Chunk scene spremljene, `Tools/V11/Provjeri ID-jeve` bez greške
- Test odlaska i povratka prolazi
- Push je prošao
