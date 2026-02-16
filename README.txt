# HeadOf Pozisyon Düzeltme Rehberi

## Sorun Neydi?

Scenario 5 (Ders sahnesi) içinde karakterler birbirlerine bakarken yanlış yüksekliklere bakıyorlardı:
- **Anne** → Öğretmen'e bakarken göğüs seviyesine bakıyordu (kafasına bakması gerekirken)
- **Kız (Deniz)** → Yetişkinlere bakarken gereğinden fazla yukarı bakıyordu

## Çözüm: HeadOfDiagnostic Script

`HeadOfDiagnostic.cs` script'i oluşturuldu. Bu script:
- Tüm karakterlerin HeadOf pozisyonlarını analiz eder
- Her karakter için ayrı ayrı HeadOf yüksekliğini ayarlar
- Scene view'da görsel olarak HeadOf pozisyonlarını gösterir

## Kullanım

### 1. Script'i Sahneye Ekle

1. Unity'de `Scenario 5 - Ders.unity` sahnesini aç
2. Hierarchy'de boş bir GameObject oluştur (sağ tık → Create Empty)
3. GameObject'i "HeadOf Diagnostic" olarak adlandır
4. Bu GameObject'e `HeadOfDiagnostic` component'ini ekle (Add Component)

### 2. Otomatik Düzeltme (Tüm Karakterler İçin)

Inspector'da:
-  **Auto Find Characters**: İşaretli (otomatik tüm karakterleri bulur)
-  **Auto Fix Head Positions**: İşaretli
- **Head Height Percentage**: `0.9` (karakterin %90'ı yüksekliğinde)

Play Mode'a gir → Otomatik düzeltir

### 3. Karakter Bazında Özel Ayarlama

Belirli karakterler için farklı yükseklikler ayarlamak için:

#### Inspector'da:
1. **Per-Character Adjustments** bölümünü genişlet
2. **Character Offsets** → **Size** değerini ayarlamak istediğin karakter sayısı kadar yap
3. Her element için:
   - **Character Name**: Karakter adı (örn: "Girl", "Mother", "Teacher")
   - **Character**: Hierarchy'den karakteri sürükle
   - **Use Percentage**: ✓ (yüzde kullan) veya ☐ (sabit offset kullan)
   - **Head Height Percentage**: 0.7 - 1.0 arası değer

#### Önerilen Değerler:

| Karakter | Percentage | Açıklama |
|----------|-----------|----------|
| **Yetişkinler** (Anne, Öğretmen) | `0.90` | Karakterin %90'ı yüksekliğinde |
| **Çocuk** (Kız/Deniz) | `0.88` | Biraz daha aşağı (çocuk daha kısa) |

### 4. Manuel Offset Kullanımı

Yüzde yerine sabit değer kullanmak için:
- **Use Percentage**: ☐ (işareti kaldır)
- **Head Offset Y**: Pozitif değer (yukarı) veya negatif değer (aşağı)
  - Örnek: `0.05` = 5cm yukarı, `-0.05` = 5cm aşağı

## Görsel Debug

### Scene View'da Gizmos

Inspector'da:
-  **Show Gizmos**: İşaretli

Scene view'da:
- **Yeşil küreler**: HeadOf pozisyonları
- **Sarı çizgiler**: Karakter gövdesinden kafasına çizgi

### Console Logları

Play Mode'a girdiğinde Console'da her karakter için:
```
Character: Mother
  Body Position: (x, y, z)
  Head Position: (x, y, z)
  Head Height (world): 1.650
  Head at 89.5% of character height
  ✓ Mother's HeadOf position looks reasonable
  ✓ LookAtController found
    - headWeight: 1
    - bodyWeight: 0.5
```

## Sorun Giderme

###  "HeadOf seems too low!"
HeadOf pozisyonu karakterin %70'inden aşağıda. `headHeightPercentage` değerini artır.

###  "HeadOf is above character!"
HeadOf pozisyonu karakterin üstünde. `headHeightPercentage` değerini azalt.

###  "NO LookAtController component!"
Karakterde LookAtController yok. Karakter prefab'ına LookAtController component'i ekle.

### Karakter Hala Yanlış Bakıyor
1. Console loglarını kontrol et - HeadOf pozisyonları doğru mu?
2. Animator'da **IK Pass** aktif mi kontrol et
3. LookAtController'ın `headWeight` ve `bodyWeight` değerlerini kontrol et

## Teknik Detaylar

### HeadOf Nedir?

Her `HelperBase` karakterinin bir `HeadOf` component'i vardır. Bu component:
- Karakterin kafasının/gözlerinin nerede olduğunu işaretler
- `LookAtController` bu pozisyonu kullanarak IK hesaplaması yapar
- Yanlış pozisyonda olursa karakter yanlış yere bakar

### LookAtController Nasıl Çalışır?

```csharp
// HelperBase.cs
public Transform Head => _headOfRig; // HeadOf component'inin transform'u

// Scenario12Manager.cs
Mother.LookAt(Teacher.Head); // Anne, Öğretmen'in Head transform'una bakar

// LookAtController.cs
animator.SetLookAtPosition(objectToLookAt.position); // Unity IK sistemi
animator.SetLookAtWeight(currentLookWeight, bodyWeight, headWeight);
```

### Neden Yüzde Kullanıyoruz?

Karakterler farklı boyutlarda olabilir:
- Yetişkin: ~1.7m
- Çocuk: ~1.2m

Sabit değer (örn: 1.5m) kullanırsak:
- Yetişkin için doğru olur
- Çocuk için çok yukarıda olur

Yüzde kullanarak (%90) her karakterin kendi boyutuna göre ayarlanır.

## Dosya Konumları

- **Script**: `Assets/Scripts/Helper/HeadOfDiagnostic.cs`
- **Scenario Manager**: `Assets/Scripts/Scenario 12/Scenario12Manager.cs`
- **HeadOf Component**: `Assets/Scripts/Helper/HeadOf.cs`
- **LookAtController**: `Assets/Scripts/AnimationRetargeter/LookAtController.cs`

## Notlar

-  Bu düzeltme **runtime'da** çalışır (Play Mode'da)
-  Prefab'lara dokunmaz, sadece scene'deki instance'ları düzeltir
-  Play Mode'dan çıkınca ayarlar sıfırlanır
-  Kalıcı yapmak için: Play Mode'da doğru değerleri bul → Prefab'larda HeadOf pozisyonlarını manuel ayarla

## Kalıcı Çözüm (Opsiyonel)

Düzeltmeleri kalıcı yapmak için:

1. Play Mode'da doğru `headHeightPercentage` değerlerini bul
2. Play Mode'dan çık
3. Her karakter prefab'ını aç
4. HeadOf GameObject'ini bul
5. Transform pozisyonunu manuel ayarla:
   - Y pozisyonu = Karakter yüksekliği × percentage
   - Örnek: 1.7m karakter × 0.9 = 1.53m Y pozisyonu

---

