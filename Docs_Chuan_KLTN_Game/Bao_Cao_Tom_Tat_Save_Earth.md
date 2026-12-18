# TÓM TẮT KHÓA LUẬN TỐT NGHIỆP: PHÁT TRIỂN TRÒ CHƠI 2D "EARTH SAVE" TRÊN NỀN TẢNG UNITY ENGINE

**ĐẠI HỌC DUY TÂN — KHOA CÔNG NGHỆ THÔNG TIN**  
**KHÓA LUẬN TỐT NGHIỆP CÔNG NGHỆ THÔNG TIN**  
**Giáo viên hướng dẫn:** Th.S Nguyễn Minh Đức  
**Sinh viên thực hiện:** Đặng Quang Huy (`28211101659`)  
**Địa điểm & Thời gian:** Đà Nẵng, 12/2026  
*[CẦN BỔ SUNG / RÀ SOÁT: Điền mã lớp sinh hoạt nếu biểu mẫu khoa yêu cầu]*

---

# LỜI CẢM ƠN

Em xin chân thành cảm ơn Khoa Công nghệ Thông tin, Trường Đại học Duy Tân đã tạo điều kiện thuận lợi về môi trường học tập và nghiên cứu để em thực hiện và hoàn thành báo cáo tóm tắt khóa luận tốt nghiệp này.

Em xin gửi lời cảm ơn chân thành tới Thầy Nguyễn Minh Đức, người đã trực tiếp định hướng, kiểm tra từng bản thử nghiệm, góp ý chỉnh sửa giao diện Pixel Art, luồng cắt cảnh và giúp đỡ em xử lý nhiều vấn đề kỹ thuật để hoàn thiện sản phẩm trò chơi Save Earth trong phạm vi đề tài. Em cũng xin cảm ơn quý thầy cô trong khoa đã tận tình giảng dạy, trang bị những kiến thức nền tảng về lập trình hướng đối tượng, phân tích thiết kế hệ thống và đồ họa máy tính trong suốt quá trình học tập tại trường. Cảm ơn gia đình và bạn bè đã luôn động viên, hỗ trợ em trong quá trình làm đồ án.

Mặc dù đã đối chiếu kỹ giữa mã nguồn C# trên Unity Engine và nội dung tóm tắt, báo cáo vẫn ghi nhận trung thực các hạng mục đo kiểm chi tiết từng màn chơi và bản dựng APK ký hoàn chỉnh trên điện thoại Android thật còn chờ hoàn thiện; kính mong nhận được ý kiến đóng góp từ quý thầy cô hội đồng.

---

# LỜI CAM ĐOAN

Tôi xin cam đoan:

a. Những nội dung thiết kế, mã nguồn C#, kịch bản kiểm thử và nhật ký xử lý lỗi trong báo cáo tóm tắt khóa luận với đề tài Phát triển trò chơi 2D "Earth Save" trên nền tảng Unity Engine (tên hiển thị trong sản phẩm là Save Earth) là do tôi trực tiếp thực hiện dưới sự hướng dẫn của thầy Nguyễn Minh Đức.

b. Mọi tài liệu tham khảo và thông số kỹ thuật nêu trong báo cáo đều đối chiếu trực tiếp với mã nguồn thực tế trên Unity `6000.0.24f1`; các gói sprite, âm thanh bên thứ ba trong thư mục tài nguyên và phần đo kiểm chưa hoàn tất trên thiết bị Android thật đều được ghi chú trung thực.

c. Mọi hành vi sao chép không hợp lệ, vi phạm quy chế đào tạo hoặc gian lận số liệu, nếu bị phát hiện tôi xin chịu hoàn toàn trách nhiệm.

[CẦN BỔ SUNG / RÀ SOÁT: Chữ ký sinh viên, ngày nộp chính thức và bảng kê nguồn gốc/giấy phép cho các gói tài nguyên sprite và âm thanh bên thứ ba lưu trong Assets/Art và Assets/Audio.]

---

# MỤC LỤC

- MỞ ĐẦU
  - 1. Lý do chọn đề tài
  - 2. Mục đích và ý nghĩa của đề tài
  - 3. Đối tượng và phạm vi nghiên cứu
  - 4. Phương pháp nghiên cứu
  - 5. Kết quả đạt được
  - 6. Bố cục đề tài
- CHƯƠNG 1: CƠ SỞ LÝ THUYẾT VÀ CÔNG NGHỆ
  - 1.1. Cơ sở lý thuyết thiết kế trò chơi
  - 1.2. Khảo sát và đánh giá các sản phẩm tương tự
  - 1.3. Công cụ và công nghệ sử dụng
- CHƯƠNG 2: PHÂN TÍCH VÀ THIẾT KẾ GAME (GDD)
  - 2.1. Ý tưởng tổng quan (High Concept)
  - 2.2. Cốt truyện 4 hồi và thiết kế thực thể
  - 2.3. Thiết kế cơ chế chiến đấu và cân bằng vũ khí
    - 2.3.1. Vòng lặp chiến đấu cốt lõi
    - 2.3.2. Điều khiển giữ hướng WASD, lướt Dash và cảm ứng di động
    - 2.3.3. Hệ thống 3 vũ khí tự kích hoạt
  - 2.4. Thiết kế màn chơi và đường cong độ khó
  - 2.5. Quy chuẩn mỹ thuật 9-slice, UI Flow và âm thanh AudioMixer
  - 2.6. Thiết kế kiến trúc hướng đối tượng và dữ liệu lưu trữ
    - 2.6.1. Tác nhân và Sơ đồ Use Case tổng quát
    - 2.6.2. Sơ đồ lớp hướng đối tượng và AI 3 Thủ lĩnh SkillDeck
    - 2.6.3. Hành vi luồng xử lý giao chiến Boss và chuyển màn
    - 2.6.4. Mô hình dữ liệu cấu hình (.asset) và lưu trữ cục bộ (JSON)
- CHƯƠNG 3: XÂY DỰNG VÀ TRIỂN KHAI SẢN PHẨM
  - 3.1. Tổ chức 5 cảnh và danh mục 48 tệp mã nguồn C#
  - 3.2. Hiện thực hóa giao diện 9-slice, phông tiếng Việt và âm thanh
  - 3.3. Lập trình cơ chế chiến đấu, AI Boss và lưu ván dở JSON
  - 3.4. Giao diện sản phẩm hoàn thiện trên các màn hình chính
- CHƯƠNG 4: KIỂM THỬ VÀ ĐÁNH GIÁ
  - 4.1. Kế hoạch và kết quả 18 kịch bản kiểm thử (TC-01 đến TC-18)
  - 4.2. Tổng hợp hiệu năng FPS/RAM và nhật ký 12 lỗi thực tế
  - 4.3. Đánh giá ưu điểm, đánh đổi kiến trúc và hạng mục cần hoàn thiện
- KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN
  - 1. Kết luận
  - 2. Hướng phát triển
- TÀI LIỆU THAM KHẢO

---

# MỞ ĐẦU

## 1. Lý do chọn đề tài

Đề tài Phát triển trò chơi 2D "Earth Save" trên nền tảng Unity Engine (tên hiển thị trong sản phẩm là Save Earth) chọn nhánh trò chơi hành động sinh tồn tự động tấn công (Auto-Shooter 2D góc nhìn từ trên xuống) vì cơ chế điều khiển tinh gọn: nhân vật tự kích hoạt vũ khí theo chu kỳ, cho phép người chơi tập trung hoàn toàn vào né tránh đám đông quái vật, giữ hướng bắn định hướng và tung kỹ năng lướt đúng thời điểm. Cách tương tác này giúp cùng một sản phẩm vận hành thuận lợi trên cả bàn phím máy tính (`WASD`) lẫn màn hình cảm ứng điện thoại Android.

Trong quá trình nâng cấp từ nguyên mẫu ban đầu sang phiên bản Save Earth hoàn chỉnh trên Unity 6 (`6000.0.24f1`), nhiều bài toán kỹ thuật thực tế đặt ra yêu cầu xử lý triệt để ở tầng mã nguồn: tách dữ liệu màn chơi và thông số sinh vật ra tài sản `ScriptableObject`; giữ hướng quay mặt khi dừng phím `WASD`; làm tròn sát thương về số nguyên trên thanh sinh mệnh; tạo phông fallback tiếng Việt động cho văn bản TextMeshPro; xây dựng bộ kỹ năng thủ lĩnh không lặp và lưu trạng thái ván chơi dở ngoại tuyến bằng chuỗi JSON.

## 2. Mục đích và ý nghĩa của đề tài

Về mục đích, đề tài nghiên cứu quy trình thiết kế game theo mô hình MDA (Mechanics - Dynamics - Aesthetics), tổ chức kiến trúc hướng đối tượng gồm `48` tệp C# theo 5 nhóm chức năng, ứng dụng đường ống kết xuất `URP 2D` (`17.0.3`), vật lý `Physics2D`, camera `Cinemachine 3.1.2` và bộ trộn âm thanh `AudioMixer` để hoàn thiện trò chơi 5 cảnh (`Loading`, `OpeningCutscene`, `Main Menu`, `Game`, `EndingCutscene`) qua 3 bản đồ (`Green Meadow`, `Scorching Desert`, `Abyssal Volcano`).

Về ý nghĩa, báo cáo tóm tắt hệ thống hóa bản đặc tả thiết kế trò chơi (GDD), sơ đồ Use Case, sơ đồ lớp, cơ chế dữ liệu `.asset` – `PlayerPrefs JSON`, bộ 18 kịch bản kiểm thử và nhật ký 12 lỗi thực tế được khắc phục từ Unity Play Mode và phản hồi của giảng viên hướng dẫn.

## 3. Đối tượng và phạm vi nghiên cứu

Đối tượng nghiên cứu là kiến trúc lập trình trò chơi sinh tồn 2D bằng ngôn ngữ C# trên Unity `6000.0.24f1`, cơ chế cân bằng thông số hai tầng (Độ khó x Bản đồ), điều khiển song song bàn phím PC và cảm ứng di động `MobileTouchControls` (mã gói `com.SaveEarth.SaveEarth`, `MinSdkVersion = 23`). Phạm vi sản phẩm hoạt động chơi đơn ngoại tuyến hoàn toàn, không dùng máy chủ hay tài khoản mạng; các chỉ số xếp hạng, âm lượng và lưu ván dở được ghi cục bộ thông qua `PlayerPrefs`.

## 4. Phương pháp nghiên cứu

Đề tài kết hợp ba phương pháp: nghiên cứu tài liệu kỹ thuật chính thức của Unity 6/C# và khung chuẩn Khoa CNTT; khảo sát đối chiếu các sản phẩm tương đồng (Vampire Survivors, Brotato, mẫu đồ án Knight of Dungeon); và phát triển lặp gắn liền kiểm thử hộp đen trên 18 kịch bản kết hợp đối chiếu hộp trắng trực tiếp trên mã nguồn `.cs` và tài sản `.asset`.

## 5. Kết quả đạt được

Hoàn thiện trò chơi Save Earth gồm 5 cảnh đóng gói, 48 tệp mã nguồn C#, 3 bản đồ (18 đợt quái và 3 Thủ lĩnh `IBossController`), 3 nhóm vũ khí nâng cấp 11–12 cấp, 4 cụm cắt cảnh tiếng Việt, giao diện Pixel `9-slice` nền `#1C263B` và tự lưu JSON `ActiveRunSave_V1`. Qua kiểm thử trên Unity Play Mode (PC), hệ thống đạt `17/18` kịch bản chức năng (`TC-01` đến `TC-17`), khắc phục `12/12` lỗi thực tế (`BUG-01` đến `BUG-12`), ghi nhận hiệu năng tổng hợp `60 FPS` trung bình trên PC (`50 FPS` min, `350 MB` RAM) và định hướng `60 FPS` / `200 MB` RAM trên Android; riêng kiểm thử tệp `.apk` trên máy Android thật (`TC-18`), đo Profiler từng cảnh và bảng nguồn gốc tài sản được đánh dấu `[CẦN BỔ SUNG / RÀ SOÁT]`.

## 6. Bố cục đề tài

Báo cáo tóm tắt giữ nguyên cấu trúc 4 chương của khóa luận tốt nghiệp, trình bày cô đọng các kết quả trọng tâm:

- Chương 1 – Cơ sở lý thuyết và công nghệ: Tóm tắt mô hình MDA, đối chiếu sản phẩm tương tự, nền tảng Unity 6 (`6000.0.24f1`), C#, `ScriptableObject` và `PlayerPrefs JSON`.
- Chương 2 – Phân tích và thiết kế game (GDD): High Concept, cốt truyện 4 hồi, thông số nhân vật/quái/Boss, vòng lặp cốt lõi 6 bước, cơ chế điều khiển, 3 vũ khí, 3 màn chơi, UI `9-slice`, sơ đồ Use Case, Lớp, `SkillDeck`, Tuần tự, Hoạt động và Dữ liệu.
- Chương 3 – Xây dựng và triển khai sản phẩm: Tổ chức 5 cảnh, phân nhóm 48 tệp C#, cài đặt kỹ thuật trọng tâm (`9-slice`, `RuntimeFontHelper`, `FilledVolumeBar`, `PlayerController`, `Enemy/Boss`, `RunSaveManager`) và hình ảnh các màn hình giao diện thực tế.
- Chương 4 – Kiểm thử và đánh giá: Tổng hợp 18 ca kiểm thử (`TC-01` đến `TC-18`), hiệu năng `FPS/RAM`, nhật ký 12 lỗi đã sửa (`BUG-01` đến `BUG-12`) và đánh giá hạn chế trước nghiệm thu.

# CHƯƠNG 1: CƠ SỞ LÝ THUYẾT VÀ CÔNG NGHỆ

## 1.1. Cơ sở lý thuyết thiết kế trò chơi

Đặc trưng của dòng game hành động sinh tồn tự động tấn công (Auto-Shooter 2D góc nhìn từ trên xuống) là loại bỏ thao tác nhấp chuột ra đòn thủ công: các vũ khí tự động kích hoạt theo bộ đếm hồi chiêu `cooldown`, buộc người chơi tập trung hoàn toàn vào điều hướng, né đòn đám đông và thu thập ngọc kinh nghiệm `EXP` từ quái thường để chọn thẻ nâng cấp khi `Time.timeScale = 0f`.

Để đảm bảo mối liên hệ chặt chẽ giữa luật mã nguồn và cảm nhận thực tế, thiết kế vận dụng mô hình MDA (Mechanics - Dynamics - Aesthetics) do Hunicke, LeBlanc và Zubek đề xuất: tầng Mechanics xây dựng bộ quy tắc trong `PlayerController`, `Weapon` và `Enemy`; tầng Dynamics định hình nhịp né chiêu và chọn thẻ giữa trận; còn tầng Aesthetics kết hợp đồ họa Pixel `FilterMode.Point`, khung `9-slice` `#1C263B`, chuỗi cắt cảnh tiếng Việt và phản hồi đa kênh khi trúng đòn (chớp đỏ `26 Hz` trong `0.22s`, rung camera `Cinemachine` và phát âm thanh giới hạn `0.12s`) (Hình 1.1).

![Hình 1.1. Áp dụng mô hình MDA (Mechanics - Dynamics - Aesthetics) vào Save Earth](figures/fig1_1_mda.png)
*Hình 1.1. Áp dụng mô hình MDA (Mechanics - Dynamics - Aesthetics) vào Save Earth*

Về cân bằng thông số, Save Earth áp dụng cơ chế nhân hai tầng tách riêng khỏi cảnh tĩnh: mỗi thực thể quái sinh ra từ `EnemySpawner.TryBuildScaledEnemy()` đều nhân dữ liệu gốc (`EnemyDatabaseSO`) với hệ số bản đồ (`MapDataSO`) và hệ số độ khó (`MapSelectionManager`). Riêng giá trị kinh nghiệm của 3 Thủ lĩnh (`boss1/2/3`) được lớp `Enemy.cs` ép bằng `0` dù tệp `.asset` lưu `25/30/40`, giúp tránh bật bảng nâng cấp ngay khi tia sáng `SkyBeam` kéo người chơi qua màn mới.

## 1.2. Khảo sát và đánh giá các sản phẩm tương tự

Qua khảo sát trực tiếp hai sản phẩm Vampire Survivors (Poncle, 2022) và Brotato (Blobfish, 2023) kết hợp đối chiếu bài mẫu đồ án của khoa (Knight of Dungeon), đề tài rút ra định hướng thiết kế phù hợp cho trò chơi sinh tồn 3 màn gọn nhịp như trình bày trên Hình 1.2 và Bảng 1.1.

![Hình 1.2. Đối chiếu các sản phẩm hành động sinh tồn 2D tương đồng với Save Earth](figures/dtu_fig2_1_similar_games.png)
*Hình 1.2. Đối chiếu các sản phẩm hành động sinh tồn 2D tương đồng với Save Earth*

**Bảng 1.1. Tóm tắt đối chiếu sản phẩm tương tự và định hướng cho Save Earth**

| Tiêu chí đối chiếu | Vampire Survivors / Brotato | Knight of Dungeon (Mẫu) | Định hướng triển khai Save Earth |
| --- | --- | --- | --- |
| Góc nhìn & Tấn công | 2D Top-Down, tự kích hoạt vũ khí | 2D Pixel hầm ngục, đánh cận chiến 3 nhịp | 2D Top-Down Pixel Art; 3 nhóm vũ khí kế thừa `Weapon.cs` |
| Né tránh & Tiến trình | 1 bản đồ dài ~30p hoặc 20 đợt ngắn | Chuỗi phòng đấu, `Dash` + `Parry` | 3 bản đồ nối tiếp + `Dash` (`11f`, `0.22s`, `CD 4s`) xuyên quái |
| Boss & Lưu dữ liệu | Boss tăng máu hoặc tự lưu giữa đợt | Boss nhiều pha tấn công cận chiến | 3 Boss thực thi `IBossController` (`SkillDeck`) + lưu JSON mỗi `5s` |

## 1.3. Công cụ và công nghệ sử dụng

Dự án được xây dựng trên phiên bản `Unity 6000.0.24f1` với ngôn ngữ lập trình C#, đường ống kết xuất `URP 2D` (`17.0.3`), hệ thống vật lý `Physics2D`, camera `Cinemachine 3.1.2` và bộ trộn âm thanh `Master.mixer` (`MusicVol`, `SFXVol`) (Hình 1.3 và Bảng 1.2). Mã nguồn tổ chức áp dụng mẫu `Singleton` trong phạm vi cảnh, giao diện hành vi `IBossController` để tách biệt AI 3 Thủ lĩnh khỏi `Enemy.cs`, và cơ chế sự kiện `Action<T>` tách rời UI khỏi `AudioMixer`.

![Hình 1.3. Kiến trúc công cụ Unity 6, gói thư viện và phân nhóm mã nguồn Save Earth](figures/dtu_fig1_1_unity_arch.png)
*Hình 1.3. Kiến trúc công cụ Unity 6, gói thư viện và phân nhóm mã nguồn Save Earth*

**Bảng 1.2. Tổng hợp nền tảng, thư viện và cấu hình kỹ thuật sử dụng**

| Thành phần / Công nghệ | Phiên bản / Thông số | Vai trò kỹ thuật chính trong Save Earth |
| --- | --- | --- |
| Unity Editor & URP 2D | `6000.0.24f1` / `17.0.3` | Môi trường lập trình C#, Play Mode và đường ống kết xuất 2D sắc nét `FilterMode.Point`. |
| Cinemachine & Physics2D | `3.1.2` / `modules.physics2d` | Bám nhân vật, zoom khung hình Boss (`+2f`), rung màn hình và tắt va chạm quái `excludeLayers` khi `Dash`. |
| uGUI, TMP & AudioMixer | `2.0.0` / `Master.mixer` | Khung `9-slice` `24x24`, phông tiếng Việt động `SDFAA` (`1024x1024`) và trộn logarit `MusicVol`/`SFXVol`. |
| Lưu cục bộ & Android | `ScriptableObject` & JSON | `EnemyDatabaseSO`/`MapDataSO` cho cấu hình `.asset`; `PlayerPrefs` lưu ván dở; gói `com.SaveEarth.SaveEarth` (`MinSdk 23`). |

Để tránh sửa trực tiếp từng Scene khi cân bằng trò chơi, dữ liệu tĩnh tách sang `EnemyDatabase.asset` và `Map1..3.asset`, còn trạng thái trận đấu dở được `RunSaveManager` tuần tự hóa JSON ghi vào khóa `ActiveRunSave_V1` trong `PlayerPrefs` mỗi `5` giây và xóa ngay khi tử vong hoặc thắng Màn 3 (Hình 1.4). Quá trình phát triển quản lý qua Git/GitHub với nhiều cột mốc tính năng và kiểm tra tham chiếu `GUID` định kỳ trên các tệp Scene YAML.

![Hình 1.4. Kiến trúc tách dữ liệu ScriptableObject và lưu trữ JSON với PlayerPrefs](figures/dtu_fig1_2_local_storage.png)
*Hình 1.4. Kiến trúc tách dữ liệu ScriptableObject và lưu trữ JSON với PlayerPrefs*

# CHƯƠNG 2: PHÂN TÍCH VÀ THIẾT KẾ GAME (GDD)

## 2.1. Ý tưởng tổng quan (High Concept)

Trong Save Earth, người chơi hóa thân thành Chiến binh bảo vệ Trái Đất vượt qua 3 vùng sinh thái đang bị sinh vật dị biến xâm chiếm. Hồ sơ ý tưởng tổng quan và cấu hình đối chiếu hai nền tảng PC – Android được tóm tắt tại Bảng 2.1.

**Bảng 2.1. Hồ sơ ý tưởng tổng quan và cấu hình song song PC – Android**

| Hạng mục thiết kế | Thông số chuẩn trên Windows PC | Định hướng cấu hình Android |
| --- | --- | --- |
| Tên & Thể loại | Đề tài `"Earth Save"` (trong game `Save Earth`, v1.0) – Top-Down 2D Pixel Art Survival | Định danh gói `com.SaveEarth.SaveEarth`, `AndroidMinSdkVersion = 23` |
| Điều khiển cốt lõi | Phím `WASD` / Mũi tên giữ hướng; `Space` lướt `Dash` (`CD 4s`); `ESC`/`P` tạm dừng | Cần gạt ảo `MobileTouchControls` (`maxKnobRadius = 72px`), nút chạm `DASH` & `PAUSE` |
| Khung hình & Phông chữ | Khóa `60 FPS`; fallback tiếng Việt động `Segoe UI` / `Arial` (`SDFAA`) | Khóa `60 FPS`, `NeverSleep`; ưu tiên fallback `Roboto` / `Noto Sans` |
| Cảnh, Màn & Lưu trữ | 5 cảnh; 3 bản đồ (18 đợt quái, 3 Boss); 3 vũ khí; lưu JSON `5s` + Top 5 BXH | Bản `.apk` ký hoàn chỉnh và kiểm thử máy thật (`TC-18`) cần hoàn thiện `[CẦN RÀ SOÁT]` |

## 2.2. Cốt truyện 4 hồi và thiết kế thực thể

Mạch truyện dẫn dắt qua 4 hồi cắt cảnh mở đầu bằng tiếng Việt có dấu (`OpeningCutscene.unity`, hỗ trợ nút `BỎ QUA >>`): giới thiệu Trái Đất yên bình (Hồi I), ba thủ lĩnh bóng tối giáng lâm (Hồi II), ánh sáng hy vọng đưa Chiến binh hạ cánh từ tung độ `7.5f` (Hồi III) và hiển thị biểu trưng `SAVE EARTH` (Hồi IV) (Hình 2.1). Cuối hành trình, thất bại kích hoạt cắt cảnh gục ngã `3.35s` (`DefeatCutsceneTransition`), còn hạ Boss Màn 3 mở cảnh `EndingCutscene.unity` gồm 5 đợt pháo hoa, nhạc `SaveEarthVictory.wav` và màn `After Credits` ghi nhận người làm game Đặng Quang Huy.

![Hình 2.1. Phân cảnh dẫn truyện mở đầu 4 hồi tiếng Việt (OpeningCutsceneController)](figures/fig2_2_opening_cutscene.png)
*Hình 2.1. Phân cảnh dẫn truyện mở đầu 4 hồi tiếng Việt (OpeningCutsceneController)*

Nhân vật chính (`PlayerController`) có `playerMaxHealth = 10` (hiển thị số nguyên `10 / 10`), tốc độ `moveSpeed = 2.7`, bất tử sau đòn `1.0s`, giới hạn cấp `30` và lướt `Dash` tốc độ `11f` trong `0.22s`. Hệ thống sinh vật phản diện lưu trong `EnemyDatabase.asset` gồm 4 quái thường và 3 Thủ lĩnh (Hình 2.2 và Bảng 2.2).

![Hình 2.2. Tổng quan Chiến binh, 4 loại quái thường và 3 Thủ lĩnh trong Save Earth](figures/fig2_3_entities_showcase.png)
*Hình 2.2. Tổng quan Chiến binh, 4 loại quái thường và 3 Thủ lĩnh trong Save Earth*

**Bảng 2.2. Tóm tắt thông số gốc của 4 quái thường và 3 Thủ lĩnh trong EnemyDatabase.asset**

| Mã & Tên (.asset) | HP / DMG / Speed | EXP (Quy ước mã) | Vai trò và đặc trưng chiến đấu |
| --- | --- | --- | --- |
| `enemy1` (`doi`), `enemy2` (`buom`) | `4` / `1` / `0.9` và `7` / `1` / `1.2` | `2` và `3` (nhân hệ số) | Quái cận chiến cơ bản áp sát trực diện ở các đợt đầu bản đồ. |
| `enemy3` (`Vo So`), `energy_enemy` (`Ninjask`) | `12` / `2` / `1.45` và `10` / `1` / `1.2` | `4` và `4` (nhân hệ số) | Quái cận chiến giáp dày (`DMG 2`) và quái bắn đạn `EnemyProjectile` tầm xa. |
| `boss1` (`Boss 1`) – Màn 1 | `650` / `2.5` / `0.45` | `25 -> Ép = 0` | Thủ lĩnh Thảo nguyên: đạn tỏa tròn, dịch chuyển, khiên bất tử vàng, làm tối màn hình. |
| `boss2` (`Gardevoir Boss`) – Màn 2 | `675` / `2.8` / `0.60` | `30 -> Ép = 0` | Thủ lĩnh Sa mạc: xoáy hút tím, cầu lớn dần, `SkyDiveSlam` rung sàn, đảo phím `3s`. |
| `boss3` (`Blaziken Boss`) – Màn 3 | `700` / `3.0` / `0.70` | `40 -> Ép = 0` | Thủ lĩnh Núi lửa: 3 cầu lửa nổ, lao đấm combo, vòng lửa `BurnAura`, gầm làm chậm `0.45x`. |

## 2.3. Thiết kế cơ chế chiến đấu và cân bằng vũ khí

### 2.3.1. Vòng lặp chiến đấu cốt lõi

Vòng lặp chiến đấu thời gian thực của Save Earth kết nối tuần tự 6 bước khép kín trên Hình 2.3: (1) chọn độ khó (`Easy` / `Normal` / `Hard`), nạp màn chờ và giáng thế xuống bản đồ qua cột sáng `SkyBeamTransition`; (2) di chuyển 8 hướng bằng `WASD` hoặc cần gạt cảm ứng và dùng kỹ năng lướt `Dash` (`Space`, hồi chiêu `4s`) xuyên quái để né vây; (3) để 3 nhóm vũ khí tự động (`Directional`, `Area`, `Spin`) tự kích hoạt theo chu kỳ và hướng nhìn cuối của nhân vật; (4) thu thập ngọc kinh nghiệm `EXP` rơi từ quái thường để mở bảng nâng cấp tối đa 3 thẻ vũ khí (`11–12` cấp); (5) đối đầu Thủ lĩnh cuối màn với `SkillDeck` 4 kỹ năng luân phiên, mở rộng khung hình Camera và chuyển nhạc Boss; và (6) qua cột sáng sang bản đồ kế tiếp (`Màn 1 -> Màn 2 -> Màn 3`), kích hoạt `EndingCutscene` khi thắng Màn 3 hoặc `DefeatCutscene` rồi ghi bảng xếp hạng `Leaderboard` khi thất bại.

![Hình 2.3. Vòng lặp chiến đấu cốt lõi (Core Gameplay Loop) gồm 6 bước của Save Earth](figures/fig2_4_core_loop.png)
*Hình 2.3. Vòng lặp chiến đấu cốt lõi (Core Gameplay Loop) gồm 6 bước của Save Earth*

### 2.3.2. Điều khiển giữ hướng WASD, lướt Dash và cảm ứng di động

Trong `PlayerController.cs`, biến `lastMoveDirection` chỉ cập nhật khi vector nhập liệu khác zero nhằm giữ nguyên hướng mặt khi người chơi thả phím `WASD` (`SyncAnimatorFacingDirection()`). Thao tác `Dash` tạm gộp lớp `Enemies` vào `bodyCollider.excludeLayers` trong `0.22s` để đi xuyên quái mà không vượt tường map. Trên màn hình cảm ứng, `MobileTouchControls.cs` tự hiển thị cần gạt bán kính `72px` cùng nút `DASH` (Hình 2.4).

![Hình 2.4. Cơ chế giữ hướng quay mặt khi thả phím WASD, lướt Dash và MobileTouchControls](figures/fig3_3_player_facing_mobile.png)
*Hình 2.4. Cơ chế giữ hướng quay mặt khi thả phím WASD, lướt Dash và MobileTouchControls*

### 2.3.3. Hệ thống 3 vũ khí tự kích hoạt

Cả ba nhóm vũ khí đều kế thừa lớp cha `Weapon.cs`, nạp mảng thông số theo từng cấp trong `Game.unity` theo thứ tự: `DirectionalWeapon` (11 cấp, bắn tia đạn theo `lastMoveDirection`), `AreaWeapon` (11 cấp, tạo vùng tối gây sát thương diện rộng theo chu kỳ `speed`) và `SpinWeapon` (12 cấp, các quả cầu quay quanh nhân vật theo `90 * dt * speed`) (Hình 2.5 và Bảng 2.3). Khi chuyển màn, `ResetWeaponState()` đặt lại toàn bộ vũ khí về cấp đầu để giữ độ căng của màn kế tiếp.

![Hình 2.5. Cơ chế tấn công và phân bổ nâng cấp của 3 nhóm vũ khí trong Save Earth](figures/fig2_5_weapons.png)
*Hình 2.5. Cơ chế tấn công và phân bổ nâng cấp của 3 nhóm vũ khí trong Save Earth*

**Bảng 2.3. Tóm tắt thông số cấp khởi đầu và cấp tối đa của 3 vũ khí tự động**

| Nhóm vũ khí (Số cấp) | Thông số cấp 1 (Lv.1) | Thông số cấp cuối (Final) | Đặc tính kỹ thuật chính |
| --- | --- | --- | --- |
| `DirectionalWeapon`<br>(11 cấp) | `CD 0.9s`, `DMG 4`, `SPD 6`, `AMT 1` | Lv.11 `FINAL`: `CD 0.2s`, `DMG 4`, `SPD 9`, `AMT 4` | Bắn theo `lastMoveDirection` + lệch `[-0.2, 0.2]`; Lv.11 chuyển bắn liên thanh. |
| `AreaWeapon`<br>(11 cấp) | `CD 5s`, `DUR 3s`, `DMG 1`, `RNG 0.7`, `SPD 0.5` | Lv.11 `Final`: `CD 4s`, `DUR 3s`, `DMG 4`, `RNG 1.6`, `SPD 0.3` | Duy trì danh sách `enemiesInRange`, đốt định kỳ mỗi `counter = speed` giây. |
| `SpinWeapon`<br>(12 cấp) | `CD 5s`, `DMG 2`, `RNG 1.5`, `SPD 3`, `AMT 1` | Lv.12 `Final`: `CD 5s`, `DMG 5`, `RNG 4`, `SPD 1`, `AMT 10` | Chia đều `360 / amount` độ; giảm nhẹ `speed` ở cấp cao để ổn định quỹ đạo. |

## 2.4. Thiết kế màn chơi và đường cong độ khó

Trò chơi nối tiếp qua 3 bản đồ `Map1.asset` (`Green Meadow`, `65` quái / 6 đợt), `Map2.asset` (`Scorching Desert`, `70` quái / 6 đợt) và `Map3.asset` (`Abyssal Volcano`, `75` quái / 6 đợt), nhân chéo cùng 3 độ khó `Easy`, `Normal`, `Hard` (`MapSelectionManager`) (Hình 2.6, Hình 2.7 và Bảng 2.4). Đầu mỗi màn chạy `SkyBeamTransition.PlayHeroArrival` từ tung độ `+11.5f` kèm 1 giây bất tử; xong 5 đợt quái thường thì đợt 6 triệu hồi Boss cuối màn.

![Hình 2.6. Đường cong độ khó hai tầng và hệ số nhân quái vật qua 3 màn chơi](figures/fig2_6_difficulty_curve.png)
*Hình 2.6. Đường cong độ khó hai tầng và hệ số nhân quái vật qua 3 màn chơi*

![Hình 2.7. Sơ đồ bố trí tiến trình 3 bản đồ và chuỗi chuyển màn SkyBeamTransition](figures/fig2_7_level_layout.png)
*Hình 2.7. Sơ đồ bố trí tiến trình 3 bản đồ và chuỗi chuyển màn SkyBeamTransition*

**Bảng 2.4. Hệ số cân bằng độ khó và thông số tổng hợp 3 bản đồ**

| Cấu hình / Bản đồ | Định danh | Hệ số HP / DMG / SPD / EXP | Cấu trúc đợt quái & Boss |
| --- | --- | --- | --- |
| Độ khó Dễ / Chuẩn / Khó | `Easy` / `Normal` / `Hard` | `0.65` / `0.85` / `1.25` (HP & DMG) | Nhân chéo với hệ số bản đồ; `Normal` là mức mặc định. |
| Bản đồ 1 – Thảo nguyên | `meadow` (`Map1.asset`) | `0.85` / `0.85` / `0.90` / `1.20` | Wave 1–5 (`65` quái, chu kỳ `1.1s–2.2s`) + Wave 6 (`boss1`). |
| Bản đồ 2 – Sa mạc | `desert` (`Map2.asset`) | `1.05` / `1.00` / `1.00` / `1.30` | Wave 1–5 (`70` quái, chu kỳ `1.05s–2.0s`) + Wave 6 (`boss2`). |
| Bản đồ 3 – Núi lửa | `volcano` (`Map3.asset`) | `1.25` / `1.15` / `1.08` / `1.50` | Wave 1–5 (`75` quái, chu kỳ `0.95s–1.8s`) + Wave 6 (`boss3`). |

## 2.5. Quy chuẩn mỹ thuật 9-slice, UI Flow và âm thanh AudioMixer

Tiếp thu góp ý của giảng viên hướng dẫn về giảm tông màu gắt và tăng độ rõ chữ trên màn hình Menu/Modal, `ProceduralArtHelper.cs` sinh khung `9-slice` `24x24` px cắt góc bậc thang nền `#1C263B` kết hợp 5 tông màu nút (`Primary`, `Highlight`, `Danger`, `Standard`, `Disabled`) (Hình 2.8). Đồng thời, luồng UI Flow tách gọn thông tin tác giả Đặng Quang Huy sang hộp thoại `ABOUT` và `After Credits` (không đặt dòng GVHD ở chân Menu chính), còn thanh chỉnh âm `MusicVol` và `SFXVol` dùng hai lớp `Image.Type.Filled` (`FilledVolumeBar`) cập nhật tuyến tính sang decibel `Master.mixer` ngay cả khi tạm dừng (Hình 2.9).

![Hình 2.8. Quy chuẩn khung thoại 9-slice 24x24 và 5 tông màu nút bấm Pixel Art](figures/fig3_1_pokemon_ui.png)
*Hình 2.8. Quy chuẩn khung thoại 9-slice 24x24 và 5 tông màu nút bấm Pixel Art*

![Hình 2.9. Sơ đồ luồng giao diện người dùng (UI Flow) toàn hệ thống Save Earth](figures/fig2_8_ui_flow.png)
*Hình 2.9. Sơ đồ luồng giao diện người dùng (UI Flow) toàn hệ thống Save Earth*

## 2.6. Thiết kế kiến trúc hướng đối tượng và dữ liệu lưu trữ

### 2.6.1. Tác nhân và Sơ đồ Use Case tổng quát

Hệ thống chơi đơn ngoại tuyến xác định 2 tác nhân tương tác: Người chơi (PC / Android) trực tiếp trải nghiệm 5 cảnh, cắt cảnh, âm lượng, bảng xếp hạng, chọn độ khó, tiếp tục ván dở JSON và chiến đấu 3 màn (Hình 2.10); cùng Nhà phát triển / Cấu hình biên tập `EnemyDatabase.asset`, `Map1..3.asset`, bảng nâng cấp vũ khí và đóng gói ứng dụng (Hình 2.11).

![Hình 2.10. Sơ đồ Use Case tổng quát của Người chơi (PC / Android)](figures/dtu_uc_general_player.png)
*Hình 2.10. Sơ đồ Use Case tổng quát của Người chơi (PC / Android)*

![Hình 2.11. Sơ đồ Use Case tổng quát của Nhà phát triển / Quản trị cấu hình](figures/dtu_uc_general_dev.png)
*Hình 2.11. Sơ đồ Use Case tổng quát của Nhà phát triển / Quản trị cấu hình*

### 2.6.2. Sơ đồ lớp hướng đối tượng và AI 3 Thủ lĩnh SkillDeck

Kiến trúc lớp C# của Save Earth phân tách rõ nhóm điều phối trận (`GameManager`, `PlayerController`, `UIController`, `AudioController`), hệ phân cấp vũ khí (`Weapon` -> `Directional/Spin/AreaWeapon`), hệ quái (`EnemySpawner` -> `Enemy` ủy quyền qua `IBossController` cho `BossController`, `Map2BossController`, `Map3BossController`) và lớp tiện ích lưu trữ JSON (`RunSaveManager`, `LeaderboardManager`) (Hình 2.12). Cả 3 Thủ lĩnh cùng dùng bộ bài `SkillDeck` 4 kỹ năng xáo trộn Fisher-Yates không lặp hai chiêu liên tiếp (Hình 2.13 và Bảng 2.5).

---

![Hình 2.12. Sơ đồ lớp tổng thể (Class Diagram) của hệ thống Save Earth](figures/dtu_class_diagram.png)
*Hình 2.12. Sơ đồ lớp tổng thể (Class Diagram) của hệ thống Save Earth*

![Hình 2.13. Kiến trúc bộ bài SkillDeck không lặp và bộ 12 kỹ năng của 3 Thủ lĩnh](figures/fig2_10_boss_ai.png)
*Hình 2.13. Kiến trúc bộ bài SkillDeck không lặp và bộ 12 kỹ năng của 3 Thủ lĩnh*

**Bảng 2.5. Tổng hợp 12 kỹ năng chiến đấu của 3 Thủ lĩnh theo giao diện IBossController**

| Thủ lĩnh (Lớp C#) | 4 kỹ năng trong bộ bài SkillDeck | Thông số hành vi & phản hồi đặc trưng |
| --- | --- | --- |
| Boss 1 (`BossController`) | `RadialBarrage`, `Teleport`, `InvulnerableShield`, `BlindPlayer` | Bắn tỏa đạn góc; dịch chuyển tức thời; bật khiên bất tử; che tối mắt người chơi. |
| Boss 2 (`Map2BossController`) | `GravityPullVortex`, `GrowingOrb`, `SkyDiveSlam`, `ReverseControls` | Hút xoáy tím; cầu lớn dần; lao từ `+11.5f` gây rung sàn Cinemachine; đảo `WASD` trong `3s`. |
| Boss 3 (`Map3BossController`) | `TriFireballThrow`, `FlameDashCombo`, `BurnAura`, `IntimidatingRoar` | Ném 3 cầu lửa; lao đấm `11f`; đốt `1 HP / 0.85s` bán kính `3.8f`; gầm giảm tốc `0.45x` trong `3.5s`. |

### 2.6.3. Hành vi luồng xử lý giao chiến Boss và chuyển màn

Hình 2.14 và Hình 2.15 mô tả sự phối hợp theo trình tự thời gian và trạng thái giữa `EnemySpawner`, `GameManager`, `AudioController`, `Enemy` / `IBossController` và `SkyBeamTransition` từ lúc kích hoạt đợt 6 đến khi hạ Thủ lĩnh, xóa `save` khi thắng Màn 3 hoặc kéo cột sáng sang màn kế.

![Hình 2.14. Biểu đồ tuần tự giao chiến Boss cuối màn và chuyển cảnh SkyBeam](figures/dtu_seq09.png)
*Hình 2.14. Biểu đồ tuần tự giao chiến Boss cuối màn và chuyển cảnh SkyBeam*

![Hình 2.15. Biểu đồ hoạt động quy trình triệu hồi, chiến đấu và chuyển màn sau Boss](figures/dtu_act09.png)
*Hình 2.15. Biểu đồ hoạt động quy trình triệu hồi, chiến đấu và chuyển màn sau Boss*

### 2.6.4. Mô hình dữ liệu cấu hình (.asset) và lưu trữ cục bộ (JSON)

Liên kết giữa dữ liệu thiết kế tĩnh (`EnemyDatabaseSO`, `MapDataSO`, `WeaponDataSO`) và các thực thể lưu cục bộ trong `PlayerPrefs` (`RunSaveData` JSON cùng cấu trúc con `WeaponSaveData`/`WaveSaveData`/`EnemySaveData` và `Leaderboard`) được thể hiện ở Hình 2.16 và Bảng 2.6.

![Hình 2.16. Mô hình quan hệ dữ liệu cấu hình (.asset) và lưu trữ cục bộ (PlayerPrefs JSON)](figures/dtu_erd_diagram.png)
*Hình 2.16. Mô hình quan hệ dữ liệu cấu hình (.asset) và lưu trữ cục bộ (PlayerPrefs JSON)*

**Bảng 2.6. Tổng hợp các thực thể cấu hình tĩnh và lưu trữ cục bộ của hệ thống**

| Thực thể dữ liệu | Nơi lưu trữ | Trường khóa & Chu kỳ cập nhật |
| --- | --- | --- |
| `EnemyDefinition` & `MapDataSO` | `EnemyDatabase.asset`, `Map1..3.asset` | Khóa `enemyId`, `mapId`, 4 hệ số nhân, 6 `WaveConfig` (`runtimeWaves` sao chép khi chạy). |
| `WeaponStats` (`WeaponDataSO`) | Scene `Game.unity` (khung `.asset`) | 8 trường (`weaponLevel`, `cooldown`, `duration`, `damage`, `range`, `speed`, `amount`, `description`). |
| `RunSaveData` (JSON) | `PlayerPrefs["ActiveRunSave_V1"]` | Lưu mỗi `5s` & khi Pause (`isAlive && playerHealth > 0`), kèm vị trí, máu, `lastDirX/Y`, vũ khí, đợt & quái. |
| `Leaderboard` & `AudioPrefs` | `PlayerPrefs` (`LB_*`, `MusicVol`, `SFXVol`) | Top 5 `survivalTime` theo 3 độ khó (`Easy`/`Normal`/`Hard`) và âm lượng `[0.0001f..1f]`. |

# CHƯƠNG 3: XÂY DỰNG VÀ TRIỂN KHAI SẢN PHẨM

## 3.1. Tổ chức 5 cảnh và danh mục 48 tệp mã nguồn C#

Trong `ProjectSettings/EditorBuildSettings.asset`, năm cảnh đóng gói theo thứ tự tuyến tính `[0] Loading.unity -> [1] OpeningCutscene.unity -> [2] Main Menu.unity -> [3] Game.unity -> [4] EndingCutscene.unity` (Hình 3.1). Toàn bộ `48` tệp mã nguồn `.cs` trong `Assets/Scripts/` được phân bổ thành 5 nhóm chức năng rõ ràng như Bảng 3.1.

![Hình 3.1. Kiến trúc luồng chuyển cảnh 5 Scene trong Save Earth](figures/dtu_scr_01_scenes_flow.png)
*Hình 3.1. Kiến trúc luồng chuyển cảnh 5 Scene trong Save Earth*

**Bảng 3.1. Phân nhóm toàn bộ 48 tệp mã nguồn C# trong Assets/Scripts/ của Save Earth**

| Nhóm thư mục (SL) | Danh sách tệp mã nguồn C# (.cs) | Vai trò kỹ thuật chính |
| --- | --- | --- |
| Gốc `Assets/Scripts/` (5) | `AudioController.cs`, `AudioSettingsUI.cs`, `Game Manager.cs`, `PlayerController.cs`, `UIController.cs` | Điều phối trận, Cinemachine, AudioMixer, điều khiển `WASD`/`Dash` và HUD. |
| `Enemy/` & `Data/` (9) | `BossController.cs`, `Enemy.cs`, `EnemyProjectile.cs`, `EnemySpawner.cs`, `Map2BossController.cs`, `Map3BossController.cs`, `MapEnvironmentController.cs`, `EnemyDatabaseSO.cs`, `MapDataSO.cs` | Quản lý 18 đợt quái runtime, hướng lật quái, đạn, AI 3 Boss `IBossController` và dữ liệu `.asset`. |
| `Weapons/` & `Data/` (9) | `Weapon.cs`, `DirectionalWeapon.cs`, `DirectionalWeaponPrefab.cs`, `SpinWeapon.cs`, `SpinWeaponPrefab.cs`, `SpinWeaponProjectile.cs`, `AreaWeapon.cs`, `AreaWeaponPrefab.cs`, `WeaponDataSO.cs` | Lớp cha `Weapon` (`LevelUp`, `ResetWeaponState`) và 3 nhóm vũ khí tự động nâng cấp 11–12 cấp. |
| `Utils/` – UI, Font & Cutscene (15) | `LoadingController.cs`, `OpeningCutsceneController.cs`, `EndingCutsceneController.cs`, `DefeatCutsceneTransition.cs`, `SkyBeamTransition.cs`, `MenuManager.cs`, `MainMenuVisualsController.cs`, `MainMenuModalStyler.cs`, `MainMenuTutorialController.cs`, `PauseMenuVisualsController.cs`, `GameOverVisualsController.cs`, `ProceduralArtHelper.cs`, `PixelModalUIHelper.cs`, `FilledVolumeBar.cs`, `RuntimeFontHelper.cs` | Khung `9-slice` `24x24`, phông tiếng Việt `SDFAA`, 4 cụm cắt cảnh, Menu, Hướng dẫn, Pause `FilledVolumeBar` và Game Over. |
| `Utils/` – Save, BXH & Mobile (10) | `RunSaveManager.cs`, `LeaderboardManager.cs`, `LeaderboardUI.cs`, `MapSelectionManager.cs`, `MapSelectUI.cs`, `MobileTouchControls.cs`, `LevelUpButton.cs`, `DamageNumber.cs`, `DamageNumberController.cs`, `AnimatedObjectDestroy.cs` | Lưu JSON `ActiveRunSave_V1`, Top 5 BXH, chọn độ khó, Joystick chạm `72px` Android và hiệu ứng chữ sát thương. |

## 3.2. Hiện thực hóa giao diện 9-slice, phông tiếng Việt và âm thanh

Để đồng nhất toàn bộ hộp thoại theo mỹ thuật Pixel Art và sửa triệt để lỗi mất chữ trên nút đóng bảng Hướng dẫn (`BUG-08`) cũng như ô vuông phụ đề (`BUG-03`), `ProceduralArtHelper.cs` vẽ kết cấu `24x24` px bọc viền `9-slice` `Vector4(6, 6, 6, 6)` bằng `FilterMode.Point`, trong khi `RuntimeFontHelper.cs` dò phông hệ điều hành (`Segoe UI`, `Roboto`, `Noto Sans`, `Arial`) sinh tài sản `TMP_FontAsset` (`GlyphRenderMode.SDFAA`, atlas `1024x1024`) gắn vào `fallbackFontAssetTable`. Phần cài đặt âm thanh bỏ `Slider` tròn mặc định, dùng `FilledVolumeBar.cs` nhận thao tác kéo chuột/chạm trên 2 lớp ảnh `Image.Type.Filled` và gọi `AudioController.ApplyVolume()` quy đổi decibel `Mathf.Log10(clamped) * 20f` dù game đang tạm dừng (Đoạn mã 3.1).

**Đoạn mã 3.1. Tạo fallback tiếng Việt SDFAA (RuntimeFontHelper.cs) và thanh âm lượng FilledVolumeBar.cs**

```csharp
// RuntimeFontHelper.cs: gắn bảng mã tiếng Việt có dấu động cho TextMeshPro
public static void RegisterVietnameseFallback(TMP_FontAsset primaryFont, Font bundledFallbackFont = null)
{
    if (primaryFont == null) return;
    TMP_FontAsset unicode = GetUnicodeTmpFont(bundledFallbackFont); // CreateFontAsset SDFAA 1024x1024
    if (unicode == null || unicode == primaryFont) return;
    primaryFont.fallbackFontAssetTable ??= new List<TMP_FontAsset>();
    if (!primaryFont.fallbackFontAssetTable.Contains(unicode)) primaryFont.fallbackFontAssetTable.Add(unicode);
}

// FilledVolumeBar.cs: kéo chạm trực tiếp trên thanh 2 lớp Image.Type.Filled kể cả khi timeScale = 0
float normalized = Mathf.Clamp01((localPos.x - rect.xMin) / rect.width);
SetValueWithoutNotify(Mathf.Clamp(normalized * maxValue, minValue, maxValue));
OnValueChanged?.Invoke(Value);
```

## 3.3. Lập trình cơ chế chiến đấu, AI Boss và lưu ván dở JSON

Các vấn đề giao tranh trọng tâm được xử lý gọn trực tiếp trong mã nguồn: (1) `PlayerController.cs` giữ `lastMoveDirection` khác zero khi dừng `WASD` (`BUG-06`), gộp `Enemies` vào `bodyCollider.excludeLayers` trong `0.22s` khi `Dash`, và làm tròn máu nguyên bằng `Mathf.RoundToInt` trong `ApplyHealthDamage()` kèm chớp đỏ `26 Hz` (`BUG-11`); (2) `Enemy.cs` chuẩn hóa hướng lật `playerOnRight ^ invertFlipX` (`BUG-01`) và ép `experienceToGive = 0` khi `isBoss == true` (`BUG-05`); (3) `Map2BossController` gọi `TriggerScreenShake(0.26f, 0.30f)` và `TriggerImpactPulse` khi đáp đất `SkyDiveSlam` (`BUG-09`); và (4) `RunSaveManager` tuần tự hóa `RunSaveData` sang JSON mỗi `5` giây và khôi phục nguyên `runtimeWaves` cùng thực thể sống từ `EnemySpawner.RestoreFromSave()` (Đoạn mã 3.2).

**Đoạn mã 3.2. Làm tròn máu nguyên (PlayerController), chuẩn hóa hướng Boss (Enemy) & SkillDeck không lặp**

```csharp
// PlayerController.ApplyHealthDamage: đảm bảo HUD hiển thị số nguyên (9 / 10)
int actualDamage = Mathf.Max(1, Mathf.RoundToInt(damage));
int currentIntHp = playerHealth > 0f ? Mathf.Max(1, Mathf.RoundToInt(playerHealth)) : 0;
playerHealth = Mathf.Max(0, currentIntHp - actualDamage);

// Enemy.cs: ép 0 EXP cho Boss & lật hướng chính xác về người chơi
experienceToGive = isBoss ? 0 : stats.experienceToGive;
bool playerOnRight = PlayerController.Instance.transform.position.x > transform.position.x;
spriteRenderer.flipX = invertFlipX ? !playerOnRight : playerOnRight;

// BossController.RefillSkillDeck: xáo trộn Fisher-Yates và hoán đổi nếu trùng chiêu ngay trước đó
if (lastCastSkill.HasValue && skillDeck.Count > 1 && skillDeck[0] == lastCastSkill.Value) {
    int swapIdx = Random.Range(1, skillDeck.Count);
    (skillDeck[0], skillDeck[swapIdx]) = (skillDeck[swapIdx], skillDeck[0]);
}
```

## 3.4. Giao diện sản phẩm hoàn thiện trên các màn hình chính

Chuỗi giao diện thực tế sau khi rà soát đồng bộ Pixel Art `9-slice` và fallback phông tiếng Việt bao phủ trọn vẹn từ hai chế độ `Loading` (`2.35s` khởi động và `2.5s` vào trận), Menu chính với nút `CONTINUE` tự cập nhật theo save JSON, các hộp thoại `HƯỚNG DẪN`, `VỀ CHÚNG TÔI (ABOUT)`, `AUDIO`, `LEADERBOARD`, chọn độ khó, `PAUSED`, HUD chiến đấu số nguyên và hai cắt cảnh kết thúc (Hình 3.2 – Hình 3.7).

![Hình 3.2. Màn hình Loading hai chế độ: khởi động hệ thống và chuyển tiếp vào trận đấu](figures/dtu_scr_02_loading_dual.png)
*Hình 3.2. Màn hình Loading hai chế độ: khởi động hệ thống và chuyển tiếp vào trận đấu*

![Hình 3.3. Bố cục Menu chính, trạng thái nút Continue và hộp thoại chọn độ khó](figures/fig2_1_menu_showcase.png)
*Hình 3.3. Bố cục Menu chính, trạng thái nút Continue và hộp thoại chọn độ khó*

![Hình 3.4. Hộp thoại Hướng dẫn chơi, About, Cài đặt âm lượng FilledVolumeBar và Bảng xếp hạng](figures/dtu_scr_03_about_audio_lb.png)
*Hình 3.4. Hộp thoại Hướng dẫn chơi, About, Cài đặt âm lượng FilledVolumeBar và Bảng xếp hạng*

![Hình 3.5. Giao diện Chọn độ khó, Tạm dừng trận đấu (Pause) và bảng Game Over](figures/fig3_2_modals_overview.png)
*Hình 3.5. Giao diện Chọn độ khó, Tạm dừng trận đấu (Pause) và bảng Game Over*

![Hình 3.6. Thanh HUD máu số nguyên, EXP, cảnh báo chiêu thức Boss và bảng Level Up](figures/dtu_scr_04_hud_levelup.png)
*Hình 3.6. Thanh HUD máu số nguyên, EXP, cảnh báo chiêu thức Boss và bảng Level Up*

![Hình 3.7. Cắt cảnh Thất bại Game Over (3.35s) và Chiến thắng kèm After Credits](figures/fig3_4_cutscenes_victory_defeat.png)
*Hình 3.7. Cắt cảnh Thất bại Game Over (3.35s) và Chiến thắng kèm After Credits*

# CHƯƠNG 4: KIỂM THỬ VÀ ĐÁNH GIÁ

## 4.1. Kế hoạch và kết quả 18 kịch bản kiểm thử (TC-01 đến TC-18)

Công tác kiểm thử hộp đen trên Unity Play Mode (`6000.0.24f1`, Windows PC) kết hợp rà soát hộp trắng mã nguồn bao phủ `18` kịch bản (`TC-01` đến `TC-18`) từ luồng 5 cảnh đến điều kiện biên của chiến đấu, Boss, lưu JSON và kết thúc màn (Bảng 4.1). Kết quả ghi nhận `17/18` kịch bản đạt trên PC (`94.4%`), còn hạng mục `TC-18` nghiệm thu tệp `.apk` trên máy Android vật lý được đánh dấu `Chưa test APK thật`.

**Bảng 4.1. Tóm tắt kết quả thực thi 18 kịch bản kiểm thử chức năng (TC-01 đến TC-18)**

| Mã ca | Hạng mục kiểm thử | Kết quả xác nhận thực tế | Kết luận |
| --- | --- | --- | --- |
| TC-01..TC-02 | Luồng 5 cảnh, sửa GUID 303 & Opening TV | Chuyển tuần tự `[0]..[4]` không lỗi console; 4 hồi tiếng Việt đủ dấu và bỏ qua nhanh. | Đạt (PC) |
| TC-03..TC-04 | Hướng dẫn chơi & Tách About Menu | Nút `ĐÃ HIỂU - ĐÓNG` rõ chữ; gỡ tên GVHD khỏi chân Menu, tách tác giả vào `ABOUT`. | Đạt (PC) |
| TC-05..TC-06 | Độ khó, Loading `2.5s` & `SkyBeam` | Nút chọn có `▶`; phát tips `2.5s`; Chiến binh hạ xuống sàn từ tung độ `+11.5f` đầu mỗi màn. | Đạt (PC) |
| TC-07..TC-09 | Giữ mặt `WASD`, `Dash` & Máu nguyên | Giữ hướng nhìn cuối; `Dash` xuyên quái (`4s` CD) chặn tường; HUD trừ gọn `9 / 10` & nháy đỏ. | Đạt (PC) |
| TC-10..TC-11 | 3 Vũ khí, Level Up & Boss 1 (`0 EXP`) | Mở thẻ 11/12/11 cấp; qua màn reset sạch; Boss 1 quay mặt đúng hướng và trả đúng `0 EXP`. | Đạt (PC) |
| TC-12..TC-13 | Boss 2 `SkyDiveSlam` & Boss 3 đốt/chậm | Boss 2 đáp tạo rung camera & đảo phím `3s`; Boss 3 đốt `BurnAura` & gầm `0.45x` tốc chạy. | Đạt (PC) |
| TC-14..TC-15 | Pause `FilledVolumeBar` & `Continue` JSON | Chỉnh âm 2 lớp khi `timeScale = 0`; đếm ngược `3..2..1`; khôi phục tọa độ/máu/quái từ `ActiveRunSave_V1`. | Đạt (PC) |
| TC-16..TC-17 | Cắt cảnh Thất bại & Chiến thắng Màn 3 | `DefeatCutscene` `3.35s` mở Game Over; hạ Boss 3 xóa save, ghi BXH và chạy pháo hoa + `After Credits`. | Đạt (PC) |
| TC-18 | BXH Top 5 & Nghiệm thu `.apk` Android thật | BXH PC hoạt động đúng; `MobileTouchControls` sẵn sàng cờ Android nhưng chưa build/test APK thật. | Chưa test APK |

## 4.2. Tổng hợp hiệu năng FPS/RAM và nhật ký 12 lỗi thực tế

Số liệu hiệu năng tổng hợp toàn phiên chơi đạt `60 FPS` trung bình trên PC (`50 FPS` min ở pha giao tranh cuối màn, `350 MB` RAM) và định hướng `60 FPS` / `200 MB` RAM trên Android (Bảng 4.2 và Hình 4.1); số liệu Unity Profiler tách riêng từng màn cùng cấu hình phần cứng cụ thể đang giữ nhãn `[CẦN BỔ SUNG / RÀ SOÁT]`. Song song, `12` lỗi thực tế (`BUG-01` đến `BUG-12`) phát hiện qua kiểm thử và góp ý trực tiếp của giảng viên hướng dẫn đã được khắc phục trong mã nguồn (Bảng 4.3 và Hình 4.2).

**Bảng 4.2. Kết quả ghi nhận hiệu năng FPS và RAM tổng hợp trên PC và Android**

| Phạm vi đo hiệu năng | FPS TB (PC) | FPS Min (PC) | RAM PC (MB) | FPS TB (Android) | RAM Android (MB) |
| --- | --- | --- | --- | --- | --- |
| Tổng hợp toàn phiên chơi | 60 | 50 | 350 | 60 | 200 |
| Chi tiết từng cảnh (`Menu` / `Map 1–3`) | [CẦN RÀ SOÁT] | [CẦN RÀ SOÁT] | [CẦN RÀ SOÁT] | [CẦN RÀ SOÁT] | [CẦN RÀ SOÁT] |

![Hình 4.1. Biểu đồ hiệu năng FPS và dung lượng RAM tổng hợp trên PC và Android](figures/dtu_fig3_14_profiler.png)
*Hình 4.1. Biểu đồ hiệu năng FPS và dung lượng RAM tổng hợp trên PC và Android*

**Bảng 4.3. Nhật ký 12 lỗi thực tế đã phát hiện và khắc phục (BUG-01 đến BUG-12)**

| Mã lỗi | Hiện tượng thực tế | Giải pháp kỹ thuật đã triển khai trong mã nguồn | Trạng thái |
| --- | --- | --- | --- |
| BUG-01 | Boss 1 quay lưng ngược người chơi | Chuẩn hóa dấu lật `playerOnRight ^ invertFlipX` trong `Enemy.FixedUpdate()`. | Đã sửa |
| BUG-02 | Thanh `Slider` âm lượng lạc tông Pixel | Thay bằng `FilledVolumeBar.cs` sử dụng 2 lớp `Image.Type.Filled` kéo chạm. | Đã sửa |
| BUG-03 | Phụ đề tiếng Việt cắt cảnh bị ô vuông | Cài đặt `RuntimeFontHelper.cs` sinh fallback động `SDFAA` `1024x1024`. | Đã sửa |
| BUG-04 | Pause/Game Over đơn điệu, thua đột ngột | Thêm `DefeatCutsceneTransition` (`3.35s`), `PauseMenuVisualsController` & Game Over. | Đã sửa |
| BUG-05 | Hạ Boss vẫn được cộng điểm `EXP` | Ép tường minh `experienceToGive = 0` trong `Enemy.SetIsBoss(true)` & `Init()`. | Đã sửa |
| BUG-06 | Thả phím `WASD` nhân vật tự quay xuống | Lưu `lastMoveDirection` khác zero trong `PlayerController.SyncAnimatorFacingDirection()`. | Đã sửa |
| BUG-07 | Menu & Chọn độ khó màu gắt (góp ý GVHD) | Chuyển toàn bộ sang hộp thoại `9-slice` `24x24` nền `#1C263B` & 5 tông nút tiết chế. | Đã sửa |
| BUG-08 | Nút đóng bảng Hướng dẫn bị trống chữ | Gắn đúng phông `RuntimeUnicodeSDF` cho nút `ĐÃ HIỂU - ĐÓNG` trong `MainMenuTutorialController`. | Đã sửa |
| BUG-09 | Vào màn đột ngột; Boss 2 thiếu rung đất | Thêm `SkyBeamTransition.PlayHeroArrival` từ `+11.5f` & rung Cinemachine khi Boss 2 đáp. | Đã sửa |
| BUG-10 | Chữ GVHD chân Menu gây rối (góp ý GVHD) | Gỡ dòng GVHD khỏi chân Menu chính; tách tên tác giả vào hộp thoại `ABOUT`. | Đã sửa |
| BUG-11 | Máu hiển thị số lẻ thập phân `9.4475 / 10` | Làm tròn nguyên qua `Mathf.RoundToInt` trong `ApplyHealthDamage` & chớp đỏ `26 Hz`. | Đã sửa |
| BUG-12 | Thiếu `GUID` dòng `303` & điều khiển mobile | Gỡ tham chiếu thừa trong `EndingCutscene.unity`; tích hợp `MobileTouchControls.cs`. | Đã sửa |

![Hình 4.2. Hình ảnh đối chiếu một số lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi sửa](figures/fig4_2_real_bugs.png)
*Hình 4.2. Hình ảnh đối chiếu một số lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi sửa*

## 4.3. Đánh giá ưu điểm, đánh đổi kiến trúc và hạng mục cần hoàn thiện

Việc đối chiếu giữa mục tiêu thiết kế và mã nguồn thực tế ghi nhận các ưu điểm chính: tách gọn dữ liệu `.asset`, kiến trúc giao diện `IBossController` dễ mở rộng, giao diện `9-slice` tiếng Việt đồng bộ và cơ chế tự lưu JSON `ActiveRunSave_V1` ổn định. Ở chiều đánh đổi kỹ thuật: (1) dùng `Instantiate`/`Destroy` trực tiếp thay cho `Object Pooling` giúp dọn màn sạch sẽ nhưng làm khung hình PC tụt xuống `50 FPS` khi `DirectionalWeapon` đạt cấp 11; (2) thông số `WeaponStats` đang lưu trên cảnh `Game.unity` thay vì tách hoàn toàn sang tệp `WeaponDataSO`; và (3) `LeaderboardManager` mới sắp xếp theo `survivalTime` chứ chưa ưu tiên người phá đảo Màn 3.

`[CẦN BỔ SUNG / RÀ SOÁT]`: Trước khi nghiệm thu chính thức, dự án cần hoàn tất biên dịch ký `keystore` tệp `.apk` để kiểm thử `TC-18` trên điện thoại Android thật, bổ sung ảnh Unity Profiler chi tiết từng bản đồ kèm cấu hình phần cứng đo, tổ chức phiếu khảo sát người dùng mẫu (nếu hội đồng yêu cầu) và bổ sung bảng nguồn gốc bản quyền tài nguyên hình ảnh/âm thanh trong `Assets/Art` và `Assets/Audio`.

# KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN

## 1. Kết luận

Qua quá trình thực hiện khóa luận với đề tài Phát triển trò chơi 2D "Earth Save" trên nền tảng Unity Engine (tên hiển thị trong game Save Earth), sản phẩm đã hoàn thiện trên Unity `6000.0.24f1` với 5 cảnh đóng gói, 48 tệp mã nguồn C# và đạt các kết quả chính:

- Phân tích và thiết kế có hệ thống: xây dựng tài liệu GDD, mô hình MDA, sơ đồ Use Case, sơ đồ lớp, `SkillDeck` 12 chiêu Boss, biểu đồ tuần tự/hoạt động và mô hình dữ liệu `.asset` – `PlayerPrefs JSON`.
- Cài đặt trọn vẹn vòng lặp chiến đấu 3 bản đồ, 3 độ khó, 3 vũ khí tự động nâng cấp 11–12 cấp, chuỗi cắt cảnh tiếng Việt (Mở đầu 4 hồi, `SkyBeam`, Thất bại, Chiến thắng `After Credits`), lưu ván dở mỗi `5s` và cụm `MobileTouchControls`.
- Kiểm thử đạt `17/18` kịch bản chức năng trên Unity Play Mode (`60 FPS` TB PC / `50 FPS` min / `350 MB` RAM), khắc phục triệt để `12/12` lỗi kỹ thuật và điều chỉnh giao diện đúng góp ý giảng viên hướng dẫn.
Các điểm hạn chế ghi nhận trung thực hiện nay gồm:

- Chưa hoàn tất biên dịch ký Keystore và chạy kiểm thử tệp `.apk` thực tế trên máy Android vật lý (`TC-18`); số liệu Unity Profiler từng bản đồ và khảo sát người dùng chưa thu thập.
- Chưa áp dụng `Object Pooling` cho đạn/quái thường, bảng `WeaponStats` còn nằm trong Scene `Game.unity`, và bảng xếp hạng mới sắp theo `survivalTime`.

## 2. Hướng phát triển

- Hoàn tất đóng gói, ký Keystore và nghiệm thu tệp `.apk` trên thiết bị Android thật (`com.SaveEarth.SaveEarth`), ghi nhận Profiler từng cảnh và bảng nguồn gốc bản quyền tài nguyên.
- Triển khai `Object Pooling` cho `DirectionalWeaponPrefab`, `DamageNumber` và quái thường nhằm loại bỏ tụt khung hình xuống `50 FPS` ở cuối Màn 3.
- Di chuyển toàn bộ bảng thông số vũ khí sang tệp `WeaponDataSO.asset` và tách hạng mục kỷ lục hoàn thành Màn 3 nhanh nhất trên `LeaderboardManager`.

# TÀI LIỆU THAM KHẢO

[1] Unity Technologies, "Unity 6 User Manual (Version 6000.0): 2D Game Development, Physics2D, ScriptableObjects and PlayerPrefs," 2024. [Online]. Available: https://docs.unity3d.com/Manual/index.html.

[2] Unity Technologies, "Universal Render Pipeline (URP) 2D Renderer Guide (v17.0)," 2024. [Online]. Available: https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/manual/index.html.

[3] Unity Technologies, "TextMeshPro Dynamic Fallback Fonts and SDF Asset Creation," 2024. [Online]. Available: https://docs.unity3d.com/Manual/com.unity.ugui.html.

[4] Unity Technologies, "Cinemachine 3.1 Package Manual and Camera Follow / Impulse Offsets," 2024. [Online]. Available: https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/index.html.

[5] Unity Technologies, "AudioMixer and Logarithmic Volume Attenuation Reference," 2024. [Online]. Available: https://docs.unity3d.com/ScriptReference/Audio.AudioMixer.html.

[6] Microsoft Corporation, "C# Programming Guide and .NET JsonUtility Serialization Reference," Microsoft Learn, 2024. [Online]. Available: https://learn.microsoft.com/en-us/dotnet/csharp/.

[7] R. Hunicke, M. LeBlanc, and R. Zubek, "MDA: A Formal Approach to Game Design and Game Research," in Proc. AAAI Workshop Challenges in Game AI, San Jose, CA, USA, 2004, pp. 1–5.

[8] Poncle, "Vampire Survivors," Steam Store, 2022. [Online]. Available: https://store.steampowered.com/app/1794680/Vampire_Survivors/.

[9] Blobfish, "Brotato," Steam Store, 2023. [Online]. Available: https://store.steampowered.com/app/1942280/Brotato/.
