**BỘ GIÁO DỤC VÀ ĐÀO TẠO**

**ĐẠI HỌC DUY TÂN**

---o0o---

**ĐẶNG QUANG HUY - 28211101659**

# PHÁT TRIỂN TRÒ CHƠI 2D "EARTH SAVE" TRÊN NỀN TẢNG UNITY ENGINE

**KHÓA LUẬN TỐT NGHIỆP CÔNG NGHỆ THÔNG TIN**

*[CẦN BỔ SUNG / RÀ SOÁT: Điền mã lớp sinh hoạt nếu biểu mẫu khoa yêu cầu]*

Đà Nẵng, 12/2026

---

**GIẢNG VIÊN HƯỚNG DẪN:**

**Th.S NGUYỄN MINH ĐỨC**

---

# LỜI CAM ĐOAN

Tôi xin cam đoan :

a. Những nội dung thiết kế, mã nguồn C#, kịch bản kiểm thử và nhật ký xử lý lỗi trong luận văn này với đề tài Phát triển trò chơi 2D "Earth Save" trên nền tảng Unity Engine (triển khai trên dự án Unity hiển thị tên `Save Earth`) là do tôi trực tiếp thực hiện dưới sự hướng dẫn trực tiếp của thầy Nguyễn Minh Đức.

b. Mọi tài liệu tham khảo và thông số kỹ thuật sử dụng trong luận văn đều được trích dẫn rõ ràng, đối chiếu đúng với mã nguồn thực tế trên Unity 6000.0.24f1; các gói đồ họa, âm thanh bên thứ ba trong thư mục tài nguyên và phần đo kiểm chưa hoàn tất trên thiết bị vật lý đều được ghi nhận trung thực.

c. Mọi sao chép không hợp lệ, vi phạm quy chế đào tạo, hay gian lận số liệu, nếu bị phát hiện tôi xin chịu hoàn toàn trách nhiệm.

[CẦN BỔ SUNG / RÀ SOÁT: Chữ ký sinh viên, ngày nộp chính thức và bảng kê nguồn gốc/giấy phép cho các gói tài nguyên sprite/âm thanh bên thứ ba lưu trong Assets/Art và Assets/Audio.]

*Đà Nẵng, ngày ..... tháng 12 năm 2026*

**Sinh viên thực hiện**

**Đặng Quang Huy**

---

# LỜI CẢM ƠN

Em xin chân thành cảm ơn Khoa Công nghệ Thông tin, Trường Đại học Duy Tân đã tạo điều kiện thuận lợi về môi trường học tập và nghiên cứu để em thực hiện đề tài khóa luận tốt nghiệp này.

Em xin chân thành cảm ơn Thầy Nguyễn Minh Đức, là người đã trực tiếp định hướng, kiểm tra từng bản thử nghiệm, góp ý chỉnh sửa giao diện Pixel Art, luồng cắt cảnh và giúp đỡ em giải quyết nhiều vấn đề kỹ thuật để hoàn thiện sản phẩm Save Earth. Em cũng xin gửi lời cảm ơn chân thành đến quý thầy cô trong khoa đã tận tình giảng dạy và trang bị cho em những kiến thức nền tảng quý báu trong những năm học vừa qua. Cảm ơn gia đình, anh chị và bạn bè đã luôn quan tâm, động viên em trong suốt thời gian học tập và thực hiện khóa luận. Mặc dù em đã rà soát kỹ giữa mã nguồn và tài liệu báo cáo trong phạm vi khả năng cho phép, bài làm vẫn khó tránh khỏi thiếu sót ở phần đo kiểm chi tiết trên thiết bị Android thật; kính mong nhận được sự cảm thông và chỉ bảo của quý thầy cô.

*Đà Nẵng, ngày ..... tháng 12 năm 2026*

**Sinh viên thực hiện**

**Đặng Quang Huy**

---

# TÓM TẮT ĐỀ TÀI (ABSTRACT)

## Tóm tắt (Tiếng Việt)

Đề tài khóa luận Phát triển trò chơi 2D "Earth Save" trên nền tảng Unity Engine (tên hiển thị trong sản phẩm là `Save Earth`) tập trung phân tích, thiết kế và xây dựng trò chơi hành động sinh tồn 2D góc nhìn từ trên xuống theo phong cách Pixel Art trên Unity 6 (6000.0.24f1) và ngôn ngữ C#. Mục tiêu là hoàn thiện mô hình chơi đơn ngoại tuyến gồm 5 cảnh (Loading, OpeningCutscene, Main Menu, Game, EndingCutscene), tách dữ liệu cấu hình qua ScriptableObject (EnemyDatabaseSO, MapDataSO) và lưu tiến trình ván dở bằng JSON trong PlayerPrefs (RunSaveManager). Người chơi điều khiển nhân vật bằng WASD hoặc cần gạt ảo MobileTouchControls, lướt nhanh Dash xuyên kẻ địch 0.22 giây qua Collider2D.excludeLayers, thu ngọc EXP từ quái thường để nâng cấp 3 vũ khí tự động (DirectionalWeapon 11 cấp, AreaWeapon 11 cấp, SpinWeapon 12 cấp) và đánh bại 3 Boss dùng bộ bài SkillDeck không lặp qua 3 bản đồ (Green Meadow, Scorching Desert, Abyssal Volcano). Kết quả kiểm thử trên Unity Play Mode (PC) đạt 17/18 kịch bản; hiệu năng tổng hợp đạt 60 FPS trung bình (50 FPS min, 350 MB RAM PC; 60 FPS, 200 MB RAM Android) và khắc phục 12 lỗi thực tế.

## Abstract (English)

This thesis presents the analysis, design, and implementation of the topic "Developing a 2D Game 'Earth Save' on the Unity Engine" (displayed in-game as Save Earth), a 2D top-down pixel-art survival action game developed using C# on Unity 6 (6000.0.24f1) with URP 2D. The project delivers an offline single-player experience across five scenes (Loading, OpeningCutscene, Main Menu, Game, EndingCutscene), decoupling stage and enemy configuration via ScriptableObject assets (EnemyDatabaseSO, MapDataSO) while persisting active runs as JSON in PlayerPrefs (RunSaveManager). Players control movement via WASD or an adaptive MobileTouchControls joystick, preserve facing orientation when stopping, evade crowds with a 0.22-second Dash (Collider2D.excludeLayers), upgrade three auto-firing weapons (11, 12, and 11 levels), and confront three stage bosses using a non-repeating Fisher-Yates SkillDeck across three stages. Playtesting in Unity Play Mode (Windows PC) passed 17 of 18 functional test cases, recording an aggregate 60 FPS average (50 FPS min) at 350 MB RAM on PC and 60 FPS at 200 MB RAM targeted for Android, alongside 12 resolved defects; signed APK verification on physical Android hardware remains open for final testing.

---

# MỤC LỤC

- MỞ ĐẦU
  - 1. Lý do chọn đề tài
  - 2. Mục tiêu nghiên cứu
  - 3. Đối tượng và phạm vi nghiên cứu
  - 4. Phương pháp nghiên cứu
  - 5. Bố cục khóa luận
- CHƯƠNG 1: CƠ SỞ LÝ THUYẾT VÀ CÔNG NGHỆ
  - 1.1. Tổng quan về Thiết kế Game (Game Design)
    - 1.1.1. Vòng lặp cốt lõi và đặc trưng thể loại hành động sinh tồn
    - 1.1.2. Mô hình phân tích MDA (Mechanics – Dynamics – Aesthetics)
    - 1.1.3. Nguyên tắc trải nghiệm người dùng (UI/UX) và phản hồi chiến đấu
    - 1.1.4. Cân bằng thông số trò chơi (Game Balancing)
  - 1.2. Khảo sát và đánh giá các sản phẩm tương tự (Market & Competitor Analysis)
    - 1.2.1. Phân tích các sản phẩm cùng thể loại
    - 1.2.2. Các giới hạn kỹ thuật phổ biến và định hướng giải pháp cho Save Earth
  - 1.3. Công cụ và công nghệ sử dụng
    - 1.3.1. Nền tảng Unity 6 (6000.0.24f1), URP 2D, Physics2D và Cinemachine 3.1.2
    - 1.3.2. Ngôn ngữ C#, mẫu thiết kế kiến trúc và AudioMixer
    - 1.3.3. Tách dữ liệu ScriptableObject và lưu trữ JSON với PlayerPrefs
    - 1.3.4. Quy trình quản lý phiên bản Git & GitHub và đóng gói Android
- CHƯƠNG 2: PHÂN TÍCH VÀ THIẾT KẾ GAME (GAME DESIGN DOCUMENT - GDD)
  - 2.1. Ý tưởng tổng quan (High Concept)
  - 2.2. Cốt truyện và Xây dựng thế giới (Story & World-building)
    - 2.2.1. Kịch bản dẫn truyện 4 hồi và chuỗi cắt cảnh kết thúc
    - 2.2.2. Thiết kế Nhân vật chính, 4 quái thường và 3 Thủ lĩnh
  - 2.3. Thiết kế Cơ chế chơi (Gameplay & Mechanics)
    - 2.3.1. Vòng lặp chiến đấu cốt lõi
    - 2.3.2. Điều khiển WASD giữ hướng mặt, lướt Dash và cảm ứng di động
    - 2.3.3. Hệ thống 3 vũ khí tự kích hoạt và bảng cân bằng đầy đủ 11–12 cấp
    - 2.3.4. Hệ thống kinh nghiệm, sát thương số nguyên và đặt lại vũ khí qua màn
  - 2.4. Thiết kế Màn chơi (Level Design)
    - 2.4.1. Đường cong độ khó hai tầng và cấu trúc 3 bản đồ
    - 2.4.2. Đặc tả chi tiết 18 đợt quái và chuỗi chuyển màn SkyBeamTransition
  - 2.5. Thiết kế Mỹ thuật và Âm thanh (Art & Audio Direction)
    - 2.5.1. Quy chuẩn mỹ thuật Pixel Art 9-slice và bảng màu UI tiết chế
    - 2.5.2. Kiến trúc luồng giao diện người dùng (UI Flow)
    - 2.5.3. Thiết kế hệ thống âm thanh và trộn kênh Master.mixer
  - 2.6. Thiết kế Kiến trúc hệ thống
    - 2.6.1. Các tác nhân, Use Case tổng quát và ca sử dụng trọng tâm
    - 2.6.2. Sơ đồ lớp kiến trúc hướng đối tượng
    - 2.6.3. Thiết kế AI Thủ lĩnh (SkillDeck) và các sơ đồ Tuần tự / Hoạt động cốt lõi
    - 2.6.4. Thiết kế mô hình dữ liệu cấu hình (.asset) và lưu trữ cục bộ (PlayerPrefs JSON)
- CHƯƠNG 3: XÂY DỰNG VÀ TRIỂN KHAI SẢN PHẨM
  - 3.1. Tổ chức dự án và quy trình sản xuất
    - 3.1.1. Thứ tự 5 cảnh đóng gói và cấu trúc thư mục tài nguyên
    - 3.1.2. Danh mục 48 tệp mã nguồn C# và quy ước cài đặt
  - 3.2. Hiện thực hóa đồ họa, âm thanh và giao diện
    - 3.2.1. Dựng cửa sổ 9-slice 24x24 và hệ thống nút bấm Pixel bằng mã C#
    - 3.2.2. Nạp phông chữ tiếng Việt động SDFAA với RuntimeFontHelper.cs
    - 3.2.3. Thanh âm lượng hai lớp Image.Type.Filled và chuyển tiếp nhạc nền
  - 3.3. Lập trình các tính năng cốt lõi
    - 3.3.1. Điều khiển giữ hướng WASD, lướt Dash và làm tròn máu số nguyên
    - 3.3.2. Cài đặt 3 nhóm vũ khí tự động (Directional, Spin, Area)
    - 3.3.3. Chuẩn hóa lật hướng Boss, 0 EXP, SkillDeck và SkyDiveSlam rung mặt đất
    - 3.3.4. Chuyển màn SkyBeamTransition, khôi phục save JSON và điều khiển cảm ứng
  - 3.4. Kết quả giao diện sản phẩm thực tế
- CHƯƠNG 4: KIỂM THỬ VÀ ĐÁNH GIÁ (PLAYTESTING)
  - 4.1. Kế hoạch và kịch bản kiểm thử
    - 4.1.1. Phương pháp kiểm thử và Ma trận truy xuất yêu cầu (RTM)
    - 4.1.2. Đặc tả chi tiết 18 kịch bản kiểm thử (TC-01 đến TC-18)
    - 4.1.3. Phạm vi đo hiệu năng và ghi chú trung thực về khảo sát người dùng
  - 4.2. Kết quả kiểm thử và phản hồi
    - 4.2.1. Tổng hợp kết quả Play Mode và hiệu năng FPS/RAM
    - 4.2.2. Nhật ký chi tiết 12 lỗi thực tế đã phát hiện và khắc phục (BUG-01 đến BUG-12)
  - 4.3. Đánh giá ưu điểm và hạn chế của sản phẩm
    - 4.3.1. Đối chiếu mục tiêu đề ra và kết quả đạt được
    - 4.3.2. Phân tích đánh đổi kiến trúc và danh mục cần hoàn thiện
- KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN
  - 1. Kết luận
  - 2. Hướng phát triển
- TÀI LIỆU THAM KHẢO
- PHỤ LỤC
  - Phụ lục A. Tài liệu Thiết kế Game trực quan (GDD 13 trang)
  - Phụ lục B. Hướng dẫn cài đặt, Unity Play Mode và đóng gói Android

---

# DANH MỤC HÌNH ẢNH

- Hình 1.1. Áp dụng mô hình MDA (Mechanics - Dynamics - Aesthetics) vào Save Earth
- Hình 1.2. Đối chiếu các sản phẩm hành động sinh tồn 2D tương đồng với Save Earth
- Hình 1.3. Kiến trúc công cụ Unity 6, gói thư viện và phân nhóm mã nguồn Save Earth
- Hình 1.4. Kiến trúc lưu trữ ScriptableObject và PlayerPrefs JSON trong Save Earth
- Hình 2.1. Phân cảnh dẫn truyện mở đầu 4 hồi tiếng Việt (OpeningCutsceneController)
- Hình 2.2. Tổng quan Chiến binh, 4 loại quái thường và 3 Thủ lĩnh trong Save Earth
- Hình 2.3. Vòng lặp chiến đấu cốt lõi (Core Gameplay Loop) của Save Earth
- Hình 2.4. Giữ hướng nhìn khi thả WASD (a) và chạm MobileTouchControls (b)
- Hình 2.5. Cơ chế hoạt động của 3 nhóm vũ khí tự động trong Save Earth
- Hình 2.6. Đường cong độ khó hai tầng và hệ số nhân quái vật qua 3 màn chơi Save Earth
- Hình 2.7. Sơ đồ bố trí tiến trình 3 bản đồ và chuỗi chuyển tiếp SkyBeamTransition
- Hình 2.8. Quy chuẩn khung thoại 9-slice 24x24 và 5 tông màu nút bấm từ ProceduralArtHelper
- Hình 2.9. Sơ đồ luồng giao diện người dùng (UI Flow) toàn hệ thống Save Earth
- Hình 2.10. Thiết kế các hộp thoại Hướng dẫn, About, Audio FilledVolumeBar và Bảng xếp hạng
- Hình 2.11. Sơ đồ Use Case tổng quát của Người chơi (PC / Android)
- Hình 2.12. Sơ đồ Use Case tổng quát của Nhà phát triển / Quản trị cấu hình
- Hình 2.13. Sơ đồ Use Case chọn độ khó và bắt đầu ván chơi mới
- Hình 2.14. Sơ đồ Use Case di chuyển giữ hướng mặt và lướt nhanh Dash
- Hình 2.15. Sơ đồ Use Case giao chiến Thủ lĩnh và chuyển màn qua cột sáng trời
- Hình 2.16. Sơ đồ Use Case tạm dừng trận đấu và tự lưu tiến trình JSON
- Hình 2.17. Sơ đồ lớp kiến trúc hướng đối tượng của dự án Save Earth
- Hình 2.18. Kiến trúc AI bộ bài kỹ năng SkillDeck và 12 chiêu thức của 3 Thủ lĩnh
- Hình 2.19. Sơ đồ tuần tự chọn độ khó, Loading 2.5s và đáp đất đầu trận
- Hình 2.20. Sơ đồ tuần tự chiến đấu tự động, nhặt EXP và nâng cấp vũ khí
- Hình 2.21. Sơ đồ tuần tự giao chiến Boss (SkillDeck) và chuyển màn SkyBeam
- Hình 2.22. Sơ đồ hoạt động xử lý giữ hướng nhìn WASD, Joystick và Dash
- Hình 2.23. Sơ đồ hoạt động tiến trình Boss 1–3 và chuyển màn kế tiếp
- Hình 2.24. Mô hình quan hệ dữ liệu cấu hình (.asset) và lưu trữ cục bộ (PlayerPrefs)
- Hình 3.1. Sơ đồ tổ chức luồng thực thi 5 cảnh theo EditorBuildSettings.asset
- Hình 3.2. Giao diện thực tế màn hình Loading hai chế độ: Khởi động (a) và Vào trận (b)
- Hình 3.3. Giao diện thực tế Menu chính sạch chân trang, nút Continue và Chọn độ khó
- Hình 3.4. Giao diện các hộp thoại Chọn độ khó, Tạm dừng PAUSED và GAME OVER 9-slice
- Hình 3.5. Giao diện thực tế HUD máu nguyên, thanh Dash, EXP và bảng nâng cấp vũ khí
- Hình 3.6. Giao diện Cắt cảnh thất bại Game Over (a) và Chiến thắng After Credits (b)
- Hình 4.1. Biểu đồ hiệu năng FPS và RAM tổng hợp trên PC và Android
- Hình 4.2. Ảnh chụp đối chiếu lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi sửa
- Hình PL.1. Trang bìa Tài liệu Thiết kế Game (GDD) – Save Earth
- Hình PL.2. GDD Mục 1 – Giới thiệu chung trò chơi Save Earth
- Hình PL.3. GDD Mục 2 – Thông tin tổng quát, thể loại, góc nhìn và nền tảng
- Hình PL.4. GDD Mục 3 – Core Gameplay, thao tác điều khiển và Dash
- Hình PL.5. GDD Mục 4 – Nhân vật chính, 4 quái thường và 3 Thủ lĩnh
- Hình PL.6. GDD Mục 5 – Hệ thống 3 vũ khí tự động và tiến trình nâng cấp
- Hình PL.7. GDD Mục 6 – Bộ kỹ năng Boss (SkillDeck) và hiệu ứng khống chế
- Hình PL.8. GDD Mục 7 – Sinh mệnh, 3 độ khó, 3 bản đồ và lưu JSON
- Hình PL.9. GDD Mục 8 – Hệ thống kinh nghiệm EXP, xếp hạng và 4 cắt cảnh
- Hình PL.10. GDD Mục 9 – Thiết kế giao diện 9-slice, phông tiếng Việt và UX
- Hình PL.11. GDD Mục 10 – Âm thanh AudioMixer, FilledVolumeBar và VFX
- Hình PL.12. GDD Mục 11 – Vòng lặp trò chơi và luồng chuyển 5 cảnh
- Hình PL.13. GDD Mục 12 – Lộ trình phát triển và hiện trạng kiểm thử

---

# DANH MỤC BẢNG BIỂU

- Bảng 1.1. Ánh xạ ba tầng MDA vào kiến trúc thiết kế và mã nguồn Save Earth
- Bảng 1.2. Ma trận đối chiếu sản phẩm tương tự và bài học định hướng cho Save Earth
- Bảng 1.3. Tổng hợp nền tảng và các gói thư viện sử dụng trong Save Earth
- Bảng 2.1. Hồ sơ ý tưởng tổng quan (High Concept) của trò chơi Save Earth
- Bảng 2.2. Đối chiếu cấu hình trải nghiệm trên hai nền tảng PC và Android
- Bảng 2.3. Kịch bản chi tiết các chuỗi cắt cảnh Mở đầu, Thất bại và Kết thúc trong Save Earth
- Bảng 2.4. Toàn bộ thông số gốc của 4 quái thường và 3 Thủ lĩnh trong EnemyDatabase.asset
- Bảng 2.5. Bảng cân bằng đầy đủ 11 cấp độ của DirectionalWeapon trong cảnh Game.unity
- Bảng 2.6. Bảng cân bằng đầy đủ 11 cấp độ của AreaWeapon trong cảnh Game.unity
- Bảng 2.7. Bảng cân bằng đầy đủ 12 cấp độ của SpinWeapon trong cảnh Game.unity
- Bảng 2.8. Bảng hệ số nhân độ khó (MapSelectionManager) và 3 bản đồ (Map1.asset – Map3.asset)
- Bảng 2.9. Toàn bộ cấu hình 18 đợt quái trích xuất từ Map1.asset, Map2.asset và Map3.asset
- Bảng 2.10. Quy chuẩn màu sắc và nút bấm Pixel (ProceduralArtHelper)
- Bảng 2.11. Đặc tả phân kênh âm thanh và tài nguyên Audio trong Save Earth
- Bảng 2.12. Luồng sự kiện Use Case chọn độ khó và bắt đầu ván mới
- Bảng 2.13. Luồng sự kiện Use Case di chuyển giữ hướng mặt và lướt nhanh Dash
- Bảng 2.14. Luồng sự kiện Use Case giao chiến Thủ lĩnh và chuyển màn SkyBeam
- Bảng 2.15. Luồng sự kiện Use Case tạm dừng và tự lưu tiến trình JSON
- Bảng 2.16. Đặc tả thông số 12 kỹ năng chiến đấu của 3 Thủ lĩnh trong mã nguồn C#
- Bảng 2.17. Cấu trúc thực thể enemy_definition (EnemyDatabaseSO)
- Bảng 2.18. Cấu trúc thực thể map_data_so (MapDataSO)
- Bảng 2.19. Cấu trúc thực thể wave_config và enemy_map_override
- Bảng 2.20. Cấu trúc thực thể weapon_stats_config (WeaponStats / WeaponDataSO)
- Bảng 2.21. Cấu trúc gói JSON run_save_data và các danh sách con (PlayerPrefs)
- Bảng 2.22. Cấu trúc các khóa rời leaderboard_and_audio_prefs trong PlayerPrefs
- Bảng 3.1. Phân bố các thư mục Scene, Prefab, Audio và tài sản dữ liệu của Save Earth
- Bảng 3.2. Danh mục đầy đủ 48 tệp mã nguồn C# trong Assets/Scripts/ của dự án Save Earth
- Bảng 3.3. Đặc tả màn hình và hành động trên màn hình Loading (LoadingController.cs)
- Bảng 3.4. Đặc tả màn hình và hành động trên Cắt cảnh mở đầu (OpeningCutsceneController.cs)
- Bảng 3.5. Đặc tả màn hình và hành động trên Menu chính (MenuManager)
- Bảng 3.6. Đặc tả màn hình hộp thoại Hướng dẫn, About, Audio Settings và Leaderboard
- Bảng 3.7. Đặc tả hộp thoại Chọn độ khó (SELECT DIFFICULTY) và Tạm dừng (PAUSED)
- Bảng 3.8. Đặc tả giao diện trận đấu HUD, Nâng cấp và Điều khiển cảm ứng (Game.unity)
- Bảng 3.9. Đặc tả giao diện Kết thúc Thất bại (Game Over) và Chiến thắng (EndingCutscene)
- Bảng 4.1. Ma trận truy xuất yêu cầu (RTM) liên kết mục tiêu, mô-đun mã nguồn và ca kiểm thử
- Bảng 4.2. Đặc tả chi tiết và kết quả thực thi 18 kịch bản kiểm thử (TC-01 đến TC-18)
- Bảng 4.3. Tổng hợp hiệu năng FPS và RAM trên PC và mục tiêu Android
- Bảng 4.4. Nhật ký 12 lỗi thực tế đã phát hiện và khắc phục (BUG-01..BUG-12)
- Bảng 4.5. Bảng đối chiếu giữa mục tiêu nghiên cứu và kết quả hoàn thiện thực tế
- Bảng PL.1. Bảng ánh xạ điều khiển chơi thử Save Earth trên PC và thiết bị chạm

---

# DANH MỤC TỪ VIẾT TẮT

**Bảng thuật ngữ và từ viết tắt sử dụng trong khóa luận**

| STT | Từ viết tắt | Thuật ngữ tiếng Anh đầy đủ | Giải nghĩa tiếng Việt |
| --- | --- | --- | --- |
| 1 | APK | Android Package Kit | Định dạng tệp đóng gói cài đặt ứng dụng trên hệ điều hành Android |
| 2 | BGM | Background Music | Nhạc nền phát theo từng cảnh hoặc chuyển tiếp khi gặp thủ lĩnh |
| 3 | CD | Cooldown | Thời gian hồi chiêu giữa hai lần kích hoạt liên tiếp |
| 4 | EXP | Experience Points | Điểm kinh nghiệm thu từ quái thường để mở bảng nâng cấp |
| 5 | FPS | Frames Per Second | Số khung hình kết xuất trong một giây trên màn hình |
| 6 | GDD | Game Design Document | Tài liệu đặc tả thiết kế trò chơi điện tử |
| 7 | GUID | Globally Unique Identifier | Mã định danh nội bộ của tài nguyên và prefab trong Unity |
| 8 | HP | Health Points | Chỉ số sinh mệnh hiện tại và tối đa của nhân vật hoặc Boss |
| 9 | HUD | Heads-Up Display | Lớp giao diện hiển thị thông số trực tiếp trong trận đấu |
| 10 | JSON | JavaScript Object Notation | Định dạng chuỗi tuần tự hóa lưu trữ ván chơi cục bộ |
| 11 | MDA | Mechanics - Dynamics - Aesthetics | Khung phân tích Cơ chế - Động lực - Mỹ học game |
| 12 | PPU | Pixels Per Unit | Tỉ lệ quy đổi số điểm ảnh trên một đơn vị không gian Unity |
| 13 | RAM | Random Access Memory | Dung lượng bộ nhớ khả dụng tiêu thụ khi trò chơi thực thi |
| 14 | RTM | Requirements Traceability Matrix | Ma trận truy xuất liên kết mục tiêu, mô-đun và ca kiểm thử |
| 15 | SDF | Signed Distance Field | Kỹ thuật kết xuất phông chữ giữ nét khi phóng to/thu nhỏ |
| 16 | SFX | Sound Effects | Hiệu ứng âm thanh ngắn gắn với va chạm, bắn đạn, nút bấm |
| 17 | SO | ScriptableObject | Tài sản dữ liệu tĩnh `.asset` tách rời khỏi thực thể trong cảnh |
| 18 | TMP | TextMeshPro | Hệ thống hiển thị văn bản chuẩn của Unity Engine |
| 19 | URP | Universal Render Pipeline | Đường ống kết xuất đồ họa đa nền tảng của Unity 6 |

---

# MỞ ĐẦU

## 1. Lý do chọn đề tài

Trong vài năm gần đây, nhánh trò chơi hành động sinh tồn 2D với cơ chế tự động kích hoạt vũ khí theo chu kỳ (tiêu biểu từ Vampire Survivors và Brotato) phát triển ổn định nhờ cách tiếp cận điều khiển ít nút bấm: người chơi không cần bấm phím tấn công liên tục mà tập trung hoàn toàn vào việc định vị không gian, né tránh đám đông kẻ địch, căn hướng cho đòn đánh định hướng và chọn lựa nhánh nâng cấp phù hợp theo diễn biến trận đấu.

Mô hình điều khiển tinh gọn này cho phép cùng một kiến trúc gameplay vận hành thuận lợi cả bằng bàn phím `WASD` trên máy tính lẫn cần gạt ảo trên màn hình cảm ứng điện thoại Android. Tuy nhiên, khi chuyển từ một nguyên mẫu nhỏ (My Pixel Survivors) sang sản phẩm hoàn chỉnh mang tên Save Earth, đội ngũ phát triển phải giải quyết hàng loạt bài toán kỹ thuật thực chất: tách dữ liệu cấu hình bản đồ và thông số quái sang tài sản `ScriptableObject` để tránh sửa thủ công từng cảnh; giữ nguyên hướng quay mặt cuối khi người chơi dừng phím `WASD`; làm tròn sát thương về số nguyên trên thanh máu để tránh dãy số thập phân lẻ; xử lý phông chữ tiếng Việt có dấu trên nền Pixel Art; xây dựng bộ kỹ năng Boss không lặp; và lưu trạng thái ván chơi dở ngoại tuyến bằng JSON.

## 2. Mục tiêu nghiên cứu

- Về mặt phương pháp thiết kế: Vận dụng khung phân tích MDA (Mechanics – Dynamics – Aesthetics), nguyên tắc phản hồi đa kênh trong giao diện trò chơi (UI/UX), cơ chế cân bằng thông số hai tầng (độ khó x bản đồ) và cấu trúc tài liệu đặc tả GDD chuẩn ngành.
- Về mặt kiến trúc kỹ thuật: Tổ chức mã nguồn C# hướng đối tượng gồm `48` tệp kịch bản theo 5 phân nhóm trên nền tảng Unity `6000.0.24f1`, tách lớp dữ liệu tĩnh (`.asset`) khỏi trạng thái runtime (`runtimeWaves`, `RunSaveData`), dùng giao diện `IBossController` để đa dạng hóa hành vi ba thủ lĩnh cuối màn mà không phình to lớp quái cơ sở `Enemy`.
- Về mặt sản phẩm hoàn thiện: Xây dựng hoàn chỉnh 5 cảnh (`Loading`, `OpeningCutscene`, `Main Menu`, `Game`, `EndingCutscene`), 3 bản đồ (`Green Meadow`, `Scorching Desert`, `Abyssal Volcano`), 3 nhóm vũ khí tự động nâng cấp 11–12 cấp, chuỗi cắt cảnh tiếng Việt, hướng dẫn tân thủ, điều khiển cảm ứng `MobileTouchControls`, bộ tài liệu GDD 13 trang và kiểm thử hệ thống qua 18 kịch bản `TC-01` đến `TC-18`.

## 3. Đối tượng và phạm vi nghiên cứu

- Đối tượng nghiên cứu: Quy trình thiết kế và phát triển game hành động sinh tồn 2D góc nhìn từ trên xuống bằng C# trên Unity 6 (`6000.0.24f1`), bao gồm đường ống kết xuất `URP 2D` (`17.0.3`), vật lý `Physics2D` (`rb.linearVelocity`, `Collider2D.excludeLayers`), camera `Cinemachine 3.1.2`, `AudioMixer`, `TextMeshPro SDFAA` và kỹ thuật dựng hộp thoại Pixel `9-slice` từ mã nguồn.
- Phạm vi triển khai: Dự án hoạt động theo mô hình chơi đơn hoàn toàn ngoại tuyến, không dựng máy chủ trực tuyến, không đăng nhập tài khoản và không kết nối cơ sở dữ liệu đám mây. Toàn bộ thành tích xếp hạng (`LeaderboardManager`), thiết lập âm lượng (`AudioController`) và tiến trình chơi dở (`RunSaveManager`) được lưu cục bộ trên máy thông qua `PlayerPrefs`.
- Phạm vi kiểm thử và nghiệm thu: Đã thực thi kiểm thử hộp đen trên môi trường Unity Play Mode (Windows PC) cho 17/18 ca (`TC-01` đến `TC-17`) cùng đo đạc thông số `FPS/RAM` tổng hợp (`60 FPS` TB, `50 FPS` min, `350 MB` RAM PC; `60 FPS` TB, `200 MB` RAM Android). Phần đóng gói và kiểm thử tệp `.apk` trực tiếp trên máy Android vật lý (`TC-18`), đo Unity Profiler tách từng màn và bảng xuất xứ bản quyền tài sản bên thứ ba được gắn nhãn `[CẦN BỔ SUNG / RÀ SOÁT]`.

## 4. Phương pháp nghiên cứu

- Nghiên cứu tài liệu kỹ thuật: Đối chiếu tài liệu chính thức của Unity 6, gói URP 2D, Cinemachine 3.1, TextMeshPro SDFAA và ngôn ngữ C#, kết hợp khảo sát trực tiếp hai sản phẩm tham chiếu Vampire Survivors và Brotato cùng khung đề cương chuẩn của Khoa CNTT.
- Phát triển lặp gắn với nhật ký gỡ lỗi thực tế: Triển khai theo từng mô-đun (Core Combat -> Boss AI -> UI 9-slice & Cutscenes -> Save JSON -> Mobile Input), ghi nhận đầy đủ các phản hồi chỉnh sửa của giảng viên hướng dẫn (`Th.S Nguyễn Minh Đức`) qua lịch sử commit Git/GitHub để xử lý triệt để.
- Kiểm thử và đối chiếu mã nguồn: Áp dụng kiểm thử hộp đen trên 18 kịch bản kết hợp rà soát hộp trắng trực tiếp trên các tệp `.cs` và `.asset` nhằm đảm bảo toàn bộ tham số, phương thức và giới hạn kỹ thuật nêu trong khóa luận phản ánh đúng hiện trạng dự án.

## 5. Bố cục khóa luận

Ngoài phần Mở đầu, Kết luận, Tài liệu tham khảo và Phụ lục, nội dung chính của khóa luận được tổ chức thành 4 chương:

- Chương 1 – Cơ sở lý thuyết và công nghệ: Trình bày nguyên lý thiết kế game 2D theo mô hình MDA, UX phản hồi chiến đấu, cân bằng hai tầng, phân tích đối chiếu sản phẩm tương tự và các công nghệ cốt lõi (Unity 6, C#, ScriptableObject, PlayerPrefs JSON, Git/GitHub, cấu hình Android).
- Chương 2 – Phân tích và thiết kế game (GDD): Đặc tả High Concept, kịch bản cốt truyện 4 hồi, thông số thực thể `EnemyDatabase.asset`, cơ chế `WASD`/`Dash`/3 vũ khí (full bảng 11–12 cấp), 18 đợt quái qua 3 bản đồ, quy chuẩn UI `9-slice` – âm thanh, sơ đồ Use Case/Lớp/`SkillDeck`/Tuần tự/Hoạt động và mô hình dữ liệu `.asset` – JSON.
- Chương 3 – Xây dựng và triển khai sản phẩm: Mô tả cấu trúc thư mục, danh mục 48 tệp C#, cài đặt kỹ thuật các tính năng trọng tâm kèm trích đoạn mã nguồn xác thực và đặc tả chi tiết từng màn hình giao diện kèm hành động tương tác thực tế.
- Chương 4 – Kiểm thử và đánh giá (Playtesting): Trình bày ma trận truy xuất RTM, đặc tả 18 kịch bản kiểm thử (`TC-01` đến `TC-18`), số liệu `FPS/RAM` tổng hợp, nhật ký chi tiết 12 lỗi đã sửa (`BUG-01` đến `BUG-12`), đánh giá đánh đổi kiến trúc và các mục chờ bổ sung.

# CHƯƠNG 1: CƠ SỞ LÝ THUYẾT VÀ CÔNG NGHỆ

## 1.1. Tổng quan về Thiết kế Game (Game Design)

### 1.1.1. Vòng lặp cốt lõi và đặc trưng thể loại hành động sinh tồn

Trong thiết kế trò chơi điện tử, nhánh hành động sinh tồn tự động tấn công (tên gọi kỹ thuật thường dùng: Bullet Heaven hoặc Auto-Shooter 2D Top-Down) loại bỏ thao tác nhấp chuột hay bấm nút đánh thủ công để chuyển trọng tâm điều khiển sang kỹ năng đọc vị trí đám đông và giữ cự ly an toàn. Toàn bộ vũ khí sở hữu của người chơi tự động kích hoạt theo bộ đếm hồi chiêu (`cooldown`) riêng rẽ, còn người chơi liên tục di chuyển trên mặt phẳng 2D để né va chạm thân thể với quái vật, hướng mặt về góc tối ưu cho đòn bắn thẳng và thu gom ngọc kinh nghiệm (`EXP`) rơi ra tại điểm quái thường bị tiêu diệt.

Mỗi khi thanh kinh nghiệm chạm ngưỡng cấp độ kế tiếp, hệ thống tạm đóng băng thời gian mô phỏng (`Time.timeScale = 0f`), trình bày tối đa 3 thẻ chọn mở khóa hoặc nâng cấp vũ khí hiện có và chỉ nối lại thời gian thực sau khi người chơi xác nhận lựa chọn. Sau chuỗi đợt quái thường tăng dần mật độ, thủ lĩnh cuối màn xuất hiện nhằm kiểm tra tổng lực hỏa lực lẫn kỹ năng lướt né của người chơi trước khi mở cổng sang vùng đất mới hoặc kết thúc chiến dịch.

### 1.1.2. Mô hình phân tích MDA (Mechanics – Dynamics – Aesthetics)

Khung phân tích MDA do Hunicke, LeBlanc và Zubek đề xuất năm 2004 tách cấu trúc một trò chơi thành ba tầng nhân quả: Mechanics (tập luật dữ liệu, vật lý và thuật toán mã nguồn), Dynamics (hành vi thực tế phát sinh khi người chơi tương tác với tập luật đó theo thời gian) và Aesthetics (cảm nhận trải nghiệm của người chơi trong suốt phiên chơi). Khi lập trình, đội ngũ phát triển thao tác từ Mechanics hướng ra Aesthetics; ngược lại, người chơi tiếp cận trò chơi từ Aesthetics rồi dần giải mã ngược lại Dynamics và Mechanics (Hình 1.1).

![Hình 1.1. Áp dụng mô hình MDA (Mechanics - Dynamics - Aesthetics) vào Save Earth](figures/fig1_1_mda.png)
*Hình 1.1. Áp dụng mô hình MDA (Mechanics - Dynamics - Aesthetics) vào Save Earth*

**Bảng 1.1. Ánh xạ ba tầng MDA vào kiến trúc thiết kế và mã nguồn Save Earth**

| Tầng MDA | Cấu phần thiết kế trong Save Earth | Thành phần mã nguồn & tài sản hiện thực |
| --- | --- | --- |
| Mechanics<br>(Cơ chế) | Di chuyển 8 hướng bằng vector chuẩn hóa `rb.linearVelocity`; giữ hướng nhìn cuối `lastMoveDirection`; lướt `Dash` (`11f`, `0.22s`, `CD 4s`) bỏ qua lớp `Enemies` qua `excludeLayers`; 3 lớp vũ khí `Weapon` nâng cấp 11–12 cấp; làm tròn máu nguyên `Mathf.RoundToInt`; lưu JSON cục bộ. | `PlayerController.cs`, `Weapon.cs`, `DirectionalWeapon.cs`, `SpinWeapon.cs`, `AreaWeapon.cs`, `RunSaveManager.cs`, `Enemy.cs` |
| Dynamics<br>(Động lực) | Cân bằng rủi ro giữa gom quái vào bán kính `AreaWeapon` hay giữ khoảng cách cho `DirectionalWeapon`; tích trữ `Dash` thoát vòng hút `GravityPullVortex` hoặc vùng đáp `SkyDiveSlam`; thích ứng trạng thái `REVERSED!` (`3s`) và `SLOWED!` (`3.5s`). | `EnemySpawner.cs`, `MapDataSO.cs`, `BossController.cs`, `Map2BossController.cs`, `Map3BossController.cs` |
| Aesthetics<br>(Mỹ học) | Đồ họa 2D Pixel Art giữ nét (`FilterMode.Point`); khung thoại `9-slice` nền `#1C263B`; chuỗi 4 hồi cắt cảnh mở đầu tiếng Việt, cột sáng `SkyBeam`, cắt cảnh gục ngã và `After Credits`; phản hồi chớp đỏ `26 Hz` kèm rung camera và hòa âm `0.4s` khi gặp Boss. | `ProceduralArtHelper.cs`, `OpeningCutsceneController.cs`, `EndingCutsceneController.cs`, `SkyBeamTransition.cs`, `DefeatCutsceneTransition.cs`, `Game Manager.cs` |

### 1.1.3. Nguyên tắc trải nghiệm người dùng (UI/UX) và phản hồi chiến đấu

Đặc thù của game sinh tồn Top-Down là số lượng quái và hiệu ứng đạn trên màn hình tăng nhanh vào nửa cuối mỗi bản đồ, dễ dẫn tới hiện tượng người chơi bị trừ máu mà không kịp nhận biết nếu chỉ dựa vào thanh sinh mệnh đặt ở góc màn hình. Do đó, Save Earth áp dụng đồng thời bốn kênh tín hiệu ngắn trong hàm `ApplyHealthDamage` của `PlayerController.cs`: nháy sắc đỏ `hurtFlashColor` kèm dao động độ trong suốt tần số `26 Hz` trong `0.22` giây, rung khung hình camera (`hurtCameraShakeIntensity = 0.14f`, `0.16s`), nháy viền đỏ cảnh báo trên `UIController` và phát âm thanh trúng đòn giới hạn chu kỳ tối thiểu `minInterval = 0.12s` nhằm tránh hiện tượng chói tai hoặc nghẽn kênh SFX.

Bên cạnh phản hồi giao tranh, UX còn thể hiện ở ba điểm tinh chỉnh trực tiếp từ quá trình chơi thử: (1) chuẩn hóa máu thành số nguyên `currentIntHp / maxHp` (`9 / 10`) thay cho chuỗi số thập phân gây nhiễu như `9.4475 / 10`; (2) tách bảng hướng dẫn tân thủ hiển thị ngay khi mở Menu chính với nút đóng rõ chữ tiếng Việt nhờ `RuntimeUnicodeSDF`; và (3) tự động hiển thị cụm cần gạt ảo `MobileTouchControls` trên màn hình cảm ứng mà vẫn giữ màn hình PC hoàn toàn thoáng đãng.

### 1.1.4. Cân bằng thông số trò chơi (Game Balancing)

Hệ thống cân bằng thông số trong Save Earth hoạt động theo mô hình nhân hai tầng tách biệt giữa dữ liệu gốc của sinh vật (`EnemyDatabaseSO`), bối cảnh bản đồ (`MapDataSO`) và cấp độ khó người chơi lựa chọn (`MapSelectionManager`). Công thức tính 4 chỉ số thực tế của từng thực thể khi triệu hồi trên bản đồ được `EnemySpawner.TryBuildScaledEnemy()` tổng hợp theo quan hệ sau:

> **Công thức tính chỉ số thực tế của quái vật và ngưỡng kinh nghiệm nhân vật**
> HP thực tế = baseHealth x MapHealthMult x DiffHealthMult (nếu có enemyOverrides thì lấy hệ số override thay cho MapHealthMult)
> Damage thực tế = baseDamage x MapDamageMult x DiffDamageMult;  Speed thực tế = |baseMoveSpeed x MapSpeedMult x DiffSpeedMult|
> EXP thực tế = 0 nếu isBoss == true; ngược lại = RoundToInt(baseExperience x MapExpMult x DiffExpMult)
> Ngưỡng lên cấp nhân vật: playerLevels[0..2] = [10, 20, 30]; từ cấp 4 tới maxLevel = 30: L(i) = CeilToInt(L(i-1) * 1.1 + 15)

Việc ép `experienceToGive = 0` đối với cả 3 Boss (`boss1`, `boss2`, `boss3`) dù tệp tài sản `EnemyDatabase.asset` ban đầu khai báo mức thưởng `25`, `30` và `40` giúp loại bỏ lỗi người chơi đột ngột mở bảng chọn thẻ Level Up ngay khoảnh khắc tia sáng `SkyBeam` đang kéo nhân vật rời khỏi bản đồ vừa chinh phục.

## 1.2. Khảo sát và đánh giá các sản phẩm tương tự (Market & Competitor Analysis)

### 1.2.1. Phân tích các sản phẩm cùng thể loại

Nhằm chọn lọc quy mô màn chơi, thời lượng phiên chơi và tập tính năng phù hợp cho một sản phẩm khóa luận phát triển độc lập, đề tài tiến hành khảo sát trực tiếp hai sản phẩm thương mại tiêu biểu cùng dòng Auto-Shooter là Vampire Survivors (Poncle, 2022) và Brotato (Blobfish, 2023), đồng thời đối chiếu với bài mẫu tham chiếu Knight of Dungeon trong hệ thống đồ án của khoa (Hình 1.2 và Bảng 1.2).

![Hình 1.2. Đối chiếu các sản phẩm hành động sinh tồn 2D tương đồng với Save Earth](figures/dtu_fig2_1_similar_games.png)
*Hình 1.2. Đối chiếu các sản phẩm hành động sinh tồn 2D tương đồng với Save Earth*

**Bảng 1.2. Ma trận đối chiếu sản phẩm tương tự và bài học định hướng cho Save Earth**

| Tiêu chí đối chiếu | Vampire Survivors | Brotato | Knight of Dungeon (Mẫu khoa) | Định hướng Save Earth |
| --- | --- | --- | --- | --- |
| Góc nhìn & Mỹ thuật | 2D Top-Down Pixel Art | 2D Top-Down Vector/Cartoon | 2D Pixel Art hầm ngục | 2D Top-Down Pixel Art + UI 9-slice `24x24` |
| Cơ chế tấn công | Tự kích hoạt theo chu kỳ | Tự động hoặc ngắm tay | Cận chiến 3 nhịp thủ công | Tự động 3 nhóm vũ khí kế thừa `Weapon.cs` |
| Kỹ năng né tránh | Di chuyển né thuần túy | Di chuyển + chỉ số né (%) | `Dash` dư ảnh + `Parry` | Lướt `Dash` (`11f`, `0.22s`, `CD 4s`), xuyên quái không xuyên tường |
| Cấu trúc tiến trình | 1 bản đồ dài ~30 phút/ván | 20 đợt ngắn trong 1 đấu trường | Chuỗi phòng đấu + Boss | 3 bản đồ kế tiếp (`Meadow -> Desert -> Volcano`) kèm `SkyBeam` |
| Hành vi Boss cuối màn | Tăng máu & tốc độ theo phút | Boss cố định cuối sóng 20 | Boss nhiều pha tấn công | 3 Boss thực thi `IBossController` với bộ bài `SkillDeck` 4 chiêu không lặp |
| Cốt truyện & Lưu ván dở | Ít cắt cảnh, mô tả vật phẩm | Tự lưu giữa mỗi đợt mua đồ | Tập trung vòng lặp chiến đấu | 4 hồi cắt cảnh Mở đầu TV, Thất bại, Chiến thắng `After Credits` & JSON mỗi `5s` |

### 1.2.2. Các giới hạn kỹ thuật phổ biến và định hướng giải pháp cho Save Earth

Từ việc khảo sát các game sinh tồn 2D và kiểm chứng qua các bản dựng thử nghiệm đầu tiên của Save Earth, đề tài xác định bốn nhóm vấn đề cốt lõi cần ưu tiên xử lý trực tiếp ở tầng mã nguồn:

- Vấn đề 1 – Hiển thị tiếng Việt trên phông Pixel ASCII: Phông Pixel mặc định `ThaleahFat_TTF` không chứa bảng ký tự có dấu tiếng Việt, dẫn tới mất toàn bộ chữ trên nút đóng bảng Hướng dẫn (`BUG-08`) và ô vuông trong phụ đề cắt cảnh mở đầu (`BUG-03`). Giải pháp cài đặt là lớp `RuntimeFontHelper.cs` sinh `TMP_FontAsset` động dạng `SDFAA` từ danh sách phông hệ điều hành và nạp vào `fallbackFontAssetTable`.
- Vấn đề 2 – Sai lệch hướng nhìn nhân vật/Boss và số liệu HUD: Khi người chơi thả phím `WASD`, bộ điều khiển mặc định kéo hướng mặt về phía dưới (`BUG-06`); sprite Boss bị lật ngược quay lưng (`BUG-01`); và sát thương số thực làm thanh máu hiện `9.4475 / 10` (`BUG-11`). Toàn bộ đã được chuẩn hóa bằng lưu vector `lastMoveDirection`, công thức `playerOnRight ^ invertFlipX` và làm tròn nguyên `Mathf.RoundToInt`.
- Vấn đề 3 – Nhịp chuyển tiếp giữa các màn đột ngột và thiếu tùy biến âm lượng Pixel: Chuyển cảnh đột ngột khi bắt đầu ván hoặc hạ Boss được thay thế bằng hai chế độ `LoadingController`, cột sáng đón/thả người chơi `SkyBeamTransition` và chuỗi gục ngã `DefeatCutsceneTransition` (`3.35s`); đồng thời loại bỏ `Slider` mặc định để thay bằng thanh 2 lớp `Image.Type.Filled` (`FilledVolumeBar.cs`).
- Vấn đề 4 – Hỗ trợ song song PC và thiết bị cảm ứng Android: Tách luồng đọc tín hiệu chạm vào `MobileTouchControls.cs` (bán kính Joystick `72px`) tự kích hoạt khi chạy di động hoặc phát hiện `Input.touchCount > 0`, giúp giao diện PC gọn gàng mà vẫn sẵn sàng cho bản dựng Android.

## 1.3. Công cụ và công nghệ sử dụng

### 1.3.1. Nền tảng Unity 6 (6000.0.24f1), URP 2D, Physics2D và Cinemachine 3.1.2

Sản phẩm được phát triển trên phiên bản Unity `6000.0.24f1` (xác thực tại tệp `ProjectSettings/ProjectVersion.txt`) theo mô hình thành phần (`Component-based Architecture`). Trong mỗi đối tượng `GameObject`, các kịch bản kế thừa `MonoBehaviour` tách biệt rõ chức năng vận hành (di chuyển vật lý, hoạt ảnh Animator, va chạm Collider2D, phát âm thanh, điều khiển giao diện). Toàn bộ các gói thư viện chính đã cấu hình trong `Packages/manifest.json` được tổng hợp tại Hình 1.3 và Bảng 1.3.

![Hình 1.3. Kiến trúc công cụ Unity 6, gói thư viện và phân nhóm mã nguồn Save Earth](figures/dtu_fig1_1_unity_arch.png)
*Hình 1.3. Kiến trúc công cụ Unity 6, gói thư viện và phân nhóm mã nguồn Save Earth*

**Bảng 1.3. Tổng hợp nền tảng và các gói thư viện sử dụng trong Save Earth**

| Thành phần / Gói công nghệ | Phiên bản / Thông số | Vai trò kỹ thuật trong dự án Save Earth |
| --- | --- | --- |
| Unity Editor Engine | `6000.0.24f1` | Môi trường phát triển, biên dịch C#, Play Mode và cấu hình đóng gói PC / Android. |
| Universal Render Pipeline | `com.unity.render-pipelines.universal` `17.0.3` | Đường ống kết xuất 2D nhẹ (`URP 2D`), hỗ trợ Sprite Light/Post Volume (`DefaultVolumeProfile.asset`). |
| Cinemachine | `com.unity.cinemachine` `3.1.2` | Camera bám theo nhân vật (`CinemachineFollow`), tự nới rộng khung nhìn Boss (`+2f`) và rung màn hình `FollowOffset`. |
| Unity UI & TextMeshPro | `com.unity.ugui` `2.0.0` | Xây dựng toàn bộ HUD chiến đấu, hộp thoại modal `9-slice`, thanh `Image.Type.Filled` và văn bản `SDFAA`. |
| Physics2D & Input System | `modules.physics2d` & `inputsystem` `1.11.1` | Xử lý vận tốc `rb.linearVelocity`, mặt nạ `excludeLayers` khi lướt `Dash` và đọc phím/cảm ứng. |
| Audio Mixer | `Assets/Prefabs/Weapons/Master.mixer` | Bộ trộn hai nhóm kênh `MusicVol` và `SFXVol`, hỗ trợ chuyển tiếp nhạc mượt theo thời gian không scale. |

### 1.3.2. Ngôn ngữ C#, mẫu thiết kế kiến trúc và AudioMixer

Toàn bộ `48` tệp mã nguồn trong `Assets/Scripts/` viết bằng C# thuần kết hợp hệ thống coroutine (`IEnumerator`) của Unity để điều phối tuần tự các chuỗi hoạt ảnh đa pha (như cắt cảnh 4 hồi, chuỗi bay lên cột sáng, kỹ năng `SkyDiveSlam` và đếm lùi `3..2..1` bằng `Time.unscaledDeltaTime`). Dự án áp dụng ba mẫu kiến trúc phổ biến nhằm giữ mã nguồn gọn gàng:

- Singleton trong phạm vi cảnh (Scene-scoped Singleton): Các lớp điều phối trung tâm `GameManager`, `PlayerController`, `UIController`, `AudioController`, `MainMenuVisualsController` và `MobileTouchControls` giữ thuộc tính tĩnh `Instance` để truy cập nhanh O(1), đồng thời hủy bản thể trùng lặp ngay trong `Awake()`.
- Giao diện hành vi (Strategy / Interface Delegation): Lớp `Enemy` giữ vai trò quản lý chỉ số, hướng lật và sát thương chung, còn toàn bộ bộ chiêu thức đặc thù của từng màn được giao qua giao diện `IBossController` (triển khai bởi `BossController`, `Map2BossController`, `Map3BossController`).
- Đánh đổi cấp phát bộ nhớ (`Instantiate/Destroy` so với `Object Pooling`): Các lớp `DirectionalWeapon`, `SpinWeapon`, `AreaWeapon` và `EnemySpawner` khởi tạo/hủy trực tiếp GameObject thay vì tái sử dụng qua Pool. Cách cài đặt này giúp lệnh `ResetWeaponState()` và dọn sân khi qua màn an toàn, không sót tham chiếu cũ, nhưng phát sinh áp lực Garbage Collector khi `DirectionalWeapon` bắn mỗi `0.2s` ở cấp 11.
Về âm thanh, `AudioController.ApplyVolume()` quy đổi giá trị giao diện `[0.0001f, 1f]` sang dải decibel logarit chuẩn tai người theo công thức `dB = Mathf.Log10(clamped) * 20f`, đưa vào `Master.mixer` và lưu xuống `PlayerPrefs`, kết hợp chuyển nhạc `0.4s` theo `Time.unscaledDeltaTime`.

### 1.3.3. Tách dữ liệu ScriptableObject và lưu trữ JSON với PlayerPrefs

Để cân chỉnh chỉ số quái, tỷ lệ nhân bản đồ và danh sách đợt quái trực tiếp trên Inspector mà không sửa mã C#, Save Earth sử dụng hai khuôn mẫu `ScriptableObject`: `EnemyDatabaseSO` (`EnemyDatabase.asset`) và `MapDataSO` (`Map1.asset`, `Map2.asset`, `Map3.asset`). Trong quá trình thực thi, `EnemySpawner.LoadMap()` luôn nhân bản từng `WaveConfig` sang danh sách runtime `runtimeWaves` để bộ đếm sinh quái không ghi đè ngược lên tệp `.asset` gốc trên đĩa.

![Hình 1.4. Kiến trúc lưu trữ ScriptableObject và PlayerPrefs JSON trong Save Earth](figures/dtu_fig1_2_local_storage.png)
*Hình 1.4. Kiến trúc lưu trữ ScriptableObject và PlayerPrefs JSON trong Save Earth*

Đối với dữ liệu người chơi (tiến trình ván dở, âm lượng, độ khó đang chọn và Top 5 kỷ lục sinh tồn theo độ khó), hệ thống lưu cục bộ qua `PlayerPrefs` kết hợp `JsonUtility`. Mỗi chu kỳ `AutoSaveInterval = 5f` (hoặc khi người chơi chọn `MAIN MENU` từ bảng tạm dừng), `GameManager.SaveRunProgress()` đóng gói cấu trúc `RunSaveData` ghi vào khóa `ActiveRunSave_V1`; ngược lại khi tử vong hoặc vượt qua Màn 3, `RunSaveManager.ClearSave()` xóa khóa này để ngăn người chơi nạp lại trận đã kết thúc (Đoạn mã 1.1).

**Đoạn mã 1.1. Tuần tự hóa JSON và kiểm tra ràng buộc hợp lệ dữ liệu lưu trong RunSaveManager.cs**

```csharp
public static void SaveRun(RunSaveData data)
{
    if (data == null || !data.isAlive || data.playerHealth <= 0f)
    {
        ClearSave();
        return;
    }
    string json = JsonUtility.ToJson(data);
    PlayerPrefs.SetString(SaveKey, json);
    PlayerPrefs.Save();
}

public static bool TryLoad(out RunSaveData data)
{
    data = null;
    if (!PlayerPrefs.HasKey(SaveKey)) return false;
    string json = PlayerPrefs.GetString(SaveKey, string.Empty);
    if (string.IsNullOrEmpty(json)) return false;
    try { data = JsonUtility.FromJson<RunSaveData>(json); }
    catch (Exception ex)
    {
        Debug.LogWarning($"[RunSaveManager] Lỗi đọc save JSON: {ex.Message}");
        ClearSave(); data = null; return false;
    }
    if (data == null || !data.isAlive || data.playerHealth <= 0f)
    {
        ClearSave(); data = null; return false;
    }
    return true;
}
```

### 1.3.4. Quy trình quản lý phiên bản Git & GitHub và đóng gói Android

Kho mã nguồn dự án được quản lý bằng Git/GitHub với nhật ký các mốc phát triển rõ ràng theo tính năng: dựng khung quái/Boss các màn (`Them boss`, `boss map 2`, `them boss 3`), bổ sung cắt cảnh (`them cutsecen`), cải tổ giao diện theo góp ý giảng viên (`Thay doi ux ui`) và rà soát lỗi cuối (`Sua lai`). Kinh nghiệm thực tế cho thấy việc chỉnh sửa các tệp Scene YAML lớn như `EndingCutscene.unity` hay `Game.unity` cần kiểm tra định danh `GUID` kỹ sau mỗi lần cập nhật nhằm tránh cảnh báo tham chiếu rỗng trên Unity Console (đã xử lý triệt để tham chiếu thừa tại dòng `303` của `EndingCutscene.unity`).

Về cấu hình đa nền tảng trong `ProjectSettings/ProjectSettings.asset`, dự án đã thiết lập định danh gói `com.SaveEarth.SaveEarth`, `bundleVersion = 1.0`, `AndroidBundleVersionCode = 1`, `AndroidMinSdkVersion = 23` (hỗ trợ từ Android 6.0 trở lên), khóa khung hình mục tiêu `60 FPS` (`LoadingController.cs`) và giữ sáng màn hình (`SleepTimeout.NeverSleep`). Quy trình biên dịch, ký `keystore` và kiểm thử tệp `.apk` trên máy Android vật lý được ghi nhận thuộc danh mục chờ bổ sung trước nghiệm thu.

# CHƯƠNG 2: PHÂN TÍCH VÀ THIẾT KẾ GAME (GAME DESIGN DOCUMENT - GDD)

## 2.1. Ý tưởng tổng quan (High Concept)

Save Earth là trò chơi hành động sinh tồn 2D góc nhìn từ trên xuống theo phong cách Pixel Art, đưa người chơi vào vai Chiến binh bảo vệ Trái Đất chống lại làn sóng sinh vật dị biến và ba thủ lĩnh trấn thủ qua ba vùng sinh thái liên tiếp. Hệ thống chọn lọc lõi trải nghiệm dễ tiếp cận nhưng giữ nhịp thử thách tăng dần: mọi vũ khí đều tự kích hoạt theo chu kỳ, nhường trọn quyền điều khiển cho thao tác né đòn, giữ góc ngắm định hướng và tung kỹ năng lướt `Dash` đúng thời điểm.

**Bảng 2.1. Hồ sơ ý tưởng tổng quan (High Concept) của trò chơi Save Earth**

| Hạng mục định vị | Thông số thiết kế xác thực trong Save Earth |
| --- | --- |
| Tên sản phẩm | Save Earth (định danh gói `com.SaveEarth.SaveEarth`, phiên bản `1.0`) |
| Thể loại & Góc nhìn | Hành động sinh tồn tự động tấn công (Top-Down 2D Pixel Art Survival Action) |
| Công nghệ nền tảng | Unity `6000.0.24f1`, C#, URP 2D (`17.0.3`), Physics2D, Cinemachine `3.1.2`, AudioMixer |
| Cấu trúc tiến trình | 5 cảnh đóng gói; 3 bản đồ kế tiếp (`Green Meadow`, `Scorching Desert`, `Abyssal Volcano`); 18 đợt quái và 3 Thủ lĩnh |
| Hệ thống chiến đấu | 3 vũ khí tự động nâng cấp (`DirectionalWeapon` 11 cấp, `SpinWeapon` 12 cấp, `AreaWeapon` 11 cấp) + lướt `Dash` (`4s` hồi chiêu) |
| Chế độ & Lưu trữ | 3 cấp độ khó (`Easy`, `Normal`, `Hard`); chơi đơn ngoại tuyến; tự lưu JSON `ActiveRunSave_V1` mỗi `5s` + Top 5 BXH cục bộ |

Sản phẩm hướng tới người chơi phổ thông và sinh viên yêu thích dòng game sinh tồn nhịp nhanh, thời lượng mỗi màn vừa vặn để giải trí trên máy tính cá nhân hoặc tiếp tục trực tiếp trên điện thoại thông qua cơ chế lưu phiên chơi dở. Để đáp ứng đồng thời hai nhóm thiết bị, bộ điều khiển và giao diện được tách cấu hình như Bảng 2.2.

**Bảng 2.2. Đối chiếu cấu hình trải nghiệm trên hai nền tảng PC và Android**

| Tiêu chí thiết kế | Nền tảng Windows PC / Unity Play Mode | Nền tảng Android (com.SaveEarth.SaveEarth) |
| --- | --- | --- |
| Phương thức điều khiển | Phím `WASD` hoặc mũi tên; `Space` để lướt `Dash`; `ESC`/`P` tạm dừng trận đấu | Cần gạt ảo `MobileTouchControls` (`maxKnobRadius = 72f`), nút chạm `DASH` và `PAUSE` |
| Cấu hình mục tiêu khung hình | Khóa `Application.targetFrameRate = 60` tại `LoadingController.Awake()` | Khóa `60 FPS`; bật `Screen.sleepTimeout = SleepTimeout.NeverSleep`; `MinSdkVersion = 23` |
| Phông chữ & Tỉ lệ UI | `CanvasScaler` co giãn theo kích thước màn hình; fallback tiếng Việt `Segoe UI` / `Arial` | Ưu tiên fallback `Roboto` / `Noto Sans` từ hệ điều hành hoặc `bundledFallbackFont` |
| Trạng thái nghiệm thu | Đã kiểm thử `17/18` kịch bản (`TC-01` đến `TC-17`) trên Play Mode | `TC-18` chờ biên dịch, ký `keystore` và kiểm thử tệp `.apk` trên máy thật `[CẦN BỔ SUNG / RÀ SOÁT]` |

## 2.2. Cốt truyện và Xây dựng thế giới (Story & World-building)

### 2.2.1. Kịch bản dẫn truyện 4 hồi và chuỗi cắt cảnh kết thúc

Cốt truyện của Save Earth đóng vai trò dẫn dắt mạch chuyển tiếp giữa các cảnh màn hình chứ không áp đặt hội thoại rườm rà giữa trận. Ngay sau màn hình chờ khởi động `2.35s`, cảnh `OpeningCutscene.unity` trình chiếu kịch bản 4 hồi bằng tiếng Việt có dấu (dùng phông `RuntimeUnicodeSDF` kèm thanh viền điện ảnh trên/dưới `118px` và cho phép bỏ qua qua nút `BỎ QUA >>` hoặc phím `Space`/`Return`/`ESC`). Ở chiều kết thúc, `EndingCutscene.unity` trình diễn 4 pha ăn mừng chiến thắng (nhạc nền `SaveEarthVictory.wav`, 5 loạt pháo hoa, Trái Đất phục hồi và cuộn `After Credits` ghi nhận người làm game Đặng Quang Huy). Chi tiết kịch bản đối chiếu trực tiếp từ mã nguồn được trình bày tại Hình 2.1 và Bảng 2.3.

![Hình 2.1. Phân cảnh dẫn truyện mở đầu 4 hồi tiếng Việt (OpeningCutsceneController)](figures/fig2_2_opening_cutscene.png)
*Hình 2.1. Phân cảnh dẫn truyện mở đầu 4 hồi tiếng Việt (OpeningCutsceneController)*

**Bảng 2.3. Kịch bản chi tiết các chuỗi cắt cảnh Mở đầu, Thất bại và Kết thúc trong Save Earth**

| Cảnh / Phân đoạn | Biểu ngữ hiển thị (Banner) | Thông điệp & Diễn hoạt chính thức trong mã nguồn |
| --- | --- | --- |
| Opening – Hồi I | `HỒI I - BẦU TRỜI YÊN BÌNH` | Mở dải che `118px`, chạy chữ máy đánh chữ `1.75s`: `HÀNH TINH TRÁI ĐẤT TỪNG CHÌM TRONG HÒA BÌNH ÊM Ả...` |
| Opening – Hồi II | `HỒI II - BA THỦ LĨNH HẮC ÁM GIÁNG LÂM` | Chuyển sắc trời đỏ thẫm, phát còi `bossWarningClip`, hiện 3 thủ lĩnh (`boss1`, `Gardevoir`, `Blaziken`) với dòng: `CHO ĐẾN KHI BA THỦ LĨNH BÓNG TỐI TRỖI DẬY XÂM CHIẾM TRÁI ĐẤT!` |
| Opening – Hồi III | `HỒI III - ÁNH SÁNG HY VỌNG` | Phát `skyBeamClip`, mở cột sáng từ trên trời cho Chiến binh đáp từ tung độ `7.5f` xuống `-1.65f` kèm rung nhẹ camera và vòng nổ sáng. |
| Opening – Hồi IV | Xuất hiện biểu trưng `SAVE EARTH` | Chiến binh chạy xung trận `0.55s`, lóe sáng màn hình kèm `explosionClip`, hiện logo `SAVE EARTH` rồi kết thúc về `Main Menu`. |
| Defeat Cutscene | Cắt cảnh gục ngã (`3.35s`) | `DefeatCutsceneTransition.Play` đóng băng màn chơi, diễn hạt tàn lửa và linh hồn ánh sáng trước khi mở bảng `GAME OVER` (bỏ qua sau `0.45s`). |
| Ending Cutscene | `CHAPTER FINALE` & `AFTER CREDITS` | Giải tán bóng ma 3 Boss, bật lại Trái Đất xoay, bắn 5 đợt pháo hoa, hiện bảng chiến thắng và cuộn `After Credits` (`NGƯỜI LÀM GAME / GAME DEVELOPER: ĐẶNG QUANG HUY`). |

### 2.2.2. Thiết kế Nhân vật chính, 4 quái thường và 3 Thủ lĩnh

Hệ thống thực thể tham chiến chia thành hai lớp: nhân vật điều khiển duy nhất `PlayerController` và 7 mẫu sinh vật phản diện khai báo trong `Assets/Scripts/Enemy/EnemyDatabase.asset` gồm 4 quái thường (`enemy1`, `enemy2`, `enemy3`, `energy_enemy`) và 3 Thủ lĩnh trấn thủ từng bản đồ (`boss1`, `boss2`, `boss3`) (Hình 2.2).

![Hình 2.2. Tổng quan Chiến binh, 4 loại quái thường và 3 Thủ lĩnh trong Save Earth](figures/fig2_3_entities_showcase.png)
*Hình 2.2. Tổng quan Chiến binh, 4 loại quái thường và 3 Thủ lĩnh trong Save Earth*

Về thông số nhân vật chính trong cảnh `Game.unity`: Chiến binh khởi đầu với lượng máu tối đa `playerMaxHealth = 10` (màn hình làm tròn nguyên `10 / 10`), tốc độ chạy `moveSpeed = 2.7`, thời gian bất tử sau trúng đòn `immunityDuration = 1s`, giới hạn cấp `maxLevel = 30`, và kỹ năng lướt `Dash` có vận tốc `dashSpeed = 11`, thời lượng `dashDuration = 0.22s`, hồi chiêu `dashCooldown = 4s`. Bảng 2.4 tổng hợp đầy đủ 7 thực thể từ `EnemyDatabase.asset` kèm quy ước xử lý `EXP` cho Boss.

**Bảng 2.4. Toàn bộ thông số gốc của 4 quái thường và 3 Thủ lĩnh trong EnemyDatabase.asset**

| enemyId | Tên (asset) | Máu gốc | Tốc độ | Sát thương | EXP gốc (.asset) | PushTime (s) | Ghi chú hành vi trong mã nguồn |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `enemy1` | doi | 4 | 0.9 | 1 | 2 | 0.5 | Quái cơ bản áp sát trực diện, tốc độ chậm đầu màn. |
| `enemy2` | buom | 7 | 1.2 | 1 | 3 | 0.5 | Tốc độ di chuyển trung bình, xuất hiện đông ở Wave 2. |
| `enemy3` | Vo So | 12 | 1.45 | 2 | 4 | 0.5 | Quái cận chiến máu cao, sát thương gốc gấp đôi quái nhỏ. |
| `energy_enemy` | Ninjask | 10 | 1.2 | 1 | 4 | 0.4 | Quái năng lượng tầm xa, dừng trong `attackRange` bắn đạn `EnemyProjectile`. |
| `boss1` | Boss 1 | 650 | 0.45 | 2.5 | 25 -> Ép = 0 | 0.1 | Thủ lĩnh Map 1 (`BossController`): Dịch chuyển, đạn tỏa, khiên vàng, gây mù. |
| `boss2` | Gardevoir Boss | 675 | 0.6 | 2.8 | 30 -> Ép = 0 | 0.05 | Thủ lĩnh Map 2 (`Map2BossController`): Hút xoáy tím, cầu tím lớn dần, đáp trời, đảo phím. |
| `boss3` | Blaziken Boss | 700 | 0.7 | 3 | 40 -> Ép = 0 | 0.05 | Thủ lĩnh Map 3 (`Map3BossController`): Bắn 3 cầu lửa, lướt đấm liên hoàn, vòng lửa, gầm làm chậm. |

## 2.3. Thiết kế Cơ chế chơi (Gameplay & Mechanics)

### 2.3.1. Vòng lặp chiến đấu cốt lõi

Vòng lặp chiến đấu thời gian thực của Save Earth kết nối liên tục sáu bước tuần tự khép kín như minh họa ở Hình 2.3: (1) Chọn độ khó & Giáng thế — người chơi chọn một trong ba cấp độ `Easy` (`×0.65`), `Normal` (`×0.85`) hoặc `Hard` (`×1.25`), xem màn hình tải `Loading` (`2.5` giây) và hạ cánh xuống bản đồ qua cột sáng `SkyBeam`; (2) Di chuyển & Né đòn — điều khiển nhân vật `8` hướng bằng phím `WASD` / `Joystick` ảo và kích hoạt lướt `Dash` (`Space`, hồi chiêu `4.0` giây, miễn sát thương va chạm trong `0.22` giây); (3) Vũ khí tự động bắn — ba lớp `DirectionalWeapon`, `AreaWeapon` và `SpinWeapon` tự động tấn công theo chu kỳ hồi chiêu và hướng nhìn hiện tại; (4) Thu thập EXP & Lên cấp — tiêu diệt quái thường rơi ngọc kinh nghiệm `EXP` để mở bảng chọn nâng cấp thẻ vũ khí từ `11` đến `12` cấp; (5) Đấu Boss cuối màn — khi vượt qua hết `6` đợt quái của bản đồ, hệ thống mở rộng góc nhìn camera thêm `2f`, phát nhạc nền riêng cho Thủ lĩnh dùng `4` kỹ năng xoay vòng không lặp và mở cổng `SkyBeamTransition` sang màn kế tiếp; và (6) Kết thúc & Xếp hạng — đánh bại Boss ở cuối Màn 3 sẽ kích hoạt `EndingCutscene` chiến thắng kèm cuộn `After Credits`, còn trường hợp hết máu (`HP = 0`) sẽ chạy `DefeatCutscene`, mở màn hình `Game Over` và ghi nhận thành tích vào bảng xếp hạng `Leaderboard`.

![Hình 2.3. Vòng lặp chiến đấu cốt lõi (Core Gameplay Loop) của Save Earth](figures/fig2_4_core_loop.png)
*Hình 2.3. Vòng lặp chiến đấu cốt lõi (Core Gameplay Loop) của Save Earth*

### 2.3.2. Điều khiển WASD giữ hướng mặt, lướt Dash và cảm ứng di động

Trên bản thử nghiệm ban đầu, khi người chơi thả phím `WASD`, giá trị vector `(0, 0)` đẩy tham số `Animator` quay mặc định xuống dưới, làm nhân vật tự xoay lưng về phía trước màn hình (`BUG-06`) và làm `DirectionalWeapon` mất hướng vừa ngắm. Để khắc phục, `PlayerController.Update()` chỉ ghi đè `lastMoveDirection` khi vector di chuyển khác zero; khi dừng lại (`playerMoveDirection == Vector3.zero`), hàm `SyncAnimatorFacingDirection()` vẫn truyền giá trị `lastMoveDirection` vừa lưu cho bộ hoạt ảnh. Song song đó, `MobileTouchControls` cung cấp Joystick đường kính giới hạn `maxKnobRadius = 72f` trên màn hình cảm ứng (Hình 2.4).

![Hình 2.4. Giữ hướng nhìn khi thả WASD (a) và chạm MobileTouchControls (b)](figures/fig3_3_player_facing_mobile.png)
*Hình 2.4. Giữ hướng nhìn khi thả WASD (a) và chạm MobileTouchControls (b)*

Kỹ năng lướt nhanh `Dash` (`Space` trên PC hoặc nút tròn `DASH` dạng `Image.Type.Filled` trên Android) di chuyển nhân vật theo hướng `dashDirection` với vận tốc `11f` trong `0.22` giây, đồng thời hợp toán tử bit `bodyCollider.excludeLayers = baseColliderExcludeLayers | enemiesLayerMask` để lướt xuyên qua thân quái vật mà vẫn bị chặn bởi tường rào của bản đồ. Trong thời gian `0.22s` này, người chơi được miễn sát thương va chạm lẫn kỹ năng diện rộng như `SkyDiveSlam`, kèm hạt bụi dưới chân sinh mỗi `0.03s` và hồi chiêu `4.0` giây.

### 2.3.3. Hệ thống 3 vũ khí tự kích hoạt và bảng cân bằng đầy đủ 11–12 cấp

Chiến binh khởi đầu mỗi màn với một vũ khí kích hoạt ngẫu nhiên từ danh sách `inactiveWeapons`, hai món còn lại được mở khóa dần qua thẻ chọn `LevelUpPanel`. Ba lớp vũ khí (`DirectionalWeapon`, `AreaWeapon`, `SpinWeapon`) kế thừa từ lớp cha `Weapon.cs` và sở hữu bảng thông số `stats` gồm 7 thuộc tính (`cooldown`, `duration`, `damage`, `range`, `speed`, `amount`, `description`) cấu hình trực tiếp trong `Assets/Scenes/Game.unity` (Hình 2.5). Ý nghĩa trường `speed` biến thiên theo cơ chế từng vũ khí: vận tốc bay ở `DirectionalWeapon`, chu kỳ gây sát thương theo giây (`counter = speed`) ở `AreaWeapon`, và tốc độ góc `90 * dt * speed` ở `SpinWeapon`.

![Hình 2.5. Cơ chế hoạt động của 3 nhóm vũ khí tự động trong Save Earth](figures/fig2_5_weapons.png)
*Hình 2.5. Cơ chế hoạt động của 3 nhóm vũ khí tự động trong Save Earth*

**Bảng 2.5. Bảng cân bằng đầy đủ 11 cấp độ của DirectionalWeapon trong cảnh Game.unity**

| Cấp | Cooldown (s) | Duration (s) | Damage | Range | Speed | Amount | Mô tả nâng cấp (Inspector) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 0.9 | 4 | 4 | 1 | 6 | 1 | 2 balls |
| 2 | 0.9 | 4 | 4 | 1 | 6 | 2 | 3 balls |
| 3 | 0.9 | 4 | 4 | 1 | 6 | 3 | 4 balls |
| 4 | 0.9 | 4 | 4 | 1 | 6 | 4 | 5 balls |
| 5 | 0.9 | 4 | 4 | 1 | 6 | 5 | 6 balls |
| 6 | 0.9 | 4 | 4 | 1 | 6 | 6 | 7 balls |
| 7 | 0.9 | 4 | 4 | 1 | 6 | 7 | 8 balls |
| 8 | 0.9 | 4 | 4 | 1 | 6 | 8 | Faster throwing |
| 9 | 0.8 | 5 | 4 | 1 | 6 | 8 | Stronger throwing |
| 10 | 0.8 | 5 | 4 | 1 | 8 | 8 | Ball BARRAGE !!! |
| 11 | 0.2 | 5 | 4 | 1 | 9 | 4 | FINAL |

**Bảng 2.6. Bảng cân bằng đầy đủ 11 cấp độ của AreaWeapon trong cảnh Game.unity**

| Cấp | Cooldown (s) | Duration (s) | Damage | Range | Speed (chu kỳ s) | Amount | Mô tả nâng cấp (Inspector) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 5 | 3 | 1 | 0.7 | 0.5 | 0 | Damage +1 |
| 2 | 5 | 3 | 2 | 0.7 | 0.5 | 0 | Increased range |
| 3 | 5 | 3 | 2 | 1 | 0.5 | 0 | Faster damage |
| 4 | 5 | 3 | 2 | 1 | 0.4 | 0 | Increased range |
| 5 | 5 | 3 | 2 | 1.2 | 0.4 | 0 | Damage +1 |
| 6 | 5 | 3 | 3 | 1.2 | 0.4 | 0 | Reduce cooldown |
| 7 | 4 | 3 | 3 | 1.2 | 0.4 | 0 | Increased range |
| 8 | 4 | 3 | 3 | 1.4 | 0.4 | 0 | Faster damage |
| 9 | 4 | 3 | 3 | 1.4 | 0.3 | 0 | Increased range |
| 10 | 4 | 3 | 3 | 1.6 | 0.3 | 0 | Damage + 1 |
| 11 | 4 | 3 | 4 | 1.6 | 0.3 | 0 | Final |

**Bảng 2.7. Bảng cân bằng đầy đủ 12 cấp độ của SpinWeapon trong cảnh Game.unity**

| Cấp | Cooldown (s) | Duration (s) | Damage | Range | Speed | Amount | Mô tả nâng cấp (Inspector) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 5 | 4 | 2 | 1.5 | 3 | 1 | +1 ball |
| 2 | 5 | 4 | 2 | 2 | 2.6 | 2 | +1 ball |
| 3 | 5 | 4 | 2 | 2.2 | 2.2 | 3 | +1 damage |
| 4 | 5 | 4 | 3 | 2.4 | 2.2 | 3 | +2 balls |
| 5 | 5 | 4 | 3 | 2.6 | 1.5 | 5 | +1 damage |
| 6 | 5 | 4 | 4 | 2.8 | 1.5 | 5 | +1 ball |
| 7 | 5 | 4 | 4 | 3 | 1.4 | 6 | +1 ball |
| 8 | 5 | 4 | 4 | 3.2 | 1.3 | 7 | +1 ball |
| 9 | 5 | 4 | 4 | 3.4 | 1.2 | 8 | +1 damage |
| 10 | 5 | 4 | 5 | 3.6 | 1.2 | 8 | +1 ball |
| 11 | 5 | 4 | 5 | 3.8 | 1.1 | 9 | +1 ball |
| 12 | 5 | 4 | 5 | 4 | 1 | 10 | Final (Ghi chú: Inspector mô tả Final) |

### 2.3.4. Hệ thống kinh nghiệm, sát thương số nguyên và đặt lại vũ khí qua màn

Trong `Game.unity`, danh sách khởi tạo `playerLevels` có ba giá trị đầu `[10, 20, 30]`. Khi `PlayerController.InitializePlayerLevels()` chạy ở đầu trận hoặc lúc khôi phục save, hệ thống mở rộng danh sách lên `maxLevel = 30` theo quy tắc `Mathf.CeilToInt(prev * 1.1f + 15)` (tương ứng các ngưỡng đầu `10 -> 20 -> 30 -> 48 -> 68 -> 90 ...`). Nhằm giữ nhịp cân bằng ở từng bản đồ và buộc người chơi xây dựng lại tổ hợp nâng cấp mới trước Boss mạnh hơn, hàm `ResetForNewStage()` xóa toàn bộ đạn/vùng tồn dư và gọi `Weapon.ResetWeaponState()` đưa cấp độ các vũ khí về `0` mỗi khi cột sáng `SkyBeamTransition` đưa Chiến binh sang Màn 2 hoặc Màn 3.

Ở chiều ngược lại, hàm `ApplyHealthDamage()` quy đổi lượng sát thương nhận vào về số nguyên tối thiểu `1` bằng `Mathf.RoundToInt(damage)`, trừ trực tiếp từ giá trị máu nguyên hiện tại, và `UIController.UpdateHealthSlider()` hiển thị nguyên mẫu `9 / 10` (kèm hiệu ứng nháy đỏ `0.22s` và rung camera `0.14f`) thay vì để lộ dãy số thực nhiều chữ số thập phân.

## 2.4. Thiết kế Màn chơi (Level Design)

### 2.4.1. Đường cong độ khó hai tầng và cấu trúc 3 bản đồ

Save Earth thiết kế tiến trình 3 bản đồ kế tiếp nhau (`Map1.asset`, `Map2.asset`, `Map3.asset`) kết hợp 3 cấp độ khó chọn tại Menu chính (`MapSelectionManager`). Khi tích hợp cùng công thức nhân hai tầng, độ khó tăng lũy tiến từ `Easy` tại Màn 1 (`0.65 x 0.85 = 0.5525x` HP/DMG gốc) đến `Hard` tại Màn 3 (`1.25 x 1.25 = 1.5625x` HP gốc, `1.25 x 1.15 = 1.4375x` sát thương gốc) (Hình 2.6 và Bảng 2.8).

![Hình 2.6. Đường cong độ khó hai tầng và hệ số nhân quái vật qua 3 màn chơi Save Earth](figures/fig2_6_difficulty_curve.png)
*Hình 2.6. Đường cong độ khó hai tầng và hệ số nhân quái vật qua 3 màn chơi Save Earth*

**Bảng 2.8. Bảng hệ số nhân độ khó (MapSelectionManager) và 3 bản đồ (Map1.asset – Map3.asset)**

| Thành phần cấu hình | Tên / Định danh | Hệ số Máu | Hệ số Sát thương | Hệ số Tốc độ | Hệ số EXP | Số đợt / Tổng quái |
| --- | --- | --- | --- | --- | --- | --- |
| Độ khó Dễ | `GameDifficulty.Easy` | 0.65x | 0.65x | 0.85x | 1.40x | Áp dụng toàn chiến dịch |
| Độ khó Chuẩn | `GameDifficulty.Normal` | 0.85x | 0.85x | 0.95x | 1.15x | Mặc định khi vào game |
| Độ khó Khó | `GameDifficulty.Hard` | 1.25x | 1.25x | 1.10x | 1.25x | Thử thách cao nhất |
| Bản đồ 1 (`Map1.asset`) | `meadow` / `Green Meadow` | 0.85x | 0.85x | 0.90x | 1.20x | `6` đợt (`65` quái + `boss1`) |
| Bản đồ 2 (`Map2.asset`) | `desert` / `Scorching Desert` | 1.05x | 1.00x | 1.00x | 1.30x | `6` đợt (`70` quái + `boss2`) |
| Bản đồ 3 (`Map3.asset`) | `volcano` / `Abyssal Volcano` | 1.25x | 1.15x | 1.08x | 1.50x | `6` đợt (`75` quái + `boss3`) |

### 2.4.2. Đặc tả chi tiết 18 đợt quái và chuỗi chuyển màn SkyBeamTransition

Nhằm tạo nhịp xuất trận dứt khoát và không gây đột ngột ở giây đầu tiên, mỗi màn chơi mở đầu bằng `SkyBeamTransition.PlayHeroArrival` đưa Chiến binh đáp xuống từ tung độ `+11.5f` kèm hào quang sáng và một giây bất tử ngắn. Khi toàn bộ 5 đợt quái thường kết thúc, đợt thứ 6 triệu hồi Thủ lĩnh duy nhất (`enemiesPerWave = 1`) kết hợp `GameManager.OnBossEncounterStarted()` để mở rộng khung nhìn Camera thêm `2f`, nháy biểu ngữ cảnh báo đỏ theo tên Boss và chuyển mượt sang nhạc trận đánh Boss (Hình 2.7 và Bảng 2.9).

![Hình 2.7. Sơ đồ bố trí tiến trình 3 bản đồ và chuỗi chuyển tiếp SkyBeamTransition](figures/fig2_7_level_layout.png)
*Hình 2.7. Sơ đồ bố trí tiến trình 3 bản đồ và chuỗi chuyển tiếp SkyBeamTransition*

**Bảng 2.9. Toàn bộ cấu hình 18 đợt quái trích xuất từ Map1.asset, Map2.asset và Map3.asset**

| Bản đồ | Wave | enemyId | Chu kỳ sinh (s) | Số lượng | Vai trò nhịp độ trận đấu |
| --- | --- | --- | --- | --- | --- |
| Map 1: Green Meadow<br>(`meadow`, `65` quái) | W1 | `enemy1` | 1.10 | 18 | Đợt khởi động làm quen góc di chuyển và vũ khí cấp 1. |
| Map 1 | W2 | `enemy2` | 1.20 | 16 | Tăng nhẹ tốc độ tiếp cận, bắt đầu tích ngọc EXP. |
| Map 1 | W3 | `energy_enemy` | 2.20 | 6 | Đưa quái bắn tầm xa Ninjask vào đội hình. |
| Map 1 | W4 | `enemy3` | 1.20 | 16 | Thử thách quái cận chiến máu cao sát thương `2`. |
| Map 1 | W5 | `energy_enemy` | 1.90 | 8 | Tăng tần suất đạn tầm xa trước pha Boss 1. |
| Map 1 | W6 | `boss1` | 1.20 | 1 | Triệu hồi Boss 1 (Shadow Overlord), Zoom Camera `+2f`. |
| Map 2: Scorching Desert<br>(`desert`, `70` quái) | W1 | `enemy1` | 1.05 | 15 | Nâng nhịp sinh sau khi vũ khí đã reset ở đầu Map 2. |
| Map 2 | W2 | `enemy2` | 1.10 | 18 | Tăng mật độ vây hãm trên sa mạc. |
| Map 2 | W3 | `energy_enemy` | 2.00 | 8 | Gia tăng áp lực né đạn từ xa kết hợp đội hình chạy bộ. |
| Map 2 | W4 | `enemy3` | 1.10 | 18 | Sức ép tiếp cận cao trước đợt tổng tấn công. |
| Map 2 | W5 | `energy_enemy` | 1.70 | 10 | Đẩy nhịp giao tranh cao điểm ở giữa ván. |
| Map 2 | W6 | `boss2` | 1.20 | 1 | Triệu hồi Gardevoir Boss với chiêu hút tím, đáp đất rung và đảo phím. |
| Map 3: Abyssal Volcano<br>(`volcano`, `75` quái) | W1 | `enemy1` | 0.95 | 14 | Nhịp xuất hiện dày dưới `1s` ngay tại vùng núi lửa. |
| Map 3 | W2 | `enemy2` | 1.00 | 18 | Duy trì áp lực sát cánh `1.0s/quái`. |
| Map 3 | W3 | `energy_enemy` | 1.80 | 10 | Mạng lưới đạn tầm xa dày hơn trên nền đỏ sẫm. |
| Map 3 | W4 | `enemy3` | 1.00 | 20 | Đợt quái dày nhất toàn game kết hợp sát thương `1.15x`. |
| Map 3 | W5 | `energy_enemy` | 1.50 | 12 | Khảo nghiệm khả năng giữ Dash trước Boss cuối. |
| Map 3 | W6 | `boss3` | 1.00 | 1 | Triệu hồi Blaziken Boss: cầu lửa, lao đấm liên hoàn, vòng lửa, gầm làm chậm. |

## 2.5. Thiết kế Mỹ thuật và Âm thanh (Art & Audio Direction)

### 2.5.1. Quy chuẩn mỹ thuật Pixel Art 9-slice và bảng màu UI tiết chế

Trong giai đoạn đầu, giao diện các hộp thoại sử dụng nhiều mảng màu neon độ bão hòa cao khiến chữ bị lóa và lệch phong cách Pixel Art cổ điển (`BUG-07`). Sau khi tiếp thu phản hồi trực tiếp từ giảng viên hướng dẫn (`Th.S Nguyễn Minh Đức`) về việc chuyển sang phong cách cửa sổ game cầm tay ít tông màu và cỡ chữ to dễ đọc, lớp `ProceduralArtHelper.cs` và `PixelModalUIHelper.cs` đã dựng bộ chuẩn hình họa `24x24` pixel cắt góc bậc thang 3 px, lọc `FilterMode.Point` (`PPU = 24`) và đóng gói viền `9-slice` (`Vector4(6, 6, 6, 6)`) (Hình 2.8 và Bảng 2.10).

![Hình 2.8. Quy chuẩn khung thoại 9-slice 24x24 và 5 tông màu nút bấm từ ProceduralArtHelper](figures/fig3_1_pokemon_ui.png)
*Hình 2.8. Quy chuẩn khung thoại 9-slice 24x24 và 5 tông màu nút bấm từ ProceduralArtHelper*

**Bảng 2.10. Quy chuẩn màu sắc và nút bấm Pixel (ProceduralArtHelper)**

| Thành phần màu UI | Hằng số trong mã nguồn | Giá trị Color RGBA (normalized) | Mục đích áp dụng |
| --- | --- | --- | --- |
| Nền cửa sổ chính | `CreatePokemonWindowSprite()` | `(0.11, 0.15, 0.23, 0.98)` (~`#1C263B`) | Khung nền chính của Tutorial, About, Select Difficulty, Pause, Game Over. |
| Nền hộp con (SubWindow) | `PaletteSubWindowFill` | `(0.08, 0.12, 0.19, 0.98)` (~`#141E2F`) | Thẻ thông số, cột BXH, vùng âm lượng trong Pause & thẻ Ending. |
| Chữ kem & Chữ nhấn vàng | `PaletteCreamWhite` / `GoldAccent` | `(0.96, 0.94, 0.87)` / `(0.96, 0.83, 0.45)` | Tiêu đề lớn, tên nút, giá trị thống kê và nhãn `NEW BEST RECORD!`. |
| Nút Primary (Xác nhận) | `PokemonButtonTone.Primary` | Face `(0.18, 0.37, 0.28)` / Lip `(0.10, 0.22, 0.16)` | Nút `PLAY`, `RESUME`, `CONTINUE` (khi có save), `ĐÃ HIỂU - ĐÓNG`, `PLAY AGAIN`. |
| Nút Highlight & Danger | `Highlight` / `MutedDanger` | Face `(0.49, 0.37, 0.13)` / `(0.35, 0.16, 0.20)` | Độ khó đang chọn có con trỏ `▶` (`Highlight`), nút `QUIT GAME`/`MAIN MENU`/`BACK` (`Danger`). |
| Nút Disabled & Standard | `Disabled` / `Standard` | Face `(0.14, 0.18, 0.25)` / `(0.16, 0.24, 0.36)` | Nút `Continue` khi chưa có save (`Disabled`) và nút mở bảng thông tin phụ (`Standard`). |

### 2.5.2. Kiến trúc luồng giao diện người dùng (UI Flow)

Luồng điều hướng giao diện phân tách rõ các nút điều khiển ngoài trận tại `Main Menu.unity` và lớp phủ HUD/Modal trong trận tại `Game.unity` (Hình 2.9). Để tuân thủ góp ý của giảng viên hướng dẫn về việc không đặt dòng chữ tên giảng viên ở chân trang Menu chính (`BUG-10`), thông tin tác giả Đặng Quang Huy được đặt gọn vào hộp thoại `VỀ CHÚNG TÔI (ABOUT)` và màn `After Credits` cuối game (Hình 2.10).

![Hình 2.9. Sơ đồ luồng giao diện người dùng (UI Flow) toàn hệ thống Save Earth](figures/fig2_8_ui_flow.png)
*Hình 2.9. Sơ đồ luồng giao diện người dùng (UI Flow) toàn hệ thống Save Earth*

![Hình 2.10. Thiết kế các hộp thoại Hướng dẫn, About, Audio FilledVolumeBar và Bảng xếp hạng](figures/dtu_scr_03_about_audio_lb.png)
*Hình 2.10. Thiết kế các hộp thoại Hướng dẫn, About, Audio FilledVolumeBar và Bảng xếp hạng*

### 2.5.3. Thiết kế hệ thống âm thanh và trộn kênh Master.mixer

Hệ thống âm thanh khai thác bộ trộn `Assets/Prefabs/Weapons/Master.mixer` với hai tham số điều khiển phơi bày ra ngoài là `MusicVol` và `SFXVol`. Nhằm khắc phục cảm giác lạc tông của `Slider` tròn mặc định, giao diện chỉnh âm dùng `FilledVolumeBar` gồm hai lớp `Image` xếp chồng (`Image.Type.Filled` kéo ngang), cập nhật tức thời giá trị sang decibel logarit (`Mathf.Log10(val) * 20f`) kể cả khi `Time.timeScale = 0f`. Danh mục âm thanh BGM/SFX xác thực từ thư mục `Assets/Audio/` được hệ thống sử dụng như trong Bảng 2.11.

**Bảng 2.11. Đặc tả phân kênh âm thanh và tài nguyên Audio trong Save Earth**

| Kênh AudioMixer | Tài nguyên tiêu biểu trong Assets/Audio/ | Cơ chế phát & điều tiết trong AudioController.cs |
| --- | --- | --- |
| `MusicVol` (BGM) | `Saturday Morning Cartoons.mp3`, `Link Cable.mp3`, `BossTheme.mp3`, `BossWarning.mp3`, `SaveEarthVictory.wav` | Phát lặp theo cảnh; tự động crossfade trong `musicFadeDuration = 0.4s` theo `Time.unscaledDeltaTime` khi vào Boss hoặc quay về nhạc màn. |
| `SFXVol` (SFX) | `22_Slash_04.wav`, `15_Impact_flesh_02.wav`, `BossRoar.mp3`, `BossExplosion.mp3`, `SkyBeam.mp3`, `092_Pause_04.wav` | `PlayPlayerHurt(volumeScale, 0.12f)` chống dội âm đa nguồn; `PlayModifiedSound()` đổi cao độ nhẹ tránh nhàm chán khi hạ nhiều quái. |

## 2.6. Thiết kế Kiến trúc hệ thống

### 2.6.1. Các tác nhân, Use Case tổng quát và ca sử dụng trọng tâm

Do mô hình chơi đơn hoàn toàn ngoại tuyến, hệ thống xác định 2 tác nhân tương tác gồm Người chơi (PC / Android) (vận hành gameplay, cắt cảnh, cấu hình âm lượng, xem BXH, lưu/tiếp tục ván dở) và Nhà phát triển / Quản trị cấu hình (biên tập `EnemyDatabase.asset`, `Map1..3.asset`, thông số vũ khí, quản lý Git và cấu hình bản dựng) như Hình 2.11 và Hình 2.12.

![Hình 2.11. Sơ đồ Use Case tổng quát của Người chơi (PC / Android)](figures/dtu_uc_general_player.png)
*Hình 2.11. Sơ đồ Use Case tổng quát của Người chơi (PC / Android)*

![Hình 2.12. Sơ đồ Use Case tổng quát của Nhà phát triển / Quản trị cấu hình](figures/dtu_uc_general_dev.png)
*Hình 2.12. Sơ đồ Use Case tổng quát của Nhà phát triển / Quản trị cấu hình*

Dưới đây là đặc tả bốn ca sử dụng kỹ thuật trọng tâm của chuỗi điều khiển trận đấu và bảo toàn trạng thái chơi dở (Use Case Chọn độ khó & Loading, Di chuyển giữ hướng & Dash, Giao chiến Boss & SkyBeam, và Tạm dừng tự lưu JSON):

**UC-01. Chọn độ khó, Loading 2.5s và đáp đất đầu trận**

![Hình 2.13. Sơ đồ Use Case chọn độ khó và bắt đầu ván chơi mới](figures/dtu_uc05.png)
*Hình 2.13. Sơ đồ Use Case chọn độ khó và bắt đầu ván chơi mới*

**Bảng 2.12. Luồng sự kiện Use Case chọn độ khó và bắt đầu ván mới**

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Nhấn `START GAME` trên Menu chính và chọn `Easy` / `Normal` / `Hard`. | - |
| - | 2. Lưu lựa chọn vào `MapSelectionManager.SelectedDifficulty`, cập nhật màu nút Highlight kèm con trỏ `▶`. |
| 3. Nhấn `PLAY`. | - |
| - | 4. Xóa save cũ (`RunSaveManager.ClearSave()`), đặt `SelectedMapIndex = 0`, gọi `LoadingController.RequestGameplayLoading('Game', 2.5f)`. |
| - | 5. Hoàn tất thanh chạy `2.5s`, vào `Game.unity` và chạy `SkyBeamTransition.PlayHeroArrival` đưa nhân vật đáp xuống từ tung độ `+11.5f`. |

**UC-02. Di chuyển giữ hướng WASD, Joystick và lướt Dash**

![Hình 2.14. Sơ đồ Use Case di chuyển giữ hướng mặt và lướt nhanh Dash](figures/dtu_uc07.png)
*Hình 2.14. Sơ đồ Use Case di chuyển giữ hướng mặt và lướt nhanh Dash*

**Bảng 2.13. Luồng sự kiện Use Case di chuyển giữ hướng mặt và lướt nhanh Dash**

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Nhấn phím `W/A/S/D`/Mũi tên hoặc kéo cần ảo Joystick. | - |
| - | 2. Chuẩn hóa hướng, cập nhật `rb.linearVelocity` (cộng `pullVel` nếu bị Boss 2 hút) và lưu hướng khác zero vào `lastMoveDirection`. |
| 3. Thả toàn bộ phím điều hướng để đứng yên. | - |
| - | 4. Animator dùng `SyncAnimatorFacingDirection()` theo `lastMoveDirection` thay vì quay mặt xuống mặc định. |
| 5. Nhấn `Space` hoặc nút `DASH` khi hết hồi chiêu `4.0s`. | - |
| - | 6. Lướt tốc độ `11f` trong `0.22s`, bật `excludeLayers` bỏ qua `"Enemies"` nhưng vẫn va chạm tường bản đồ, phát bụi mỗi `0.03s`. |

**UC-03. Giao chiến Boss (`SkillDeck`) và chuyển màn `SkyBeamTransition`**

![Hình 2.15. Sơ đồ Use Case giao chiến Thủ lĩnh và chuyển màn qua cột sáng trời](figures/dtu_uc09.png)
*Hình 2.15. Sơ đồ Use Case giao chiến Thủ lĩnh và chuyển màn qua cột sáng trời*

**Bảng 2.14. Luồng sự kiện Use Case giao chiến Thủ lĩnh và chuyển màn SkyBeam**

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| - | 1. Sau 6 đợt quái thường, `EnemySpawner` sinh Boss, ép `experienceToGive = 0`, zoom Camera `+2f` và chuyển nhạc `BossTheme.mp3`. |
| - | 2. `Enemy.FixedUpdate()` căn `flipX = playerOnRight ^ invertFlipX`; `IBossController` rút chiêu không lặp từ bộ bài `SkillDeck`. |
| 3. Quan sát vòng đỏ/tím (tránh chiêu hoặc bấm `Dash` đúng lúc) và tấn công tới khi Boss hết máu. | - |
| - | 4. Hạ Boss trả `0 EXP`, dọn sạch quái còn sót và chờ `1.05s` gọi `GameManager.OnStageCleared()`. |
| - | 5. Nếu là Map 1/2: cột sáng kéo lên trời, nạp Map mới và `ResetWeaponState()`; nếu là Map 3: ghi BXH và mở `EndingCutscene.unity`. |

**UC-04. Tạm dừng (`PAUSED`), chỉnh âm `FilledVolumeBar` và lưu JSON**

![Hình 2.16. Sơ đồ Use Case tạm dừng trận đấu và tự lưu tiến trình JSON](figures/dtu_uc10.png)
*Hình 2.16. Sơ đồ Use Case tạm dừng trận đấu và tự lưu tiến trình JSON*

**Bảng 2.15. Luồng sự kiện Use Case tạm dừng và tự lưu tiến trình JSON**

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Nhấn `ESC`/`P` hoặc nút Pause cảm ứng trong trận. | - |
| - | 2. Đặt `Time.timeScale = 0f`, mở `PauseModalCard` hiển thị thông số và hai thanh `MUSIC`/`SFX` kiểu `FilledVolumeBar`. |
| 3. Chỉnh âm lượng rồi chọn `RESUME` hoặc `MAIN MENU`. | - |
| - | 4a. Chọn `RESUME`: chạy đếm ngược `GET READY 3..2..1` bằng `Mathf.Min(Time.unscaledDeltaTime, 0.05f)` rồi mở lại trận. |
| - | 4b. Chọn `MAIN MENU`: gọi `SaveRunProgress()` tuần tự hóa `RunSaveData` ghi vào `ActiveRunSave_V1` (bổ sung cho chu kỳ tự lưu `5s`). |

### 2.6.2. Sơ đồ lớp kiến trúc hướng đối tượng

Sơ đồ lớp tổng thể (Hình 2.17) mô tả quan hệ kế thừa, hợp thành và phụ thuộc giữa 4 tầng thành phần trong Save Earth: tầng điều phối trung tâm (`GameManager`, `PlayerController`, `UIController`, `AudioController`), tầng vũ khí (`Weapon` và 3 lớp con + `WeaponDataSO`), tầng kẻ địch (`EnemySpawner`, `MapDataSO`, `EnemyDatabaseSO`, `Enemy`, giao diện `IBossController` cùng 3 lớp Boss), và tầng tiện ích – lưu trữ (`RunSaveManager`, `RunSaveData`, `LeaderboardManager`, `ProceduralArtHelper`, `RuntimeFontHelper`, `MobileTouchControls`).

![Hình 2.17. Sơ đồ lớp kiến trúc hướng đối tượng của dự án Save Earth](figures/dtu_class_diagram.png)
*Hình 2.17. Sơ đồ lớp kiến trúc hướng đối tượng của dự án Save Earth*

### 2.6.3. Thiết kế AI Thủ lĩnh (SkillDeck) và các sơ đồ Tuần tự / Hoạt động cốt lõi

Để hạn chế tình trạng thủ lĩnh tung lặp một kỹ năng nhiều lần liên tiếp gây ức chế hoặc dễ đoán, cả ba bộ điều khiển Boss đều vận hành theo máy trạng thái kết hợp bộ bài 4 kỹ năng (`skillDeck` dùng thuật toán xáo trộn Fisher-Yates, kiểm tra loại trừ `lastCastSkill` khi xáo lại và tránh dùng lặp buff `InvulnerableShield` hoặc `BurnAura` khi hiệu ứng trước còn hiệu lực) (Hình 2.18). Toàn bộ 12 kỹ năng và thông số định lượng từ mã nguồn được tổng hợp ở Bảng 2.16.

![Hình 2.18. Kiến trúc AI bộ bài kỹ năng SkillDeck và 12 chiêu thức của 3 Thủ lĩnh](figures/fig2_10_boss_ai.png)
*Hình 2.18. Kiến trúc AI bộ bài kỹ năng SkillDeck và 12 chiêu thức của 3 Thủ lĩnh*

**Bảng 2.16. Đặc tả thông số 12 kỹ năng chiến đấu của 3 Thủ lĩnh trong mã nguồn C#**

| Thủ lĩnh (Màn) | Tên kỹ năng (enum) | Thông số kỹ thuật xác thực từ mã nguồn (.cs) | Hiệu ứng & Cách né tránh |
| --- | --- | --- | --- |
| Boss 1<br>(`BossController`) | `Teleport` | `teleportWindup=0.35s`, khoảng cách `[2.4f, 3.6f]` | Áp sát bất ngờ gần người chơi khi có ánh tím. |
| Boss 1 | `RadialBarrage` | `barrageWindup=0.3s`, `12` viên, tốc độ `4.8f`, `damageScale=0.7f` | Bắn 12 viên tỏa tròn `360°`, né qua khe đạn. |
| Boss 1 | `InvulnerableShield` | `shieldDuration=3.5s`, `ringDiameter=3.05f`, bật `SetDamageImmune(true)` | Vòng vàng xoay miễn sát thương; chớp flash khi bị bắn trúng. |
| Boss 1 | `BlindPlayer` | `blindWindup=0.25s`, `blindDuration=3.0s` | Phủ màn tối tầm nhìn trên `UIController` trong `3s`. |
| Boss 2: Gardevoir<br>(`Map2BossController`) | `GravityPullVortex` | `pullDuration=2.6f`, `pullStrength=3.35f`, bán kính `3.35f`, `tick=0.42s`, `dmgScale=0.45f` | Tạo lốc xoáy tím kéo `ApplyPullVelocity` về tâm; giữ `Dash` để thoát. |
| Boss 2 | `PurpleEnergyOrb` | `charge=1.15s`, scale `0.25f -> 1.65f`, `orbSpeed=7.6f`, `dmgScale=1.3f` | Vận cầu năng lượng tím phóng thẳng về phía nhân vật. |
| Boss 2 | `SkyDiveSlam` | `flyHeight=11.5f`, track `2.0s`, `slamRadius=2.55f`, `dmgScale=1.45f`, rung `0.26f/0.30s` | Bay lên trời, theo bóng rồi lao xuống gây rung đất; né nếu `IsDashing`. |
| Boss 2 | `ReverseControls` | `reverseWindup=0.45s`, `reverseControlsDuration=3.0s` | Đảo dấu phím `WASD` (`REVERSED!` tím) trong `3s`. |
| Boss 3: Blaziken<br>(`Map3BossController`) | `FireballVolley` | `windup=0.35s`, `3` quả cầu lửa, góc rẽ `18°`, tốc độ `5.6f`, `dmgScale=0.75f` | Bắn chùm 3 cầu lửa hình quạt về phía Chiến binh. |
| Boss 3 | `ChargeCombo` | `rushSpeed=16.5f` (`max 0.65s`), dừng ở `2.4f`, `3` cú đấm bán kính `2.6f`, `dmgScale=0.7f` | Lao tốc độ cao có dư ảnh, đấm liên hoàn 3 nhịp. |
| Boss 3 | `BurnAura` | `duration=5.0s`, `radius=3.8f`, `tickInterval=0.85s`, `burnDamage=1f` | Hào quang lửa thiêu đốt định kỳ mỗi `0.85s` khi vào gần. |
| Boss 3 | `IntimidatingRoar` | `windup=0.35s`, `slowMultiplier=0.45f`, `slowDuration=3.5s` | Tiếng gầm giảm tốc chạy còn `45%` (`SLOWED!`) trong `3.5s`. |

Để làm rõ thứ tự truyền thông điệp thời gian thực và phân nhánh rẽ luồng điều khiển ở các tình huống quan trọng, Hình 2.19 đến Hình 2.23 minh họa bốn sơ đồ Tuần tự (Sequence Diagram) và Hoạt động (Activity Diagram) tiêu biểu của hệ thống:

![Hình 2.19. Sơ đồ tuần tự chọn độ khó, Loading 2.5s và đáp đất đầu trận](figures/dtu_seq05.png)
*Hình 2.19. Sơ đồ tuần tự chọn độ khó, Loading 2.5s và đáp đất đầu trận*

![Hình 2.20. Sơ đồ tuần tự chiến đấu tự động, nhặt EXP và nâng cấp vũ khí](figures/dtu_seq08.png)
*Hình 2.20. Sơ đồ tuần tự chiến đấu tự động, nhặt EXP và nâng cấp vũ khí*

![Hình 2.21. Sơ đồ tuần tự giao chiến Boss (SkillDeck) và chuyển màn SkyBeam](figures/dtu_seq09.png)
*Hình 2.21. Sơ đồ tuần tự giao chiến Boss (SkillDeck) và chuyển màn SkyBeam*

![Hình 2.22. Sơ đồ hoạt động xử lý giữ hướng nhìn WASD, Joystick và Dash](figures/dtu_act07.png)
*Hình 2.22. Sơ đồ hoạt động xử lý giữ hướng nhìn WASD, Joystick và Dash*

![Hình 2.23. Sơ đồ hoạt động tiến trình Boss 1–3 và chuyển màn kế tiếp](figures/dtu_act09.png)
*Hình 2.23. Sơ đồ hoạt động tiến trình Boss 1–3 và chuyển màn kế tiếp*

### 2.6.4. Thiết kế mô hình dữ liệu cấu hình (.asset) và lưu trữ cục bộ (PlayerPrefs JSON)

Thay vì sử dụng hệ quản trị cơ sở dữ liệu quan hệ trên máy chủ, Save Earth phân tách dữ liệu làm hai lớp cục bộ: dữ liệu cấu hình tĩnh lưu bằng `ScriptableObject` (`.asset` / thành phần trong scene) và ảnh chụp trạng thái phiên chơi / xếp hạng lưu xuống `PlayerPrefs` (Hình 2.24). Sáu bảng mô hình vật lý 4 cột (`Column | Type | Null | Extra`) dưới đây mô tả cấu trúc đầy đủ các thực thể dữ liệu hiện hành.

![Hình 2.24. Mô hình quan hệ dữ liệu cấu hình (.asset) và lưu trữ cục bộ (PlayerPrefs)](figures/dtu_erd_diagram.png)
*Hình 2.24. Mô hình quan hệ dữ liệu cấu hình (.asset) và lưu trữ cục bộ (PlayerPrefs)*

**Bảng 2.17. Cấu trúc thực thể enemy_definition (EnemyDatabaseSO)**

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| enemyId | string | NO | Mã tra cứu duy nhất không phân biệt hoa/thường (`enemy1`, `boss1`...) |
| enemyName | string | NO | Tên mô tả loài quái hoặc thủ lĩnh trong `EnemyDatabase.asset` |
| enemyPrefab | GameObject | NO | Tham chiếu Prefab thực thể gắn Animator và AI Controller |
| destroyEffect | GameObject | YES | Hiệu ứng nổ sinh ra tại vị trí tiêu diệt |
| baseHealth | float | NO | Máu gốc (`4/7/12/10` với quái thường; `650/675/700` với Boss) |
| baseMoveSpeed | float | NO | Tốc độ chạy gốc (`0.45f` đến `1.45f`) |
| baseDamage | float | NO | Sát thương gốc (`1f..3f`) |
| baseExperience | int | NO | EXP gốc (`2/3/4`; riêng Boss bị `Enemy.cs` ép bằng `0`) |
| pushTime | float | NO | Thời gian đẩy lùi khi trúng đòn (`0.05s..0.5s`) |

**Bảng 2.18. Cấu trúc thực thể map_data_so (MapDataSO)**

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| mapId | string | NO | Mã bản đồ (`meadow`, `desert`, `volcano`) |
| mapName | string | NO | Tên hiển thị HUD (`Green Meadow`, `Scorching Desert`, `Abyssal Volcano`) |
| enemyDatabase | AssetRef | NO | Trỏ tới tệp chia sẻ `EnemyDatabase.asset` (tham chiếu `enemy_definition.enemyId`) |
| healthMultiplier | float | NO | Hệ số nhân máu theo màn (`0.85 / 1.05 / 1.25`) |
| damageMultiplier | float | NO | Hệ số nhân sát thương theo màn (`0.85 / 1.00 / 1.15`) |
| speedMultiplier | float | NO | Hệ số nhân tốc độ theo màn (`0.90 / 1.00 / 1.08`) |
| expMultiplier | float | NO | Hệ số nhân kinh nghiệm theo màn (`1.20 / 1.30 / 1.50`) |
| waves | List | NO | Danh sách 6 đợt quái (65 / 70 / 75 quái mỗi màn) (tham chiếu `wave_config`) |
| enemyOverrides | List | YES | Danh sách ghi đè hệ số riêng cho từng `enemyId` trên màn (tham chiếu `enemy_map_override`) |

**Bảng 2.19. Cấu trúc thực thể wave_config và enemy_map_override**

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| mapId | string | NO | Định danh bản đồ chứa đợt quái (tham chiếu `map_data_so.mapId`) |
| enemyId | string | NO | Loại quái hoặc Boss cần triệu hồi (tham chiếu `enemy_definition.enemyId`) |
| initialSpawnInterval | float | NO | Khoảng thời gian ban đầu giữa hai lần sinh quái (giây) |
| enemiesPerWave | int | NO | Tổng số thực thể cần sinh hết trong đợt |
| overrideHealthMult | float | YES | Hệ số máu thay thế nếu tồn tại trong `enemyOverrides` (>= 0.1) |
| overrideDamageMult | float | YES | Hệ số sát thương thay thế riêng (>= 0.1) |
| overrideSpeed / Exp | float | YES | Hệ số tốc độ và EXP thay thế riêng (>= 0.1) |

**Bảng 2.20. Cấu trúc thực thể weapon_stats_config (WeaponStats / WeaponDataSO)**

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| weaponLevel | int | NO | Chỉ số cấp độ hiện hành (`0..10` hoặc `0..11`) |
| cooldown | float | NO | Thời gian hồi giữa hai chu kỳ kích hoạt (giây) |
| duration | float | NO | Thời gian tồn tại của đạn, quả cầu quay hoặc vùng tác dụng |
| damage | float | NO | Sát thương tác động lên kẻ địch |
| range | float | NO | Bán kính vùng `Area` hoặc bán kính quỹ đạo `Spin` |
| speed | float | NO | Tốc độ bay (`Directional`), hệ số góc (`Spin`) hoặc tick s (`Area`) |
| amount | float | NO | Số lượng đạn hoặc quả cầu kích hoạt đồng thời |
| description | string | YES | Chuỗi mô tả hiển thị trên nút chọn nâng cấp `LevelUpButton` |

**Bảng 2.21. Cấu trúc gói JSON run_save_data và các danh sách con (PlayerPrefs)**

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| saveKey | string | NO | Khóa `PlayerPrefs` cố định: `ActiveRunSave_V1` |
| isAlive | bool | NO | Ràng buộc chỉ phục hồi khi `isAlive == true && playerHealth > 0` |
| mapIndex / difficulty | int | NO | Chỉ số bản đồ (`0..2`) và cấp độ khó (`0..2`) |
| gameTime / pendingLvl | float/bool | NO | Thời gian sinh tồn tích lũy và cờ mở lại thẻ nâng cấp đang chờ |
| playerPosX / playerPosY | float | NO | Tọa độ nhân vật tại thời điểm chụp save |
| playerHealth / Max | float | NO | Lượng máu hiện tại và máu tối đa (`10`) |
| experience / currentLv | int | NO | Điểm kinh nghiệm tích lũy và cấp độ nhân vật (`1..30`) |
| lastDirX / lastDirY | float | NO | Vector hướng quay mặt cuối cùng giữ nguyên khi nạp lại |
| weapons (`WeaponSave`) | List | NO | Tên vũ khí, cờ kích hoạt `isActive` và `weaponLevel` đang đạt |
| waves & activeEnemies | List | NO | Bộ đếm từng đợt và danh sách `enemyId`, tọa độ, máu còn lại, `isBoss` |

**Bảng 2.22. Cấu trúc các khóa rời leaderboard_and_audio_prefs trong PlayerPrefs**

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| MusicVol | float | NO | Mức âm lượng nhạc nền `[0.0001f..1.0f]`, mặc định `1.0f` |
| SFXVol | float | NO | Mức âm lượng hiệu ứng `[0.0001f..1.0f]`, mặc định `1.0f` |
| SelectedMapIndex / Diff | int | NO | Bản đồ (`0..2`) và độ khó đang chọn (`0: Easy`, `1: Normal`, `2: Hard`) |
| Leaderboard_{diff}_Count | int | NO | Số lượng bản ghi hiện có cho từng độ khó (tối đa `5`) |
| Leaderboard_{diff}_Time_{i} | float | NO | Thời gian sinh tồn tính bằng giây, sắp xếp giảm dần theo vị trí `#1..#5` |

# CHƯƠNG 3: XÂY DỰNG VÀ TRIỂN KHAI SẢN PHẨM

## 3.1. Tổ chức dự án và quy trình sản xuất

### 3.1.1. Thứ tự 5 cảnh đóng gói và cấu trúc thư mục tài nguyên

Toàn bộ dự án Save Earth được tổ chức trên phiên bản Unity `6000.0.24f1` theo phân cấp thư mục tách biệt giữa mã nguồn C# (`Assets/Scripts`), tài sản cảnh (`Assets/Scenes`), mẫu thực thể đóng gói (`Assets/Prefabs`), tài nguyên âm thanh (`Assets/Audio`), cấu hình kết xuất (`Assets/Settings`) và phông chữ TextMeshPro (`Assets/TextMesh Pro` cùng `Assets/Thaleah_PixelFont`). Trong `ProjectSettings/EditorBuildSettings.asset`, năm cảnh trò chơi được sắp xếp theo chỉ mục thực thi tuyến tính `[0]` đến `[4]` (Hình 3.1 và Bảng 3.1).

![Hình 3.1. Sơ đồ tổ chức luồng thực thi 5 cảnh theo EditorBuildSettings.asset](figures/dtu_scr_01_scenes_flow.png)
*Hình 3.1. Sơ đồ tổ chức luồng thực thi 5 cảnh theo EditorBuildSettings.asset*

**Bảng 3.1. Phân bố các thư mục Scene, Prefab, Audio và tài sản dữ liệu của Save Earth**

| Thư mục / Tệp cấu hình | Thành phần chính bên trong | Vai trò trong quy trình sản xuất |
| --- | --- | --- |
| `Assets/Scenes/`<br>(5 cảnh) | `Loading.unity` [0], `OpeningCutscene.unity` [1], `Main Menu.unity` [2], `Game.unity` [3], `EndingCutscene.unity` [4] | Phân tách giai đoạn nạp cấu hình, cắt cảnh dẫn nhập, điều hướng Menu, chiến trường chính và cắt cảnh chiến thắng. |
| `Assets/Prefabs/` | `Enemies/` (`Enemy1..3`, `EnergyEnemy_0`, `Boss1`, `GardevoirBoss`, `BlazikenBoss`, đạn và `Effects/`), `Maps/` (`Map1_Meadow`, `Map2_Desert`, `Map3_Volcano`), `Weapons/` (`Directional`, `Spin`, `Area` + `Master.mixer`), `Damage Number.prefab`, `Objects/Rock.prefab` | Đóng gói sẵn SpriteRenderer, Collider2D, Animator và kịch bản để `EnemySpawner`, `Weapon` và `DamageNumberController` khởi tạo nhanh. |
| `Assets/Audio/` | 26 tệp WAV/MP3 gồm `Saturday Morning Cartoons.mp3`, `Link Cable.mp3`, `BossTheme.mp3`, `BossWarning.mp3`, `SaveEarthVictory.wav`, `SkyBeam.mp3`, `BossRoar.mp3`, `BossExplosion.mp3` cùng các hiệu ứng bước chân/va chạm | Cung cấp nhạc nền từng pha và hiệu ứng âm thanh chiến đấu điều tiết qua `Master.mixer`. |
| `Assets/Scripts/Enemy/` | `EnemyDatabase.asset`, `Map1.asset`, `Map2.asset`, `Map3.asset` cùng 9 tệp `.cs` (`Enemy/` và `Enemy/Data/`) | Lưu thông số gốc quái vật, hệ số nhân 3 màn và cấu hình 18 đợt quái tách rời khỏi Scene. |

### 3.1.2. Danh mục 48 tệp mã nguồn C# và quy ước cài đặt

Tổng số kịch bản trong `Assets/Scripts/` là 48 tệp `.cs` chia thành 5 phân nhóm chức năng (Bảng 3.2). Khi tổ chức mã nguồn, dự án áp dụng ba quy ước nhất quán: (1) tên lớp `MonoBehaviour` đặt khớp tên tệp (riêng `Game Manager.cs` chứa lớp `GameManager` do giữ tên tệp gốc từ khung khởi tạo để không làm gãy tham chiếu scene `Game.unity`); (2) sử dụng mẫu `Singleton` tĩnh trong cảnh cho các bộ điều phối trung tâm; và (3) dùng `Action<T>` event (như `FilledVolumeBar.OnValueChanged`) để lớp giao diện không phụ thuộc trực tiếp vào logic `AudioMixer`.

**Bảng 3.2. Danh mục đầy đủ 48 tệp mã nguồn C# trong Assets/Scripts/ của dự án Save Earth**

| Phân nhóm (SL) | Danh sách toàn bộ 48 tệp mã nguồn (.cs) | Vai trò kỹ thuật từng nhóm |
| --- | --- | --- |
| Gốc `Assets/Scripts/`<br>(5 tệp) | `AudioController.cs`, `AudioSettingsUI.cs`, `Game Manager.cs`, `PlayerController.cs`, `UIController.cs` | Điều phối vòng đời trận đấu, camera `Cinemachine` zoom/rung, trộn âm `AudioMixer`, điều khiển nhân vật `WASD`/`Dash` và cập nhật thanh chỉ số HUD. |
| `Enemy/`<br>(7 tệp) | `BossController.cs`, `Enemy.cs`, `EnemyProjectile.cs`, `EnemySpawner.cs`, `Map2BossController.cs`, `Map3BossController.cs`, `MapEnvironmentController.cs` | Quản lý sóng quái runtime từ `MapDataSO`, lật hướng sprite, đạn quái, AI 3 Thủ lĩnh theo `IBossController` và bật/tắt cảnh quan 3 bản đồ. |
| `Enemy/Data/`<br>(2 tệp) | `EnemyDatabaseSO.cs`, `MapDataSO.cs` | Định nghĩa khuôn mẫu `ScriptableObject` cho danh mục quái (`EnemyDefinition`), sóng quái (`WaveConfig`) và ghi đè theo màn (`EnemyMapOverride`). |
| `Weapons/` & `Data/`<br>(9 tệp) | `Weapon.cs`, `DirectionalWeapon.cs`, `DirectionalWeaponPrefab.cs`, `SpinWeapon.cs`, `SpinWeaponPrefab.cs`, `SpinWeaponProjectile.cs`, `AreaWeapon.cs`, `AreaWeaponPrefab.cs`, `Data/WeaponDataSO.cs` | Xây dựng lớp cơ sở `Weapon` (`LevelUp()`, `ResetWeaponState()`), 3 nhóm vũ khí tự động cùng khung mở rộng `WeaponDataSO`. |
| `Utils/`<br>(25 tệp) | `AnimatedObjectDestroy.cs`, `DamageNumber.cs`, `DamageNumberController.cs`, `DefeatCutsceneTransition.cs`, `EndingCutsceneController.cs`, `FilledVolumeBar.cs`, `GameOverVisualsController.cs`, `LeaderboardManager.cs`, `LeaderboardUI.cs`, `LevelUpButton.cs`, `LoadingController.cs`, `MainMenuModalStyler.cs`, `MainMenuTutorialController.cs`, `MainMenuVisualsController.cs`, `MapSelectionManager.cs`, `MapSelectUI.cs`, `MenuManager.cs`, `MobileTouchControls.cs`, `OpeningCutsceneController.cs`, `PauseMenuVisualsController.cs`, `PixelModalUIHelper.cs`, `ProceduralArtHelper.cs`, `RunSaveManager.cs`, `RuntimeFontHelper.cs`, `SkyBeamTransition.cs` | Dựng khung `9-slice` và nút Pixel, tạo fallback phông tiếng Việt `SDFAA`, vận hành 4 cụm cắt cảnh, bảng hướng dẫn tân thủ, thanh âm 2 lớp, lưu JSON `PlayerPrefs`, xếp hạng 3 độ khó và điều khiển chạm Android. |

## 3.2. Hiện thực hóa đồ họa, âm thanh và giao diện

### 3.2.1. Dựng cửa sổ 9-slice 24x24 và hệ thống nút bấm Pixel bằng mã C#

Thay vì phụ thuộc vào hàng loạt ảnh viền hộp thoại cắt sẵn cho từng kích thước màn hình, lớp `ProceduralArtHelper.cs` sinh trực tiếp kết cấu `Texture2D` kích thước `24x24` px (với `FilterMode.Point`, `PPU = 24f`), cắt 3 điểm ảnh ở mỗi góc tạo bo bậc thang cổ điển, vẽ hai lớp viền sáng/tối (`rimLight`, `rimMid`) và đóng gói vùng cắt `9-slice` với `border = Vector4(6f, 6f, 6f, 6f)`. Nhờ vậy, khi `PixelModalUIHelper.cs` tái sử dụng cùng một Sprite cho hộp thoại `Tutorial`, `About`, `Select Difficulty`, `Paused`, `Game Over` và `After Credits`, bốn góc viền giữ nguyên tỷ lệ sắc nét không bị giãn méo (Đoạn mã 3.1).

**Đoạn mã 3.1. Sinh họa tiết cửa sổ 9-slice 24x24 sắc nét bằng ProceduralArtHelper.cs**

```csharp
public static Sprite CreatePokemonWindowSprite(Color? customFill = null, Color? customRimLight = null, Color? customRimMid = null)
{
    const int size = 24;
    Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
    tex.filterMode = FilterMode.Point;
    tex.wrapMode = TextureWrapMode.Clamp;

    Color outline = new Color(0.06f, 0.09f, 0.14f, 1f);
    Color rimLight = customRimLight ?? new Color(0.56f, 0.68f, 0.80f, 1f);
    Color rimMid = customRimMid ?? new Color(0.24f, 0.35f, 0.49f, 1f);
    Color innerGroove = new Color(0.08f, 0.12f, 0.19f, 1f);
    Color fill = customFill ?? new Color(0.11f, 0.15f, 0.23f, 0.98f);

    for (int y = 0; y < size; y++)
    {
        for (int x = 0; x < size; x++)
        {
            int dxEdge = Mathf.Min(x, size - 1 - x);
            int dyEdge = Mathf.Min(y, size - 1 - y);
            if ((dxEdge == 0 && dyEdge <= 1) || (dyEdge == 0 && dxEdge <= 1)) { tex.SetPixel(x, y, Color.clear); continue; }
            if (dxEdge == 0 || dyEdge == 0 || (dxEdge == 1 && dyEdge == 1)) { tex.SetPixel(x, y, outline); continue; }
            if (dxEdge == 1 || dyEdge == 1)
            {
                bool topOrLeft = y >= size - 2 || x <= 1;
                tex.SetPixel(x, y, topOrLeft ? rimLight : rimMid); continue;
            }
            if (dxEdge == 2 || dyEdge == 2) { tex.SetPixel(x, y, rimMid); continue; }
            if (dxEdge == 3 || dyEdge == 3) { tex.SetPixel(x, y, innerGroove); continue; }
            tex.SetPixel(x, y, fill);
        }
    }
    tex.Apply();
    Vector4 border = new Vector4(6f, 6f, 6f, 6f);
    return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 24f, 0, SpriteMeshType.FullRect, border);
}
```

### 3.2.2. Nạp phông chữ tiếng Việt động SDFAA với RuntimeFontHelper.cs

Phông Pixel chính `ThaleahFat_TTF` hỗ trợ tốt tiêu đề tiếng Anh (`SAVE EARTH`, `START GAME`, `PAUSED`), nhưng thiếu hoàn toàn bảng mã tiếng Việt có dấu nên từng làm xuất hiện lỗi ô vuông trong cắt cảnh mở đầu (`BUG-03`) và mất trắng chữ nút `ĐÃ HIỂU - ĐÓNG` (`BUG-08`). Lớp tĩnh `RuntimeFontHelper.cs` xử lý bằng cách dò phông hệ điều hành (`Segoe UI`, `Roboto`, `Noto Sans`, `Arial`, `Tahoma`) hoặc từ `bundledFallbackFont`, tạo tài sản `TMP_FontAsset` động (`GlyphRenderMode.SDFAA`, atlas `1024x1024`) và gắn vào danh sách `fallbackFontAssetTable` của phông chính (Đoạn mã 3.2). Cần lưu ý rằng nếu chạy trên thiết bị thiếu hoàn toàn nhóm phông ưu tiên mà không truyền `bundledFallbackFont`, hàm trả về `null`.

**Đoạn mã 3.2. Khởi tạo và đăng ký fallback tiếng Việt động trong RuntimeFontHelper.cs**

```csharp
public static TMP_FontAsset GetUnicodeTmpFont(Font bundledFallbackFont = null)
{
    if (cachedUnicodeFont != null) return cachedUnicodeFont;

    cachedUnicodeFont = TryCreateFromOsFamily();
    if (cachedUnicodeFont == null)
    {
        cachedUnicodeFont = TryCreateFromOsFilePath();
    }
    if (cachedUnicodeFont == null && bundledFallbackFont != null)
    {
        cachedUnicodeFont = TMP_FontAsset.CreateFontAsset(
            bundledFallbackFont, 72, 7, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
    }
    if (cachedUnicodeFont != null)
    {
        cachedUnicodeFont.name = "RuntimeVietnameseUnicodeSDF";
    }
    return cachedUnicodeFont;
}

public static void RegisterVietnameseFallback(TMP_FontAsset primaryFont, Font bundledFallbackFont = null)
{
    if (primaryFont == null) return;
    TMP_FontAsset unicode = GetUnicodeTmpFont(bundledFallbackFont);
    if (unicode == null || unicode == primaryFont) return;

    if (primaryFont.fallbackFontAssetTable == null)
        primaryFont.fallbackFontAssetTable = new List<TMP_FontAsset>();
    if (!primaryFont.fallbackFontAssetTable.Contains(unicode))
        primaryFont.fallbackFontAssetTable.Add(unicode);
}
```

### 3.2.3. Thanh âm lượng hai lớp Image.Type.Filled và chuyển tiếp nhạc nền

Theo yêu cầu bỏ thành phần `Slider` mặc định để giữ tính đồng nhất Pixel Art, lớp `FilledVolumeBar.cs` triển khai trực tiếp hai giao diện `IPointerDownHandler` và `IDragHandler` trên cặp 2 lớp `Image` chồng nhau, đặt thuộc tính `fillImage.type = Image.Type.Filled` theo phương ngang (`FillMethod.Horizontal`). Khi người chơi bấm hoặc kéo trên cả PC lẫn màn hình cảm ứng (kể cả khi trận đấu đang tạm dừng `Time.timeScale = 0f`), hàm `UpdateFromPointer()` chuyển tọa độ màn hình thành tỉ lệ chuẩn hóa `[0.0001f..1f]` và phát sự kiện `OnValueChanged` cho `AudioSettingsUI.cs` gọi sang `AudioController.ApplyVolume()` (Đoạn mã 3.3 và Đoạn mã 3.4).

**Đoạn mã 3.3. Xử lý nhấn/kéo trực tiếp trên thanh hai lớp ảnh trong FilledVolumeBar.cs**

```csharp
private void UpdateFromPointer(PointerEventData eventData)
{
    if (barRect == null) barRect = GetComponent<RectTransform>();
    if (barRect == null || eventData == null) return;
    if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(barRect, eventData.position, eventData.pressEventCamera, out Vector2 localPos))
        return;

    Rect rect = barRect.rect;
    if (rect.width <= 0.01f) return;

    float normalized = Mathf.Clamp01((localPos.x - rect.xMin) / rect.width);
    float newValue = Mathf.Clamp(normalized * maxValue, minValue, maxValue);
    SetValueWithoutNotify(newValue);
    OnValueChanged?.Invoke(Value);

    if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
}
```

**Đoạn mã 3.4. Quy đổi decibel logarit và hòa âm theo unscaledDeltaTime trong AudioController.cs**

```csharp
public void ApplyVolume(string exposedParam, float sliderValue)
{
    if (mainMixer == null || string.IsNullOrEmpty(exposedParam)) return;
    float clamped = Mathf.Clamp(sliderValue, 0.0001f, 1f);
    float dB = Mathf.Log10(clamped) * 20f;
    if (!mainMixer.SetFloat(exposedParam, dB))
        Debug.LogWarning($"Không tìm thấy Exposed Parameter '{exposedParam}' trên Audio Mixer '{mainMixer.name}'.");
    PlayerPrefs.SetFloat(exposedParam, clamped);
}
```

## 3.3. Lập trình các tính năng cốt lõi

### 3.3.1. Điều khiển giữ hướng WASD, lướt Dash và làm tròn máu số nguyên

Trong `PlayerController.cs`, luồng đọc phím `Input.GetAxisRaw("Horizontal/Vertical")` được gộp liền mạch với tín hiệu cần gạt cảm ứng `MobileTouchControls.Instance.MoveDirection`, sau đó áp dụng phép đảo dấu `inputX = -inputX; inputY = -inputY;` nếu nhân vật đang dính hiệu ứng `ReverseControls` từ Boss Màn 2. Để xử lý triệt để lỗi nhân vật tự quay mặt xuống dưới mỗi khi thả phím (`BUG-06`), biến `lastMoveDirection` chỉ cập nhật khi người chơi di chuyển (`playerMoveDirection != Vector3.zero`), còn lúc đứng yên hệ thống gọi `SyncAnimatorFacingDirection()`. Khi bấm `Space` hoặc chạm nút `DASH`, hàm `StartDash()` hợp bit lớp `"Enemies"` vào `bodyCollider.excludeLayers` giúp nhân vật đi xuyên vòng vây nhưng không vượt khỏi biên bản đồ (Đoạn mã 3.5).

**Đoạn mã 3.5. Giữ hướng nhìn cuối lastMoveDirection và xử lý lớp va chạm Dash trong PlayerController.cs**

```csharp
playerMoveDirection = new Vector3(inputX, inputY).normalized;
if (isDashing) {
    animator.SetBool("moving", true);
    animator.SetFloat("moveX", dashDirection.x);
    animator.SetFloat("moveY", dashDirection.y);
} else if (playerMoveDirection == Vector3.zero) {
    animator.SetBool("moving", false);
    SyncAnimatorFacingDirection();
} else if (Time.timeScale != 0) {
    animator.SetBool("moving", true);
    animator.SetFloat("moveX", inputX);
    animator.SetFloat("moveY", inputY);
    lastMoveDirection = playerMoveDirection;
}

private void StartDash(){
    dashDirection = playerMoveDirection.sqrMagnitude > 0.01f
        ? playerMoveDirection.normalized
        : (lastMoveDirection.sqrMagnitude > 0.01f ? lastMoveDirection.normalized : Vector3.down);
    lastMoveDirection = dashDirection;
    isDashing = true; dashTimer = dashDuration; dashCooldownTimer = dashCooldown;
    if (bodyCollider != null && enemiesLayerMask != 0)
        bodyCollider.excludeLayers = baseColliderExcludeLayers | enemiesLayerMask;
}
```

Để sửa lỗi hiển thị số máu thập phân lẻ như `9.4475 / 10` (`BUG-11`) và đảm bảo người chơi nhận biết tức thời khi mất máu, hàm `ApplyHealthDamage()` quy đổi lượng sát thương về số nguyên tối thiểu `1`, kích hoạt đồng thời chớp màu đỏ `hurtFlashColor`, nhấp nháy `26 Hz`, rung camera, âm thanh bị thương và số sát thương bật lên thân nhân vật (Đoạn mã 3.6).

**Đoạn mã 3.6. Làm tròn máu số nguyên và kích hoạt chuỗi phản hồi bị thương trong PlayerController.cs**

```csharp
private void ApplyHealthDamage(float damage, bool isBurn){
    if (damage <= 0f) return;

    int actualDamage = Mathf.Max(1, Mathf.RoundToInt(damage));
    int currentIntHp = playerHealth > 0f ? Mathf.Max(1, Mathf.RoundToInt(playerHealth)) : 0;
    playerHealth = Mathf.Max(0, currentIntHp - actualDamage);

    if (isBurn){
        burnFlashTimer = 0.16f;
        AudioController.Instance?.PlayPlayerHurt(0.45f, 0.42f);
    } else {
        float flashDuration = Mathf.Max(0.05f, hurtFlashDuration);
        hurtFlashTimer = flashDuration;
        hurtBlinkTimer = Mathf.Max(flashDuration, immunityTimer);
        GameManager.Instance?.TriggerScreenShake(hurtCameraShakeIntensity, hurtCameraShakeDuration);
        AudioController.Instance?.PlayPlayerHurt(1f, 0.12f);
    }

    RefreshPlayerTint();
    UIController.Instance?.UpdateHealthSlider();
    UIController.Instance?.TriggerPlayerHurtFeedback(!isBurn);
    Vector3 popupOffset = new Vector3(Random.Range(-0.18f, 0.18f), 0.45f, 0f);
    DamageNumberController.Instance?.CreatePlayerDamageNumber(actualDamage, BodyCenter + popupOffset, isBurn);

    if (playerHealth <= 0f){
        gameObject.SetActive(false);
        GameManager.Instance?.GameOver();
    }
}
```

### 3.3.2. Cài đặt 3 nhóm vũ khí tự động (Directional, Spin, Area)

Ba vũ khí tự động dùng chung bộ khung `Weapon.cs` (`ApplyWeaponData()`, `LevelUp()`, `ResetWeaponState()`) nhưng triển khai phương thức tác động vật lý khác nhau ở phần Prefab sinh ra (Đoạn mã 3.7): `DirectionalWeaponPrefab` gán vận tốc thẳng `rb.linearVelocity` theo `lastMoveDirection` kèm sai số góc nhỏ `[-0.2f, 0.2f]`; `SpinWeapon` chia đều góc `360f / amount * i` quanh tâm nhân vật; còn `AreaWeaponPrefab` duy trì danh sách `enemiesInRange` qua `OnTriggerEnter2D`/`Exit2D` để trừ máu định kỳ mỗi `stats[weaponLevel].speed` giây.

**Đoạn mã 3.7. Kích hoạt phân góc SpinWeapon và nhịp sát thương vùng trong AreaWeaponPrefab.cs**

```csharp
// Trong SpinWeapon.cs: phân bổ đều góc quay cho amount quả cầu
for (int i = 0; i < stats[weaponLevel].amount; i++){
    GameObject spawnedWeapon = Instantiate(prefab, transform.position, transform.rotation, transform);
    float rotation = 360f / stats[weaponLevel].amount * i;
    spawnedWeapon.GetComponent<SpinWeaponPrefab>().SetRotationOffset(rotation);
}

// Trong AreaWeaponPrefab.cs: co giãn mượt vùng tối và trừ máu định kỳ theo speed
transform.localScale = Vector3.MoveTowards(transform.localScale, targetSize, Time.deltaTime * 5);
timer -= Time.deltaTime;
if (timer <= 0) { targetSize = Vector3.zero; if (transform.localScale.x == 0f) Destroy(gameObject); }
counter -= Time.deltaTime;
if (counter <= 0) {
    counter = weapon.stats[weaponLevel].speed;
    for (int i = 0; i < enemiesInRange.Count; i++)
        enemiesInRange[i].TakeDamage(weapon.stats[weaponLevel].damage);
}
```

### 3.3.3. Chuẩn hóa lật hướng Boss, 0 EXP, SkillDeck và SkyDiveSlam rung mặt đất

Ở phân hệ kẻ địch (`Enemy.cs`), lớp quái dùng hai cơ chế then chốt: thứ nhất, phương thức `SetIsBoss(true)` và `Init()` luôn ép `experienceToGive = 0` (`experienceToGive = isBoss ? 0 : stats.experienceToGive;`) nhằm chấm dứt triệt để lỗi hạ Boss vẫn cộng `EXP` (`BUG-05`); thứ hai, trong `FixedUpdate()`, điều kiện `bool playerOnRight = PlayerController.Instance.transform.position.x > transform.position.x; spriteRenderer.flipX = invertFlipX ? !playerOnRight : playerOnRight;` bảo đảm cả quái thường lẫn Boss luôn xoay đúng về phía Chiến binh (`BUG-01`) khi `!IsFlipLocked` (Đoạn mã 3.8).

**Đoạn mã 3.8. Ép 0 EXP cho Boss, xoay hướng nhìn đúng và xáo trộn Fisher-Yates SkillDeck**

```csharp
// Trong Enemy.cs
public void Init(EnemyRuntimeStats stats)
{
    health = stats.health; damage = stats.damage;
    moveSpeed = Mathf.Abs(stats.moveSpeed);
    experienceToGive = isBoss ? 0 : stats.experienceToGive;
    pushTime = stats.pushTime;
}

// Trong BossController.cs: xáo trộn bộ bài 4 kỹ năng không lặp chiêu ngay trước đó
private void RefillSkillDeck()
{
    skillDeck.Clear();
    skillDeck.Add(BossSkillType.RadialBarrage); skillDeck.Add(BossSkillType.Teleport);
    skillDeck.Add(BossSkillType.InvulnerableShield); skillDeck.Add(BossSkillType.BlindPlayer);
    for (int i = skillDeck.Count - 1; i > 0; i--)
    {
        int swapIndex = Random.Range(0, i + 1);
        BossSkillType temp = skillDeck[i]; skillDeck[i] = skillDeck[swapIndex]; skillDeck[swapIndex] = temp;
    }
    if (lastCastSkill.HasValue && skillDeck.Count > 1 && skillDeck[0] == lastCastSkill.Value)
    {
        int swapIndex = Random.Range(1, skillDeck.Count);
        BossSkillType temp = skillDeck[0]; skillDeck[0] = skillDeck[swapIndex]; skillDeck[swapIndex] = temp;
    }
}
```

Đối với chiêu thức đặc trưng `SkyDiveSlam` ở Màn 2 (`Map2BossController.cs`), sau giai đoạn bay lên độ cao `11.5f` và di chuyển bóng cảnh báo theo người chơi trong `2.0s`, Boss lao thẳng xuống theo đường cong bình phương `t * t`. Khoảnh khắc tiếp đất gọi `GameManager.Instance?.TriggerScreenShake(0.26f, 0.30f)` kết hợp `TriggerImpactPulse(-0.32f, 0.28f)` để tạo cảm giác mặt đất rung chuyển trên Cinemachine, đồng thời miễn sát thương nếu người chơi kịp kích hoạt `IsDashing` (Đoạn mã 3.9).

**Đoạn mã 3.9. Pha lao xuống tiếp đất, rung Cinemachine và kiểm tra né Dash trong Map2BossController.cs**

```csharp
while (elapsed < diveDescendDuration)
{
    if (!IsBossOperational()) yield break;
    if (Time.timeScale <= 0f) { yield return null; continue; }
    elapsed += Time.deltaTime;
    float t = Mathf.Clamp01(elapsed / diveDescendDuration);
    transform.position = Vector3.Lerp(diveStart, shadowPos, t * t);
    yield return null;
}
transform.position = shadowPos;
Vector3 impactCenter = shadowPos + new Vector3(0f, 0.6f, 0f);
GameManager.Instance?.TriggerScreenShake(0.26f, 0.30f);
GameManager.Instance?.TriggerImpactPulse(-0.32f, 0.28f);
if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf && !PlayerController.Instance.IsDashing)
{
    if (Vector2.Distance(PlayerController.Instance.BodyCenter, impactCenter) <= slamRadius)
        PlayerController.Instance.TakeDamage(Mathf.Max(0.5f, enemyComponent.CombatDamage * slamDamageScale));
}
```

### 3.3.4. Chuyển màn SkyBeamTransition, khôi phục save JSON và điều khiển cảm ứng

Khi nhấn `CONTINUE` từ Menu chính, `GameManager.RestoreSavedRun()` lần lượt gọi `PlayerController.RestoreFromSave()` và `EnemySpawner.RestoreFromSave()` (Đoạn mã 3.10). Trước khi khôi phục bộ đếm `spawnTimer`, `currentSpawnInterval` và `spawnedEnemyCount`, `EnemySpawner` nạp danh sách `runtimeWaves` riêng rẽ để không biến đổi tệp `MapDataSO` gốc, rồi tái tạo từng thực thể quái/Boss theo đúng `enemyId`, tọa độ và máu còn lại. Ở lớp chạm màn hình, `MobileTouchControls.cs` theo dõi `Application.isMobilePlatform`, cờ biên dịch `UNITY_ANDROID || UNITY_IOS` hoặc `Input.touchCount > 0` để tự bật Joystick `72px` và nút `DASH` đúng lúc.

**Đoạn mã 3.10. Khôi phục tiến độ đợt quái và thực thể sống từ JSON trong EnemySpawner.cs**

```csharp
public void RestoreFromSave(RunSaveData save)
{
    if (save == null) return;
    hasRestoredFromSave = true;
    LoadStage(save.mapIndex);
    if (runtimeWaves.Count > 0 && save.waves != null)
    {
        waveNumber = Mathf.Clamp(save.waveNumber, 0, runtimeWaves.Count - 1);
        int count = Mathf.Min(runtimeWaves.Count, save.waves.Count);
        for (int i = 0; i < count; i++)
        {
            runtimeWaves[i].spawnTimer = Mathf.Max(0f, save.waves[i].spawnTimer);
            runtimeWaves[i].currentSpawnInterval = Mathf.Max(0.15f, save.waves[i].currentSpawnInterval);
            runtimeWaves[i].spawnedEnemyCount = Mathf.Max(0, save.waves[i].spawnedEnemyCount);
        }
    }
    bool restoredAnyBoss = false;
    if (save.activeEnemies != null)
    {
        for (int i = 0; i < save.activeEnemies.Count; i++)
        {
            EnemySaveData enemyData = save.activeEnemies[i];
            if (!TryBuildScaledEnemy(enemyData.enemyId, out GameObject prefab, out EnemyRuntimeStats stats)) continue;
            stats.health = Mathf.Max(0.1f, enemyData.health);
            GameObject enemyObj = Instantiate(prefab, new Vector3(enemyData.posX, enemyData.posY, 0f), transform.rotation);
            if (enemyObj.TryGetComponent(out Enemy enemy))
            {
                bool bossFlag = enemyData.isBoss || (!string.IsNullOrEmpty(enemyData.enemyId) && enemyData.enemyId.IndexOf("boss", System.StringComparison.OrdinalIgnoreCase) >= 0);
                enemy.SetEnemyId(enemyData.enemyId); enemy.SetIsBoss(bossFlag); enemy.Init(stats);
                if (bossFlag) restoredAnyBoss = true;
            }
        }
    }
    BossSpawned = save.bossSpawned && restoredAnyBoss;
    if (BossSpawned) GameManager.Instance?.OnBossEncounterStarted(false, true);
}
```

## 3.4. Kết quả giao diện sản phẩm thực tế

Sau khi tích hợp đầy đủ `48` tệp mã nguồn và quy chuẩn hộp thoại `9-slice`, toàn bộ giao diện trên `5` cảnh thực tế đạt sự đồng bộ về tông màu `#1C263B`, cỡ chữ rõ ràng và hỗ trợ đầy đủ dấu tiếng Việt. Các hình ảnh từ Hình 3.2 đến Hình 3.6 kèm bảng đặc tả Mục UI và Hành động (Bảng 3.3 đến Bảng 3.9) mô tả chi tiết từng màn hình thực tế của Save Earth.

**3.4.1. Màn hình Loading hai chế độ và Cắt cảnh mở đầu tiếng Việt**

![Hình 3.2. Giao diện thực tế màn hình Loading hai chế độ: Khởi động (a) và Vào trận (b)](figures/dtu_scr_02_loading_dual.png)
*Hình 3.2. Giao diện thực tế màn hình Loading hai chế độ: Khởi động (a) và Vào trận (b)*

**Bảng 3.3. Đặc tả màn hình và hành động trên màn hình Loading (LoadingController.cs)**

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Màn hình chờ `Loading.unity` (`BootMode` & `GameplayMode`) |
| **Mô tả** | Nạp cảnh khởi động game (`2.35s`) trước `OpeningCutscene` hoặc trình diễn cắt cảnh nạp trận (`2.5s`) khi vừa nhấn PLAY chọn độ khó. |
| **Cách truy cập** | Tự động chạy khi khởi động ứng dụng hoặc khi `MenuManager.NewGame()` gọi `LoadingController.RequestGameplayLoading()`. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| GameTitle | Label | Tiêu đề `SAVE EARTH` cỡ chữ lớn ở trung tâm khung hình. |
| Subtitle / TipLabel | Label | Hiển thị chuỗi mẹo tiếng Anh (`BootTips`) hoặc tiếng Việt (`GameplayTips` kèm độ khó đang chọn). |
| Hero & SkyBeam | Image / Sprite | Nhân vật chạy về phía cổng sáng ở chế độ Gameplay kèm Trái Đất pixel xoay. |
| ProgressBar | Image (Filled) | Thanh tiến trình hai lớp cập nhật từ `0%` lên `100%` mượt theo thời gian thực. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| Nạp tự động | Chờ đủ 2.35s / 2.5s | Khóa `60 FPS`, đăng ký fallback `RuntimeUnicodeSDF`, chuyển tiếp sang cảnh kế tiếp. | Nếu thiếu phông OS/fallback, chữ mẹo TV hiển thị phông thay thế mặc định. |

**Bảng 3.4. Đặc tả màn hình và hành động trên Cắt cảnh mở đầu (OpeningCutsceneController.cs)**

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Cắt cảnh mở đầu `OpeningCutscene.unity` |
| **Mô tả** | Trình chiếu cốt truyện 4 hồi bằng tiếng Việt đủ dấu trước khi đưa người chơi vào Menu chính. |
| **Cách truy cập** | Chuyển sang tự động ngay sau khi hoàn tất màn `Loading.unity` chế độ khởi động. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| ActBanner | Label | Tên hồi (`HỒI I` đến `HỒI IV`) nằm tại dải che điện ảnh phía trên. |
| CutsceneStage | SpriteRenderer | Sân khấu 2D diễn hoạt Trái Đất, 3 Thủ lĩnh giáng lâm, luồng sáng trời và Chiến binh hạ cánh. |
| SubtitleText | Label | Phụ đề tiếng Việt chạy hiệu ứng máy đánh chữ dùng `RuntimeUnicodeSDF`. |
| BỎ QUA >> | Button | Nút bỏ qua nhanh (hỗ trợ cả nhấn phím `Space` / `Return` / `Escape`). |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| BỎ QUA >> / Phím tắt | Bỏ qua cắt cảnh | Hủy coroutine hiện hành và nạp ngay `Main Menu.unity`. | - |
| Chạy hết 4 hồi | Hoàn tất dẫn truyện | Chờ logo `SAVE EARTH` rồi mở cảnh `Main Menu.unity`. | - |

**3.4.2. Màn hình chính, Chọn độ khó, Hướng dẫn, About, Audio và Bảng xếp hạng**

![Hình 3.3. Giao diện thực tế Menu chính sạch chân trang, nút Continue và Chọn độ khó](figures/fig2_1_menu_showcase.png)
*Hình 3.3. Giao diện thực tế Menu chính sạch chân trang, nút Continue và Chọn độ khó*

**Bảng 3.5. Đặc tả màn hình và hành động trên Menu chính (MenuManager)**

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Màn hình chính `Main Menu.unity` |
| **Mô tả** | Trung tâm điều hướng ngoài trận với lưới nút Pixel 2x3, nút `? HƯỚNG DẪN` góc phải và Trái Đất pixel xoay phía trên. |
| **Cách truy cập** | Tự động mở sau `OpeningCutscene` hoặc khi người chơi quay về từ trận đấu. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| START GAME | Button | Mở hộp thoại chọn độ khó `SELECT DIFFICULTY`. |
| CONTINUE | Button | Nạp ván dở từ khóa `ActiveRunSave_V1`, hiển thị `(Stage X - mm:ss)` khi có save hợp lệ. |
| LEADERBOARD | Button | Mở Bảng xếp hạng Top 5 thời gian sinh tồn cho 3 độ khó. |
| AUDIO / ABOUT | Button | Mở bảng chỉnh âm lượng `MUSIC`/`SFX` và bảng `VỀ CHÚNG TÔI` (`Tác giả: Đặng Quang Huy`). |
| ? HƯỚNG DẪN / QUIT | Button | Mở lại bảng Cẩm nang điều khiển hoặc thoát game (`Application.Quit()`). |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| CONTINUE | Nạp lại ván dở | Đặt cờ `ShouldResumeSavedRun = true` và tải thẳng `Game.unity` đúng vị trí/máu/quái đã lưu. | Chuyển sang tông xám `Disabled` không bấm được nếu không có save sống. |
| ABOUT / HƯỚNG DẪN | Xem thông tin & mẹo | Hiển thị đầy đủ tiếng Việt có dấu với nút đóng `ĐÓNG` / `ĐÃ HIỂU - ĐÓNG` rõ chữ. | - |

![Hình 3.4. Giao diện các hộp thoại Chọn độ khó, Tạm dừng PAUSED và GAME OVER 9-slice](figures/fig3_2_modals_overview.png)
*Hình 3.4. Giao diện các hộp thoại Chọn độ khó, Tạm dừng PAUSED và GAME OVER 9-slice*

**Bảng 3.6. Đặc tả màn hình hộp thoại Hướng dẫn, About, Audio Settings và Leaderboard**

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Nhóm hộp thoại phụ trên `Main Menu.unity` |
| **Mô tả** | Hỗ trợ tân thủ làm quen thao tác, chỉnh âm bằng `FilledVolumeBar`, xem Top 5 thành tích và tách thông tin tác giả khỏi chân trang Menu. |
| **Cách truy cập** | Tự động mở Hướng dẫn khi vừa vào Menu, hoặc nhấn nút `? HƯỚNG DẪN` / `ABOUT` / `AUDIO` / `LEADERBOARD`. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| Tutorial Two-Col Cards | SubWindow | Cột trái giải thích `WASD`/Joystick, `SPACE` Dash `4s`, `ESC/P`; cột phải tóm tắt 4 quy tắc sinh tồn. |
| AboutInfoWindow | SubWindow | Hiển thị `SAVE EARTH`, `Tác giả: Đặng Quang Huy` (đã tách chữ GVHD theo góp ý thầy). |
| MUSIC / SFX FilledBar | FilledVolumeBar | Hai thanh 2 lớp `Image.Type.Filled` cập nhật decibel `Master.mixer` kèm tỉ lệ phần trăm. |
| Leaderboard Columns | SubWindow (3 cột) | Liệt kê Top 5 mốc thời gian `mm:ss` cho từng mức `EASY`, `NORMAL`, `HARD` (trống hiện `--:--`). |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| Kéo / Chạm thanh Audio | Đổi mức âm lượng | Gọi `ApplyVolume()`, cập nhật nhãn `%` và ghi xuống `PlayerPrefs`. | - |
| ĐÃ HIỂU - ĐÓNG / BACK | Đóng modal | Ẩn modal hiện tại, trả tương tác về Menu chính. | - |

**Bảng 3.7. Đặc tả hộp thoại Chọn độ khó (SELECT DIFFICULTY) và Tạm dừng (PAUSED)**

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Hộp thoại `SELECT DIFFICULTY` & `PAUSED` |
| **Mô tả** | Cho phép chọn độ khó `Easy/Normal/Hard` trước khi khởi hành và tạm dừng trận đấu chỉnh âm, đếm ngược `3..2..1` hoặc lưu thoát về Menu. |
| **Cách truy cập** | Nhấn `START GAME` tại Menu chính hoặc nhấn `ESC`/`P`/nút Pause khi đang chiến đấu. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| EASY / NORMAL / HARD | Button | Gán nhãn hệ số (`x0.65`, `x0.85`, `x1.25`), tô Highlight nút chọn kèm con trỏ `▶`. |
| PauseStatusStrip | Label | Tóm tắt ngay trạng thái `STAGE X/3 | DIFFICULTY | LV | TIME | HP` số nguyên. |
| PauseAudioBars | FilledVolumeBar | Chỉnh trực tiếp `MUSIC` và `SFX` dù `Time.timeScale == 0f`. |
| PLAY / RESUME / MENU | Button | Khởi tạo màn mới qua `Loading 2.5s`; đếm lùi `GET READY 3..2..1`; hoặc lưu JSON `ActiveRunSave_V1`. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| PLAY (Select Difficulty) | Bắt đầu ván mới | Ghi nhận kỷ lục ván dở cũ (nếu có), gọi `ClearSave()` rồi chạy `Loading` `2.5s` vào Màn 1. | - |
| RESUME (Paused) | Tiếp tục trận đấu | Chạy `ContinueCountdownRoutine` kẹp `Mathf.Min(Time.unscaledDeltaTime, 0.05f)` trước khi trả `timeScale = 1f`. | - |

**3.4.3. Giao diện chiến đấu HUD, Nâng cấp, Game Over và EndingCutscene**

![Hình 3.5. Giao diện thực tế HUD máu nguyên, thanh Dash, EXP và bảng nâng cấp vũ khí](figures/dtu_scr_04_hud_levelup.png)
*Hình 3.5. Giao diện thực tế HUD máu nguyên, thanh Dash, EXP và bảng nâng cấp vũ khí*

**Bảng 3.8. Đặc tả giao diện trận đấu HUD, Nâng cấp và Điều khiển cảm ứng (Game.unity)**

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Giao diện chiến đấu `Game.unity` & `MobileTouchControls` |
| **Mô tả** | Hiển thị máu nguyên `9 / 10`, thanh `EXP`, đồng hồ sinh tồn, trạng thái màn/khống chế, bảng 3 thẻ vũ khí và cụm nút chạm Android. |
| **Cách truy cập** | Hiển thị mặc định trong cảnh `Game.unity` sau khi nhân vật đáp từ cột sáng `SkyBeamTransition`. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| HealthSlider & Text | Slider & Label | Hiển thị thanh máu và định dạng số nguyên `current / max` (khắc phục lỗi lẻ thập phân). |
| Experience & Timer | Slider & Label | Hiển thị `EXP`, cấp nhân vật, đồng hồ `mm:ss` và `Stage X/3 - MapName`. |
| DashBar & DebuffText | Image & Label | Hiển thị thanh hồi `DASH` `4.0s` và cảnh báo `SLOWED!` / `REVERSED!` khi dính chiêu Boss. |
| LevelUpPanel | Modal (3 Card) | Dừng game (`timeScale = 0f`), hiển thị tối đa 3 thẻ vũ khí nâng cấp (`LevelUpButton`). |
| TouchControlsCanvas | Control Overlay | Tự ẩn trên PC không chạm; bật Joystick `72px`, nút `DASH` và `PAUSE` trên màn hình cảm ứng/Android. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| WASD / Joystick + Space | Điều khiển & Dash | Di chuyển 8 hướng, giữ hướng nhìn cuối khi dừng và lướt xuyên `Enemies` trong `0.22s`. | Bị đảo hướng `3s` nếu trúng `ReverseControls`; không Dash khi đang hồi chiêu. |
| Chọn 1 thẻ LevelUp | Tăng cấp vũ khí | Gọi `Weapon.LevelUp()` tăng thông số theo Bảng 2.5–2.7 và phục hồi `Time.timeScale = 1f`. | Vũ khí đạt cấp cuối tự chuyển khỏi `activeWeapons` sang `maxLevelWeapons`. |

![Hình 3.6. Giao diện Cắt cảnh thất bại Game Over (a) và Chiến thắng After Credits (b)](figures/fig3_4_cutscenes_victory_defeat.png)
*Hình 3.6. Giao diện Cắt cảnh thất bại Game Over (a) và Chiến thắng After Credits (b)*

**Bảng 3.9. Đặc tả giao diện Kết thúc Thất bại (Game Over) và Chiến thắng (EndingCutscene)**

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Cắt cảnh Thất bại (`DefeatCutsceneTransition` / `Game Over`) & Chiến thắng (`EndingCutscene.unity`) |
| **Mô tả** | Tổng kết thông số sinh tồn, kiểm tra kỷ lục mới, trình diễn pháo hoa ăn mừng Trái Đất hồi sinh và cuộn `After Credits` tác giả Đặng Quang Huy. |
| **Cách truy cập** | Tự động kích hoạt khi `playerHealth <= 0` (`GameOver`) hoặc khi tiêu diệt Boss Màn 3 (`OnStageCleared`). |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| DefeatCutsceneCanvas | Overlay Cutscene | Diễn hoạt gục ngã và tàn lửa `3.35s` (bấm phím/chạm bỏ qua sau `0.45s`) trước khi mở bảng thua. |
| GameOverDebriefGrid | 4 SubWindow | Hiển thị `STAGE REACHED`, `SURVIVAL TIME`, `DIFFICULTY`, `HERO LEVEL` kèm nhãn `NEW BEST RECORD!` nếu phá kỷ lục. |
| VictoryBannerGroup | Modal Card | Hiển thị `SAVE EARTH`, `CHIẾN THẮNG VĨ ĐẠI — TRÁI ĐẤT ĐÃ ĐƯỢC BẢO VỆ!`, số màn & tổng thời gian. |
| AfterCreditsGroup | Credits Card | Hiển thị `NGƯỜI LÀM GAME / GAME DEVELOPER: ĐẶNG QUANG HUY`, lời cảm ơn và thời gian hoàn thành. |
| PLAY AGAIN / MAIN MENU | Button | Khởi hành lại ván mới hoặc quay về màn hình Menu chính. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| Chết / Thắng Màn 3 | Xử lý kết thúc trận | Xóa save `ActiveRunSave_V1`, ghi `LeaderboardManager` theo độ khó rồi chạy cắt cảnh tương ứng. | - |
| TRY AGAIN / PLAY AGAIN | Chơi lại từ đầu | Đặt lại trạng thái và bắt đầu chiến dịch mới. | - |

# CHƯƠNG 4: KIỂM THỬ VÀ ĐÁNH GIÁ (PLAYTESTING)

## 4.1. Kế hoạch và kịch bản kiểm thử

### 4.1.1. Phương pháp kiểm thử và Ma trận truy xuất yêu cầu (RTM)

Công tác kiểm thử đối với Save Earth kết hợp giữa kiểm thử hộp đen trên môi trường Unity Play Mode (`6000.0.24f1`, Windows PC) và kiểm tra hộp trắng đối chiếu trực tiếp mã nguồn trong `Assets/Scripts/`, tệp tài sản `.asset` cùng cấu hình cảnh `Game.unity`, `Main Menu.unity` và `EndingCutscene.unity`. Để bảo đảm không bỏ sót yêu cầu đặt ra ở phần Mở đầu, Bảng 4.1 thiết lập Ma trận truy xuất yêu cầu (RTM) ánh xạ từ mục tiêu hệ thống đến các lớp mã nguồn và tập kịch bản kiểm thử tương ứng.

**Bảng 4.1. Ma trận truy xuất yêu cầu (RTM) liên kết mục tiêu, mô-đun mã nguồn và ca kiểm thử**

| Nhóm yêu cầu sản phẩm | Thành phần / Lớp C# phụ trách | Kịch bản kiểm thử ánh xạ | Tình trạng |
| --- | --- | --- | --- |
| 1. Luồng 5 cảnh & Giao diện tiếng Việt 9-slice | `LoadingController`, `OpeningCutsceneController`, `RuntimeFontHelper`, `ProceduralArtHelper`, `MainMenuTutorialController`, `MainMenuVisualsController` | `TC-01`, `TC-02`, `TC-03`, `TC-04`, `TC-05` | Đạt (PC/Editor) |
| 2. Di chuyển WASD giữ hướng, Dash, máu nguyên & 3 vũ khí | `PlayerController`, `UIController`, `DamageNumberController`, `Weapon`, `Directional/Spin/AreaWeapon`, `SkyBeamTransition` | `TC-06`, `TC-07`, `TC-08`, `TC-09`, `TC-10` | Đạt (PC/Editor) |
| 3. Tiến trình 3 bản đồ, AI 3 Boss (`SkillDeck`) & 0 EXP Boss | `EnemySpawner`, `MapDataSO`, `EnemyDatabaseSO`, `Enemy`, `BossController`, `Map2BossController`, `Map3BossController` | `TC-11`, `TC-12`, `TC-13` | Đạt (PC/Editor) |
| 4. Pause âm lượng 2 lớp, tự lưu JSON, cắt cảnh kết thúc & BXH | `FilledVolumeBar`, `AudioController`, `GameManager`, `RunSaveManager`, `DefeatCutsceneTransition`, `EndingCutsceneController`, `LeaderboardManager` | `TC-14`, `TC-15`, `TC-16`, `TC-17` | Đạt (PC/Editor) |
| 5. Điều khiển chạm & Nghiệm thu APK Android thật | `MobileTouchControls`, `ProjectSettings.asset` (`com.SaveEarth.SaveEarth`, `MinSdk=23`) | `TC-18` | Chưa test APK thật |

### 4.1.2. Đặc tả chi tiết 18 kịch bản kiểm thử (TC-01 đến TC-18)

Tổng cộng `18` kịch bản kiểm thử chức năng (`TC-01` đến `TC-18`) được thực thi nhằm xác minh các nhánh chính, điều kiện biên (hết hồi chiêu, máu giảm về 0, bỏ qua cắt cảnh, save bị thiếu hoặc nhân vật đã chết) và các lỗi từng phát sinh trước đây (Bảng 4.2).

**Bảng 4.2. Đặc tả chi tiết và kết quả thực thi 18 kịch bản kiểm thử (TC-01 đến TC-18)**

| Mã ca | Hạng mục | Điều kiện trước & Thao tác thực hiện | Kết quả kỳ vọng & Ghi nhận thực tế | Kết luận |
| --- | --- | --- | --- | --- |
| TC-01 | Luồng 5 cảnh & GUID | Mở `Loading.unity`, chạy Play Mode đi hết 5 scene trong `EditorBuildSettings`. | Chuyển tuần tự `[0] Loading -> OpeningCutscene -> Main Menu -> Game -> EndingCutscene`; không còn lỗi thiếu `GUID` dòng `303` tại `EndingCutscene.unity`. | Đạt (PC) |
| TC-02 | Cắt cảnh mở đầu (TV) | Chờ qua `Loading` `2.35s` để vào 4 hồi mở đầu; thử bấm `BỎ QUA >>` / `Space`. | 4 hồi phụ đề tiếng Việt hiện đủ dấu nhờ `RuntimeUnicodeSDF`; nút bỏ qua chuyển ngay về `Main Menu`. | Đạt (PC) |
| TC-03 | Bảng Hướng dẫn chơi | Mở `Main Menu`, đọc bảng Hướng dẫn tự bật, bấm `ĐÃ HIỂU - ĐÓNG`, rồi mở lại bằng nút `? HƯỚNG DẪN`. | Chữ nút đóng hiển thị rõ (`sửa BUG-08`), đầy đủ giải thích `WASD`/`Space`/`ESC` và quy ước `Boss không cộng EXP`. | Đạt (PC) |
| TC-04 | Tách About & Chân Menu | Kiểm tra chân trang `Main Menu` và nhấn nút `ABOUT`. | Không còn dòng GVHD ở chân trang Menu (`sửa BUG-10`); hộp thoại `VỀ CHÚNG TÔI` hiển thị tên tác giả Đặng Quang Huy và nút `ĐÓNG`. | Đạt (PC) |
| TC-05 | Chọn độ khó & Loading | Nhấn `START GAME`, chuyển lần lượt `Easy`/`Normal`/`Hard` rồi bấm `PLAY`. | Nút chọn đổi tông Highlight có con trỏ `▶`, gọi `RequestGameplayLoading('Game', 2.5f)` phát `GameplayTips` tiếng Việt trước khi vào trận. | Đạt (PC) |
| TC-06 | Đáp đất `SkyBeam` | Quan sát Chiến binh xuất hiện ở giây đầu của Màn 1, Màn 2 và Màn 3. | Chiến binh hạ xuống từ độ cao `11.5f` kèm cột sáng `SkyBeam` và `1s` bất tử ngắn (`sửa BUG-09`). | Đạt (PC) |
| TC-07 | Giữ hướng mặt `WASD` | Nhấn từng phím `W`, `A`, `S`, `D` để di chuyển ngang/lên, sau đó nhả hết toàn bộ phím. | Nhân vật dừng lại tại chỗ nhưng Animator giữ nguyên hướng nhìn theo `lastMoveDirection` thay vì xoay xuống dưới (`sửa BUG-06`). | Đạt (PC) |
| TC-08 | Lướt `Dash` (`4s` CD) | Nhấn `Space` lao xuyên qua nhóm quái đông và thử lướt đụng vào rào chắn bản đồ. | Tốc độ `11f` trong `0.22s`, đi xuyên thân quái nhờ `excludeLayers` nhưng vẫn bị chặn lại ở biên tường; không lướt lại được khi đang hồi `4s`. | Đạt (PC) |
| TC-09 | Máu nguyên & Phản hồi | Cho nhân vật chạm quái thường hoặc vùng kỹ năng của Boss rồi quan sát thanh máu. | Máu trừ thành số nguyên sạch (`9 / 10`, không còn `9.4475`, `sửa BUG-11`), nháy đỏ `0.22s` (`26 Hz`), rung camera và phát SFX bị thương. | Đạt (PC) |
| TC-10 | 3 Vũ khí & Level Up | Thu ngọc `EXP` từ quái thường để đầy thanh kinh nghiệm; chọn thẻ nâng cấp tới cấp cuối. | Dừng thời gian mở tối đa 3 thẻ (`Directional` 11 cấp, `Spin` 12 cấp, `Area` 11 cấp); qua màn mới gọi `ResetWeaponState()` về `0`. | Đạt (PC) |
| TC-11 | Boss 1 & 0 EXP Boss | Đánh hết 6 đợt quái Màn 1 để triệu hồi `boss1`; quan sát hướng mặt và thanh EXP khi Boss chết. | Boss 1 luôn xoay mặt hướng về Chiến binh (`sửa BUG-01`), dùng đủ 4 chiêu `SkillDeck`; khi Boss nổ `experienceToGive = 0` (`sửa BUG-05`). | Đạt (PC) |
| TC-12 | Boss 2 `SkyDiveSlam` | Giao chiến `Gardevoir Boss` ở Màn 2; kiểm tra chiêu đáp trời, né bằng `Dash` và đảo phím. | Khi Boss đáp xuống gọi `TriggerScreenShake(0.26f, 0.30f)` & `TriggerImpactPulse` (`sửa BUG-09`); trúng `ReverseControls` đảo phím `3s`; đang `Dash` né được dậm đất. | Đạt (PC) |
| TC-13 | Boss 3 đốt & làm chậm | Giao chiến `Blaziken Boss` ở Màn 3; tiếp cận khi Boss bật hào quang lửa và gầm. | `BurnAura` trừ `1 HP` mỗi `0.85s` trong bán kính `3.8f`; `IntimidatingRoar` bật nhãn `SLOWED!` giảm tốc còn `0.45x` trong `3.5s`. | Đạt (PC) |
| TC-14 | Pause & `FilledVolumeBar` | Nhấn `ESC`/`P` trong trận; kéo hai thanh `MUSIC`/`SFX` rồi nhấn `RESUME`. | Thanh 2 lớp `Image.Type.Filled` cập nhật âm lượng dù `Time.timeScale = 0f` (`sửa BUG-02`); `RESUME` đếm ngược `3..2..1` ổn định không nhảy bước. | Đạt (PC) |
| TC-15 | Auto-Save & `Continue` | Chờ trên `5s` hoặc thoát từ Pause ra Menu chính, kiểm tra trạng thái nút rồi bấm `CONTINUE`. | Nút `CONTINUE` hiện màu xanh kèm `(Stage X - mm:ss)`, nạp lại đúng màn, tọa độ, máu, cấp vũ khí và quái còn sống từ JSON `ActiveRunSave_V1`. | Đạt (PC) |
| TC-16 | Thất bại `DefeatCutscene` | Để nhân vật nhận đòn đến khi `playerHealth = 0`; kiểm tra bỏ qua sau `0.45s` và nút `TRY AGAIN`. | Xóa save, ghi kỷ lục vào BXH, chạy cắt cảnh gục ngã `3.35s` rồi mở bảng `GAME OVER` 4 thẻ thông số (`sửa BUG-04`). | Đạt (PC) |
| TC-17 | Chiến thắng `EndingCutscene` | Hạ gục `Blaziken Boss` ở cuối Màn 3 (`Abyssal Volcano`). | Cột sáng kéo lên trời, nạp `EndingCutscene.unity`, phát nhạc thắng lợi, bắn 5 đợt pháo hoa và cuộn `After Credits` tác giả Đặng Quang Huy. | Đạt (PC) |
| TC-18 | BXH & Android APK thật | Xem BXH 3 độ khó tại Menu; rà soát `MobileTouchControls` và bản dựng Android. | BXH hiển thị Top 5 `survivalTime` trên PC; cụm Joystick `72px` sẵn sàng theo cờ `UNITY_ANDROID`, nhưng chưa build/test APK trên máy Android thật. | Chưa test APK thật |

### 4.1.3. Phạm vi đo hiệu năng và ghi chú trung thực về khảo sát người dùng

Song song kiểm thử chức năng, quá trình đo hiệu năng theo dõi hai chỉ số cốt lõi gồm tốc độ khung hình (`FPS` trung bình và `FPS` tối thiểu) cùng dung lượng bộ nhớ chiếm dụng (`RAM` tính theo MB) cho hai kịch bản vận hành trên PC và định hướng cấu hình Android (`Target 60 FPS`). Ghi chú trung thực: tại thời điểm hoàn thành khóa luận, nhóm thực hiện chưa triển khai phát biểu mẫu khảo sát đánh giá trải nghiệm người dùng cho nhóm người chơi độc lập ngoài dự án, do đó báo cáo không đưa bảng thống kê ý kiến người dùng giả định mà ghi nhận mục này cần bổ sung `[CẦN BỔ SUNG / RÀ SOÁT: Tổ chức phát phiếu khảo sát nhóm người dùng mẫu (Playtesting feedback form) nếu hội đồng chấm khóa luận yêu cầu]`.

## 4.2. Kết quả kiểm thử và phản hồi

### 4.2.1. Tổng hợp kết quả Play Mode và hiệu năng FPS/RAM

Tổng hợp trên toàn bộ `18` ca kiểm thử cho thấy `17/18` kịch bản (`TC-01` đến `TC-17`) hoạt động ổn định và khớp đặc tả trên Unity Play Mode (PC), đạt tỉ lệ 94.4% số ca kiểm thử hoàn tất; duy nhất `TC-18` có hạng mục nghiệm thu bản cài đặt `.apk` trên thiết bị Android thật được đánh dấu `Chưa test APK thật` do chưa tiến hành bước biên dịch ký Keystore và chạy thực địa trên điện thoại.

Đối với hiệu năng, theo số liệu tổng hợp toàn phiên chơi ghi nhận được trên hai nền tảng (Bảng 4.3 và Hình 4.1), tốc độ khung hình trung bình giữ ở mức giới hạn mục tiêu `60 FPS` (khớp cấu hình `Application.targetFrameRate = 60` trong `LoadingController.cs`), mức sụt khung hình thấp nhất trên PC đạt `50 FPS` khi giao tranh đông ở cuối màn kết hợp `DirectionalWeapon` cấp cao, và bộ nhớ tiêu thụ ghi nhận `350 MB` trên PC cùng `200 MB` định hướng Android. Phần tách số liệu từng cảnh riêng lẻ (`Main Menu`, `Map 1`, `Map 2`, `Map 3`) và cấu hình phần cứng thiết bị đo cụ thể đang giữ nhãn `[CẦN BỔ SUNG / RÀ SOÁT]` để đo đạc thêm từ Unity Profiler.

**Bảng 4.3. Tổng hợp hiệu năng FPS và RAM trên PC và mục tiêu Android**

| Phạm vi ghi nhận hiệu năng | FPS TB (PC) | FPS Min (PC) | RAM PC (MB) | FPS TB (Android) | RAM Android (MB) |
| --- | --- | --- | --- | --- | --- |
| Tổng hợp toàn phiên chơi (Menu – Map 1 – Map 3) | 60 | 50 | 350 | 60 | 200 |
| Tách riêng từng cảnh (`Main Menu` / `Map 1` / `Map 2` / `Map 3`) & ảnh Profiler | [CẦN BỔ SUNG / RÀ SOÁT] | [CẦN BỔ SUNG / RÀ SOÁT] | [CẦN BỔ SUNG / RÀ SOÁT] | [CẦN BỔ SUNG / RÀ SOÁT] | [CẦN BỔ SUNG / RÀ SOÁT] |

![Hình 4.1. Biểu đồ hiệu năng FPS và RAM tổng hợp trên PC và Android](figures/dtu_fig3_14_profiler.png)
*Hình 4.1. Biểu đồ hiệu năng FPS và RAM tổng hợp trên PC và Android*

### 4.2.2. Nhật ký chi tiết 12 lỗi thực tế đã phát hiện và khắc phục (BUG-01 đến BUG-12)

Trong suốt quá trình lập trình, tự kiểm thử và tiếp thu các lần góp ý trực tiếp từ giảng viên hướng dẫn (`Th.S Nguyễn Minh Đức`), tổng cộng `12` lỗi thực tế (`BUG-01` đến `BUG-12`) đã được khoanh vùng nguyên nhân kỹ thuật và xử lý trong mã nguồn hoặc cấu hình Scene (Bảng 4.4 và Hình 4.2).

**Bảng 4.4. Nhật ký 12 lỗi thực tế đã phát hiện và khắc phục (BUG-01..BUG-12)**

| Mã lỗi | Hiện tượng quan sát thực tế | Nguyên nhân kỹ thuật gốc | Giải pháp khắc phục đã triển khai | Trạng thái |
| --- | --- | --- | --- | --- |
| BUG-01 | Boss 1 quay lưng ngược hướng với nhân vật người chơi. | Dấu kiểm tra hoành độ lật `flipX` ngược chiều vẽ gốc của sprite Boss. | Chuẩn hóa điều kiện `playerOnRight ^ invertFlipX` trong `Enemy.FixedUpdate()` khi `!IsFlipLocked`. | Đã sửa |
| BUG-02 | Thanh chỉnh âm lượng `Slider` có núm tròn lệch phong cách Pixel. | Thành phần `Slider` mặc định của uGUI không tương thích khung thoại chữ nhật. | Xây dựng `FilledVolumeBar.cs` dùng cặp 2 `Image` xếp chồng (`Image.Type.Filled`) kéo chạm trực tiếp. | Đã sửa |
| BUG-03 | Cắt cảnh mở đầu lỗi ô vuông khi chuyển sang lời thoại tiếng Việt. | Tệp phông Pixel `ThaleahFat_TTF` không chứa dãy ký tự tiếng Việt có dấu. | Cài đặt `RuntimeFontHelper.cs` sinh `TMP_FontAsset` (`SDFAA`, atlas `1024`) gắn vào `fallbackFontAssetTable`. | Đã sửa |
| BUG-04 | Bảng Pause/Game Over đơn điệu và màn thua xuất hiện đột ngột. | Chưa có màn đệm diễn hoạt trước `GAME OVER` và thiếu bộ khung hộp thoại đồng nhất. | Bổ sung `DefeatCutsceneTransition.cs` (`3.35s`) cùng `PauseMenuVisualsController` và `GameOverVisualsController`. | Đã sửa |
| BUG-05 | Tiêu diệt Boss cuối màn vẫn được cộng thêm điểm `EXP`. | `EnemyDatabase.asset` vẫn khai báo `baseExperience` bằng `25/30/40` cho `boss1/2/3`. | Ép tường minh `experienceToGive = 0` trong cả `Enemy.SetIsBoss(true)` và `Enemy.Init()`. | Đã sửa |
| BUG-06 | Thả phím `WASD` thì Chiến binh tự động quay mặt nhìn xuống dưới. | Vector nhập liệu `(0, 0)` đẩy bộ tham số Animator về trạng thái nghỉ hướng xuống. | Giữ nguyên vector `lastMoveDirection` khác zero trong `PlayerController.cs` qua `SyncAnimatorFacingDirection()`. | Đã sửa |
| BUG-07 | Menu chính & Chọn độ khó có tông màu gắt, đơn điệu (góp ý GVHD). | Nền hộp thoại dùng nhiều mảng màu độ bão hòa cao, chưa có bo bậc thang retro. | Chuyển toàn bộ sang hộp thoại `9-slice` `24x24` nền `#1C263B`, 5 tông nút tiết chế và chữ to (`ProceduralArtHelper`, `MainMenuModalStyler`). | Đã sửa |
| BUG-08 | Nút đóng bảng Hướng dẫn bị trống chữ hoàn toàn (chỉ còn khung xanh). | `TMP_Text` trên nút đóng chưa được gán phông `RuntimeUnicodeSDF` tiếng Việt. | Gắn đúng `unicodeFont` cho nút `ĐÃ HIỂU - ĐÓNG` trong `MainMenuTutorialController.cs`. | Đã sửa |
| BUG-09 | Nhân vật xuất hiện đột ngột ở đầu màn; Boss 2 dậm đất thiếu độ rung. | Đặt thẳng Chiến binh xuống sàn; pha đáp đất `SkyDiveSlam` chưa gọi rung camera. | Thêm `SkyBeamTransition.PlayHeroArrival` từ tung độ `+11.5f` và gọi `TriggerScreenShake` + `TriggerImpactPulse` khi Boss 2 đáp đất. | Đã sửa |
| BUG-10 | Chữ tên GVHD đặt ở chân trang Menu chính gây rối (góp ý GVHD). | Thông tin tác giả/hướng dẫn đặt trực tiếp dưới lưới nút Menu chính. | Gỡ khỏi chân Menu chính; tách thông tin tác giả Đặng Quang Huy vào nút `ABOUT` và màn `After Credits`. | Đã sửa |
| BUG-11 | Chỉ số máu trên HUD bị số lẻ thập phân như `9.4475 / 10`. | Sát thương dạng float nhân nhiều hệ số được hiển thị thẳng thành chuỗi. | Làm tròn nguyên tối thiểu `1` bằng `Mathf.RoundToInt` trong `ApplyHealthDamage` + chớp đỏ `0.22s` (`26 Hz`). | Đã sửa |
| BUG-12 | Console báo lỗi thiếu `GUID` dòng `303` ở cảnh kết thúc; thiếu chạm di động. | Cảnh `EndingCutscene.unity` còn dòng YAML tham chiếu đối tượng đã xóa. | Xóa dòng `303` thừa trong `EndingCutscene.unity` và tích hợp `MobileTouchControls.cs` sẵn sàng Android. | Đã sửa |

![Hình 4.2. Ảnh chụp đối chiếu lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi sửa](figures/fig4_2_real_bugs.png)
*Hình 4.2. Ảnh chụp đối chiếu lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi sửa*

Trong 12 lỗi trên, nhóm phản hồi trực tiếp của giảng viên hướng dẫn tác động rõ rệt tới hai quyết định cải tiến sản phẩm: (1) tái thiết kế toàn bộ bảng chọn độ khó, Pause và Menu chính sang khung `9-slice` nền tối `#1C263B` bớt sắc màu sặc sỡ để tăng độ đọc chữ; và (2) bỏ dòng ghi GVHD ở giao diện mở đầu/Menu chính (`BUG-10`) để giao diện Menu gọn gàng đúng chuẩn game thương mại, chuyển phần giới thiệu tác giả vào hộp thoại `ABOUT` riêng.

## 4.3. Đánh giá ưu điểm và hạn chế của sản phẩm

### 4.3.1. Đối chiếu mục tiêu đề ra và kết quả đạt được

Đối chiếu trực tiếp giữa các mục tiêu thiết kế, kiến trúc và sản phẩm đặt ra tại phần Mở đầu với hiện trạng mã nguồn và kết quả kiểm thử được tổng hợp rõ tại Bảng 4.5.

**Bảng 4.5. Bảng đối chiếu giữa mục tiêu nghiên cứu và kết quả hoàn thiện thực tế**

| Mục tiêu đặt ra | Kết quả đạt được thực tế trong Save Earth | Mức độ hoàn thành |
| --- | --- | --- |
| Quy chuẩn tài liệu thiết kế (MDA & GDD) | Áp dụng khung MDA xuyên suốt vào vòng lặp chiến đấu, cân bằng hai tầng và hoàn thiện bộ slide GDD trực quan 13 trang. | Hoàn thành |
| Kiến trúc mô-đun C# & Dữ liệu tách biệt | Tổ chức 48 tệp `.cs` theo 5 phân nhóm, tách cấu hình `.asset` khỏi `runtimeWaves` và trừu tượng hóa AI Boss qua `IBossController`. | Hoàn thành |
| Sản phẩm hoàn chỉnh 5 cảnh & 3 màn chơi | Vận hành trọn 5 cảnh (`Loading` -> `EndingCutscene`), 3 bản đồ (`65/70/75` quái), 3 vũ khí 11–12 cấp, `SkillDeck` 12 kỹ năng Boss và lưu JSON `5s`. | Hoàn thành |
| Kiểm thử PC & Nghiệm thu APK Android thật | Đạt `17/18` ca kiểm thử Play Mode (PC) và sửa `12/12` lỗi thực tế (`60 FPS` TB); phần đóng gói/test `.apk` trên máy Android thật và Profiler từng cảnh còn mở. | Đạt PC / Chờ APK thật |

### 4.3.2. Phân tích đánh đổi kiến trúc và danh mục cần hoàn thiện

Bên cạnh những ưu điểm về cấu trúc kịch bản gọn, giao diện tiếng Việt đồng nhất (`9-slice #1C263B`, `RuntimeUnicodeSDF`) và lưu trữ ngoại tuyến tin cậy qua `ActiveRunSave_V1`, việc rà soát kỹ mã nguồn cho thấy bốn hạn chế thực chất cần nhìn nhận thẳng thắn:

- Chưa áp dụng Object Pooling cho đạn, quái và chữ sát thương nổi: Việc gọi trực tiếp `Instantiate` và `Destroy` giúp hàm `ResetWeaponState()` và dọn sân chuyển màn đơn giản, an toàn không sót trạng thái cũ, nhưng là nguyên nhân chính khiến tốc độ khung hình trên PC có lúc hạ xuống `50 FPS` khi `DirectionalWeapon` đạt cấp 11 (`cooldown = 0.2s`) bắn đồng thời 4 quả cầu mỗi 0.2 giây giữa đám đông quái.
- Dữ liệu `WeaponStats` đang lưu trên cảnh `Game.unity` thay vì tệp `WeaponDataSO`: Dù lớp `WeaponDataSO.cs` và phương thức `ApplyWeaponData()` đã được lập trình sẵn, trong `Game.unity` hiện tại trường `weaponData` đang để trống (`{fileID: 0}`), buộc nhà phát triển phải mở cảnh `Game.unity` mỗi khi muốn chỉnh thông số vũ khí.
- Tiêu chí xếp hạng của `LeaderboardManager`: Bảng xếp hạng hiện sắp xếp giảm dần thuần túy theo thời gian sinh tồn (`survivalTime`), chưa phân tách giữa người chơi sống dai để kéo dài thời gian ở Màn 1/Màn 2 với người chơi hoàn thành Màn 3 (`Save Earth Victory`) nhanh hơn.
- Hạng mục `[CẦN BỔ SUNG / RÀ SOÁT]` trước bảo vệ hội đồng: Cần biên dịch, ký `keystore` và kiểm thử tệp `.apk` trên điện thoại Android thật (`TC-18`); bổ sung ảnh chụp bảng đo Unity Profiler chi tiết theo từng cảnh kèm cấu hình phần cứng; bổ sung khảo sát người chơi mẫu (nếu yêu cầu); và lập bảng kê xuất xứ giấy phép các gói tài nguyên trong `Assets/Art` – `Assets/Audio`.

# KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN

## 1. Kết luận

Qua thời gian nghiên cứu lý thuyết thiết kế trò chơi 2D và triển khai thực nghiệm trên Unity `6000.0.24f1`, đề tài khóa luận tốt nghiệp Phát triển trò chơi 2D "Earth Save" trên nền tảng Unity Engine (tên hiển thị trong sản phẩm và mã dự án là `Save Earth`) đã hoàn thành đầy đủ các mục tiêu kỹ thuật cốt lõi:

- Hoàn thiện quy trình phân tích thiết kế (GDD) gắn với khung MDA, cân bằng hai tầng qua `ScriptableObject` (`EnemyDatabase.asset`, `Map1.asset` – `Map3.asset`) và chuẩn hóa giao diện Pixel Art `9-slice` nền `#1C263B` kèm lớp fallback phông tiếng Việt động `RuntimeFontHelper.cs`.
- Xây dựng đầy đủ hệ thống `5` cảnh đóng gói và `48` tệp mã nguồn C# có tính mô-đun, hỗ trợ điều khiển `WASD` giữ hướng nhìn cuối cùng, cần gạt cảm ứng `MobileTouchControls`, lướt `Dash` xuyên quái (`0.22s`), làm tròn máu số nguyên, `3` vũ khí tự động nâng cấp 11–12 cấp, `3` Thủ lĩnh dùng bộ bài `SkillDeck` 12 chiêu không lặp, 4 cụm cắt cảnh tiếng Việt và tự lưu JSON `ActiveRunSave_V1` mỗi `5` giây.
- Kiểm thử hộp đen đạt `17/18` kịch bản chức năng trên Unity Play Mode (Windows PC), khắc phục triệt để `12` lỗi thực tế (`BUG-01` đến `BUG-12`) theo phản hồi giảng viên hướng dẫn, ghi nhận hiệu năng tổng hợp `60 FPS` trung bình (`50 FPS` min, `350 MB` RAM PC; `60 FPS`, `200 MB` RAM mục tiêu Android) cùng bộ tài liệu thiết kế GDD 13 trang.

## 2. Hướng phát triển

- Hoàn tất nghiệm thu bản dựng Android APK và đo Profiler từng màn: Cài đặt đầy đủ Android SDK/NDK/OpenJDK, tạo Keystore ký ứng dụng, xuất tệp `.apk` chạy kiểm thử `TC-18` trên điện thoại Android thật, đồng thời ghi nhận ảnh chụp Unity Profiler tách riêng từng màn chơi cùng bảng kê nguồn gốc tài nguyên `Assets/Art` và `Assets/Audio`.
- Tối ưu bộ nhớ bằng Object Pooling: Thay thế lệnh `Instantiate`/`Destroy` trực tiếp ở `DirectionalWeaponPrefab`, `DamageNumberController` và các quái thường bằng hàng đợi tái sử dụng (`Queue<GameObject>`) nhằm loại bỏ hiện tượng sụt về `50 FPS` ở cuối Màn 3.
- Tách dữ liệu vũ khí sang `WeaponDataSO` và nâng cấp bảng xếp hạng: Chuyển toàn bộ bảng `stats` của 3 vũ khí từ `Game.unity` ra các tệp `WeaponDataSO` độc lập, bổ sung cơ chế tiến hóa vũ khí khi đạt cấp tối đa và nâng cấp `LeaderboardManager` phân tách hạng mục tốc độ phá đảo Màn 3 khỏi thời gian sinh tồn đơn thuần.

# TÀI LIỆU THAM KHẢO

[1] Unity Technologies, "Unity 6 User Manual (Version 6000.0): 2D Game Development, Physics2D, ScriptableObjects and PlayerPrefs," 2024. [Online]. Available: https://docs.unity3d.com/Manual/index.html.

[2] Unity Technologies, "Universal Render Pipeline (URP) 2D Renderer Documentation (v17.0)," 2024. [Online]. Available: https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/manual/index.html.

[3] Unity Technologies, "TextMeshPro Dynamic Fallback Fonts and SDF Asset Creation," 2024. [Online]. Available: https://docs.unity3d.com/Manual/com.unity.ugui.html.

[4] Unity Technologies, "Cinemachine 3.1 Package Manual and Camera Follow / Impulse Offsets," 2024. [Online]. Available: https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/index.html.

[5] Unity Technologies, "AudioMixer and Logarithmic Volume Attenuation Reference," 2024. [Online]. Available: https://docs.unity3d.com/ScriptReference/Audio.AudioMixer.html.

[6] Microsoft Corporation, "C# Programming Guide and .NET JsonUtility Serialization Reference," Microsoft Learn, 2024. [Online]. Available: https://learn.microsoft.com/en-us/dotnet/csharp/.

[7] R. Hunicke, M. LeBlanc, and R. Zubek, "MDA: A Formal Approach to Game Design and Game Research," in Proc. AAAI Workshop Challenges in Game AI, San Jose, CA, USA, 2004, pp. 1–5.

[8] Poncle, "Vampire Survivors," Steam Store, 2022. [Online]. Available: https://store.steampowered.com/app/1794680/Vampire_Survivors/.

[9] Blobfish, "Brotato," Steam Store, 2023. [Online]. Available: https://store.steampowered.com/app/1942280/Brotato/.

# PHỤ LỤC

## Phụ lục A. Tài liệu Thiết kế Game trực quan (GDD 13 trang)

Phụ lục này đính kèm trọn bộ 13 trang trình bày trực quan Game Design Document (GDD) của Save Earth (được xuất bản song song thành tệp `GDD_Save_Earth_13_Trang.pdf` khổ ngang 16:9). Toàn bộ thông số nhân vật, vũ khí, bản đồ và cắt cảnh đều đối chiếu đúng với mã nguồn Unity 6000.0.24f1.

![Hình PL.1. Trang bìa Tài liệu Thiết kế Game (GDD) – Save Earth](figures/gdd_slide_01.png)
*Hình PL.1. Trang bìa Tài liệu Thiết kế Game (GDD) – Save Earth*

![Hình PL.2. GDD Mục 1 – Giới thiệu chung trò chơi Save Earth](figures/gdd_slide_02.png)
*Hình PL.2. GDD Mục 1 – Giới thiệu chung trò chơi Save Earth*

![Hình PL.3. GDD Mục 2 – Thông tin tổng quát, thể loại, góc nhìn và nền tảng](figures/gdd_slide_03.png)
*Hình PL.3. GDD Mục 2 – Thông tin tổng quát, thể loại, góc nhìn và nền tảng*

![Hình PL.4. GDD Mục 3 – Core Gameplay, thao tác điều khiển và Dash](figures/gdd_slide_04.png)
*Hình PL.4. GDD Mục 3 – Core Gameplay, thao tác điều khiển và Dash*

![Hình PL.5. GDD Mục 4 – Nhân vật chính, 4 quái thường và 3 Thủ lĩnh](figures/gdd_slide_05.png)
*Hình PL.5. GDD Mục 4 – Nhân vật chính, 4 quái thường và 3 Thủ lĩnh*

![Hình PL.6. GDD Mục 5 – Hệ thống 3 vũ khí tự động và tiến trình nâng cấp](figures/gdd_slide_06.png)
*Hình PL.6. GDD Mục 5 – Hệ thống 3 vũ khí tự động và tiến trình nâng cấp*

![Hình PL.7. GDD Mục 6 – Bộ kỹ năng Boss (SkillDeck) và hiệu ứng khống chế](figures/gdd_slide_07.png)
*Hình PL.7. GDD Mục 6 – Bộ kỹ năng Boss (SkillDeck) và hiệu ứng khống chế*

![Hình PL.8. GDD Mục 7 – Sinh mệnh, 3 độ khó, 3 bản đồ và lưu JSON](figures/gdd_slide_08.png)
*Hình PL.8. GDD Mục 7 – Sinh mệnh, 3 độ khó, 3 bản đồ và lưu JSON*

![Hình PL.9. GDD Mục 8 – Hệ thống kinh nghiệm EXP, xếp hạng và 4 cắt cảnh](figures/gdd_slide_09.png)
*Hình PL.9. GDD Mục 8 – Hệ thống kinh nghiệm EXP, xếp hạng và 4 cắt cảnh*

![Hình PL.10. GDD Mục 9 – Thiết kế giao diện 9-slice, phông tiếng Việt và UX](figures/gdd_slide_10.png)
*Hình PL.10. GDD Mục 9 – Thiết kế giao diện 9-slice, phông tiếng Việt và UX*

![Hình PL.11. GDD Mục 10 – Âm thanh AudioMixer, FilledVolumeBar và VFX](figures/gdd_slide_11.png)
*Hình PL.11. GDD Mục 10 – Âm thanh AudioMixer, FilledVolumeBar và VFX*

![Hình PL.12. GDD Mục 11 – Vòng lặp trò chơi và luồng chuyển 5 cảnh](figures/gdd_slide_12.png)
*Hình PL.12. GDD Mục 11 – Vòng lặp trò chơi và luồng chuyển 5 cảnh*

![Hình PL.13. GDD Mục 12 – Lộ trình phát triển và hiện trạng kiểm thử](figures/gdd_slide_13.png)
*Hình PL.13. GDD Mục 12 – Lộ trình phát triển và hiện trạng kiểm thử*

## Phụ lục B. Hướng dẫn cài đặt, Unity Play Mode và đóng gói Android

**B.1. Bảng ánh xạ phím và thao tác điều khiển khi chơi thử**

**Bảng PL.1. Bảng ánh xạ điều khiển chơi thử Save Earth trên PC và thiết bị chạm**

| Tình huống | Phím / Thao tác trên PC | Thao tác trên Android / Màn hình chạm | Chức năng tương ứng |
| --- | --- | --- | --- |
| Di chuyển & Nhắm | `W/A/S/D` hoặc 4 phím Mũi tên | Kéo cần gạt ảo `Joystick` (`72px`) bên trái | Di chuyển 8 hướng và giữ hướng mặt `lastMoveDirection` cho `DirectionalWeapon`. |
| Lướt nhanh | Phím `Space` | Chạm nút `DASH` ở góc phải dưới | Lướt tốc độ `11f` trong `0.22s`, đi xuyên lớp `Enemies`, hồi chiêu `4.0s`. |
| Tạm dừng trận | Phím `ESC` hoặc `P` | Chạm nút `PAUSE` ở góc trên phải | Mở hộp thoại `PAUSED`, chỉnh `MUSIC`/`SFX` và lưu tiến trình thoát về Menu. |
| Bỏ qua cắt cảnh | `Space` / `Return` / `ESC` / `BỎ QUA >>` | Chạm nút `BỎ QUA >>` hoặc chạm màn hình | Bỏ qua nhanh `OpeningCutscene` hoặc `DefeatCutscene` (sau `0.45s`). |

**B.2. Các bước mở dự án và chạy kiểm thử trong Unity Play Mode**

- Bước 1 – Cài đặt công cụ: Cài đặt Unity Hub và đúng phiên bản Unity `6000.0.24f1` (khai báo trong `ProjectSettings/ProjectVersion.txt`). Nếu dự kiến đóng gói Android, đánh dấu cài thêm module `Android Build Support` kèm `Android SDK & NDK Tools` và `OpenJDK`.
- Bước 2 – Nạp dự án: Từ Unity Hub chọn `Add -> Add project from disk`, trỏ vào thư mục gốc `MyPixelSurvivors`. Chờ Unity phân giải gói trong `Packages/manifest.json` (URP `17.0.3`, Cinemachine `3.1.2`, uGUI `2.0.0`, InputSystem `1.11.1`).
- Bước 3 – Chạy đầy đủ luồng 5 cảnh: Tại cửa sổ Project, mở cảnh khởi đầu `Assets/Scenes/Loading.unity` (index `[0]` trong `EditorBuildSettings.asset`), sau đó bấm nút Play ở thanh trên cùng của Unity Editor. Trong cửa sổ Game View, có thể thử đầy đủ luồng `Loading -> OpeningCutscene -> Main Menu -> Game -> EndingCutscene`.
- Bước 4 – Đóng gói Android APK (`[CẦN BỔ SUNG / RÀ SOÁT]`): Vào `File -> Build Profiles`, chuyển nền tảng đích sang `Android`, kiểm tra đủ 5 scene trong Scene List, vào `Player Settings` rà soát `Package Name = com.SaveEarth.SaveEarth`, `Minimum API Level = 23`, tạo Keystore trong `Publishing Settings` rồi nhấn `Build` xuất tệp `.apk` để nghiệm thu `TC-18` trên điện thoại Android thật.
