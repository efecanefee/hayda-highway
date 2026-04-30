# BMC Arcade Demo Kurulumu (PC + Mobil Uyumlu)

Bu proje script tabanli bir cekirdek olarak hazirlandi. Ayni kontrol mimarisi mobilde UI butonlar ile, PC'de klavye ile calisir.

## 1) Unity Sahne Kurulumu

1. Bos bir sahne ac.
2. `Ground` isminde bir Plane ekle (yol prototipi).
3. `Player` isminde bir GameObject olustur:
   - Primitive: Cube (gecici arac)
   - `Rigidbody` ekle (`Use Gravity`: false)
   - `Tag`: `Player`
   - Scriptler:
     - `PlayerController`
4. `Player` altina iki cocuk trigger olustur:
   - `NearMissLeft`
   - `NearMissRight`
   - Her birine `BoxCollider` (`Is Trigger`: true) ekle.
   - Her birine `NearMissTriggerRelay` scripti ekle.
5. `Managers` isminde bos bir obje olustur:
   - `PlatformBootstrap`
   - `CoinWallet`
   - `OvertakeManager`
   - `DemoHud`
6. `Input` isminde bos bir obje olustur:
   - `DesktopInputAdapter` (PC test icin)
   - Mobil testte UI butonlari kullanacaksan `MobileInputBridge` ekle.
7. `TrafficObstacle` prefab olustur:
   - Cube veya basit model
   - `Tag`: `Obstacle`
   - `BoxCollider`
   - `Rigidbody` (`isKinematic`: true, `Use Gravity`: false)
   - `TrafficObstacle` scripti
8. `TrafficSpawner` objesi olustur:
   - `SimpleTrafficSpawner` scripti
   - `player` alanina `Player`
   - `obstaclePrefab` alanina `TrafficObstacle` prefabini ver.

## 2) Referans Baglantilari

- `OvertakeManager.playerController` -> `PlayerController`
- `OvertakeManager.coinWallet` -> `CoinWallet`
- `NearMissLeft/NearMissRight.overtakeManager` -> `OvertakeManager`
- `NearMissLeft.isLeftSide` = true, `NearMissRight.isLeftSide` = false
- `DesktopInputAdapter.playerController` -> `PlayerController`
- `DemoHud.playerController` -> `PlayerController`
- `DemoHud.wallet` -> `CoinWallet`
- `DemoHud.overtakeManager` -> `OvertakeManager`

## 3) PC Test Kontrolleri

- Sol: `A` veya `LeftArrow`
- Sag: `D` veya `RightArrow`
- Gaz: `W` veya `UpArrow`
- Fren: `S` veya `DownArrow` veya `Space`

## 4) Mobil Uyum Notlari

- `PlatformBootstrap` landscape auto-rotation acik hale getirir.
- Mobilde UI buton eventleri `MobileInputBridge` metodlarina baglanmalidir:
  - `OnSteerLeftDown/Up`
  - `OnSteerRightDown/Up`
  - `OnGasDown/Up`
  - `OnBrakeDown/Up`
- Android ve iOS'ta ayni `PlayerController` ve `OvertakeManager` kullanilir.

## 5) Deneme Surumu Tanimi

Bu kurulumla:
- Surekli ileri giden agir hisli arac kontrolu
- Gaz/fren ile hiz degisimi
- Near miss ile coin + combo
- PC'de anlik HUD ile test

hazir olur ve prototip deneme surumu olarak oynanabilir.
