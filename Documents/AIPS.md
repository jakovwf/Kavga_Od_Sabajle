# Kavga do sabajle

Dizajn dokument igre i okvirna arhitektura projekta
Predmet: Arhitektura i projektovanje softvera · Verzija 0.1 · 5. 12. 2026.

---

## Sadržaj

1. Koncept
2. Terminologija
3. Osnovni brojevi
4. Tok partije (game loop)
5. Kavga i prepucavanje
6. Računanje štete i limit runde
7. Statusi
8. Karte i vučenje
9. Merakovi
10. Arhetipovi (interno)
11. Spisak karata
12. Ton, imena i flavor tekst
13. Okvirna arhitektura projekta
14. Dodatne ideje (za kasnije)
15. Odbačeni koncepti
16. Otvorena pitanja

---

## 1. Koncept

**Kavga do sabajle** je kompetitivna party igra kartama za 3–6 igrača, smeštena u srpsku kafanu. Igrači sede za istim astalom i kroz noć ulaze u kavge: gađaju se tanjirima, flašama, tacnama, pesmom i sarmom. Pobeđuje onaj ko poslednji ostane za astalom do sabajle.

Stubovi dizajna:

- **Jednostavna petlja.** Svaka runda izgleda isto, a nova pravila stižu samo na prelazu etape.
- **Kompetitivno, ali ne surovo.** Šteta je ograničena limitom runde, slabiji igrači dobijaju malu prednost, a niko ne ispada prerano.
- **Sinergije umesto čistog RNG-a.** Merakovi (augmenti) su javni i povlače igrača ka kombinacijama, a zamke su skrivene i donose napetost i blef.
- **Party haos u meri.** Igrači koji nisu u kavgi dobacuju, a neke karte pogađaju ceo astal. Igra je namerno malo nefer, ali zabavna.

Vizuelni stil je u duhu Inscryption-a, ali veseliji: igra se na kafanskom astalu sa kariranim stolnjakom, uz zrnastu teksturu i fotografisane prave predmete (piksla, tanjir, flaša, tacna).

---

## 2. Terminologija

| U igri | Značenje | Interni / tehnički naziv |
|---|---|---|
| Kavga | duel dva igrača u rundi | Duel |
| Prepucavanje | lanac zamki koje odgovaraju jedna na drugu | Chain |
| Udarac | karta napada (ili Šamar) | AttackCard |
| Šamar | osnovni udarac, uvek dostupan, nije karta | BaseAttack |
| Zamka | karta koja se postavlja licem nadole i aktivira u prozoru | TrapCard |
| Merak | augment, bira se 1 od 3 na početku etape | Augment |
| Živci | životni poeni | HP |
| Etapa | Veče, Ponoć, Sabajle | Stage |
| Runda | jedna petlja: vučenje, priprema, kavge | Round |
| Kad zamahne | prozor kad je udarac objavljen, pre štete | Window.OnDeclare |
| Kad zvekne | prozor posle nanete štete | Window.AfterDamage |
| E, nećeš! | prozor odgovora na zamku u prepucavanju | Window.Counter |
| Krš | status: razbijeno staklo oko igrača | Status.Shards |
| Dert | status: šteta na početku kavge | Status.Dert |
| Ceh | status: zapisana primljena šteta za naplatu | Status.Tab |
| Dobacivanje | mala intervencija u tuđoj kavgi | Intervention |
| Izbačen | igrač bez živaca, dobacuje sa trotoara | Eliminated |
| Slobodna runda | runda bez kavge kod neparnog broja igrača | Bye |
| Na ivici | stanje igrača sa malo živaca | Underdog |
| Gazda astala | pobednik | Winner |

Imena arhetipova (Lomljava, Staklo, Kelner, Pevačica, Hrana) su **interna**. Igrači ih nikad ne vide kao kategorije. Na kartama se vide samo kroz ilustraciju i ikonicu predmeta.

---

## 3. Osnovni brojevi

Sve vrednosti su početne i menjaju se posle testiranja.

| Parametar | Vrednost |
|---|---|
| Broj igrača | 3–6 (preporučeno 4) |
| Početni živci | 35 |
| Početna ruka | 4 karte (2 udarca + 2 zamke) |
| Maksimum karata u ruci | 6 |
| Vučenje | 2 u prvoj rundi etape, 1 u ostalim rundama |
| Postavljene zamke | najviše 2 istovremeno |
| Šamar | 2 štete |
| Limit runde | Veče 4 · Ponoć 7 · Sabajle 10, pa +2 svake sledeće runde |
| Krš | najviše 3 |
| Dert | najviše 3 |
| Ceh | najviše onoliko koliki je limit runde trenutne etape |
| Dobacivanje | 1 po rundi (2 u slobodnoj rundi) |
| Na ivici | 12 živaca ili manje |
| Tajmer poteza | 20 sekundi |
| Težina vučenja za merak | ×1,5 po merak-u istog arhetipa, najviše ×2 |

**Garancija preživljavanja:** u najgorem slučaju igrač kroz prve dve etape primi 3 × 4 + 3 × 7 = 33 štete. Sa 35 živaca svako sigurno stigne do prve runde Sabajla.

**Procena trajanja:** sa 4 igrača su 2 kavge po rundi, oko 1 minut svaka, a partija ima 8–10 rundi. To je oko 20–25 minuta. Sa 6 igrača partija traje duže, pa je 6 maksimum.

---

## 4. Tok partije (game loop)

### Etape

| Etapa | Runde | Limit runde | Šta se dešava na početku |
|---|---|---|---|
| Veče | 1–3 | 4 | svako bira merak |
| Ponoć | 4–6 | 7 | svako bira merak |
| Sabajle | 7+ | 10, +2 svake runde | svako bira merak, a limit raste do kraja (sudden death) |

### Jedna runda

1. **Početak etape** (samo u prvoj rundi etape): svi istovremeno biraju 1 od 3 ponuđena meraka. Merakovi su javni.
2. **Vučenje** (svi istovremeno): pri svakom vučenju igrač bira iz kog špila vuče, udaraca ili zamki.
3. **Priprema** (svi istovremeno): svako postavlja zamke licem nadole, najviše 2 postavljene istovremeno. Postavljene zamke ostaju dok se ne aktiviraju.
4. **Uparivanje:** nasumični parovi. Izbegava se isti protivnik u dve uzastopne runde.
   - Kod neparnog broja igrača jedan ima **slobodnu rundu**: ne prima štetu iz kavge i ima 2 dobacivanja. Slobodne runde se rotiraju, pa niko ne dobija drugu dok svi nisu imali prvu.
5. **Kavge** (jedna po jedna): ostali gledaju i mogu da dobace.
6. **Kraj runde:** igrači sa 0 živaca su izbačeni. Statusi ostaju, uz svoje limite.

### Kraj partije

- Pobeđuje poslednji igrač sa više od 0 živaca, **Gazda astala**.
- Ostali se rangiraju po redosledu izbacivanja.
- Ako dva igrača ispadnu u istoj rundi, bolje mesto ima onaj ko je imao više živaca na početku te runde. Ako su i tu izjednačeni, dele mesto.

### Izbačeni igrači

Izbačeni igrač ostaje u partiji kao posmatrač "sa trotoara". Ne prima štetu, ali zadržava **1 dobacivanje po rundi**, pa niko ne sedi pasivno do kraja.

### Dobacivanje

- Svaki igrač koji nije u trenutnoj kavgi (uključujući izbačene) ima 1 dobacivanje po rundi.
- Dobacivanje se troši u bilo kojoj tuđoj kavgi, najviše jednom po kavgi.
- Bira se jedan efekat:
  - +1 šteta udarcu jedne strane,
  - -1 šteta udarcu jedne strane,
  - otkrij jednu postavljenu zamku jedne strane (svima).

### Na ivici

Igrač sa 12 ili manje živaca je **Na ivici**. Pored njegovog imena stoji ikonica, pa svi vide stanje.

- Njegovi udarci su +1.
- Njegov limit runde je manji za 2.
- U kavgi on udara prvi. Ako su oba igrača Na ivici ili nijedan nije, prvi udara onaj sa manje živaca, a kod jednakosti odlučuje nasumičan izbor.

---

## 5. Kavga i prepucavanje

### Tok kavge

1. **Početak kavge:** okida se Dert oba igrača.
2. **Prvi igrač zamahne:** bira jedan udarac iz ruke ili Šamar. Udarac se otkriva.
3. **Prozor "Kad zamahne":** zamke koje reaguju na objavu udarca. Sledi prepucavanje.
4. **Šteta se nanosi**, prema redosledu iz poglavlja 6.
5. **Prozor "Kad zvekne":** zamke koje reaguju na nanetu štetu. Sledi prepucavanje.
6. **Drugi igrač zamahne** i ponavljaju se koraci 3–5.
7. **Kraj kavge.** Neaktivirane zamke ostaju postavljene.

Svaki igrač udari **tačno jednom** po kavgi, Šamarom ili jednom kartom udarca.

### Ko može šta da aktivira

Svaka zamka navodi:
- **prozor:** Kad zamahne, Kad zvekne ili E, nećeš!,
- **na čiji udarac reaguje:** tvoj, na tebe ili bilo koji.

Aktivirati se mogu samo postavljene zamke, ne zamke iz ruke. Zamke koje reaguju na tvoj udarac služe kao pojačanja, a zamke koje reaguju na udarac na tebe služe kao odbrana.

### Prepucavanje

- Kad se zamka aktivira, druga strana može da odgovori zamkom iz prozora **E, nećeš!**. Na to se opet može odgovoriti.
- Prepucavanje se zatvara kad oba igrača kažu "pas".
- Rešava se **od poslednje karte ka prvoj** (LIFO, stek).
- Pošto su postavljene najviše 2 zamke po igraču, prepucavanje nikad nije duže od 4 karte.

### Primer kavge

> Mika (20 živaca) i Žika (28 živaca), etapa Ponoć, limit 7. Mika udara prvi jer ima manje živaca.
>
> Mika zamahne sa **Tanjir pa tanjir** (2 pogotka po 2 štete). Ima merak **Tradicija** (+1 po pogotku).
> Kad zamahne: Mika aktivira svoju **Okrnjen tanjir** (+1 po pogotku). Žika odgovara sa **Nesta struja** i poništava je. Mika pasuje.
> Prepucavanje se rešava unazad: Nesta struja poništava Okrnjen tanjir.
> Šteta: 2 × (2 + 1) = 6. Žika prima 6.
> Kad zvekne: Žika aktivira **Kriva tacna** (vraća svaki pogodak od 2 ili manje). Pogoci su bili po 3, pa nema efekta. Loš izbor tajminga.
>
> Žika zamahne sa **Flašom u glavu** (7, Rizičan 3). Mika nema odgovor. Mika prima 7, a Žika dobija 1 Krš.
>
> Kraj kavge: Mika ima 13 živaca, Žika 22, a Kriva tacna je potrošena.

### Lock i istovremenost

- **Kavga (pesimističko zaključavanje):** pravo akcije ima samo igrač na potezu ili igrač koji je na redu u prepucavanju. Ostali gledaju u realnom vremenu. Pas, kraj poteza ili istek tajmera predaju pravo sledećem.
- **Diskonekt:** potez se automatski završava kao pas, a pravo prelazi na sledećeg.
- **Istovremeni rad:** biranje meraka, vučenje, priprema i dobacivanje. Konflikte rešava server po redosledu prijema.

---

## 6. Računanje štete i limit runde

### Redosled (fiksan, ne menja se)

1. Broj pogodaka i osnovna šteta po pogotku.
2. Bonusi po pogotku.
3. Smanjenja po pogotku.
4. Bonusi na ukupnu štetu.
5. Smanjenja ukupne štete.
6. **Limit runde.**

### Limit runde

Limit je najveća ukupna šteta koju igrač može da primi u jednoj rundi, **iz bilo kog izvora**: kavga, Prskanje, Dert, preusmeravanje, vraćena šteta i kazna za Rizičan udarac. Šteta iznad limita se poništava.

Isti limit seče i jake kombinacije, pa nijedna sinergija ne može da "slomi" igru. Ako nešto ispadne prejako, podesi se broj na karti.

### Ključne reči udaraca

Ovo nisu vrste napada koje igrač bira. To su osobine koje dobija određeni udarac, zamka ili merak.

- **Višestruki (N):** udarac ima N pogodaka. Bonusi i smanjenja "po pogotku" važe za svaki.
- **Rizičan (X):** ako udarac bude otkazan, napadač prima X štete.
- **Probojan:** udarac ne može biti otkazan, samo smanjen.
- **Prskanje (X):** svi igrači osim napadača i protivnika primaju X štete.

### Šteta van kavge

Prskanje, preusmeravanje i nasumične mete mogu pogoditi igrače koji nisu u kavgi. Izbačeni igrači nikad ne primaju štetu. Ako nema validne mete (na primer, igraju samo dvojica), preusmeravanje ne važi i udarac pogađa prvobitnu metu.

### Lečenje

Lečenje ne može podići živce iznad maksimuma.

---

## 7. Statusi

| Status | Efekat | Max | Trajanje |
|---|---|---|---|
| **Krš** | Kad neko udari igrača sa Kršom, napadač posle štete prima 1 po komadu Krša. Okida se jednom po udarcu, ne po pogotku. | 3 | ostaje između rundi |
| **Dert** | Na početku svoje kavge igrač gubi 1 živac po Dertu, pa se uklanja 1 Dert. Dert nije udarac, pa ga zamke ne mogu vratiti. | 3 | ostaje dok ne opadne |
| **Ceh** | Svaka šteta koju igrač primi dodaje se na njegov Ceh. Ceh se troši kartom *Plaćaš ceh!*. | limit runde trenutne etape | ostaje dok se ne naplati |

Ceh se prikazuje kao traka koja se puni. Pošto max raste sa etapom (4, 7, 10), Ceh sam postaje jači kako noć odmiče.

---

## 8. Karte i vučenje

### Dva špila

- **Špil udaraca** i **špil zamki**. Svaki igrač ima svoju kopiju oba špila, istog sastava.
- Pri svakom vučenju igrač **bira iz kog špila vuče**. To je deo strategije.
- Šamar uvek postoji, pa igrač nikad nije zaglavljen bez udarca.

### Ponderisano vučenje

Svaka karta ima interni tag arhetipa. Karta čiji tag odgovara igračevim merakovima ima veću težinu pri vučenju: ×1,5 za jedan merak tog arhetipa, a najviše ×2. Efekat je mali, ali se sinergije pojavljuju češće. Igrači ovo ne vide kao pravilo.

### Veličina

| | MVP | Puna verzija |
|---|---|---|
| Jedinstvene karte | 26 (★) | 52 |
| Merakovi | 11 (★) | 19 |
| Špil udaraca (sa kopijama) | 21 | 24–28 |
| Špil zamki (sa kopijama) | 20 | 24–28 |

Neutralne karte čine otprilike 1/4 do 1/3 svakog špila.

---

## 9. Merakovi

- Biraju se na početku svake etape, ukupno 3 u partiji.
- Ponuda su 3 meraka iz 3 različite grupe (5 arhetipova + neutralni). Igrač uvek ima opciju koja kontrira ono što drugi imaju.
- **Merakovi su javni**, svi vide ko šta ima. **Zamke su skrivene.**
- Svaki merak menja tačno jedan pojam iz pravila (pogodak, Rizičan, Krš, Ceh, Dert, lečenje…). Zato su sinergije predvidive, a kontre vidljive.
- Jaki merakovi imaju cenu.

---

## 10. Arhetipovi (interno)

Arhetipovi postoje samo za dizajnere. Pomažu da karte imaju smisla zajedno, kao YGO dekovi, ali igrači nemaju setove: svi vuku iz istih nasumičnih špilova.

### Krug kontri

> **Lomljava** → jaka protiv → **Pevačice** → jaka protiv → **Stakla** → jako protiv → **Kelnera** → jak protiv → **Lomljave**
>
> **Hrana** je džoker van kruga.

- Lomljava ne zavisi od zamki, pa Pevačica nema šta da vidi ni da ukrade, a gubi trku u šteti.
- Pevačica vidi i krade Trubu, pa Staklo ostaje bez zaštite i Rizičan udarac pukne.
- Truba gasi zamke, pa Kelnerova Tacna ne može da se aktivira.
- Kriva tacna vraća svaki mali pogodak, pa Lomljava kažnjava samu sebe.
- Hrana je haos: menja mete, leči i prska. Slaba je protiv poništavanja (Nesta struja).

### Pregled

| Arhetip | Predmeti | Identitet | Mehanike | Slab protiv |
|---|---|---|---|---|
| Lomljava | tanjiri, piksle, posuđe, escajg | mnogo malih pogodaka, bonusi po pogotku | Višestruki | Kelner (Kriva tacna) |
| Staklo | flaše, čaše, krš | ogromni Rizični udarci, krš kao odbrana | Rizičan, Krš, zabrana zamki | Pevačica |
| Kelner | tacna, ceh, prosuto piće | vraća štetu, pamti i naplaćuje, prska ceo astal | vraćanje štete, Ceh, Prskanje | Staklo (Truba) |
| Pevačica | pesma, mikrofon, pare na čelo | zna sve zamke, krade ih, pesmom nanosi štetu kroz odbranu | Dert, otkrivanje, krađa | Lomljava |
| Hrana | sarma, kajmak, mezetluk | haos, promena meta, malo lečenja | nasumična meta, preusmeravanje, lečenje | poništavanje |

### Pravilo za nove karte

Svaka nova karta mora da:
1. pripada jednom arhetipu ili da bude neutralna,
2. ima bar jednu postojeću kartu koja je kontrira,
3. koristi samo pojmove iz pravila (prozori, ključne reči, statusi).

Ako karta prođe sva tri uslova, sinergije ostaju pod kontrolom i kad karata bude mnogo više.

---

## 11. Spisak karata

★ = MVP. Kopije za MVP špil su navedene uz ★ karte. Za ostale karte broj kopija je predlog za punu verziju.

Skraćenice prozora: **KZ** = Kad zamahne, **KZV** = Kad zvekne, **EN** = E, nećeš!

### Neutralne

**Udarci**

| | Karta | Efekat | Kopije |
|---|---|---|---|
| — | Šamar | 2 štete. Osnovni udarac, nije karta, uvek dostupan. | — |
| ★ | Stolicom | 5 štete | 3 |
| ★ | Ispod astala | 3 štete, Probojan | 2 |
| | Za brkove | 2 štete; uništi jednu nasumičnu protivnikovu postavljenu zamku | 1 |
| | Prevrći astal! | 4 štete; oba igrača gube sve postavljene zamke | 1 |
| | Iz zasede | 4 štete; +2 ako udaraš drugi u kavgi | 2 |

**Zamke**

| | Karta | Prozor | Efekat | Kopije |
|---|---|---|---|---|
| ★ | Iza šanka | KZ (na tebe) | smanji ukupnu štetu za 3 | 2 |
| ★ | Sagni se, more! | KZ (na tebe) | otkaži udarac | 1 |
| ★ | Nesta struja | EN | poništi zamku | 2 |
| | Drž'te me! | KZV (na tebe) | ako još nisi udario u ovoj kavgi, tvoj udarac je +3 | 2 |
| | Gazda reče dosta | EN | poništi zamku i vrati je vlasniku u ruku | 1 |

**Merakovi**

| | Merak | Efekat |
|---|---|---|
| ★ | Tvrda glava | tvoj limit runde -2, tvoji udarci -1 |
| | Imam vezu | tvoje zamke ne mogu biti ukradene ni otkrivene |
| | Brza ruka | kad vučeš, vuci 2 iz izabranog špila, zadrži 1, a drugu vrati na dno |
| | Ovde sam od '89. | +5 maksimalnih živaca (i odmah +5) |

### Lomljava

**Udarci**

| | Karta | Efekat | Kopije |
|---|---|---|---|
| ★ | Tanjir pa tanjir | Višestruki (2), 2 štete po pogotku | 2 |
| ★ | Piksla s pepelom | Višestruki (2): prvi pogodak 3, drugi (pepeo) 1 | 2 |
| | Mirazni servis | Višestruki (4), 1 šteta po pogotku | 1 |
| | Escajg | Višestruki (3), 1 šteta po pogotku | 2 |
| | Lom! | Višestruki (N), 1 šteta po pogotku; N = 1 + broj Višestrukih udaraca koje si ranije odigrao u partiji, max 5 | 1 |

**Zamke**

| | Karta | Prozor | Efekat | Kopije |
|---|---|---|---|---|
| ★ | Okrnjen tanjir | KZ (tvoj) | +1 štete po pogotku | 1 |
| ★ | Daj još jedan! | KZ (tvoj Višestruki) | +1 pogodak | 1 |
| | Opaaa! | KZV (tvoj, 3+ pogotka) | protivnik ne može da igra EN zamke do kraja kavge | 1 |
| | Poklopac od šerpe | KZ (na tebe) | smanji svaki pogodak za 1 | 1 |

**Merakovi**

| | Merak | Efekat |
|---|---|---|
| ★ | Tradicija | +1 štete po pogotku |
| ★ | Babin kredenac | Višestruki udarci imaju +1 pogodak |
| | Majstor za lom | +2 po pogotku, ali udarci sa jednim pogotkom imaju -2 |

**Ključna sinergija:** Tanjir pa tanjir + Tradicija + Okrnjen tanjir = 2 × (2+1+1) = 8 štete.

### Staklo

**Udarci**

| | Karta | Efekat | Kopije |
|---|---|---|---|
| ★ | Flašom u glavu | 7 štete, Rizičan (3); uvek dobijaš 1 Krš | 1 |
| ★ | Čašu o zid | 3 štete; dobijaš 1 Krš | 2 |
| | Razbijen grlić | 3 štete + 2 po tvom Kršu, Rizičan (3) | 1 |
| | Kristalna čaša | 5 štete, Rizičan (2); ako prođe, protivnik ne može da igra KZV zamke na ovaj udarac | 1 |

**Zamke**

| | Karta | Prozor | Efekat | Kopije |
|---|---|---|---|---|
| ★ | Truba | KZ (tvoj) | protivnik na ovaj udarac može da odgovori samo EN zamkom | 2 |
| ★ | Pazi gde gaziš | KZ (na tebe) | dobij 2 Krša (napadač ih oseti već posle ovog udarca) | 1 |
| | Pazi, staklo bre! | EN | poništi zamku i dobij 1 Krš | 1 |
| | Lupi čašom o astal | KZV (na tebe) | ako imaš 3+ Krša, napadač prima još 3, a tvoj Krš se briše | 1 |

**Merakovi**

| | Merak | Efekat |
|---|---|---|
| ★ | Ne puca | dok imaš 2+ Krša, tvoji Rizični udarci su Probojni |
| ★ | Flaša od kisele | Rizični udarci +3, ali je kazna za otkaz +2 |
| | Krš do kolena | na početku svake tvoje kavge dobij 1 Krš; tvoj max Krša je 5 |

**Ključna sinergija:** Truba + Flašom u glavu. Protivnik može samo da pokuša EN na Trubu. Ako nema EN zamku, prima punih 7.

### Kelner

**Udarci**

| | Karta | Efekat | Kopije |
|---|---|---|---|
| ★ | Plaćaš ceh! | šteta = tvoj Ceh; Ceh se briše | 1 |
| ★ | Prosuto piće | 2 štete, Prskanje (1) | 2 |
| | Tacnom u čelo | 3 štete; +3 ako si u ovoj rundi vratio štetu | 2 |
| | Tura za ceo astal | 0 štete protivniku, Prskanje (2), +2 Ceha | 1 |

**Zamke**

| | Karta | Prozor | Efekat | Kopije |
|---|---|---|---|---|
| ★ | Tacna | KZV (na tebe) | vrati napadaču polovinu primljene štete (zaokruženo naviše) | 2 |
| ★ | Kriva tacna | KZV (na tebe) | vrati napadaču štetu svakog pogotka od 2 ili manje | 1 |
| ★ | Na recku | KZV (na tebe) | Ceh raste za još onoliko koliko si upravo primio | 1 |
| | Nisam to poručio! | EN | zamka na koju odgovaraš vraća se vlasniku u ruku; dobij +2 Ceha | 1 |
| | Krpom preko astal | KZ (na tebe) | ukloni sav Krš sa svih igrača; smanji štetu za 1 | 1 |

**Merakovi**

| | Merak | Efekat |
|---|---|---|
| ★ | Tacna od srebro | vraćena šteta ne može biti smanjena ni otkazana |
| ★ | Šef sale | ne primaš Prskanje; tvoje Prskanje je +1 |
| | Nema popust | Plaćaš ceh! je Probojan i ignoriše smanjenja |

**Ključna sinergija:** Na recku + Plaćaš ceh!. Primiš 4, Ceh skoči na 8 (do max-a etape), a sledeće runde naplaćuješ.

### Pevačica

**Udarci**

| | Karta | Efekat | Kopije |
|---|---|---|---|
| ★ | Za tvoju dušu | 2 štete + 2 Derta | 2 |
| ★ | Pare na čelo | 2 štete; pogledaj sve protivnikove postavljene zamke | 2 |
| | Sevdah | šteta = 2 × Dert na protivniku | 1 |
| | Visoki ton | 3 štete; protivnik ne može da igra EN zamke na ovaj udarac | 1 |

**Zamke**

| | Karta | Prozor | Efekat | Kopije |
|---|---|---|---|---|
| ★ | Naručena pesma | KZ (na tebe) | ukradi jednu protivnikovu postavljenu zamku (biraš naslepo) i postavi je kao svoju | 1 |
| ★ | Ona zna sve | EN | poništi zamku; njen vlasnik dobija 1 Dert | 1 |
| | Refren (Ajde svi!) | KZV (tvoj) | ako protivnik ima Dert, dodaj još 1 | 2 |
| | Daj mu mikrofon | KZ (na tebe) | napadač dobija 2 Derta | 1 |

**Merakovi**

| | Merak | Efekat |
|---|---|---|
| ★ | Zna ceo repertoar | na početku kavge vidiš sve protivnikove postavljene zamke |
| ★ | Dubok dert | Dert koji ti naneseš ide do 5 i ne opada |
| | Bis! | kad tvoj Dert nanese štetu, tvoj sledeći udarac je +1 |

**Ključna sinergija:** Za tvoju dušu + Refren = 3 Derta, pa Sevdah u sledećoj kavgi nanosi 6.

### Hrana

**Udarci**

| | Karta | Efekat | Kopije |
|---|---|---|---|
| ★ | Leti sarma | 3 štete nasumičnom igraču osim tebe; može pogoditi i nekog ko nije u kavgi | 2 |
| | Prase sa ražanj | 4 štete, Prskanje (1) | 1 |
| | Ljut ajvar u oči | 2 štete; sledeća protivnikova zamka dobija nasumičnu metu | 1 |
| | Leskovačka | 3 štete; vrati 1 živac | 2 |

**Zamke**

| | Karta | Prozor | Efekat | Kopije |
|---|---|---|---|---|
| ★ | Kajmak na pod | KZ (na tebe) | udarac pogađa nasumičnog igrača koji nije u kavgi (izbačeni se ne računaju) | 1 |
| ★ | Ovo nije moje! | EN | zamka na koju odgovaraš menja metu (vlasnik ↔ protivnik) | 1 |
| ★ | Mezetluk | KZV (na tebe) | vrati 2 živca | 2 |
| | Čalabrcno sam | KZ (na tebe) | smanji štetu za 2; kod Višestrukog udarca otkaži poslednji pogodak | 1 |

**Merakovi**

| | Merak | Efekat |
|---|---|---|
| ★ | Pun astal | šteta koju preusmeriš je +2 |
| ★ | Kuvar | svako tvoje lečenje je +1 |
| | Mućkalica | kad aktiviraš zamku koja leči ili menja metu, svi ostali igrači primaju 1 štetu |

### Sastav MVP špilova

- **Špil udaraca (21):** Stolicom 3, Ispod astala 2, Tanjir pa tanjir 2, Piksla s pepelom 2, Flašom u glavu 1, Čašu o zid 2, Plaćaš ceh! 1, Prosuto piće 2, Za tvoju dušu 2, Pare na čelo 2, Leti sarma 2.
- **Špil zamki (20):** Iza šanka 2, Sagni se more! 1, Nesta struja 2, Okrnjen tanjir 1, Daj još jedan! 1, Truba 2, Pazi gde gaziš 1, Tacna 2, Kriva tacna 1, Na recku 1, Naručena pesma 1, Ona zna sve 1, Kajmak na pod 1, Ovo nije moje! 1, Mezetluk 2.
- **Merakovi (11):** Tvrda glava, Tradicija, Babin kredenac, Ne puca, Flaša od kisele, Tacna od srebro, Šef sale, Zna ceo repertoar, Dubok dert, Pun astal, Kuvar.

---

## 12. Ton, imena i flavor tekst

### Pravilo za jezik

- **Imena karata:** pretežno standardni jezik, sa jednim kafanskim ili južnjačkim detaljem (astal, ceh, dert, merak, mezetluk).
- **Flavor tekst** (kurzivna rečenica na dnu karte): tu ide pun jug (*bre*, *more*, *nesta*, *kvo*, bez padeža).
- **Tekst pravila je uvek standardni jezik**, da svako razume šta karta radi.

### Šta izbegavamo

Prave pevače i poznate ličnosti (imena i likove), nacionalne i političke simbole, etničke šale i pesme koje nose takav naboj. Humor je slapstick kao u crtanom filmu: leti tanjir, sarma pljusne, nema krvi.

### Primeri flavor teksta

- *Nesta struja:* „Kvo bi sad? Ko ugasi?"
- *Flašom u glavu:* „Pun je bio, ama nema veze."
- *Na recku:* „Ne brini, sve se zapisuje."
- *Kajmak na pod:* „Ko ga baci, bre? Ćutni, gazi pažljivo."
- *Sagni se, more!:* „Nemoj posle da kažeš da ti nesam rekao."
- *Leskovačka:* „Jedi dok je toplo, posle ćemo se bijemo."
- *Refren (Ajde svi!):* „Ajde svi, da se čuje do Vranje!"

### Vizuelni stil

- Igra se na kafanskom astalu: kariran stolnjak, piksla, čaše, harmonika na zidu, kalendar.
- **Fotografisani pravi predmeti** (piksla, tanjir, flaša, tacna, stolica), isečeni i provučeni kroz isti filter: niža rezolucija, dithering, zrno, malo boje.
- Okviri karata i UI iz besplatnih CC0 paketa (npr. Kenney.nl), sa prilagođenim bojama.
- Prostorija iz generičkog paketa za krčmu, uz par kafanskih detalja.
- Sve je 2D, sa par jednostavnih animacija.

---

## 13. Okvirna arhitektura projekta

Ovo je pregled radi orijentacije. Detaljna arhitektura ide u arhitekturni dokument (faza 1).

### Komponente

| Komponenta | Tehnologija | Uloga |
|---|---|---|
| Klijent | Unity 6 LTS, C# | prikaz, ulaz, animacije; MVP obrazac (prezenter drži stanje, MonoBehaviour je samo view) |
| Game server | ASP.NET Core | autoritativna logika igre: lobiji, mečevi, kavge, validacija poteza |
| Real-time komunikacija | SignalR | klijent ↔ server, jedna SignalR grupa po meču |
| Message broker | RabbitMQ | server objavljuje događaje meča (pub/sub) |
| Persistence servis | .NET worker, EF Core + Npgsql | prima događaje iz RabbitMQ-a i upisuje ih u bazu |
| Baza | PostgreSQL | korisnici, mečevi, potezi, karte, merakovi; jsonb za fleksibilne parametre efekata |
| Deljena biblioteka | .NET Standard 2.1 | domenski model, pravila i poruke (DTO); koriste je i Unity i server |

Server čita stanje meča iz baze preko Repository sloja (na primer za nastavak posle pada), a upisuje ga asinhrono preko RabbitMQ-a i persistence servisa.

### Pravila arhitekture

- **Server je autoritativan.** Klijent samo predlaže poteze, a server ih validira i rešava.
- **Domen je van Unity-ja.** Pravila igre i obrasci žive u čistom C#-u u deljenoj biblioteci. Mogu se testirati bez Unity-ja i bez mreže.
- **Deljena biblioteka ne sadrži EF Core entitete.** Business model i entity model su odvojeni, a mapira ih Data Mapper u persistence sloju (zahtev faze 2).
- **Sadržaj je u podacima.** Karte, merakovi, imena i flavor tekst se učitavaju iz baze ili JSON-a. Kod koristi neutralne engleske nazive (`AttackCard`, `TrapCard`, `Augment`, `Duel`), pa se tema može promeniti bez izmene koda.

### Alati

| Alat | Za šta |
|---|---|
| NuGetForUnity | uvoz SignalR klijenta i ostalih paketa u Unity |
| Newtonsoft.Json | serijalizacija poruka na obe strane (polimorfni efekti) |
| Docker Compose | Postgres i RabbitMQ lokalno, isto okruženje za sve |
| xUnit | testovi domenske logike |
| Git + Git LFS | verzionisanje; LFS za slike i zvuk; dogovor ko radi u kojoj sceni |
| Visual Paradigm | UML dijagrami |

### Arhitekturni obrasci

Klijent–server, slojevita arhitektura na serveru, publish–subscribe (RabbitMQ i SignalR grupe), Repository / Data Mapper, MVP na klijentu i event-driven tok (potezi kao događaji).

### Projektni obrasci u domenu

| Obrazac | Gde |
|---|---|
| State | etape, faze runde, prozori kavge; izvor ograničenja "šta je dozvoljeno sada" |
| Decorator | merakovi nad igračem, udarcima i zamkama |
| Strategy | ponderisano vučenje (`DrawStrategy`), biranje mete (nasumično, preusmereno) |
| Observer | zamke i statusi koji slušaju događaje kavge |
| Command | svaka akcija u prepucavanju je objekat; stek se rešava unazad; isti objekti idu u log, RabbitMQ i bazu (replay) |
| Chain of Responsibility | pipeline računanja štete (6 koraka), u koji merakovi ubacuju svoje korake |
| Factory Method / Abstract Factory | kreiranje karata i meraka iz podataka |

### Mapiranje na zahteve projekta

| Zahtev | Kako je pokriven |
|---|---|
| 1. Perzistencija preko ORM-a | EF Core + PostgreSQL; potezi, mečevi, karte, merakovi |
| 2. Istovremeni rad | lock u kavgi i prepucavanju (pesimistički), istovremeni rad u biranju meraka, pripremi i dobacivanju |
| 3. Message passing / broker | RabbitMQ za događaje + persistence modul; SignalR za klijente |
| 4. Više dokumenata | više mečeva paralelno, svaki sa svojom grupom igrača |
| 5. Vizuelizacija po ulozi | svoja ruka vidljiva, tuđe zamke licem nadole, prikaz za izbačene igrače |
| 6. Ograničenja po stanju | prozori, etape, limit runde, zabrane (Truba, Visoki ton, Opaaa!) |
| 7. Projektni obrasci | tabela iznad |

---

## 14. Dodatne ideje (za kasnije)

> Ovo nije deo plana. Ideje za slučaj da ostane vremena.

- **Replay partije** iz loga poteza (Command objekti su već tu).
- **Istorija mečeva i statistika:** najigranije karte i merakovi, procenat pobeda. Korisno i za balans.
- **Tutorial kavga** protiv skriptovanog protivnika.
- **Bot** za popunjavanje mesta za astalom.
- **Specijalne runde ili događaji**, na primer "Slava u kafani" sa posebnim pravilom za jednu rundu.
- **Kozmetika:** različiti astali, stolnjaci, kafane.
- **Brze fraze za dobacivanje** (unapred spremljene južnjačke dobacivačke rečenice).
- **Zvuk:** trubači kad se aktivira Truba, lom stakla, harmonika u pozadini.

---

## 15. Odbačeni koncepti

> Zabeleženo da se ne vraćamo na iste rasprave.

| Koncept | Zašto je odbačen | Zamena |
|---|---|---|
| Globalni augment | dodaje kompleksnost; odloženo, ne zauvek | nema za sada |
| Istovremene kavge | gubi se party osećaj i komplikuje UI | sekvencijalne kavge |
| Ghost protivnik kod neparnog broja | traži AI | slobodna runda |
| Energija i više poteza po kavgi | predugo i previše računanja | jedan udarac po igraču |
| Posebne karte odbrane / oklop | zamke već pokrivaju odbranu | zamke KZ (na tebe) |
| Veća šansa za udarac posle izvučene zamke | skriveno i teško za objasniti | biranje špila + Šamar |
| Setovi / dekovi po arhetipu | igrači ne biraju dekove | isti špilovi + ponderisano vučenje |
| Limit po kavgi + poseban limit van kavge | dva pravila za isto | jedinstveni limit runde |
| Logaritamski rast Ceha | limit ga već kontroliše | max Ceha = limit runde |
| Tema cirkus | nije legla | srpska kafana |
| Tema srednji vek | dosadna | srpska kafana |

---

## 16. Otvorena pitanja

1. Da li je Pevačica previše kompleksna (Dert, krađa i otkrivanje zajedno)? Ako jeste, zadržati samo Dert ili samo krađu.
2. Da li nasumične mete kod Hrane previše frustriraju? Proveriti na testu.
3. Brojevi: 35 živaca, limiti 4/7/10, Na ivici na 12. Sve treba proveriti papirnim testom.
4. Koliko traje kavga u praksi i da li je tajmer od 20 sekundi dovoljan?
5. Da li SignalR prihvatljiv za komunikaciju klijent–server? Proveriti sa asistentom.
6. Da li je C# stek prihvaćen umesto Jave sa vežbi? Proveriti sa asistentom.

**Sledeći korak:** papirna verzija MVP karata i nekoliko partija sa 3–4 igrača pre prve linije koda.