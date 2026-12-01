# Minutnik — zadanie 3.1 (Moduł 3, Budowa 1)

Minutnik pracy i przerwy w Avalonia (.NET 10). Odmierza 25 minut pracy, potem
5 minut przerwy, liczy skończone cykle i pokazuje historię cykli.

## Uruchomienie

```
dotnet run --project minutnik
```

## Siedem zasad (spełnione naraz)

| # | Zasada | Gdzie w kodzie |
|---|--------|----------------|
| 1 | praca 25 min, przerwa 5 min, obie wartości do zmiany w oknie | pola „Praca (min)” i „Przerwa (min)” |
| 2 | jeden przycisk start/pauza, drugi reset | `StartPauseButton`, `ResetButton` |
| 3 | widoczny licznik skończonych cykli | `CycleCountText` |
| 4 | po skończonej pracy przerwa startuje sama | `OnTimerTick` w `MainWindow.axaml.cs` |
| 5 | czas pokazywany jako `mm:ss` | `UpdateDisplay` |
| 6 | interfejs po polsku, nazwy w kodzie po angielsku | — |
| 7 | bez dodatkowych bibliotek | tylko pakiety z szablonu `dotnet new avalonia.app` |

Cała logika jest w `minutnik/MainWindow.axaml.cs`, bez osobnych klas
pośredniczących.

## Historia cykli (blok „Własną ręką: lista”)

W `MainWindow.axaml` dodany `ListBox` o nazwie `HistoryList`, w
`MainWindow.axaml.cs` pole `private readonly List<string> _history = new();`,
a po zwiększeniu licznika cykli wpis `HH:mm — cykl N` plus
`HistoryList.ItemsSource = _history.ToArray();`. Zmiana wpisana ręcznie ma
osobny commit `wlasna reka: historia cykli`.

## Cztery liczby z lekcji

Data pomiaru: **2026-12-01**.

Narzędzie do zliczania tokenów: **js-tiktoken 1.0.21**, tokenizer **cl100k_base**.
Mierzony tekst to pierwszy prompt z lekcji (polecenie zbudowania minutnika).

1. Pierwsza wiadomość **po polsku**: **163 tokeny**
   (461 znaków, ok. 2,83 znaku na token).
2. Pierwsza wiadomość **po angielsku** (tłumaczenie tego samego promptu):
   **104 tokeny** (501 znaków, ok. 4,82 znaku na token).

   Dla porównania, ten sam tekst w tokenizerze `o200k_base`: PL = 146, EN = 105.
   Ten sam tekst po polsku zajmuje więc więcej tokenów niż po angielsku.

3. **Okno kontekstu** modelu Claude (aktualna linia: Fable 5.2 / Opus 5.5 /
   Sonnet 5.5 / Haiku 5.5): **1 000 000 tokenów**.
   Narzędzie/źródło: dokumentacja Anthropic „Models overview”, sprawdzona
   2026-12-01 — https://platform.claude.com/docs/en/about-claude/models/overview
4. **Maksymalna długość odpowiedzi** tego modelu: **128 000 tokenów**.
   To druga, osobna liczba z tej samej tabeli (kolumna „Max output”),
   źródło jak wyżej.

## Test pola długości: `25,5` a `25.5`

Uruchomiona aplikacja, system z kulturą **pl-PL**, pole „Praca (min)”,
stan wyjściowy `25:00`.

| Wpisane | Co się stało |
|---------|--------------|
| `25,5`  | wartość przyjęta — minutnik pokazuje **25:30** |
| `25.5`  | wartość **nieprzyjęta** — pole pokazuje `25.5`, ale minutnik zostaje na poprzedniej wartości (25:30) |

Przyczyna: tekst jest parsowany przez
`double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture)`. Kultura
pl-PL ma przecinek jako separator dziesiętny, więc `25,5` się parsuje, a `25.5`
już nie — wpis jest wtedy ignorowany.

## Historia commitów

Każda prośba do agenta ma osobny commit, a zmiana wpisana własną ręką ma swój
(`wlasna reka: historia cykli`). Widać to w `git log`.
