# Daydream 2.0 — Tasarım Belgesi

Taslak 1 · 7 Aralık 2026

## 1. Tek cümle

Patlamak üzere olan bir gemide her sabah aynı yatakta uyanırsın; her denemede "ya şunu yaparsam?" sorusunun cevabı bir son, her son da geminin bir köşesini kalıcı olarak değiştirir.

## 2. 1.0'dan ne öğrendik

| 1.0'da | Sonuç |
|---|---|
| 9 sonun 7'si "X eşyasını Y yerinde kullan" | İpucu çözümü veriyor, keşif yok |
| Bir son bulunca dünya aynı kalıyor | İkinci tur birincinin tekrarı |
| Son = ayrı bir metin ekranı | Espriyi oyuncu görmüyor, okuyor |
| Tur sonunda sahne yeniden yükleniyor, menüye dönülüyor | Tekrar denemek 10+ saniye |
| Tek doğru yol: kart al, kapı aç | Eşyalar arasında seçim yok |

Çare tek tek daha çok son eklemek değil; sonları **kurallardan** üretmek.

## 3. Tasarım ilkeleri

1. **Her tetikleyici bağlama göre farklı son verir.** Warp pedi tek başına "Wrong Warp", bombayla "Extinct", sandviçle "New Pet". Eşya sayısı × tetikleyici sayısı = son sayısı. Bu, içeriğin çoğalma motoru.
2. **Ölmek bir sondur.** Düşmek, uzaya açılmak, bombayı tutmak, geç kalmak. Oyuncu "aptalca" bir şey denediğinde cezalandırılmaz, ödüllendirilir.
3. **Gemi rüyaları hatırlar.** Sonların yaklaşık yarısı dünyayı kalıcı değiştirir: bir kapak açık kalır, dolaba bir giysi konur, bir NPC yeni bir şey söyler. İlerleme hissi buradan gelir.
4. **Yatağa dönüş 2 saniye.** Son kartı çıkar, tuşa basılır, karartma, yataktasın. Sahne yüklenmez.
5. **Taşımak bedel ister.** Ağır eşya zıplamayı kısar. Neyi alıp neyi bırakacağın bir bulmaca.
6. **Harita küçük ve sıkışık.** Görünen ama ulaşılamayan yerler merak uyandırır; kestirmeler sonradan açılır.
7. **1.0'ın tonu korunur:** saçma mürettebat, kibirli ama beceriksiz kahraman, Petro'nun esrarı.

## 4. Oyun döngüsü

```
Uyan (yatak) → 30–90 sn keşif → SON
  → son kartı (resim + ad + 1 satır) → "ne değişti?" satırı
  → tuş / 3 sn → karartma → yatak
```

- **Geri sayım:** her tur 5:00'da başlar, 0:00'da gemi patlar ("Time's Up"). İlk turlarda HUD'da süre görünmez; "Time's Up"ı bir kez yaşayınca HUD'a sayaç gelir. Son dakikada alarm ışıkları hızlanır. Turlar kısa olduğu için nadiren baskı yapar, ama "hiçbir şey yapma" sonunu doğal kılar.
- **Vitrin:** mevcut Endings sahnesi kalır. Bulunan her kartın altına "Bu son ne değiştirdi" satırı eklenir. Pause menüsünden de açılır.
- **Yatak odası = kupa duvarı:** her 5 sonda odaya küçük bir dekor gelir (raftaki kitap, duvardaki çerçeve). Rüya büyüdükçe oda doluyor.

## 5. Sistemler

### 5.1 Son çözücü (Ending Resolver)

Her tetikleyici nesnede sabit bir son yerine bir **kural tablosu** olur:

```
WarpPad:
  bomb in inventory      → Extinct
  sandwich in inventory  → New Pet
  else                   → Wrong Warp

Airlock:
  wearing spacesuit      → Spacewalk
  else                   → Emergency Door

RedButton:
  captain awake + petro following → Everyone Lives
  wearing captain's hat           → Promotion
  elapsed < 60 s                  → Early Bird
  else                            → All Hero!
```

Kurallar yukarıdan aşağı okunur, ilk eşleşen kazanır. Bağlam: envanter, giyilen eşya, NPC durumları (kaptan uyanık mı), Petro takip ediyor mu, geçen süre, kalıcı bayraklar.

### 5.2 Kalıcı dünya (bayraklar)

Her sonun bir `Unlocks` listesi var. Tur başında sahne bu bayraklara göre kurulur:

| Son | Kalıcı değişim |
|---|---|
| Five More Minutes | Komodinde çalar saat belirir (eşya) |
| Emergency Door | Hava kilidi dolabına uzay giysisi konur |
| Slimy Situation | Kapak açık kalır: hangar ↔ atık odası kestirmesi |
| Special Delivery | Atık odasının duvarı delinir: mutfak ↔ atık odası kestirmesi |
| Herhangi bir warp sonu | Warp astronotu ikinci hedef verir: gözlem güvertesi |
| Time's Up | HUD'a geri sayım gelir |
| Her 5 son | Hekim yeni bir "rüya" repliği söyler, odaya dekor gelir |

Kural: bayrak açmayan sonlar bile en az bir NPC repliği değiştirir. Hiçbir son boşa gitmez.

### 5.3 Ağırlık

- Eşyalar **hafif** (kartlar, saat, şapka) ya da **ağır** (bomba, uzay giysisi, sandviç tepsisi).
- Zıplama: 0 ağır eşya = 3 karo, 1 ağır = 2 karo, 2 ağır = 1 karo. Haritadaki çıkıntılar bu üç yüksekliğe göre yerleştirilir.
- **Bırakma tuşu:** Q / gamepad Y. Eşya yere düşer, aynı turda tekrar alınabilir. Bu, "bombayı burada bırakıp şapkayı alayım" türünden planlamayı açar.
- Giyilebilir eşyalar (uzay giysisi, şapka) envanterde değil karakterin üstünde görünür. Giysi giyilince ağırlığı düşer ama koşu hızı azalır.

### 5.4 Petro

Petro sandviç verilince seni takip eder (basit takip: 2 karo geride, zıplamanı taklit eder). Takip ederken bazı kapılardan geçemez (hava kilidi) ve kapsüle sığar. Sandviçi Petro'ya mı, dinozora mı, kendine mi vereceğin üç farklı sona gider; bu, tek bir eşyanın tasarım ilkesi 1'i nasıl taşıdığının örneği.

### 5.5 Hızlı yeniden başlama

- Sahne yüklenmez. `Run.Reset()`: oyuncu yatağa, envanter boş, kapılar kapalı, NPC'ler başlangıç durumunda, kalıcı bayraklar uygulanır.
- Son kartı bir overlay; mevcut `EndingPage` paneli bunun temeli. Stinger ve ses aynen kalır.
- Hedef: son göründükten sonra 2 saniyede kontrol oyuncuda.

### 5.6 Kayıt

PlayerPrefs bayrakları yerine tek bir JSON kayıt dosyası: bulunan sonlar, açık bayraklar, tur sayısı, en iyi süre. WebGL'de `persistentDataPath` + `JS_FileSystem_Sync`. Vitrin ve kupa duvarı buradan okur.

## 6. Harita

Üç güverte, 11 oda. 1.0 haritasının ayak izi (~160 birim genişlik) korunur, odalar sıklaşır.

```
Güverte 3   [Hava kilidi]—[Köprü: sayaç, kırmızı/mavi düğme]—[Kapsül]   [Gözlem güvertesi]
                 |              |                                            (çatı yolu / warp 2)
Güverte 2   [Revir]—[Biyo-oda]—[Hangar: krank, kutular, kapak↑]
                                    |
Güverte 1   [Kamara: yatak, warp]—[Koridor]—[Mutfak]—[Depo: kaptan uyuyor]
                                    |             \
                                 [Atık odası: balçık, şapka] (kapak ↓ / duvar deliği)
```

Kilitler: kırmızı kart hangar→köprü, mavi kart depo, yeşil kart biyo-oda (tüketilir), kaptan kartı kapsül. Kestirmeler §5.2'deki bayraklarla açılır.

Her oda tek ekranda sığmalı ya da en fazla 1.5 ekran olmalı; kamera ancak odalar arasında kayar.

## 7. Eşyalar

| Eşya | Nerede | Ağırlık | Kullanımlar |
|---|---|---|---|
| Kırmızı kart | Hangar | hafif | Köprü kapısı; biyo-odayı zorlamak |
| Mavi kart | Revir rafı | hafif | Depo |
| Yeşil kart | Hekim verir | hafif | Biyo-oda |
| Kaptan kartı | Uyuyan kaptanın cebi | hafif | Kapsül |
| Bomba | Hangar dolabı | ağır, 45 sn fitil | Sayaç, atık kanalı, kapsül, warp |
| Sandviç | Mutfak | ağır | Petro, dinozor, numune, kendin |
| Uzay giysisi | Hava kilidi dolabı (bayrakla) | ağır, giyilir | Hava kilidi |
| Çalar saat | Komodin (bayrakla) | hafif | Kaptanı uyandırmak |
| Kaptan şapkası | Atık odası rafı | hafif, giyilir | Düğme, hekim |

## 8. Son listesi (30)

★ = 1.0'dan gelen, artık kural tablosunun varsayılan dalı. **K** = kalıcı değişim açar.

**Yatak ve zaman**
1. Five More Minutes — 20 sn yataktan çıkma. **K**
2. Time's Up — sayaç 0:00. **K**
3. Early Bird — 60 sn altında All Hero.

**Kazalar**
4. ★ Emergency Door — hava kilidini giysisiz aç. **K**
5. Spacewalk — giysiyle aç; dışarıda süzülürken gemi arkanda patlar.
6. ★ Slimy Situation — kapaktan atık odasına düş. **K**
7. Gravity Still Works — hangar çatısından yere düş.
8. Hot Potato — bombayı 45 sn tut.
9. Compact Edition — atık kanalında sıkıştırıcıya bas.

**Bomba**
10. ★ Fastest Way Possible — bombayı sayaca at.
11. Special Delivery — bombayı atık kanalına at. **K**
12. Fireworks — bombayı kapsüle koy, acil fırlatma.
13. Extinct — bombayla warp.

**Warp**
14. ★ Wrong Warp — boş elle warp; dinozor. **K**
15. New Pet — sandviçle warp; dinozor evcilleşir.
16. Front Row Seat — gözlem güvertesindeki koltuğa otur, patlamayı izle.

**Biyo-oda ve revir**
17. ★ Endangered Species — yeşil kartla aç.
18. Feeding Time — kırmızı kartla zorla; numune seni yer.
19. Dinner Guest — besleme deliğinden sandviç ver; numune seninle kaçar.
20. Doctor's Orders — hekime kaptanın yerini söyle; seni kaptan ilan eder.

**Kaptan**
21. ★ Selfish One — uyuyan kaptanın kartıyla kapsüle bin.
22. Wake-Up Call — çalar saatle uyandır; köprüye koşar, düğmeye o basar, şan onun.
23. Promotion — şapkayla düğmeye bas; mürettebat selam durur.
24. Lost and Found — şapkayı uyuyan kaptana geri koy; uyanır, sana terfi verir, gemiyi unutur.

**Köprü**
25. ★ All Hero! — kırmızı düğme.
26. ★ Look At Me, I Am The Captain Now! — sayacı yumrukla.
27. Oops — mavi düğme: mürettebatı fırlatır, sen kalırsın.

**Petro ve mutfak**
28. ★ My Friend Petro.
29. Road Trip — sandviçle Petro'yu al, kaptan kartıyla birlikte kapsüle bin.
30. Food Coma — sandviçi mutfakta kendin ye.

**Büyük son**
31. Everyone Lives — kaptan uyanık (saat), Petro takipte (sandviç), kırmızı düğme. Saat için önce Five More Minutes gerekir: turlar arası ilerlemenin doruğu.

(31 oldu; "Food Coma" ya da "Lost and Found" kesilebilir, ya da 30 hedefi 31 olur.)

## 9. Sanat ihtiyacı (Yaren)

- Yeni odalar: mutfak, depo, gözlem güvertesi, genişleyen köprü (iki düğme).
- Eşyalar: sandviç, uzay giysisi, çalar saat, kaptan şapkası. Giyilmiş hâller için oyuncu sprite varyantı (giysi, şapka).
- Karakterler: kaptan (uyuyan + koşan), numune, dinozor (1.0'da yalnızca metinde var), Petro yürüyüş animasyonu.
- 22 yeni son resmi. 1.0'daki boyut ve stil; her resim tek bir espriyi göstermeli, metin onu tekrar etmemeli.
- Kupa duvarı için 6 küçük dekor.
- Ölçek 32 PPU, karakter 24 px şablonu korunur.

## 10. Teknik plan (Furkan)

Mevcut kod yeniden yazılmaz, genişletilir:

| Var olan | 2.0'da |
|---|---|
| `EndingTriggerer` (tek son) | `EndingTrigger` + `EndingRule[]` listesi; `EndingResolver` bağlamı toplar |
| `EndingsScriptableObject.IsGathered` (PlayerPrefs) | `SaveData` JSON; SO'ya `Unlocks`, `ChangeText` alanları |
| `InventoryManager` sözlüğü | Aynı; `Weight` ve `Drop()` eklenir, `Equipped` alanı |
| `UseItemInteraction` | Aynı; tetikleyici olarak `EndingTrigger`a bağlanabilir |
| `EndingManager` ayrı sahne yükler | Overlay + `Run.Reset()` |
| `PlayerMovement.JumpForce` | Ağırlığa göre çarpan |
| `DialogScriptableObject` | Bayrağa göre satır seçimi (`[flag] satır` biçimi) |
| `SceneFader` | Tur içi karartma için aynen |

Yeni: `Run` (tur durumu), `WorldFlags`, `Countdown`, `Follower` (Petro), `Wearable`.

## 11. Prototip: "Eğlenceli mi?" testi

Önce tüm oyunu değil, çekirdeği yapıp oynarız. Mevcut sahnede, yer tutucu sprite'larla, hedef 2 hafta.

Kapsam:
- Yeniden yükleme olmadan tur başlatma ve son overlay'i.
- Resolver: 3 tetikleyici (warp, hava kilidi, kırmızı düğme) × 2 eşya (bomba, sandviç) = 7 son.
- Ağırlık: bomba ağır, bir çıkıntı 0 ağırlık ister.
- Bir kalıcı değişim: Slimy Situation sonrası kapak açık kalır.
- Geri sayım + Time's Up + Five More Minutes.

Başarı ölçütü: 3 dış test oyuncusu. Ortalama tur süresi < 90 sn; oyuncular kendiliğinden "bombayla warp olsam ne olur?" diye soruyor mu; ilk 10 dakikada kaç son buluyorlar (hedef 5+).

Bu test geçmezse 2.0'a devam etmeyiz; ne öğrendiysek yazarız.

## 12. Üretim planı

| Aşama | Süre | Çıktı |
|---|---|---|
| 0. Prototip | 2 hafta | §11 |
| 1. Sistemler | 3 hafta | Resolver, kayıt, ağırlık, sayaç, Petro takibi, giyilebilirler |
| 2. Harita ve eşyalar | 3 hafta | 11 oda, 9 eşya, kilitler, kestirmeler |
| 3. Sonlar | 4 hafta | 5'erli paketler; her paket oynanarak kapatılır |
| 4. Cila | 2 hafta | Vitrin, kupa duvarı, müzik varyasyonları, itch/GitHub sürümü |

Toplam ~14 hafta, üç kişi yarı zamanlı. Jam oyunu bir hafta sonuydu; bu, küçük ama gerçek bir oyun.

## 13. Takımla konuşulacak açık sorular

1. 1.0 itch'te kalacak mı, yoksa 2.0 aynı sayfayı mı güncelleyecek? (Önerim: aynı sayfa, 1.0 "jam sürümü" olarak indirilebilir kalır.)
2. Geri sayım fikri hoşa gidiyor mu? Kesilirse Time's Up, Early Bird ve Five More Minutes'ın süresi başka bir kurala bağlanır.
3. Sandviçin üç kullanımı tasarımın örneği. Her eşyanın en az iki kullanımı olsun kuralını kabul ediyor muyuz?
4. Petro'nun ne olduğu açıklansın mı? (Önerim: hayır. Road Trip'te bile.)
5. Hedef platform: tarayıcı + Windows aynı kalır; Steam düşünülürse başarımlar = sonlar.
