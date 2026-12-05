# Tổng quan Dự án: MyPixelSurvivors

> Tài liệu tổng hợp thông tin kiến trúc, kỹ thuật lập trình và cách lưu trữ dữ liệu của dự án game **MyPixelSurvivors**.

---

## 1. Thông tin chung

- **Tên dự án:** MyPixelSurvivors (`README.md`: `PixelSurvivors`)
- **Engine:** Unity `6000.0.24f1` (Unity 6)
- **Thể loại:** 2D Top-Down Survival / Roguelite Auto-Shooter (phong cách *Vampire Survivors*), đồ họa Pixel Art.
- **Các Scene chính (`Assets/Scenes/`):**
  - `Main Menu.unity`: Màn hình chính (New Game, Quit, cài đặt âm thanh).
  - `Game.unity`: Màn chơi chính (bản đồ Tilemap, Player, EnemySpawner, Camera, UI HUD & Panels, Audio).

### Các Package & Công nghệ tích hợp (`Packages/manifest.json`)
| Package | Phiên bản | Vai trò trong dự án |
| :--- | :--- | :--- |
| `com.unity.render-pipelines.universal` | `17.0.3` | Render pipeline 2D (URP 2D với `Renderer2D.asset`, `UniversalRP.asset`) |
| `com.unity.feature.2d` | `2.0.1` | Hệ thống 2D: Sprite, Tilemap, Physics2D, SpriteAtlas (`Atlas1.spriteatlasv2`) |
| `com.unity.cinemachine` | `3.1.2` | Camera theo dõi nhân vật (`CinemachineCamera` trong `Game.unity`) |
| `com.unity.ugui` & TextMesh Pro | `2.0.0` | Giao diện người dùng (`Slider`, `TMP_Text`, font `Thaleah_PixelFont`) |
| `com.unity.inputsystem` | `1.11.1` | Có `InputSystem_Actions.inputactions` (code gameplay hiện dùng Legacy `Input.GetAxisRaw` / `Input.GetKeyDown`) |

---

## 2. Cấu trúc thư mục chính (`Assets/`)

- `Assets/Scripts/`:
  - `Game Manager.cs` (`GameManager`): Quản lý vòng đời trận đấu (`gameTime`, `gameActive`), Pause/Resume (`Time.timeScale`), Game Over, chuyển Scene.
  - `PlayerController.cs`: Di chuyển 8 hướng, animation, máu, miễn nhiễm sát thương (I-frames), kinh nghiệm, lên cấp và quản lý danh sách vũ khí.
  - `UIController.cs`: Cập nhật thanh máu, thanh kinh nghiệm, đồng hồ đếm thời gian, bật/tắt `pausePanel`, `levelUpPanel`, `gameOverPanel`.
  - `AudioController.cs` & `AudioSettingsUI.cs`: Điều khiển nhạc nền, SFX qua `AudioMixer` (`Master.mixer`) và đồng bộ Slider UI.
  - `Enemy/Enemy.cs` & `Enemy/EnemySpawner.cs`: AI đuổi theo người chơi, knockback, nhận sát thương, sinh quái theo wave.
  - `Weapons/`: `Weapon.cs` (lớp cha) và 3 vũ khí kế thừa (`AreaWeapon`, `DirectionalWeapon`, `SpinWeapon`) cùng các script Prefab đi kèm.
  - `Utils/`: `DamageNumberController.cs`, `DamageNumber.cs`, `LevelUpButton.cs`, `MenuManager.cs`, `AnimatedObjectDestroy.cs`.
- `Assets/Prefabs/`: Prefabs cho Enemies (`Enemy1`, `Enemy2`, `Enemy3`, `Boss1`, `EnergyEnemy_0`), Weapons (`Area Weapon Prefab`, `Directional Weapon Prefab`, `Spin Weapon Prefab`), `Damage Number`, `Effect1`, `Rock`, và `Master.mixer`.
- `Assets/Art/`, `Assets/Animations/`, `Assets/Audio/`: Tài nguyên pixel art, Tilemap (`Assets/Art/Tiles/`), Animator Controllers và âm thanh.

---

## 3. Các kỹ thuật lập trình được sử dụng

### 3.1. Design Patterns & Kiến trúc
- **Singleton Pattern:** Sử dụng biến `static Instance` ở các lớp quản lý trung tâm (`GameManager`, `PlayerController`, `UIController`, `AudioController`, `DamageNumberController`) giúp truy cập nhanh giữa các module trong `Game.unity`.
- **OOP Kế thừa (Inheritance):**
  - `Weapon` là lớp cơ sở chứa cấp độ (`weaponLevel`), danh sách chỉ số theo cấp (`List<WeaponStats> stats`), `LevelUp()`, icon và mô tả.
  - 3 lớp vũ khí con kế thừa từ `Weapon` với cơ chế tấn công riêng biệt:
    1. **`AreaWeapon` / `AreaWeaponPrefab`**: Tạo vùng sát thương theo chu kỳ; dùng `OnTriggerEnter2D` / `OnTriggerExit2D` để quản lý `List<Enemy> enemiesInRange` và gây sát thương định kỳ; hiệu ứng phóng to/thu nhỏ bằng `Vector3.MoveTowards`.
    2. **`DirectionalWeapon` / `DirectionalWeaponPrefab`**: Bắn đạn theo hướng di chuyển cuối cùng của người chơi (`lastMoveDirection`) kèm độ lệch ngẫu nhiên (`Random.Range(-0.2f, 0.2f)`), gây sát thương qua `OnCollisionEnter2D`.
    3. **`SpinWeapon` / `SpinWeaponPrefab` / `SpinWeaponProjectile`**: Sinh các vật thể xoay quanh người chơi (`Quaternion.Euler` chia đều góc `360f / amount * i`), gây sát thương qua `OnTriggerEnter2D`.

### 3.2. Gameplay & Physics 2D
- **Di chuyển & Vật lý:** `PlayerController` và `Enemy` đều đọc input / tính hướng ở `Update()` hoặc `FixedUpdate()` và gán vận tốc trực tiếp qua `Rigidbody2D.linearVelocity` (API mới của Unity 6).
- **Invulnerability Frames (I-frames):** `PlayerController` dùng cờ `isImmune` và bộ đếm `immunityTimer` (`immunityDuration`) để tránh nhận sát thương liên tục mỗi frame khi chạm quái (`OnCollisionStay2D`).
- **Knockback đơn giản:** Khi `Enemy.TakeDamage()` được gọi, `pushCounter` được gán bằng `pushTime`, khiến `moveSpeed` tạm thời đảo dấu âm để đẩy lùi quái ngược hướng người chơi trong `FixedUpdate()`.
- **Hệ thống Wave & Độ khó tăng dần (`EnemySpawner`):**
  - Sinh quái ngẫu nhiên trên 4 cạnh của vùng chữ nhật giới hạn bởi `minPos` và `maxPos` (`RandomSpawnPoint()`).
  - Sau mỗi wave hoàn thành, giảm thời gian chờ sinh quái (`spawnInterval *= 0.8f`, giới hạn tối thiểu `0.15f`) và xoay vòng danh sách wave.
- **Đường cong Level Up (`PlayerController`):** Tự động tính ngưỡng kinh nghiệm các cấp tiếp theo theo công thức `Mathf.CeilToInt(last * 1.1f + 15)` cho tới `maxLevel`. Khi lên cấp, game tạm dừng bằng `Time.timeScale = 0f` và hiển thị các nút chọn nâng cấp (`LevelUpButton`).

### 3.3. Hiệu ứng, UI & Âm thanh
- **Floating Damage Numbers:** `DamageNumberController` instantiate prefab `DamageNumber` tại vị trí quái; chữ số bay lên với tốc độ ngẫu nhiên và tự hủy sau 1 giây (`Destroy(gameObject, 1)`).
- **Tự hủy theo Animation (`AnimatedObjectDestroy`):** Hủy GameObject hiệu ứng sau đúng thời lượng của clip animation hiện tại (`animator.GetCurrentAnimatorStateInfo(0).length`).
- **Audio Mixer & Pitch Variation:** `AudioController` chuyển đổi giá trị thanh trượt `[0.0001f, 1f]` sang Decibel (`Mathf.Log10(clamped) * 20f`) cho `AudioMixer`. Hàm `PlayModifiedSound` random `pitch` trong khoảng `[0.7f, 1.3f]` để tạo cảm giác tự nhiên khi tiêu diệt nhiều quái liên tiếp.
- **Tilemap & Camera:** Dùng `Grid` kết hợp nhiều lớp `Tilemap` (có `TilemapCollider2D` cho vật cản) và `CinemachineCamera` theo dõi người chơi.

---

## 4. Cách lưu trữ dữ liệu (Data Storage)

Dự án **không sử dụng** database, file JSON/XML/CSV hay `ScriptableObject` riêng cho chỉ số gameplay. Dữ liệu được chia thành 2 nhóm chính:

### 4.1. Dữ liệu cấu hình Gameplay (Serialized trong Scene & Prefab)
Toàn bộ chỉ số cân bằng game được gắn trực tiếp thông qua `[SerializeField]` / `public` fields trên `MonoBehaviour` và lưu trong file Scene/Prefab của Unity:
- **Người chơi:** `moveSpeed`, `playerMaxHealth`, `maxLevel`, `immunityDuration`, `playerLevels` — lưu trên GameObject Player trong `Assets/Scenes/Game.unity`.
- **Quái vật:** `moveSpeed`, `damage`, `health`, `experienceToGive`, `pushTime` — lưu trên từng Prefab trong `Assets/Prefabs/Enemies/`.
- **Đợt quái (Waves):** `List<Wave>` (prefab quái, `spawnInterval`, `enemiesPerWave`) — lưu trên `EnemySpawner` trong `Assets/Scenes/Game.unity`.
- **Vũ khí & Nâng cấp:** Lớp `[System.Serializable] WeaponStats` (`cooldown`, `duration`, `damage`, `range`, `speed`, `amount`, `description`) lưu dưới dạng `List<WeaponStats>` trực tiếp trên các GameObject vũ khí trong `Game.unity`.

### 4.2. Dữ liệu lưu trữ cục bộ (Persistent Data)
- **`PlayerPrefs`:** Chỉ dùng để lưu cài đặt âm lượng giữa các phiên chơi:
  - `AudioController.cs` & `AudioSettingsUI.cs` sử dụng key `"MusicVol"` và `"SFXVol"` (giá trị mặc định `1f`).
  - *(Ghi chú: File `Assets/Volumesetting.cs` cũng tồn tại trong dự án với key `"musicVolume"` và `"SFXVolume"`).*
- **Tiến trình chơi (Run Progress):** Không lưu save game hay bảng xếp hạng/high score. Mỗi lần nhấn **New Game** hoặc **Restart**, `SceneManager.LoadScene("Game")` sẽ khởi tạo lại toàn bộ trạng thái từ đầu.
