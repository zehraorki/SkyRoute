# SkyRoute: Havayolu Uçuş ve Rezervasyon Sistemi

**SkyRoute**, ASP.NET Core MVC (C#) ile geliştirilmiş; yönlü ağırlıklı graf üzerinde rota optimizasyonu, AVL ağacıyla dengeli bilet dizinleme, Trie ile Türkçe uyumlu havalimanı otomatik tamamlama, yığın tabanlı geri/ileri alma (`Undo`/`Redo`) ve kuyruk tabanlı bekleme listesi yönetimi sunan bir uçuş rota planlama ve rezervasyon uygulamasıdır.

## Özellikler

- **Çok Kriterli Rota Planlama (`RouteFinder`):** Süre veya fiyata göre en uygun rota (**Dijkstra**), koordinat tabanlı Öklid sezgisel alt sınırıyla rota bulma (**A\***) ve en az aktarmalı rota (**BFS**).
- **Kapalı Hat Simülasyonu (`FlightGraph`):** Arama sırasında girilen hatların (`IST-LHR` vb.) `GetFlightsFrom` çıkışında filtrelenerek alternatif aktarmalı rotaların otomatik hesaplanması.
- **Otomatik Tamamlama (`AirportTrie`):** Ad, IATA kodu, ülke ve şehir dallarında Türkçe karakter normalizasyonu (`NormalizeText`) ve `HashSet<Airport>` ile tekilleştirilmiş önek araması.
- **Dengeli Bilet Yönetimi (`TicketAvlTree`):** Artan `PnrCode` kayıtlarında LL, RR, LR ve RL rotasyonlarıyla dengede kalan bilet dizini ve yönetim panelinde canlı ağaç çizimi.
- **Geri Al / İleri Al ve Bekleme Listesi (`CustomStack<T>`, `CustomQueue<T>`):** Rezervasyon işlemlerini geri/ileri alma; dolu seferlerde (ör. 3 koltuklu `TK999`) bekleme kuyruğuna katılma ve iptal/geri alma sonrası ilk yolcuya otomatik koltuk atama.
- **Sıralama ve Arama (`FlightSorter`, `FlightSearcher`):** Fiyat (`MergeSort`), süre (`QuickSort`) ve kalkış zamanı (`HeapSort`) sıralamaları; sefer numarasına göre `BinarySearchByFlightNumber` ve fiyat üst sınırı için `FindFlightsUnderPrice`.
- **JSON Kalıcılık (`FlightDataService`):** `System.Text.Json` ile `Data/skyroute_data.json` dosyasına okuma/yazma (`SaveToJson` / `LoadFromJson`), `SyncRoot` kilidi ve ilk açılışta `SeedData` (9 havalimanı, 19 uçuş).

## Proje Yapısı

- `Models/` — Veri modelleri (`Airport`, `Flight`, `Ticket`, `Reservation` vb.)
- `Data Structure/` — `FlightGraph`, `TicketAvlTree`, `TicketAvlNode`, `AirportTrie`, `TrieNode`, `CustomMinHeap<T>`, `CustomStack<T>`, `CustomQueue<T>`
- `Algorithms/` — `RouteFinder`, `FlightSorter`, `FlightSearcher`
- `Services/`, `Controllers/`, `Views/` — `FlightDataService`, MVC denetleyicileri (`Home`, `Booking`, `Admin`) ve Razor arayüzleri

## Zaman ve Uzay Karmaşıklığı

| Veri Yapısı / Algoritma | Ana Operasyonlar | Zaman Karmaşıklığı | Uzay Karmaşıklığı |
| :--- | :--- | :--- | :--- |
| `TicketAvlTree` | `Insert`, `Search`, `Delete` | $O(\log n)$ | $O(n)$ |
| `AirportTrie` | `InsertAirport`, `SearchByPrefix` | $O(m)$ | $O(\text{ALFABE} \times m)$ |
| `FlightGraph` | `AddAirport`, `AddFlight`, `GetAirport` | $O(1)$ ortalama | $O(V + E)$ |
| `CustomMinHeap<T>` | `Enqueue`, `Dequeue` / `Peek` | $O(\log V)$ / $O(1)$ | $O(V)$ |
| `CustomStack<T>` | `Push`, `Pop`, `Peek`, `Clear` | $O(1)$ | $O(n)$ |
| `CustomQueue<T>` | `Enqueue`, `Dequeue`, `Peek`, `Clear` | $O(1)$ | $O(n)$ |
| `RouteFinder` (`Dijkstra` / `A*`) | `FindOptimalRoute`, `FindRouteAStar` | $O((V + E) \log V)$ | $O(V)$ |
| `RouteFinder` (`BFS`) | `FindFewestStops` | $O(V + E)$ | $O(V)$ |
| `FlightSorter` | `MergeSort`, `QuickSort`, `HeapSort` | $O(n \log n)$ (`QuickSort` en kötü: $O(n^2)$) | `MergeSort`: $O(n)$, kopya listeler: $O(n)$ |
| `FlightSearcher` | `BinarySearchByFlightNumber`, `FindFlightsUnderPrice` | $O(\log n)$ | $O(1)$ ek arama alanı |

