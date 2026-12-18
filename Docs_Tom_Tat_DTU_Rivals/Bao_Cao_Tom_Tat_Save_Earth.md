# TÓM TẮT KHÓA LUẬN TỐT NGHIỆP: GAME HÀNH ĐỘNG SINH TỒN "SAVE EARTH"

**ĐẠI HỌC DUY TÂN — KHOA CÔNG NGHỆ THÔNG TIN**  
**KHÓA LUẬN TỐT NGHIỆP NGÀNH CÔNG NGHỆ THÔNG TIN**  
**Giáo viên hướng dẫn:** Th.S Nguyễn Minh Đức  
**Sinh viên thực hiện:** Đặng Quang Huy (`28211101659`)  
**Địa điểm & Thời gian:** Đà Nẵng, 12/2026  
*[CẦN BỔ SUNG / RÀ SOÁT: Điền mã lớp sinh hoạt nếu biểu mẫu khoa yêu cầu]*

---

# LỜI CẢM ƠN

Em xin chân thành cảm ơn Khoa Công nghệ Thông tin, Trường Trí tuệ Nhân tạo & Thông tin, Đại học Duy Tân đã tạo điều kiện thuận lợi về môi trường học tập và nghiên cứu để em hoàn thành báo cáo tóm tắt khóa luận tốt nghiệp này.

Em xin gửi lời cảm ơn tới Thầy Nguyễn Minh Đức đã trực tiếp hướng dẫn, kiểm tra từng bản thử nghiệm, góp ý chỉnh sửa chi tiết giao diện, luồng cắt cảnh và nhiều vấn đề kỹ thuật trong quá trình xây dựng trò chơi Save Earth. Em cũng xin cảm ơn quý thầy cô trong khoa đã trang bị các kiến thức nền tảng về lập trình hướng đối tượng, phân tích thiết kế hệ thống và đồ họa máy tính.

Dù đã đối chiếu kỹ giữa mã nguồn C# và nội dung báo cáo, tài liệu vẫn ghi nhận trung thực các hạng mục đo kiểm chi tiết từng cảnh và bản dựng APK ký chính thức trên máy Android vật lý chưa hoàn tất; em rất mong nhận được ý kiến đóng góp của quý thầy cô hội đồng.

---

# LỜI CAM ĐOAN

Tôi xin cam đoan:

a. Những nội dung thiết kế, mã nguồn C#, kịch bản kiểm thử và nhật ký sửa lỗi trong báo cáo tóm tắt này do tôi trực tiếp thực hiện trên dự án Save Earth dưới sự hướng dẫn của thầy Nguyễn Minh Đức.

b. Các thông số kỹ thuật, cấu trúc dữ liệu và số liệu vận hành đều đối chiếu đúng với mã nguồn Unity 6000.0.24f1 thực tế của dự án; các phần chưa hoàn tất gồm Profiler tách riêng từng màn chơi, thông số phần cứng cụ thể và tệp APK ký hoàn chỉnh đều được đánh dấu rõ ràng.

c. Mọi hành vi sao chép không hợp lệ hoặc gian lận số liệu, nếu bị phát hiện, tôi xin chịu hoàn toàn trách nhiệm theo quy chế đào tạo của nhà trường.

[CẦN BỔ SUNG / RÀ SOÁT: Chữ ký sinh viên, ngày nộp chính thức và bảng kê nguồn gốc/giấy phép cho các gói sprite và âm thanh bên thứ ba trong `Assets/Art` và `Assets/Audio`.]

---

# MỤC LỤC

- MỞ ĐẦU
    - 1. Lý do chọn đề tài
    - 2. Mục đích và ý nghĩa của đề tài
    - 3. Đối tượng và phạm vi nghiên cứu
    - 4. Phương pháp nghiên cứu
    - 5. Kết quả dự kiến
    - 6. Bố cục đề tài
- CHƯƠNG I
- TỔNG QUAN VỀ CÔNG CỤ VÀ MÔI TRƯỜNG PHÁT TRIỂN
  - 1.1. GIỚI THIỆU NGÔN NGỮ LẬP TRÌNH C#
  - 1.2. GIỚI THIỆU UNITY ENGINE (UNITY 6)
  - 1.3. LƯU TRỮ CỤC BỘ SCRIPTABLEOBJECT & PLAYERPREFS
  - 1.4. GIỚI THIỆU GIT VÀ GITHUB TRONG QUẢN LÝ MÃ NGUỒN
- CHƯƠNG II
- PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG
  - 2.1. KHẢO SÁT THỰC TRẠNG
  - 2.2. CÁC ĐỐI TƯỢNG TƯƠNG TÁC VỚI HỆ THỐNG
  - 2.3. SƠ ĐỒ USECASE SỬ DỤNG (USECASE DIAGRAM)
    - 2.3.1. Use case tổng quát
    - 2.3.2. Use case chi tiết
      - 2.3.2.1. Use case khởi động và xem cắt cảnh mở đầu
      - 2.3.2.2. Use case xem bảng hướng dẫn và thông tin dự án
      - 2.3.2.3. Use case cài đặt âm lượng hệ thống
      - 2.3.2.4. Use case xem bảng xếp hạng theo độ khó
      - 2.3.2.5. Use case chọn độ khó và bắt đầu ván mới
      - 2.3.2.6. Use case tiếp tục ván chơi dở (Continue)
      - 2.3.2.7. Use case di chuyển, giữ hướng mặt và lướt nhanh (Dash)
      - 2.3.2.8. Use case chiến đấu tự động, thu thập EXP và nâng cấp
      - 2.3.2.9. Use case giao chiến Boss và chuyển màn SkyBeam
      - 2.3.2.10. Use case tạm dừng (Pause) và tự động lưu JSON
      - 2.3.2.11. Use case xử lý thất bại và cắt cảnh chiến thắng
      - 2.3.2.12. Use case cấu hình ScriptableObject và đóng gói sản phẩm
  - 2.4. THIẾT KẾ MÔ HÌNH DỮ LIỆU CẤU HÌNH VÀ LƯU TRỮ
    - 2.4.1. Lựa chọn giải pháp lưu trữ
    - 2.4.2. Lược đồ dữ liệu
    - 2.4.3. Sơ đồ quan hệ dữ liệu
- CHƯƠNG III
- CÀI ĐẶT VÀ KIỂM THỬ
  - 3.1. KẾT QUẢ THỰC HIỆN
    - 3.1.1. Luồng 5 cảnh và giao diện Pixel Art 9-slice tiếng Việt
    - 3.1.2. Màn hình Loading hai chế độ và Cắt cảnh mở đầu tiếng Việt
    - 3.1.3. Menu chính, Hướng dẫn chơi, About, Âm lượng và Bảng xếp hạng
    - 3.1.4. Chọn độ khó, Tạm dừng (Pause) và Lưu ván dở (Continue)
    - 3.1.5. Giao diện chiến đấu HUD, điều khiển giữ hướng WASD và Android Touch
    - 3.1.6. Hệ thống 3 vũ khí tự động, 3 bản đồ và 3 thủ lĩnh (Boss)
    - 3.1.7. Cắt cảnh Thất bại (Game Over) và Chiến thắng (After Credits)
  - 3.2. KIỂM THỬ VÀ ĐÁNH GIÁ HỆ THỐNG
    - 3.2.1. Kiểm thử chức năng (18 kịch bản kiểm thử)
    - 3.2.2. Kết quả ghi nhận hiệu năng FPS và RAM
    - 3.2.3. Nhật ký 12 lỗi thực tế đã khắc phục (BUG-01 đến BUG-12)
- KẾT LUẬN
- TÀI LIỆU THAM KHẢO

---

# MỞ ĐẦU

### 1. Lý do chọn đề tài

- Thể loại hành động sinh tồn 2D tự động tấn công đơn giản hóa thao tác ra đòn bằng chu kỳ tự kích hoạt của vũ khí, tập trung thử thách vào kỹ năng di chuyển né tránh, định vị góc đứng và lựa chọn nâng cấp. Cách điều khiển tối giản này cho phép cùng một trò chơi vận hành thuận lợi trên cả bàn phím PC lẫn màn hình cảm ứng điện thoại Android.
- Trong quá trình phát triển Save Earth trên Unity 6 (`6000.0.24f1`), nhiều bài toán kỹ thuật thực tế phát sinh đòi hỏi xử lý triệt để: tách dữ liệu màn chơi và quái ra khỏi cảnh bằng `ScriptableObject`; làm tròn sát thương số nguyên trên thanh máu; giữ hướng mặt nhân vật khi thả phím `WASD`; cho phép lướt `Dash` xuyên quái nhưng vẫn chặn tường bản đồ; khắc phục lỗi phông Pixel ASCII thiếu dấu tiếng Việt trên TextMeshPro.

### 2. Mục đích và ý nghĩa của đề tài

Về mục đích, đề tài nghiên cứu kiến trúc thành phần của Unity 6, hệ thống vật lý `Physics2D`, camera `Cinemachine 3`, âm thanh `AudioMixer` và cơ chế tạo tài sản giao diện tại thời điểm chạy nhằm hoàn thiện trò chơi sinh tồn 3 bản đồ (`Green Meadow`, `Scorching Desert`, `Abyssal Volcano`) với 3 độ khó (`Easy`, `Normal`, `Hard`), 3 nhóm vũ khí tự động, 3 thủ lĩnh (Boss) và hệ thống lưu ván dở JSON.

Về ý nghĩa, báo cáo tóm tắt hệ thống hóa quy trình phân tích hướng đối tượng (Tác nhân, Sơ đồ Use Case tổng quát và 12 Use Case chi tiết, Mô hình dữ liệu), đồng thời ghi nhận trung thực các giải pháp xử lý 12 lỗi thực tế từ Play Mode và góp ý trực tiếp của giảng viên hướng dẫn.

### 3. Đối tượng và phạm vi nghiên cứu

- Đối tượng: Kiến trúc lập trình game 2D với ngôn ngữ C# trong Unity 6, vòng lặp chiến đấu sinh tồn 3 màn, quản lý vòng đời 5 cảnh, dữ liệu `ScriptableObject`, điều khiển đa nền tảng PC/Android và lưu cục bộ qua `PlayerPrefs`.
- Phạm vi: Xây dựng trò chơi chơi đơn ngoại tuyến gồm 48 tệp C#, 5 cảnh (`Loading`, `OpeningCutscene`, `Main Menu`, `Game`, `EndingCutscene`) và 4 tệp cấu hình `.asset`; thực hiện 18 ca kiểm thử chức năng trên PC/Editor và tổng hợp hiệu năng FPS/RAM; riêng việc ký gói APK chạy thực tế trên máy Android vật lý được đánh dấu cần bổ sung trước nghiệm thu.

### 4. Phương pháp nghiên cứu

- Đối chiếu tài liệu kỹ thuật Unity 6/C# cùng mẫu báo cáo tóm tắt khóa luận của Khoa CNTT; khảo sát các sản phẩm tương tự (*Vampire Survivors*, *Brotato*); kết hợp phát triển lặp trên nhánh Git và kiểm thử hộp đen từng bản dựng trên Unity Play Mode.

### 5. Kết quả dự kiến

Hoàn chỉnh phiên bản trò chơi Save Earth đạt mức `60 FPS` trung bình trên PC (tối thiểu `50 FPS`, `350 MB` RAM), thiết lập sẵn cấu hình hướng mục tiêu Android (`com.SaveEarth.SaveEarth`, `AndroidMinSdkVersion = 23`, tổng hợp `60 FPS` / `200 MB` RAM) và hoàn thành báo cáo tóm tắt phân tích – thiết kế – kiểm thử đúng chuẩn.

### 6. Bố cục đề tài

- Chương I – Tổng quan về công cụ và môi trường phát triển: Giới thiệu C#, Unity 6, danh mục 48 tệp mã nguồn C#, hệ thống `ScriptableObject` – `PlayerPrefs` và quy trình Git/GitHub.
- Chương II – Phân tích và thiết kế hệ thống: Trình bày khảo sát thực trạng, đối chiếu game tương tự, các tác nhân tương tác, sơ đồ Use Case tổng quát – 12 Use Case chi tiết và mô hình dữ liệu lưu trữ cục bộ.
- Chương III – Cài đặt và kiểm thử: Tóm tắt kết quả cài đặt các màn hình/tính năng chính, thông số 3 vũ khí, 18 kịch bản kiểm thử, hiệu năng FPS/RAM và nhật ký 12 lỗi thực tế.

# CHƯƠNG I

# TỔNG QUAN VỀ CÔNG CỤ VÀ MÔI TRƯỜNG PHÁT TRIỂN

## 1.1. GIỚI THIỆU NGÔN NGỮ LẬP TRÌNH C#

Ngôn ngữ lập trình C# do Microsoft phát triển là ngôn ngữ kịch bản chính trong Unity Engine. Với mô hình hướng đối tượng định kiểu mạnh, dự án Save Earth tổ chức rõ tính kế thừa ở phân hệ vũ khí (`Weapon` làm lớp cha cho `DirectionalWeapon`, `SpinWeapon`, `AreaWeapon`) và tính đa hình qua giao diện `IBossController` giúp 3 màn cài đặt bộ AI thủ lĩnh độc lập mà không sửa đổi lớp quái chung `Enemy`. Các tiến trình bất đồng bộ `IEnumerator` (`Coroutine`) kết hợp `Time.unscaledDeltaTime` đảm nhiệm chuyển cảnh, cắt cảnh và đếm ngược ngay cả khi tạm dừng (`Time.timeScale = 0f`), trong khi cơ chế sự kiện `Action<T>` tách biệt thanh giao diện âm lượng `FilledVolumeBar` khỏi `AudioController`.

## 1.2. GIỚI THIỆU UNITY ENGINE (UNITY 6)

Trò chơi được xây dựng trên phiên bản `Unity 6000.0.24f1` với đường ống kết xuất `URP 2D` (`17.0.3`), sử dụng lọc điểm ảnh `FilterMode.Point` để giữ sắc nét đồ họa Pixel Art. Vật lý 2D (`Physics2D`) điều khiển vận tốc qua `Rigidbody2D.linearVelocity` và tắt va chạm tạm thời theo lớp bit (`Collider2D.excludeLayers`) khi lướt `Dash`. Camera sử dụng `Cinemachine 3.1.2` để mở rộng tầm nhìn khi gặp Boss và tạo xung rung khi trúng đòn hoặc khi Boss 2 đáp xuống sàn; âm thanh đi qua `AudioMixer` với hai kênh độc lập `MusicVol` và `SFXVol`.

Toàn bộ 48 tệp mã nguồn C# thực tế trong thư mục `Assets/Scripts` được tổ chức theo 5 nhóm chức năng như minh họa trên Hình 1.1 và phân bổ chi tiết trong Bảng 1.1.

![Hình 1.1 Kiến trúc công cụ, thư viện Unity 6 và phân nhóm 48 tệp C# trong Save Earth](figures/dtu_fig1_1_unity_arch.png)
*Hình 1.1 Kiến trúc công cụ, thư viện Unity 6 và phân nhóm 48 tệp C# trong Save Earth*

*Bảng 1.1 Phân nhóm danh mục 48 tệp mã nguồn C# thực tế trong thư mục Assets/Scripts*

| Nhóm thư mục (SL) | Danh sách tệp mã nguồn (.cs) | Vai trò kỹ thuật chính |
| --- | --- | --- |
| Gốc `Assets/Scripts/`; (5 tệp) | `AudioController.cs`, `AudioSettingsUI.cs`, `Game Manager.cs`, `PlayerController.cs`, `UIController.cs` | Điều phối vòng đời trận đấu, camera Cinemachine, trộn âm AudioMixer, điều khiển nhân vật và thanh chỉ số HUD. |
| `Enemy/`; (7 tệp) | `BossController.cs`, `Enemy.cs`, `EnemyProjectile.cs`, `EnemySpawner.cs`, `Map2BossController.cs`, `Map3BossController.cs`, `MapEnvironmentController.cs` | Quản lý đợt sinh quái theo bản đồ, hành vi quái thường, đạn quái, AI ba thủ lĩnh và chuyển cảnh quan 3 màn. |
| `Enemy/Data/`; (2 tệp) | `EnemyDatabaseSO.cs`, `MapDataSO.cs` | Định nghĩa khuôn mẫu dữ liệu tĩnh `ScriptableObject` lưu thông số quái gốc và cấu hình từng bản đồ. |
| `Weapons/` & `Data/`; (9 tệp) | `Weapon.cs`, `DirectionalWeapon.cs`, `DirectionalWeaponPrefab.cs`, `SpinWeapon.cs`, `SpinWeaponPrefab.cs`, `SpinWeaponProjectile.cs`, `AreaWeapon.cs`, `AreaWeaponPrefab.cs`, `Data/WeaponDataSO.cs` | Triển khai lớp cha `Weapon`, 3 nhóm vũ khí tự kích hoạt cùng khung tài sản dữ liệu mở rộng. |
| `Utils/`; (25 tệp) | `AnimatedObjectDestroy.cs`, `DamageNumber.cs`, `DamageNumberController.cs`, `DefeatCutsceneTransition.cs`, `EndingCutsceneController.cs`, `FilledVolumeBar.cs`, `GameOverVisualsController.cs`, `LeaderboardManager.cs`, `LeaderboardUI.cs`, `LevelUpButton.cs`, `LoadingController.cs`, `MainMenuModalStyler.cs`, `MainMenuTutorialController.cs`, `MainMenuVisualsController.cs`, `MapSelectionManager.cs`, `MapSelectUI.cs`, `MenuManager.cs`, `MobileTouchControls.cs`, `OpeningCutsceneController.cs`, `PauseMenuVisualsController.cs`, `PixelModalUIHelper.cs`, `ProceduralArtHelper.cs`, `RunSaveManager.cs`, `RuntimeFontHelper.cs`, `SkyBeamTransition.cs` | Dựng giao diện 9-slice, fallback phông tiếng Việt động, 3 cụm cắt cảnh, bảng hướng dẫn, lưu JSON, bảng xếp hạng và điều khiển chạm Android. |

## 1.3. LƯU TRỮ CỤC BỘ SCRIPTABLEOBJECT & PLAYERPREFS

Do Save Earth là trò chơi chơi đơn ngoại tuyến, dữ liệu cấu hình tĩnh được tách ra khỏi cảnh sang tài sản `.asset` kế thừa `ScriptableObject` gồm `EnemyDatabaseSO` (`EnemyDatabase.asset` chứa 4 loại quái thường và 3 Boss) và `MapDataSO` (`Map1.asset`..`Map3.asset` lưu đợt quái cùng 4 hệ số nhân). Lúc chạy, `EnemySpawner.LoadMap()` nhân bản cấu hình đợt quái vào danh sách tạm `runtimeWaves` để tránh ghi đè dữ liệu thiết kế gốc. Đối với trạng thái ván chơi dở, `RunSaveManager` tuần tự hóa cấu trúc `RunSaveData` sang chuỗi JSON qua `JsonUtility.ToJson()` và lưu vào khóa `PlayerPrefs` mang tên `ActiveRunSave_V1` theo chu kỳ tự lưu `5` giây, kèm kiểm tra `isAlive && playerHealth > 0f` (Hình 1.2 và Đoạn mã 1.1).

![Hình 1.2 Kiến trúc lưu trữ cục bộ PlayerPrefs và JSON trong Save Earth](figures/dtu_fig1_2_local_storage.png)
*Hình 1.2 Kiến trúc lưu trữ cục bộ PlayerPrefs và JSON trong Save Earth*

**Đoạn mã 1.1 Lưu và kiểm tra hợp lệ ván chơi dở JSON trong RunSaveManager.cs**

```csharp
public static void SaveRun(RunSaveData data)
{
    if (data == null || !data.isAlive || data.playerHealth <= 0f) { ClearSave(); return; }
    PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
    PlayerPrefs.Save();
}

public static bool TryLoad(out RunSaveData data)
{
    data = null;
    if (!PlayerPrefs.HasKey(SaveKey)) return false;
    string json = PlayerPrefs.GetString(SaveKey, string.Empty);
    if (string.IsNullOrEmpty(json)) return false;
    try { data = JsonUtility.FromJson<RunSaveData>(json); }
    catch { ClearSave(); data = null; return false; }
    if (data == null || !data.isAlive || data.playerHealth <= 0f) { ClearSave(); data = null; return false; }
    return true;
}
```

## 1.4. GIỚI THIỆU GIT VÀ GITHUB TRONG QUẢN LÝ MÃ NGUỒN

Dự án dùng Git kết hợp GitHub để kiểm soát phiên bản qua từng cột mốc tính năng (`Them boss`, `boss map 2`, `them boss 3`, `them cutsecen`, `Thay doi ux ui`, `Sua lai`). Với dự án Unity, Git giúp đối chiếu mã C# và khôi phục nhanh khi cấu trúc Scene `.unity` gặp sự cố, điển hình như phát hiện và gỡ bỏ tham chiếu thiếu `GUID` tại dòng `303` của cảnh `EndingCutscene.unity` trong giai đoạn rà soát cuối.

# CHƯƠNG II

# PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG

## 2.1. KHẢO SÁT THỰC TRẠNG

Qua khảo sát hai tựa game cùng thể loại (*Vampire Survivors* và *Brotato*) kết hợp kiểm thử các bản dựng thử nghiệm đầu tiên của Save Earth, đề tài xác định bốn vấn đề trọng tâm cần xử lý ngay từ khâu thiết kế (Hình 2.1):

- Rút gọn thời lượng ván chơi dài 20–30 phút thành cấu trúc 3 màn tuyến tính kèm cơ chế tự lưu JSON (`ActiveRunSave_V1`) mỗi `5` giây để tiếp tục bất kỳ lúc nào qua nút `CONTINUE`.
- Thay phông Pixel ASCII `ThaleahFat_TTF` bị lỗi dấu tiếng Việt bằng cơ chế fallback phông hệ điều hành chuẩn `SDFAA` trong `RuntimeFontHelper.cs`.
- Khắc phục sai lệch giao tranh gồm nhân vật tự xoay mặt xuống khi thả phím `WASD`, máu hiển thị thập phân lẻ (`9.4475 / 10`), Boss quay lưng và vẫn cộng kinh nghiệm `EXP`.
- Đồng bộ giao diện Pixel Art bằng khung `9-slice` `24x24` nền `#1C263B`, thay thanh kéo âm lượng mặc định bằng `FilledVolumeBar` và bổ sung cần gạt chạm `MobileTouchControls`.
![Hình 2.1 Đối chiếu các sản phẩm hành động sinh tồn 2D tương đồng với Save Earth](figures/dtu_fig2_1_similar_games.png)
*Hình 2.1 Đối chiếu các sản phẩm hành động sinh tồn 2D tương đồng với Save Earth*

## 2.2. CÁC ĐỐI TƯỢNG TƯƠNG TÁC VỚI HỆ THỐNG

Trong phạm vi trò chơi chơi đơn ngoại tuyến không đăng nhập tài khoản máy chủ, hệ thống xác định hai nhóm tác nhân tương tác chính (Bảng 2.1).

*Bảng 2.1 Các tác nhân tương tác với hệ thống Save Earth*

| STT | Tên tác nhân | Mô tả vai trò trong hệ thống Save Earth |
| --- | --- | --- |
| 1 | Người chơi; (PC / Android) | Xem Loading và Cắt cảnh mở đầu (hoặc bỏ qua); đọc Hướng dẫn và About; chỉnh âm lượng Music/SFX; xem Bảng xếp hạng 3 độ khó; chọn độ khó hoặc tiếp tục ván dở (Continue); di chuyển WASD/Joystick, lướt Dash, thu EXP nâng cấp 3 vũ khí, đấu 3 Boss, tạm dừng và xem kết quả Thất bại/Chiến thắng. |
| 2 | Nhà phát triển /; Cấu hình dữ liệu | Thiết lập chỉ số quái gốc trong EnemyDatabaseSO, cấu hình 6 đợt quái và hệ số nhân cho 3 bản đồ trong MapDataSO, hiệu chỉnh bảng stats 3 vũ khí trong cảnh Game.unity, quản lý Git/GitHub và đóng gói PC/Android. |

## 2.3. SƠ ĐỒ USECASE SỬ DỤNG (USECASE DIAGRAM)

### 2.3.1. Use case tổng quát

- Sơ đồ Use case tổng quát cho Người chơi (PC / Android):
![Hình 2.2 Use case tổng quát của Người chơi (PC / Android)](figures/dtu_uc_general_player.png)
*Hình 2.2 Use case tổng quát của Người chơi (PC / Android)*

- Sơ đồ Use case tổng quát cho Nhà phát triển / Quản trị cấu hình:
![Hình 2.3 Use case tổng quát của Nhà phát triển / Cấu hình dữ liệu](figures/dtu_uc_general_dev.png)
*Hình 2.3 Use case tổng quát của Nhà phát triển / Cấu hình dữ liệu*

### 2.3.2. Use case chi tiết

#### 2.3.2.1. Use case khởi động và xem cắt cảnh mở đầu

![Hình 2.4 Use case khởi động và xem cắt cảnh mở đầu](figures/dtu_uc01.png)
*Hình 2.4 Use case khởi động và xem cắt cảnh mở đầu*

#### 2.3.2.2. Use case xem bảng hướng dẫn và thông tin dự án

![Hình 2.5 Use case xem bảng hướng dẫn và thông tin dự án](figures/dtu_uc02.png)
*Hình 2.5 Use case xem bảng hướng dẫn và thông tin dự án*

#### 2.3.2.3. Use case cài đặt âm lượng hệ thống

![Hình 2.6 Use case cài đặt âm lượng hệ thống](figures/dtu_uc03.png)
*Hình 2.6 Use case cài đặt âm lượng hệ thống*

#### 2.3.2.4. Use case xem bảng xếp hạng theo độ khó

![Hình 2.7 Use case xem bảng xếp hạng theo độ khó](figures/dtu_uc04.png)
*Hình 2.7 Use case xem bảng xếp hạng theo độ khó*

#### 2.3.2.5. Use case chọn độ khó và bắt đầu ván mới

![Hình 2.8 Use case chọn độ khó và bắt đầu ván mới](figures/dtu_uc05.png)
*Hình 2.8 Use case chọn độ khó và bắt đầu ván mới*

#### 2.3.2.6. Use case tiếp tục ván chơi dở (Continue)

![Hình 2.9 Use case tiếp tục ván chơi dở (Continue)](figures/dtu_uc06.png)
*Hình 2.9 Use case tiếp tục ván chơi dở (Continue)*

#### 2.3.2.7. Use case di chuyển, giữ hướng mặt và lướt nhanh (Dash)

![Hình 2.10 Use case di chuyển, giữ hướng mặt và lướt nhanh (Dash)](figures/dtu_uc07.png)
*Hình 2.10 Use case di chuyển, giữ hướng mặt và lướt nhanh (Dash)*

#### 2.3.2.8. Use case chiến đấu tự động, thu thập EXP và nâng cấp

![Hình 2.11 Use case chiến đấu tự động, thu thập EXP và nâng cấp](figures/dtu_uc08.png)
*Hình 2.11 Use case chiến đấu tự động, thu thập EXP và nâng cấp*

#### 2.3.2.9. Use case giao chiến Boss và chuyển màn SkyBeam

![Hình 2.12 Use case giao chiến Boss và chuyển màn SkyBeam](figures/dtu_uc09.png)
*Hình 2.12 Use case giao chiến Boss và chuyển màn SkyBeam*

#### 2.3.2.10. Use case tạm dừng (Pause) và tự động lưu JSON

![Hình 2.13 Use case tạm dừng và tự động lưu JSON](figures/dtu_uc10.png)
*Hình 2.13 Use case tạm dừng và tự động lưu JSON*

#### 2.3.2.11. Use case xử lý thất bại và cắt cảnh chiến thắng

![Hình 2.14 Use case xử lý thất bại và cắt cảnh chiến thắng](figures/dtu_uc11.png)
*Hình 2.14 Use case xử lý thất bại và cắt cảnh chiến thắng*

#### 2.3.2.12. Use case cấu hình ScriptableObject và đóng gói sản phẩm

![Hình 2.15 Use case cấu hình ScriptableObject và đóng gói sản phẩm](figures/dtu_uc12.png)
*Hình 2.15 Use case cấu hình ScriptableObject và đóng gói sản phẩm*

## 2.4. THIẾT KẾ MÔ HÌNH DỮ LIỆU CẤU HÌNH VÀ LƯU TRỮ

### 2.4.1. Lựa chọn giải pháp lưu trữ

Vì đặc thù game sinh tồn chơi đơn hoạt động ngoại tuyến, hệ thống không dùng máy chủ hay cơ sở dữ liệu quan hệ SQL. Dữ liệu được tách thành hai lớp lưu trữ ngay trên thiết bị: tài sản `.asset` của `ScriptableObject` dùng cho thiết kế màn chơi, quái vật và thông số nâng cấp; và khóa `PlayerPrefs` (chuỗi JSON từ `JsonUtility` kết hợp giá trị đơn lẻ) dùng cho lưu ván dở, bảng xếp hạng theo 3 độ khó và tùy chọn âm lượng.

### 2.4.2. Lược đồ dữ liệu

- **enemy_definition** *(enemyId, enemyName, enemyPrefab, destroyEffect, baseHealth, baseMoveSpeed, baseDamage, baseExperience, pushTime):* Lưu 4 quái thường (`enemy1..3`, `energy_enemy`) và 3 Boss (`boss1..3`, máu gốc `650/675/700`, ép `EXP = 0` khi `isBoss == true`) trong `EnemyDatabase.asset`.
- **map_data_so** *(mapId, mapName, enemyDatabase, healthMultiplier, damageMultiplier, speedMultiplier, expMultiplier, waves, enemyOverrides):* Cấu hình 3 bản đồ (`Green Meadow`, `Scorching Desert`, `Abyssal Volcano`) trong `Map1..3.asset` với hệ số tăng tiến theo màn.
- **wave_config** *(mapId, enemyId, initialSpawnInterval, enemiesPerWave):* Quy định 6 đợt sinh quái mỗi bản đồ (tổng `65` / `70` / `75` quái ở Map 1/2/3), được sao chép sang `runtimeWaves` lúc chạy.
- **enemy_map_override** *(mapId, enemyId, healthMultiplier, damageMultiplier, speedMultiplier, expMultiplier):* Ghi đè ngoại lệ hệ số quái/Boss trên từng bản đồ cụ thể (giá trị tối thiểu `0.1`).
- **weapon_stats_config** *(weaponLevel, cooldown, duration, damage, range, speed, amount, description):* Lưu thông số nâng cấp cho `DirectionalWeapon` (11 cấp), `SpinWeapon` (12 cấp) và `AreaWeapon` (11 cấp) trong `Game.unity` hoặc `WeaponDataSO`.
- **run_save_data** *(saveKey, isAlive, mapIndex, difficulty, gameTime, hasPendingLevelUp, playerPosX, playerPosY, playerHealth, playerMaxHealth, moveSpeed, experience, currentLevel, lastDirX, lastDirY, waveNumber, bossSpawned, weapons, waves, activeEnemies):* Ảnh chụp trạng thái trận đấu tự lưu mỗi `5s` dưới khóa `ActiveRunSave_V1` trong `PlayerPrefs`.
- **weapon_save_data / wave_save_data / enemy_save_data** *(weaponId, level | spawnTimer, currentSpawnInterval, spawnedEnemyCount | enemyId, posX, posY, health, isBoss):* Các danh sách lồng trong `run_save_data` phục vụ khôi phục chính xác cấp vũ khí, tiến độ đợt quái và tọa độ/máu quái đang sống.
- **leaderboard_entry & audio_preferences** *(difficultyIndex, rankSlot, survivalTime, mapReached | MusicVolume, SFXVolume, SelectedDifficulty):* Lưu 5 kỷ lục `survivalTime` cao nhất cho mỗi độ khó (`LB_<Difficulty>_<Slot>`) cùng hai mức âm lượng `0..1` trong `PlayerPrefs`.

### 2.4.3. Sơ đồ quan hệ dữ liệu

![Hình 2.16 Sơ đồ quan hệ dữ liệu cấu hình (.asset) và lưu trữ cục bộ (PlayerPrefs)](figures/dtu_erd_diagram.png)
*Hình 2.16 Sơ đồ quan hệ dữ liệu cấu hình (.asset) và lưu trữ cục bộ (PlayerPrefs)*

*Bảng 2.2 Tổng hợp các nhóm thực thể cấu hình và lưu trữ cục bộ trong Save Earth*

| Nhóm dữ liệu | Cơ chế lưu trữ / Tệp nguồn | Chu kỳ cập nhật & Ràng buộc toàn vẹn |
| --- | --- | --- |
| `EnemyDatabaseSO` & `MapDataSO` | `EnemyDatabase.asset`, `Map1..3.asset` | Tĩnh tại lúc biên dịch; runtime chỉ đọc bản sao `runtimeWaves`. |
| `WeaponStats` (3 vũ khí) | Scene `Game.unity` (`WeaponDataSO` dự phòng) | Tĩnh theo từng cấp; `ResetWeaponState()` đưa cấp về 0 khi sang màn. |
| `RunSaveData` | `PlayerPrefs["ActiveRunSave_V1"]` (JSON) | Tự lưu mỗi `5s` & khi Pause/Thoát; xóa ngay khi chết hoặc phá đảo. |
| `LeaderboardManager` | `PlayerPrefs` (`LB_<Diff>_<0..4>`) | Cập nhật khi thua hoặc thắng Màn 3; giữ tối đa 5 mốc `survivalTime`. |
| Cài đặt âm lượng & độ khó | `PlayerPrefs` (`MusicVolume`, `SFXVolume`) | Lưu tức thời khi kéo `FilledVolumeBar`, nạp lại khi khởi động. |

# CHƯƠNG III

# CÀI ĐẶT VÀ KIỂM THỬ

## 3.1. KẾT QUẢ THỰC HIỆN

### 3.1.1. Luồng 5 cảnh và giao diện Pixel Art 9-slice tiếng Việt

Toàn bộ trò chơi kết nối tuần tự qua 5 cảnh trong `EditorBuildSettings` (`Loading -> OpeningCutscene -> Main Menu -> Game -> EndingCutscene` — Hình 3.1). Để thống nhất thẩm mỹ Pixel Art theo góp ý của giảng viên hướng dẫn và khắc phục lỗi thiếu dấu tiếng Việt của phông `ThaleahFat_TTF`, `ProceduralArtHelper.cs` và `PixelModalUIHelper.cs` tạo lập khung `9-slice` kích thước `24x24` nền `#1C263B`, kết hợp `RuntimeFontHelper.cs` đăng ký bảng fallback động `RuntimeUnicodeSDF` (`SDFAA`, atlas `1024x1024`) phủ đủ ký tự tiếng Việt có dấu trên mọi nhãn và nút bấm (Hình 3.2).

![Hình 3.1 Kiến trúc chuyển cảnh 5 Scene trong Save Earth](figures/dtu_scr_01_scenes_flow.png)
*Hình 3.1 Kiến trúc chuyển cảnh 5 Scene trong Save Earth*

![Hình 3.2 Hệ thống khung 9-slice #1C263B, nút bấm 5 tông màu và bảng phông tiếng Việt động](figures/fig3_1_pokemon_ui.png)
*Hình 3.2 Hệ thống khung 9-slice #1C263B, nút bấm 5 tông màu và bảng phông tiếng Việt động*

### 3.1.2. Màn hình Loading hai chế độ và Cắt cảnh mở đầu tiếng Việt

Cảnh `Loading.unity` (`LoadingController.cs`) vận hành theo hai chế độ: nạp tài nguyên khởi đầu (`2.35s`) kèm thiết lập `Application.targetFrameRate = 60` và nạp chuyển vào trận đấu (`2.5s`) khi chọn xong độ khó (Hình 3.3). Kế tiếp, `OpeningCutscene.unity` trình chiếu 4 hồi dẫn truyện tiếng Việt nói về thảm họa thiên thạch và hành trình Chiến binh bảo vệ Trái Đất, hỗ trợ nút `BỎ QUA >>` hoặc phím `Space`/`Return`/`Escape` để vào thẳng Menu chính (Hình 3.4).

![Hình 3.3 Màn hình Loading hai chế độ: khởi động hệ thống và vào trận đấu](figures/dtu_scr_02_loading_dual.png)
*Hình 3.3 Màn hình Loading hai chế độ: khởi động hệ thống và vào trận đấu*

![Hình 3.4 Cắt cảnh mở đầu 4 hồi tiếng Việt kèm nút bỏ qua nhanh](figures/fig2_2_opening_cutscene.png)
*Hình 3.4 Cắt cảnh mở đầu 4 hồi tiếng Việt kèm nút bỏ qua nhanh*

### 3.1.3. Menu chính, Hướng dẫn chơi, About, Âm lượng và Bảng xếp hạng

Màn hình `Main Menu.unity` (`MenuManager.cs` và `MainMenuVisualsController.cs`) bố trí 5 nút chính (`START GAME`, `CONTINUE`, `LEADERBOARD`, `AUDIO`, `QUIT GAME`), nút `? HƯỚNG DẪN` và nút `ABOUT` (Hình 3.5). Theo góp ý chỉnh sửa thực tế, dòng tên GVHD được gỡ khỏi chân trang Menu và tách vào hộp thoại `About` (`Tác giả: Đặng Quang Huy`) cùng `After Credits`; bảng Hướng dẫn chơi hiển thị tự động lúc mới vào Menu với nút `ĐÃ HIỂU - ĐÓNG` rõ chữ; phần cài đặt âm lượng thay thế `Slider` mặc định bằng thành phần 2 lớp `Image.Type.Filled` (`FilledVolumeBar.cs`); và Bảng xếp hạng hiển thị 5 kỷ lục `survivalTime` cho từng độ khó (Hình 3.6).

![Hình 3.5 Bố cục Menu chính, trạng thái nút Continue và hộp thoại chọn độ khó](figures/fig2_1_menu_showcase.png)
*Hình 3.5 Bố cục Menu chính, trạng thái nút Continue và hộp thoại chọn độ khó*

![Hình 3.6 Các hộp thoại About, Hướng dẫn, Cài đặt âm lượng FilledVolumeBar và Bảng xếp hạng](figures/dtu_scr_03_about_audio_lb.png)
*Hình 3.6 Các hộp thoại About, Hướng dẫn, Cài đặt âm lượng FilledVolumeBar và Bảng xếp hạng*

### 3.1.4. Chọn độ khó, Tạm dừng (Pause) và Lưu ván dở (Continue)

Người chơi lựa chọn giữa 3 độ khó `Easy`, `Normal` và `Hard` (hệ số `MapSelectionManager`), sau đó bước vào màn hình `Loading Gameplay` trước khi đáp xuống sàn đấu (Hình 3.7). Trong lúc chiến đấu, nhấn `ESC` hoặc `P` mở bảng `PAUSED` (`PauseMenuVisualsController.cs`) cho phép chỉnh âm lượng bằng `FilledVolumeBar` ngay khi `Time.timeScale = 0f`, bấm `RESUME` kích hoạt đếm ngược `3..2..1` bằng `Time.unscaledDeltaTime`, hoặc về Menu chính trong khi `RunSaveManager` đã tự lưu trạng thái sang khóa JSON `ActiveRunSave_V1` để lần sau bấm `CONTINUE` khôi phục nguyên tọa độ, máu, cấp vũ khí và quái đang sống.

![Hình 3.7 Giao diện Chọn độ khó, Tạm dừng trận đấu (Pause) và bảng Game Over](figures/fig3_2_modals_overview.png)
*Hình 3.7 Giao diện Chọn độ khó, Tạm dừng trận đấu (Pause) và bảng Game Over*

### 3.1.5. Giao diện chiến đấu HUD, điều khiển giữ hướng WASD và Android Touch

Trên giao diện chiến đấu `Game.unity` (`UIController.cs`), hàm `ApplyHealthDamage` quy đổi sát thương về số nguyên bằng `Mathf.RoundToInt` để thanh máu hiển thị gọn dạng `9 / 10` (thay cho số thập phân lẻ trước đó) kèm nháy đỏ nhân vật `0.22s`, còn thanh `EXP` khi đầy sẽ tạm dừng trận đấu mở `LevelUpPanel` chọn 1 trong 3 thẻ nâng cấp (Hình 3.8). Về điều khiển (`PlayerController.cs`), hệ thống lưu `lastMoveDirection` khác zero giúp nhân vật giữ nguyên hướng quay mặt khi thả phím `WASD`, hỗ trợ lướt `Dash` xuyên lớp `Enemies` trong `0.22s` (`4s` hồi chiêu, vẫn chặn tường map), đồng thời `MobileTouchControls.cs` dựng sẵn cần gạt ảo bán kính `72px` và nút `DASH` cho màn hình cảm ứng với cấu hình Android `com.SaveEarth.SaveEarth`, `AndroidMinSdkVersion = 23` (Hình 3.9).

![Hình 3.8 Thanh HUD hiển thị máu số nguyên, EXP, cảnh báo chiêu thức và bảng Level Up](figures/dtu_scr_04_hud_levelup.png)
*Hình 3.8 Thanh HUD hiển thị máu số nguyên, EXP, cảnh báo chiêu thức và bảng Level Up*

![Hình 3.9 Cơ chế giữ hướng quay mặt khi thả WASD, lướt Dash và MobileTouchControls](figures/fig3_3_player_facing_mobile.png)
*Hình 3.9 Cơ chế giữ hướng quay mặt khi thả WASD, lướt Dash và MobileTouchControls*

### 3.1.6. Hệ thống 3 vũ khí tự động, 3 bản đồ và 3 thủ lĩnh (Boss)

Nhân vật chiến đấu bằng 3 vũ khí kế thừa lớp `Weapon.cs` cấu hình trực tiếp danh sách `stats` trên cảnh `Game.unity` (Bảng 3.1 và Hình 3.10): `DirectionalWeapon` (11 cấp, tăng từ `1` lên `8` quả cầu trước khi chuyển bắn liên thanh `cooldown = 0.2s` ở cấp 11 `FINAL`), `SpinWeapon` (12 cấp, tăng từ `1` lên `10` quả cầu quay quanh nhân vật) và `AreaWeapon` (11 cấp, mở rộng bán kính vùng tối và rút ngắn chu kỳ gây sát thương xuống `0.3s`).

*Bảng 3.1 Tóm tắt tiến trình nâng cấp 3 vũ khí tự động trong cảnh Game.unity*

| Vũ khí (Số cấp) | Thông số cấp 1 | Thông số cấp tối đa (Final) | Vai trò chiến thuật & Lưu ý thiết lập |
| --- | --- | --- | --- |
| `DirectionalWeapon`; (11 cấp) | `CD 0.9s`, `DMG 4`, `SPD 6`, `AMT 1` | Cấp 11 `FINAL`: `CD 0.2s`, `DMG 4`, `SPD 9`, `AMT 4` | Bắn xuyên mục tiêu theo `lastMoveDirection` + độ lệch `[-0.2, 0.2]`; cấp 11 đánh đổi số tia lấy tốc độ xả liên thanh. |
| `SpinWeapon`; (12 cấp) | `CD 5s`, `DMG 2`, `RNG 1.5`, `SPD 3`, `AMT 1` | Cấp 12 `Final`: `CD 5s`, `DMG 5`, `RNG 4`, `SPD 1`, `AMT 10` | Quay bảo vệ cự ly gần theo tốc độ góc `90 * dt * speed`; giảm dần hệ số góc để ổn định vận tốc dài. |
| `AreaWeapon`; (11 cấp) | `CD 5s`, `DUR 3s`, `DMG 1`, `RNG 0.7`, `SPD 0.5` | Cấp 11 `Final`: `CD 4s`, `DUR 3s`, `DMG 4`, `RNG 1.6`, `SPD 0.3` | Đốt sát thương diện rộng theo chu kỳ `counter = speed` giây; reset sạch qua `ResetWeaponState()` khi qua màn. |

![Hình 3.10 Thông số và cơ chế tấn công của 3 nhóm vũ khí tự động trong Save Earth](figures/fig2_5_weapons.png)
*Hình 3.10 Thông số và cơ chế tấn công của 3 nhóm vũ khí tự động trong Save Earth*

Tiến trình dẫn người chơi lần lượt qua `Green Meadow` (65 quái / 6 đợt), `Scorching Desert` (70 quái / 6 đợt) và `Abyssal Volcano` (75 quái / 6 đợt), hạ cánh đầu mỗi màn bằng cột sáng trời `SkyBeamTransition` từ độ cao `11.5f` (Hình 3.11). Cuối mỗi bản đồ xuất hiện một thủ lĩnh thực thi `IBossController` (`BossController`, `Map2BossController`, `Map3BossController`), dùng chung bộ bài `SkillDeck` 4 kỹ năng xáo trộn Fisher-Yates không lặp liên tiếp (Hình 3.12 và Đoạn mã 3.1). Trong `Enemy.cs`, lỗi quay lưng của Boss đã được chuẩn hóa bằng `playerOnRight ^ invertFlipX`, ép `experienceToGive = 0` khi `isBoss == true`, và riêng Boss 2 gọi `TriggerScreenShake(0.26f, 0.30f)` cùng `TriggerImpactPulse(-0.32f, 0.28f)` khi đáp đất từ chiêu `SkyDiveSlam`.

![Hình 3.11 Tiến trình 3 bản đồ và cột sáng chuyển màn SkyBeamTransition](figures/fig2_7_level_layout.png)
*Hình 3.11 Tiến trình 3 bản đồ và cột sáng chuyển màn SkyBeamTransition*

![Hình 3.12 Cơ chế SkillDeck không lặp và bộ chiêu thức của 3 thủ lĩnh](figures/fig2_10_boss_ai.png)
*Hình 3.12 Cơ chế SkillDeck không lặp và bộ chiêu thức của 3 thủ lĩnh*

**Đoạn mã 3.1 Xáo trộn bộ bài 4 kỹ năng Fisher-Yates không lặp liên tiếp trong BossController.cs**

```csharp
private void RefillSkillDeck()
{
    skillDeck.Clear();
    skillDeck.Add(BossSkillType.RadialBarrage);
    skillDeck.Add(BossSkillType.Teleport);
    skillDeck.Add(BossSkillType.InvulnerableShield);
    skillDeck.Add(BossSkillType.BlindPlayer);
    for (int i = skillDeck.Count - 1; i > 0; i--)
    {
        int j = Random.Range(0, i + 1);
        (skillDeck[i], skillDeck[j]) = (skillDeck[j], skillDeck[i]);
    }
    if (lastCastSkill.HasValue && skillDeck.Count > 1 && skillDeck[0] == lastCastSkill.Value)
    {
        int swapIndex = Random.Range(1, skillDeck.Count);
        (skillDeck[0], skillDeck[swapIndex]) = (skillDeck[swapIndex], skillDeck[0]);
    }
}
```

### 3.1.7. Cắt cảnh Thất bại (Game Over) và Chiến thắng (After Credits)

Khi lượng máu nhân vật về 0, `DefeatCutsceneTransition.cs` phát chuỗi hiệu ứng ngã xuống trong `3.35s` (cho phép bấm bỏ qua sau `0.45s`) trước khi mở bảng `GAME OVER` hiển thị 4 thẻ thông số và huy hiệu `NEW BEST RECORD!` nếu lập kỷ lục. Khi đánh bại Boss Màn 3, hệ thống xóa save dở, ghi `survivalTime` vào bảng xếp hạng và chuyển sang `EndingCutscene.unity` (`EndingCutsceneController.cs`) trình diễn 4 hồi chiến thắng cùng 5 loạt pháo hoa và phần `After Credits` ghi nhận tác giả Đặng Quang Huy cùng GVHD Th.S Nguyễn Minh Đức (Hình 3.13).

![Hình 3.13 Cắt cảnh Thất bại Game Over (a) và Chiến thắng kèm After Credits (b)](figures/fig3_4_cutscenes_victory_defeat.png)
*Hình 3.13 Cắt cảnh Thất bại Game Over (a) và Chiến thắng kèm After Credits (b)*

## 3.2. KIỂM THỬ VÀ ĐÁNH GIÁ HỆ THỐNG

### 3.2.1. Kiểm thử chức năng (18 kịch bản kiểm thử)

Hệ thống được kiểm thử hộp đen trên Unity Play Mode (Windows PC) qua 18 kịch bản bao phủ toàn bộ 5 cảnh và cơ chế chiến đấu (Bảng 3.2); riêng phần chạy thực tế bản APK trên máy Android vật lý tại `TC-18` được ghi nhận rõ trạng thái chưa nghiệm thu.

*Bảng 3.2 Tóm tắt 18 kịch bản kiểm thử chức năng hệ thống Save Earth*

| Mã ca | Hạng mục kiểm thử | Kết quả quan sát thực tế | Trạng thái |
| --- | --- | --- | --- |
| TC-01 | Luồng 5 cảnh & GUID | Chuyển cảnh đúng thứ tự 5 Scene; hết lỗi thiếu GUID dòng 303 `EndingCutscene.unity`. | Đạt (PC) |
| TC-02 | Cắt cảnh mở đầu (TV) | Hiển thị đủ 4 hồi tiếng Việt có dấu; nút `BỎ QUA >>` vào ngay Menu chính. | Đạt (PC) |
| TC-03 | Hướng dẫn tân thủ | Hiện khi mở Menu; nút `ĐÃ HIỂU - ĐÓNG` rõ chữ; mở lại được qua nút góc phải. | Đạt (PC) |
| TC-04 | About & Gỡ GVHD Menu | Chân trang Menu sạch; bảng `VỀ CHÚNG TÔI` hiển thị tên tác giả Đặng Quang Huy. | Đạt (PC) |
| TC-05 | Độ khó & Loading 2.5s | Chọn `Easy`/`Normal`/`Hard` chuyển qua màn hình `Loading Gameplay` 2.5 giây. | Đạt (PC) |
| TC-06 | Hạ cánh cột sáng SkyBeam | Chiến binh hạ cánh từ độ cao `11.5f` ở đầu mỗi bản đồ 1, 2, 3. | Đạt (PC) |
| TC-07 | Giữ hướng mặt WASD | Thả phím `W/A/S/D` nhân vật vẫn giữ nguyên hướng mặt cuối cùng. | Đạt (PC) |
| TC-08 | Lướt Dash xuyên quái | Lướt tốc độ `11f` trong `0.22s` xuyên quái (CD `4s`), vẫn chặn tường bản đồ. | Đạt (PC) |
| TC-09 | Trừ máu số nguyên & nháy đỏ | HUD cập nhật dạng `9 / 10` qua `Mathf.RoundToInt`, chớp đỏ `0.22s` & rung camera. | Đạt (PC) |
| TC-10 | 3 Vũ khí & Level Up | Đầy thanh `EXP` mở chọn 3 thẻ nâng cấp (`11/12/11` cấp); chuyển màn reset sạch. | Đạt (PC) |
| TC-11 | Hướng lật & 0 EXP Boss | Boss luôn quay mặt đúng phía người chơi; tiêu diệt Boss trả đúng `0 EXP`. | Đạt (PC) |
| TC-12 | Boss 2 SkyDiveSlam & Đảo phím | Boss 2 đáp đất tạo rung camera; chiêu đảo phím `WASD` tác dụng trong `3s`. | Đạt (PC) |
| TC-13 | Boss 3 thiêu đốt & làm chậm | `BurnAura` trừ `1 HP / 0.85s`; `IntimidatingRoar` giảm tốc còn `0.45x` trong `3.5s`. | Đạt (PC) |
| TC-14 | Pause & FilledVolumeBar | Chỉnh 2 thanh `MUSIC`/`SFX` hoạt động khi `timeScale = 0`; đếm `Continue` `3..2..1`. | Đạt (PC) |
| TC-15 | Tự lưu & Continue JSON | Khôi phục chính xác màn, tọa độ, máu, cấp vũ khí và quái từ `ActiveRunSave_V1`. | Đạt (PC) |
| TC-16 | Cắt cảnh Thất bại Game Over | Chạy chuỗi ngã xuống `3.35s` (bỏ qua sau `0.45s`) rồi mở 4 thẻ kết quả. | Đạt (PC) |
| TC-17 | Chiến thắng & After Credits | Hạ Boss 3 xóa save cũ, lưu BXH và chạy 4 hồi pháo hoa + Credits GVHD. | Đạt (PC) |
| TC-18 | Bảng xếp hạng & Android APK | BXH lưu 5 mốc `survivalTime` trên PC; bản dựng APK máy Android thật cần test thêm. | Chưa test APK |

### 3.2.2. Kết quả ghi nhận hiệu năng FPS và RAM

Số liệu hiệu năng tổng hợp toàn phiên chơi ghi nhận đạt `60 FPS` trung bình trên PC (`50 FPS` thấp nhất, `350 MB` RAM) và `60 FPS` trung bình trên Android (`200 MB` RAM) như trình bày ở Bảng 3.3 và Hình 3.14 `[CẦN BỔ SUNG / RÀ SOÁT: Bổ sung cấu hình thiết bị đo và số liệu Unity Profiler tách riêng từng cảnh nếu hội đồng yêu cầu]`.

*Bảng 3.3 Kết quả ghi nhận hiệu năng FPS và RAM tổng hợp trên PC và Android*

| Phạm vi đo | FPS TB (PC) | FPS Min (PC) | RAM PC (MB) | FPS TB (Android) | RAM Android (MB) |
| --- | --- | --- | --- | --- | --- |
| Tổng hợp toàn phiên chơi | 60 | 50 | 350 | 60 | 200 |
| Chi tiết từng cảnh (Menu / Map 1–3) | [CẦN RÀ SOÁT] | [CẦN RÀ SOÁT] | [CẦN RÀ SOÁT] | [CẦN RÀ SOÁT] | [CẦN RÀ SOÁT] |

![Hình 3.14 Biểu đồ tổng hợp hiệu năng FPS và mức tiêu thụ RAM trên PC và Android](figures/dtu_fig3_14_profiler.png)
*Hình 3.14 Biểu đồ tổng hợp hiệu năng FPS và mức tiêu thụ RAM trên PC và Android*

### 3.2.3. Nhật ký 12 lỗi thực tế đã khắc phục (BUG-01 đến BUG-12)

Qua quá trình kiểm thử và tiếp thu góp ý từ giảng viên hướng dẫn, 12 lỗi thực tế đã được khoanh vùng và xử lý trực tiếp trong mã nguồn (Bảng 3.4 và Hình 3.15).

*Bảng 3.4 Nhật ký 12 lỗi thực tế đã xử lý trong quá trình phát triển Save Earth*

| Mã lỗi | Vấn đề thực tế | Giải pháp kỹ thuật đã áp dụng trong mã nguồn | Trạng thái |
| --- | --- | --- | --- |
| BUG-01 | Boss quay lưng ngược người chơi | Chuẩn hóa dấu lật `playerOnRight ^ invertFlipX` trong `Enemy.FixedUpdate()`. | Đã sửa |
| BUG-02 | Slider âm lượng lệch tông Pixel Art | Thay bằng `FilledVolumeBar.cs` sử dụng 2 lớp `Image.Type.Filled`. | Đã sửa |
| BUG-03 | Cắt cảnh mở đầu lỗi dấu tiếng Việt | Tạo `RuntimeFontHelper.cs` nạp fallback phông OS chuẩn `SDFAA`. | Đã sửa |
| BUG-04 | Pause & Game Over đơn điệu, thua đột ngột | Bổ sung `DefeatCutsceneTransition`, `PauseMenuVisualsController`, `GameOverVisualsController`. | Đã sửa |
| BUG-05 | Tiêu diệt Boss vẫn cộng EXP | Ép tường minh `experienceToGive = 0` trong `SetIsBoss(true)` và `Enemy.Init()`. | Đã sửa |
| BUG-06 | Thả phím WASD nhân vật quay xuống | Giữ `lastMoveDirection` khác zero trong `PlayerController.cs`. | Đã sửa |
| BUG-07 | Menu & Chọn độ khó màu gắt | Tái cấu trúc khung `9-slice` `24x24` `#1C263B` qua `ProceduralArtHelper` & `MainMenuModalStyler`. | Đã sửa |
| BUG-08 | Nút đóng Hướng dẫn mất chữ hoàn toàn | Gắn phông fallback `RuntimeUnicodeSDF` cho nút `ĐÃ HIỂU - ĐÓNG`. | Đã sửa |
| BUG-09 | Vào màn đột ngột; Boss 2 thiếu rung đất | Thêm `SkyBeamTransition.PlayHeroArrival` và `TriggerScreenShake`/`TriggerImpactPulse`. | Đã sửa |
| BUG-10 | Chữ tên GVHD gây rối mắt chân trang Menu | Gỡ khỏi Menu chính theo góp ý thầy; đưa vào `About` và `After Credits`. | Đã sửa |
| BUG-11 | Máu hiển thị thập phân lẻ `9.4475 / 10` | Làm tròn nguyên qua `Mathf.RoundToInt` trong `ApplyHealthDamage` và nháy đỏ. | Đã sửa |
| BUG-12 | Thiếu GUID dòng 303 & điều khiển Android | Gỡ tham chiếu lỗi tại `EndingCutscene.unity` và tích hợp `MobileTouchControls.cs`. | Đã sửa |

![Hình 3.15 Hình ảnh đối chiếu một số lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi sửa](figures/fig4_2_real_bugs.png)
*Hình 3.15 Hình ảnh đối chiếu một số lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi sửa*

Đánh giá kiến trúc: việc dùng `Instantiate`/`Destroy` cho đạn và quái giúp xóa sạch trạng thái cũ khi chuyển màn nhưng làm tăng chi phí cấp phát bộ nhớ ở vũ khí cấp cao; bảng `stats` vũ khí hiện nằm trên cảnh `Game.unity` nên `WeaponDataSO` mới ở mức khung mở rộng; và `LeaderboardManager` đang xếp hạng theo `survivalTime` mà chưa tách riêng người chơi phá đảo Màn 3.

# KẾT LUẬN

Báo cáo đã tóm tắt đầy đủ quá trình phân tích, thiết kế, cài đặt và kiểm thử trò chơi hành động sinh tồn 2D Pixel Art Save Earth xây dựng bằng ngôn ngữ C# trên Unity 6 (`6000.0.24f1`) với 5 cảnh và 48 tệp mã nguồn.

### Ưu điểm:

- Hoàn thành mô hình phân tích thiết kế gồm 2 tác nhân, Sơ đồ Use Case tổng quát và 12 Use Case chi tiết, 8 cấu trúc lược đồ dữ liệu và Sơ đồ quan hệ dữ liệu cấu hình `.asset` – lưu cục bộ `PlayerPrefs`.
- Cài đặt hoàn chỉnh vòng lặp sinh tồn 3 bản đồ, 3 độ khó, 3 vũ khí tự động, 3 thủ lĩnh theo giao diện `IBossController`, hệ thống cắt cảnh tiếng Việt (Mở đầu, Chuyển màn `SkyBeam`, Thất bại, Chiến thắng `After Credits`), lưu ván dở JSON và nút điều khiển `MobileTouchControls`.
- Xử lý triệt để 12 lỗi thực tế từ kiểm thử và góp ý của giảng viên hướng dẫn (quay mặt Boss, `0 EXP` Boss, giữ hướng `WASD`, làm tròn máu nguyên, fallback phông `SDF` tiếng Việt, rung đất Boss 2, giao diện `9-slice`).
### Điểm hạn chế:

- Số liệu hiệu năng (`60 FPS` TB / `50 FPS` Min / `350 MB` RAM PC; `60 FPS` TB / `200 MB` RAM Android) mới dừng ở mức tổng hợp toàn phiên chơi, chưa tách chi tiết theo từng cảnh trên Unity Profiler.
- Chưa hoàn tất đóng gói ký keystore tệp `.apk` để nghiệm thu thực tế trên điện thoại Android vật lý (`TC-18`) và chưa tách bảng `stats` vũ khí khỏi cảnh sang tài sản `WeaponDataSO`.
- Cơ chế `Instantiate`/`Destroy` đạn và quái chưa áp dụng `Object Pooling`; bảng xếp hạng mới sắp xếp thuần theo thời gian sinh tồn.
### Hướng phát triển:

- Hoàn tất xuất bản APK có ký Keystore trên Android, đo đạc Profiler chi tiết từng màn và bổ sung bảng nguồn gốc bản quyền tài sản trong `Assets/Art`, `Assets/Audio`.
- Áp dụng `Object Pooling` cho đạn `DirectionalWeapon`, chữ sát thương nổi và quái thường để tối ưu bộ nhớ khi giao tranh ở cấp độ vũ khí tối đa.
- Tách toàn bộ dữ liệu vũ khí sang `WeaponDataSO` và bổ sung tiêu chí xếp hạng riêng cho người chơi hoàn thành Màn 3 nhanh nhất.

# TÀI LIỆU THAM KHẢO

1. Unity Technologies, Unity 6 User Manual (Version 6000.0): 2D Game Development, Physics2D, ScriptableObjects & PlayerPrefs, https://docs.unity3d.com/Manual/index.html

2. Unity Technologies, Universal Render Pipeline (URP) 2D Renderer Guide, https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/manual/index.html

3. Unity Technologies, TextMeshPro Dynamic Fallback Fonts & SDF Documentation, https://docs.unity3d.com/Manual/com.unity.ugui.html

4. Unity Technologies, Cinemachine 3 Package Manual & Camera Noise Impulse, https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/index.html

5. Microsoft Learn, C# Programming Guide & .NET Serialization Documentation, https://learn.microsoft.com/en-us/dotnet/csharp/

6. Poncle, Vampire Survivors (Arena Survival Game Reference), https://store.steampowered.com/app/1794680/Vampire_Survivors/

7. Blobfish, Brotato (Top-Down Arena Wave & Weapon Upgrade Reference), https://store.steampowered.com/app/1942280/Brotato/

8. Khoa Công nghệ Thông tin – Trường Trí tuệ Nhân tạo & Thông tin, Đại học Duy Tân, Tài liệu hướng dẫn trình bày và mẫu Tóm tắt Khóa luận tốt nghiệp ngành CNTT (DTU Rivals), Đà Nẵng, 2026.
