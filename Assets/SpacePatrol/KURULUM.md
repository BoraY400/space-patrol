# Space Patrol: kurulum

## En kısa yol

1. Unity'de oynatma kapalıyken üst menüden **Space Patrol > 3D Sahneyi Kur** seç.
2. İki sahne kurulur: `MainMenu` ve `SpacePatrol3D`. Play'e bas, oyun ana menüden açılır.

Bu menü aşağıdaki bütün bağlantıları kendisi yapar. Sahnede elle yaptığın değişikliklerin üzerine yazar. Kendi düzenini korumak istiyorsan menüyü kullanma, aşağıdaki tabloları izle.

## Scriptler

| Script | Görevi |
|---|---|
| `GameManager` | Durum makinesi, kararlar, olaylar |
| `StateMachine` | İzinli geçişleri tutan genel durum makinesi |
| `ShiftManager` | Vardiya, sıra, karar kaydı, istatistik |
| `LifeSystem` | Can, üst sınır, vardiya ödülü |
| `SuspectData` | Kimlik, geldiği yer, iş, risk, gizli tür |
| `SuspectController` | Şüphelinin yürüyüşü, yüzü, muayene hareketleri |
| `SecurityGuardController` | Hazmat görevlinin kapı, yönlendirme, koşma, tutma hareketleri |
| `EscortDirector` | İçeri getirme, içeri alma ve yakalama sahneleri |
| `InspectionDirector` | Muayene ve kamera yakınlaşması |
| `CameraRig` | Kadraj, `FocusOn` ve `Release` |
| `TabletController` | Tabletin kalkıp inmesi, ekran dokusu |
| `TabletUIController` | Tabletin içindeki sayfalar |
| `DeskButton`, `DeskInteractor` | Masadaki tuşlar ve fare |
| `MainMenuController` | Başlat, Nasıl oynanır, Ayarlar, Çıkış |
| `SceneLoader` | Karartarak sahne geçişi, geçişte `Time.timeScale` = 1 |
| `GameSession` | Ses, tam ekran ayarı, kalıntı verilerin sıfırlanması |
| `HardwareCursor`, `CustomCursor` | Özel imlecin iki yöntemi |
| `GameOverManager` | Oyun sonu, Tekrar dene, Ana menüye dön |
| `HudUI`, `BriefingUI`, `ShiftSummaryUI` | Üst çubuk, vardiya bilgisi, özet paneli |
| `StageDirector` | Şüpheliyi oluşturma, ışık, alarm, sabotaj |

## Durum akışı

`Briefing > WaitingForNext > EscortEnter > Inspection > ApprovedExit / AlienCaptured > WaitingForNext > ... > NextShift > Briefing`

Can biterse ya da son vardiya biterse `GameOver` gelir. `GameManager` olayları: `StateChanged`, `CaseChanged`, `SuspectSpoke`, `AlienRevealed`, `Decided`, `ShiftFinished`. `LifeSystem` olayı: `Changed`.

## Animator parametreleri

**Şüpheli** (`Stage/Animators/Men`, `Women`)

| Parametre | Tür |
|---|---|
| `Walking`, `Talking`, `Nervous`, `Laughing`, `Captured` | Bool |
| `Pace` | Float, varsayılan 1 |
| `ShowTeeth`, `ShowNails`, `ShowHair`, `ShowTongue`, `ShowPrints` | Trigger |

**Hazmat görevli** (`Stage/Animators/Guard`)

| Parametre | Tür |
|---|---|
| `Walking`, `Running`, `Grabbing`, `LeftSide` | Bool |
| `Pace` | Float, varsayılan 1 |
| `OpenDoor`, `Wave` | Trigger |

İkisinde de `Arms` adlı ikinci bir katman var. Bu katman `UpperBody` maskesini kullanır ve IK Pass açıktır. İlk katmanda da IK Pass açık olmalı.

## Inspector bağlantıları

**Space Patrol > GameManager**

| Alan | Bağlanacak nesne |
|---|---|
| Shifts, Lives | Aynı nesnedeki `ShiftManager` ve `LifeSystem` |
| Stage, Escort, Inspection | `Sahne` nesnesi |
| Tablet | `Tablet Kontrol` |
| Approve Button, Alarm Button | `ButtonApprove`, `ButtonAlarm` |

**Sahne > EscortDirector**

| Alan | Bağlanacak nesne |
|---|---|
| Door | `Kapi` |
| Spawn Point | `Dogma Noktasi` |
| Threshold Point | `Kapi Esigi` |
| Stand Point | `Durma Noktasi` |
| Exit Point | `Cikis Noktasi` |
| Look Target | `Masa Kamerasi` |
| Door Guard | `Hazmat - Kapi Gorevlisi` |
| Left Guard, Right Guard | `Hazmat - Ekip 1`, `Hazmat - Ekip 2` |

**Hazmat görevliler > SecurityGuardController**

| Alan | Bağlanacak nesne |
|---|---|
| Post | Görevlinin beklediği nokta (`Kapi Gorevlisi Yeri`, `Ekip 1 Yeri`, `Ekip 2 Yeri`) |
| Door Pad | `Kapi Paneli` |

**Sahne > StageDirector:** `Women` ve `Men` listelerine `Stage/Prefabs` içindeki `F01–F06` ve `M01–M06` prefabları gelir.

**Tablet Kontrol > TabletController:** Dock `Tablet Yuvasi`, Rig `Kamera`, Screen `TabletScreen`.

**ButtonApprove ve ButtonAlarm > DeskButton:** Cap tuşun kendisi, Label Point `... Yazisi` noktası, Sound `Sahne`.

**Arayuz:** `HudUI`, `BriefingUI`, `ShiftSummaryUI`, `GameOverManager`, `TabletUIController` ve `DeskInteractor` için Game alanı `Space Patrol`, View alanı `Kamera`.

## Tag ve Layer

Yeni tag ya da layer gerekmez. Yalnızca kamera `MainCamera` etiketini kullanır. Tuşlar ve tablet Collider istemez.

## Ayarlar

| Ne | Nerede |
|---|---|
| Başlangıç canı, en fazla can, vardiya ödülü | `LifeSystem` |
| Yakın çekim uzaklığı ve süresi | `InspectionDirector` |
| Yakalama hızı, tutma mesafesi | `EscortDirector` |
| Tabletin boyu ve uzaklığı | `TabletController` |
| Sabotajda ışık gücü, göz parlaklığı | `StageDirector` |
| Ses düzeyleri | `SoundBox` |

## Sahne sırası

**File > Build Profiles > Scene List**

| Sıra | Sahne |
|---|---|
| 0 | `Assets/Scenes/MainMenu.unity` |
| 1 | `Assets/Scenes/SpacePatrol3D.unity` |

`SampleScene` işaretsiz kalmalı. Menü kurulumu bu listeyi kendisi yapar.

## Özel imleç

İki sahnede de `Imlec` nesnesi var. Üstünde iki script durur, **aynı anda yalnız biri açık** olmalı.

| Script | Yöntem | Ne zaman |
|---|---|---|
| `HardwareCursor` | `Cursor.SetCursor` | Varsayılan. İşletim sistemi çizer, gecikmesi yoktur |
| `CustomCursor` | Arayüzde fareyi izleyen resim | Büyük imleç istersen. Ekranla birlikte ölçeklenir |

Kendi resmini kullanmak için:

1. PNG'yi `Assets/SpacePatrol/Art3D/Cursor` klasörüne at.
2. `HardwareCursor` için Texture Type **Cursor**, Read/Write **açık**, Generate Mip Maps **kapalı**, Compression **None** seç, Apply'a bas. En uygun boyut 32 ya da 48 piksel.
3. `CustomCursor` için Texture Type **Editor GUI and Legacy GUI**, Read/Write açık, Compression None seç. En uygun boyut 128 piksel.
4. Resmi scriptteki Normal, Hover ve Press alanlarına sürükle.
5. Hotspot, tıklayan noktanın resmin **sol üst köşesinden** piksel uzaklığıdır. Hazır imleçlerde 48 piksel için (4, 3), 128 piksel için (11, 8).

## Oyun sonu

Can bitince ya da son vardiya bitince `GameOverManager` açılır, `Time.timeScale` 0 olur, masadaki tuşlar kilitlenir. **Tekrar dene** ve **Ana menüye dön** sahneyi `SceneLoader` ile yeniden yükler. `GameSession.Clear` her yüklemeden önce `Time.timeScale`'i 1 yapar ve kalıntı verileri siler.

## Mat görünüm ayarları

| Yer | Ayar | Eski | Yeni |
|---|---|---|---|
| Materyal, metal duvar ve zemin | Smoothness | 0.85–0.95 | 0.45–0.55 |
| Metal maske dokusu | Metallic | 0.86–1.0 | 0.39–0.60 |
| Karakter, cilt | Smoothness Base / From Map | 0.34 / 1.5 | 0.20 / 0.55 |
| Karakter, kıyafet | Smoothness Base / From Map | 0.18 / 1.1 | 0.08 / 0.40 |
| Karakter, kenar parlaması | Rim Strength | 0.7–1.4 | 0.12–0.30 |
| Yansıma küresi | Intensity | 1.35 | 0.75 |
| Kenar ışıkları | Intensity | 26 ve 17 | 9 ve 6.5 |
| Ana ışık | Intensity | 9 | 7 |
| Bloom | Threshold / Intensity | 1.0 / 0.75 | 1.35 / 0.22 |
| Color Adjustments | Contrast / Saturation | 16 / -8 | 4 / -16 |
| Tonemapping | Mode | ACES | ACES |
| Project Settings > Player > Color Space | | Linear | Linear, değiştirme |

Bir materyal hâlâ parlıyorsa önce Smoothness'ı düşür. Boya, kumaş ve deri için Metallic 0 olmalı. URP Lit materyalinde Advanced Options altındaki **Specular Highlights** ve **Environment Reflections** kutularını kapatırsan parlama tamamen kalkar.

## Ekrandaki yazılar

| Yazı | Nasıl kalkar |
|---|---|
| Oyun kodu, Test kaydı | Kaldırıldı |
| Game penceresindeki FPS kutusu | Game penceresinin üstündeki **Stats** düğmesini kapat. Derlenen oyunda zaten görünmez |
| Development Build | **File > Build Profiles** içinde **Development Build** işaretini kaldır |

## Kendi karakterini eklemek

1. FBX'i Rig bölümünden Humanoid yap.
2. Şüpheliyse `Men` ya da `Women`, görevliyse `Guard` controller'ını Animator'a ver, Apply Root Motion'ı kapat.
3. `SuspectController` ya da `SecurityGuardController` ekle. Şüphelide Body alanına SkinnedMeshRenderer'ı bağla.
4. Prefab yapıp `StageDirector` listesine ya da `EscortDirector` alanına sürükle.
