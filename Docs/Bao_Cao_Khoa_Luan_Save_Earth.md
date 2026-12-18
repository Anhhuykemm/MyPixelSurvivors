**BỘ GIÁO DỤC VÀ ĐÀO TẠO**

**ĐẠI HỌC DUY TÂN**

**KHOA CÔNG NGHỆ THÔNG TIN**

---o0o---

**ĐẶNG QUANG HUY – 28211101659**

# NGHIÊN CỨU, THIẾT KẾ VÀ XÂY DỰNG TRÒ CHƠI HÀNH ĐỘNG SINH TỒN 2D PIXEL ART: SAVE EARTH TRÊN UNITY 6

**KHÓA LUẬN TỐT NGHIỆP CÔNG NGHỆ THÔNG TIN**

*[CẦN BỔ SUNG / RÀ SOÁT: Điền mã lớp sinh hoạt / khóa học theo quy định bìa khoa]*

*Đà Nẵng, 12/2026*

---

**GIẢNG VIÊN HƯỚNG DẪN**

**Th.S NGUYỄN MINH ĐỨC**

---

# LỜI CAM ĐOAN

Tôi tên là Đặng Quang Huy, mã số sinh viên 28211101659, sinh viên ngành Công nghệ Thông tin tại Đại học Duy Tân. Tôi xin cam đoan báo cáo khóa luận tốt nghiệp với đề tài “Nghiên cứu, thiết kế và xây dựng trò chơi hành động sinh tồn 2D Pixel Art: Save Earth trên Unity 6” là kết quả nghiên cứu, thiết kế và lập trình trực tiếp do tôi thực hiện dưới sự hướng dẫn của Th.S Nguyễn Minh Đức.

Mọi đoạn mã nguồn C#, thông số thiết kế, kịch bản kiểm thử và nhật ký lỗi được trình bày trong báo cáo đều phản ánh đúng thực trạng mã nguồn của dự án Save Earth tại thời điểm nộp báo cáo. Các hạng mục đo hiệu năng, thống kê khảo sát thực tế và phần tài nguyên đồ họa/âm thanh bên thứ ba chưa có đầy đủ dữ liệu xác minh đều được gắn nhãn đánh dấu rõ ràng thay cho việc ước lượng hoặc suy diễn.

[CẦN BỔ SUNG / RÀ SOÁT: Chữ ký sinh viên và thông tin nguồn gốc bản quyền cụ thể của các gói tài nguyên sprite/âm thanh bên thứ ba trong thư mục Assets/Art và Assets/Audio.]

*Đà Nẵng, ngày ..... tháng ..... năm 2026*

**Sinh viên thực hiện**

**Đặng Quang Huy**

# LỜI CẢM ƠN

Tôi xin gửi lời cảm ơn tới Th.S Nguyễn Minh Đức đã trực tiếp hướng dẫn, kiểm tra tiến độ, rà soát giao diện người dùng và góp ý chỉnh sửa nhiều chi tiết kỹ thuật trong suốt quá trình xây dựng trò chơi Save Earth và hoàn thiện báo cáo khóa luận.

Tôi cũng xin cảm ơn quý thầy cô Khoa Công nghệ Thông tin, Đại học Duy Tân đã truyền đạt kiến thức nền tảng về lập trình hướng đối tượng, cấu trúc dữ liệu, đồ họa và công nghệ phần mềm trong thời gian học tập tại trường. Mặc dù đã cố gắng rà soát kỹ giữa báo cáo và mã nguồn, tài liệu khó tránh khỏi các thiếu sót về số liệu đo thực tế trên thiết bị; tôi mong nhận được ý kiến nhận xét của hội đồng để hoàn thiện sản phẩm tốt hơn.

# MỤC LỤC

- LỜI CAM ĐOAN
- LỜI CẢM ƠN
- MỤC LỤC
- DANH MỤC HÌNH ẢNH
- DANH MỤC BẢNG BIỂU
- DANH MỤC TỪ VIẾT TẮT
- MỞ ĐẦU
  - 1. Lý do chọn đề tài
  - 2. Mục tiêu và phạm vi nghiên cứu
  - 3. Đối tượng và phương pháp nghiên cứu
  - 4. Ý nghĩa thực tiễn
  - 5. Bố cục khóa luận
- CHƯƠNG 1: CƠ SỞ LÝ THUYẾT VÀ PHÂN TÍCH ĐỀ TÀI
  - 1.1. Tổng quan về thiết kế trò chơi 2D và hệ thống sinh tồn
    - 1.1.1. Vòng lặp chơi cốt lõi và đặc trưng thể loại hành động sinh tồn
    - 1.1.2. Áp dụng khung phân tích MDA trong thiết kế
    - 1.1.3. Giao diện người dùng và phản hồi chiến đấu
    - 1.1.4. Cân bằng thông số theo tiến trình ván chơi
  - 1.2. Nền tảng công nghệ và công cụ phát triển
    - 1.2.1. Tổng quan về Unity 6 và hệ thống kết xuất 2D (URP 2D)
    - 1.2.2. Ngôn ngữ lập trình C# và quản lý bộ nhớ trong Unity
    - 1.2.3. Hệ thống âm thanh, xử lý vật lý 2D và camera
    - 1.2.4. Định hướng đóng gói đa nền tảng sang Android
  - 1.3. Khảo sát hiện trạng và các sản phẩm tương đồng
    - 1.3.1. Phân tích các sản phẩm hành động sinh tồn 2D tiêu biểu
    - 1.3.2. Các giới hạn thường gặp và định hướng giải pháp cho Save Earth
- CHƯƠNG 2: PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG GAME SAVE EARTH
  - 2.1. Ý tưởng cốt lõi và tổng quan thiết kế
  - 2.2. Kiến trúc hệ thống và mô hình dữ liệu
    - 2.2.1. Kiến trúc tổng thể và sơ đồ phụ thuộc mô-đun
    - 2.2.2. Quản lý trạng thái trò chơi và lưu phiên chơi dở
  - 2.3. Thiết kế thế giới và hệ thống màn chơi
    - 2.3.1. Cấu trúc kịch bản dẫn nhập, 3 màn chơi và cắt cảnh kết thúc
    - 2.3.2. Thiết kế dữ liệu bản đồ (MapDataSO), sinh quái và quy tắc không cộng EXP từ Boss
    - 2.3.3. Thiết kế 3 Boss và bộ kỹ năng phân tầng theo màn
  - 2.4. Thiết kế cơ chế chiến đấu và tiến trình nâng cấp
    - 2.4.1. Điều khiển nhân vật, hướng mặt khi dừng di chuyển và kỹ năng lướt
    - 2.4.2. Hệ thống 3 nhóm vũ khí tự động và nâng cấp bằng EXP
  - 2.5. Thiết kế giao diện người dùng và âm thanh
    - 2.5.1. Hệ thống giao diện Pixel Art, thanh máu làm tròn nguyên và bảng hướng dẫn
    - 2.5.2. Thành phần điều chỉnh âm lượng Filled Image và âm thanh theo bối cảnh
  - 2.6. Thiết kế tối ưu và kiểm soát rủi ro kỹ thuật
    - 2.6.1. Đánh đổi kiến trúc: Instantiate/Destroy so với Object Pooling
    - 2.6.2. Xử lý trường hợp biên trên di động và bộ đếm không phụ thuộc Time.timeScale
- CHƯƠNG 3: TRIỂN KHAI XÂY DỰNG TRÒ CHƠI SAVE EARTH
  - 3.1. Tổ chức dự án, cấu trúc thư mục và quy ước lập trình
    - 3.1.1. Phân tầng thư mục mã nguồn (48 tệp C#) và tài nguyên
    - 3.1.2. Quy ước đặt tên và giao tiếp giữa các mô-đun
  - 3.2. Hiện thực hóa giao diện Pixel Art, phông tiếng Việt và âm thanh
    - 3.2.1. Thuật toán sinh khung 9-slice 24x24 và bộ nút Pixel (ProceduralArtHelper)
    - 3.2.2. Nạp phông chữ tiếng Việt động cho TextMeshPro (RuntimeFontHelper)
    - 3.2.3. Hệ thống cắt cảnh, điều chỉnh âm lượng Filled Image và bộ trộn âm thanh
  - 3.3. Lập trình cơ chế chiến đấu, hành vi Boss và lưu trữ đa nền tảng
    - 3.3.1. Điều khiển nhân vật, giữ hướng mặt, lướt xuyên quái và trừ máu số nguyên
    - 3.3.2. Bộ điều khiển thủ lĩnh IBossController, Skill Deck và tiếp đất rung màn hình
    - 3.3.3. Lưu trữ ván chơi JSON, bảng xếp hạng thời gian sinh tồn và bộ đếm Continue
    - 3.3.4. Điều khiển cảm ứng di động và cấu hình đóng gói Android
  - 3.4. Tổng hợp hiện trạng tích hợp và đánh giá giải pháp kỹ thuật
    - 3.4.1. Đánh đổi kiến trúc: Instantiate/Destroy so với Object Pooling
    - 3.4.2. Trường hợp biên với EnemyDatabase.asset và dữ liệu Map1–Map3
    - 3.4.3. Tổng hợp các hạng mục cần bổ sung trước nghiệm thu
- CHƯƠNG 4: KIỂM THỬ VÀ ĐÁNH GIÁ HỆ THỐNG
  - 4.1. Kế hoạch, ma trận truy vết và kết quả kiểm thử chức năng
    - 4.1.1. Chiến lược kiểm thử và ma trận truy vết yêu cầu
    - 4.1.2. Kết quả chi tiết 18 kịch bản kiểm thử chức năng (TC-01 đến TC-18)
  - 4.2. Hiệu năng kỹ thuật, khảo sát người dùng và nhật ký sửa lỗi
    - 4.2.1. Khung đo hiệu năng FPS/RAM và khảo sát người dùng [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]
    - 4.2.2. Nhật ký 12 lỗi thực tế đã phát hiện và khắc phục (BUG-01 đến BUG-12)
  - 4.3. Đánh giá kết quả thực hiện so với mục tiêu đề tài
    - 4.3.1. Các kết quả kỹ thuật đạt được
    - 4.3.2. Các giới hạn và điểm tồn tại thực tế
- KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN
  - 1. Kết luận
  - 2. Hướng phát triển tiếp theo
- TÀI LIỆU THAM KHẢO
- PHỤ LỤC: ĐẶC TẢ THIẾT KẾ GAME (GDD) – SAVE EARTH
  - Phụ lục A. Tổng quan và bối cảnh sản phẩm (Mục 1 – 3)
  - Phụ lục B. Nhân vật, vũ khí và vòng lặp chơi (Mục 4 – 6)
  - Phụ lục C. Giao diện Pixel Art, âm thanh và cắt cảnh (Mục 7 – 9)
  - Phụ lục D. Kế hoạch kiểm thử, đo lường và lộ trình phát triển (Mục 10 – 12)

# DANH MỤC HÌNH ẢNH

- Hình 1.1. Ánh xạ khung phân tích MDA vào cấu trúc trò chơi Save Earth
- Hình 2.1. Kiến trúc tổng thể và phân nhóm 48 tệp mã nguồn C# trong Save Earth
- Hình 2.2. Vòng lặp chơi cốt lõi 6 bước từ chọn độ khó đến kết thúc trận
- Hình 2.3. Cấu trúc cắt cảnh mở đầu 4 hồi tiếng Việt (OpeningCutsceneController)
- Hình 2.4. Luồng tiến trình 3 màn chơi Green Meadow, Scorching Desert và Abyssal Volcano
- Hình 2.5. Hệ thống thực thể nhân vật chính, 4 loại quái thường và 3 thủ lĩnh trong Save Earth
- Hình 2.6. Đường cong hệ số máu quái theo bản đồ và 3 mức độ khó (MapDataSO x MapSelectionManager)
- Hình 2.7. Cơ chế bộ bài kỹ năng không lặp liên tiếp (Skill Deck) và bộ chiêu thức của 3 Boss
- Hình 2.8. Đặc tả 3 nhóm vũ khí tự động (Directional, Area, Spin) và thông số cấp khởi đầu/tối đa
- Hình 2.9. Bố cục màn hình Menu chính đồng bộ khung Pixel Art 9-slice
- Hình 2.10. Sơ đồ luồng giao diện người dùng từ Loading tới kết thúc
- Hình 3.1. Kết cấu khung cửa sổ 9-slice 24x24 và 5 tông màu nút bấm sinh bằng ProceduralArtHelper
- Hình 3.2. Giao diện các hộp thoại Hướng dẫn chơi, Chọn độ khó, Tạm dừng và Game Over
- Hình 3.3. Cắt cảnh thất bại và cắt cảnh chiến thắng kèm After Credits
- Hình 3.4. Minh họa giữ hướng nhìn khi dừng WASD và bố cục điều khiển cảm ứng MobileTouchControls
- Hình 4.1. Khung biểu đồ hiệu năng FPS và RAM PC/Android [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]
- Hình 4.2. Khung biểu đồ tổng hợp khảo sát người dùng thang đo Likert [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]
- Hình 4.3. Ảnh chụp ghi nhận các lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi khắc phục
- Hình PL.1. Trang tóm tắt định danh Tài liệu Thiết kế Game (GDD) Save Earth
- Hình PL.2. Hồ sơ Chiến binh Trái Đất (10 HP, MoveSpeed 2.7) và 3 vũ khí tự động
- Hình PL.3. Sơ đồ tiến trình 3 màn chơi – Auto-Save Continue và Bảng xếp hạng
- Hình PL.4. Lộ trình phát triển sản phẩm Save Earth qua 4 giai đoạn

# DANH MỤC BẢNG BIỂU

- Bảng 0.1. Danh mục các từ viết tắt sử dụng trong khóa luận
- Bảng 1.1. Bảng ánh xạ các tầng MDA trong thiết kế hệ thống Save Earth
- Bảng 1.2. Đối chiếu đặc trưng kỹ thuật giữa các sản phẩm cùng nhóm
- Bảng 2.1. Tổng hợp cấu trúc các lớp dữ liệu và giao diện cốt lõi trong dự án
- Bảng 2.2. Thiết kế bộ kỹ năng phân tầng theo màn chơi cho 3 Boss
- Bảng 3.1. Phân bổ 48 tệp mã nguồn C# và tài nguyên theo thư mục trong Save Earth
- Bảng 3.2. Cấu trúc dữ liệu lưu trữ ván chơi dở trong RunSaveManager.cs
- Bảng 4.1. Ma trận truy vết yêu cầu sang danh mục 18 kịch bản kiểm thử
- Bảng 4.2. Danh mục 18 kịch bản kiểm thử chức năng cho Save Earth (TC-01 đến TC-18)
- Bảng 4.3. Khung ghi nhận hiệu năng FPS và RAM từ Unity Profiler [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]
- Bảng 4.4. Biểu mẫu tổng hợp khảo sát trải nghiệm người dùng [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]
- Bảng 4.5. Nhật ký 12 lỗi thực tế đã xử lý trong quá trình phát triển Save Earth
- Bảng PL.1. Phụ lục A – Thông tin tổng quan, 3 bản đồ và cơ chế điều khiển
- Bảng PL.2. Phụ lục B – Đặc tả nhân vật, vũ khí, hệ thống quái và lưu trữ
- Bảng PL.3. Phụ lục C – Tiêu chuẩn đồ họa giao diện, âm thanh và cắt cảnh
- Bảng PL.4. Phụ lục D – Kế hoạch kiểm thử, đo lường thực nghiệm và phát hành

# DANH MỤC TỪ VIẾT TẮT

**Bảng 0.1. Danh mục các từ viết tắt sử dụng trong khóa luận**

| STT | Từ viết tắt | Thuật ngữ tiếng Anh đầy đủ | Giải nghĩa tiếng Việt |
| --- | --- | --- | --- |
| 1 | APK | Android Package Kit | Định dạng tệp đóng gói để cài đặt ứng dụng trên Android |
| 2 | BGM | Background Music | Nhạc nền phát liên tục theo từng cảnh hoặc sự kiện |
| 3 | DPS | Damage Per Second | Lượng sát thương trung bình gây ra trong một giây |
| 4 | EXP | Experience Points | Điểm kinh nghiệm thu thập từ quái thường để nâng cấp |
| 5 | FPS | Frames Per Second | Số khung hình hiển thị được trong một giây |
| 6 | GDD | Game Design Document | Tài liệu mô tả thiết kế và thông số trò chơi |
| 7 | HP | Health Points | Điểm sinh mệnh của nhân vật hoặc quái vật |
| 8 | HUD | Heads-Up Display | Lớp hiển thị thông tin trực tiếp trên màn hình chơi |
| 9 | MDA | Mechanics - Dynamics - Aesthetics | Khung phân tích gồm Cơ chế, Động lực và Mỹ học |
| 10 | PPU | Pixels Per Unit | Số điểm ảnh tương ứng một đơn vị chiều dài trong Unity |
| 11 | RAM | Random Access Memory | Bộ nhớ truy cập ngẫu nhiên tiêu thụ khi chạy ứng dụng |
| 12 | SDK | Software Development Kit | Bộ công cụ phát triển phần mềm cho nền tảng đích |
| 13 | SFX | Sound Effects | Hiệu ứng âm thanh ngắn gắn với hành động cụ thể |
| 14 | SO | ScriptableObject | Lớp lưu trữ tài sản dữ liệu tách rời khỏi đối tượng cảnh |
| 15 | TMP | TextMeshPro | Hệ thống hiển thị văn bản dùng phông chữ chuẩn trong Unity |
| 16 | UI | User Interface | Giao diện tương tác giữa người chơi và hệ thống |
| 17 | URP | Universal Render Pipeline | Đường ống kết xuất đa nền tảng mặc định trên Unity 6 |

# MỞ ĐẦU

## 1. Lý do chọn đề tài

Dòng game hành động sinh tồn 2D với cơ chế tự động kích hoạt vũ khí theo chu kỳ (phổ biến sau tựa game Vampire Survivors) tập trung yêu cầu thao tác vào việc di chuyển né tránh, chọn góc đứng và kết hợp nâng cấp qua từng màn chơi. Cấu trúc điều khiển tối giản giúp người chơi dễ tiếp cận trên cả bàn phím máy tính lẫn cần điều khiển ảo trên màn hình cảm ứng điện thoại, giảm bớt rào cản nhập liệu khi nhịp độ trận đấu tăng cao.

Ở góc độ kỹ thuật phần mềm, bài toán xây dựng một trò chơi sinh tồn 2D hoàn chỉnh đặt ra nhiều yêu cầu xử lý thực tế: tổ chức dữ liệu màn chơi và quái vật sao cho dễ cân chỉnh mà không sửa đổi mã nguồn, quản lý trạng thái vòng đời đối tượng qua nhiều cảnh, đồng bộ hiển thị số máu nguyên trên thanh HUD, xử lý va chạm xuyên vật cản trong thời gian lướt `Dash`, và thiết kế giao diện tiếng Việt đồng nhất theo phong cách đồ họa Pixel Art. Đề tài xây dựng trò chơi Save Earth trên Unity 6 được chọn nhằm giải quyết có hệ thống các bài toán kỹ thuật này và kiểm chứng tính khả thi khi biên dịch hướng mục tiêu Android.

## 2. Mục tiêu và phạm vi nghiên cứu

Đề tài xác định bốn mục tiêu kỹ thuật chính trong phạm vi thời gian thực hiện khóa luận:

- Thiết kế và cài đặt vòng lặp chơi hoàn chỉnh cho 3 màn liên tiếp (Màn 1, Màn 2, Màn 3) kèm 3 độ khó (`Easy`, `Normal`, `Hard`), hệ thống 3 Boss có kỹ năng riêng theo từng màn và 3 nhóm vũ khí tự động (`DirectionalWeapon`, `SpinWeapon`, `AreaWeapon`).
- Xây dựng cấu trúc tách dữ liệu cấu hình khỏi mã điều khiển thông qua cặp `ScriptableObject` (`EnemyDatabaseSO`, `MapDataSO`, `WeaponDataSO`), cho phép nhân hệ số quái vật theo từng bản đồ và độ khó tại thời điểm sinh quái.
- Hoàn thiện luồng trải nghiệm liên cảnh: màn hình nạp tài nguyên (`LoadingController`), cắt cảnh mở đầu tiếng Việt 4 hồi (`OpeningCutsceneController`), hiệu ứng đáp xuống và chuyển màn qua cột sáng (`SkyBeamTransition`), cắt cảnh thất bại (`DefeatCutsceneTransition`), cắt cảnh chiến thắng kèm danh sách tác giả (`EndingCutsceneController`), bảng hướng dẫn tân thủ và thành phần chỉnh âm lượng dạng 2 lớp ảnh `Image.Type.Filled`.
- Cấu hình hệ thống điều khiển cảm ứng (`MobileTouchControls`), khóa tốc độ khung hình mục tiêu `60 FPS`, ngăn tắt màn hình trên thiết bị di động và thiết lập bộ kiểm thử chức năng cùng khung đo hiệu năng để đánh giá sản phẩm trước khi bảo vệ.
Phạm vi của đề tài giới hạn ở chế độ chơi đơn ngoại tuyến, lưu dữ liệu tiến trình ván dở và bảng xếp hạng cục bộ qua `PlayerPrefs` (không xây dựng máy chủ trực tuyến, tài khoản đăng nhập hay cơ chế mua vật phẩm).

## 3. Đối tượng và phương pháp nghiên cứu

Đối tượng nghiên cứu chính là kiến trúc thành phần (`Component-based Architecture`) trong Unity 6 kết hợp đường ống đồ họa URP 2D, hệ thống vật lý `Physics2D`, cơ chế tạo phông chữ động hỗ trợ dấu tiếng Việt trong TextMeshPro và quy trình xây dựng giao diện thích ứng đa độ phân giải.

Quá trình thực hiện áp dụng ba phương pháp song hành: phân tích tài liệu kỹ thuật và tham chiếu cấu trúc khóa luận mẫu của Khoa CNTT để đối chiếu yêu cầu; phát triển lặp theo từng mô-đun kết hợp ghi nhận nhật ký lỗi thực tế khi chạy trên Unity Play Mode; và kiểm thử hộp đen trên toàn bộ các ca kiểm thử chức năng để rà soát lỗi biên.

## 4. Ý nghĩa thực tiễn

Về mặt kỹ thuật, mã nguồn Save Earth minh họa cụ thể cách tổ chức dự án game 2D vừa gọn nhẹ về kiến trúc vừa đủ khả năng mở rộng nội dung: nhân bản cấu hình wave runtime để không làm hỏng tệp tài sản `.asset`, chuẩn hóa giao diện Pixel Art 9-slice từ code (`ProceduralArtHelper`) và tạo lớp fallback phông chữ tiếng Việt tại thời điểm chạy (`RuntimeFontHelper`) nhằm tránh lỗi mất dấu khi không dùng phông chữ đóng gói sẵn.

Về mặt học thuật, báo cáo đối chiếu minh bạch những điểm làm được, những trường hợp biên đã vá trong quá trình gỡ lỗi cũng như các hạn chế kiến trúc thực tế (ví dụ chưa áp dụng Object Pooling cho đạn hoặc chưa có số liệu đo đạc trực tiếp trên máy Android vật lý).

## 5. Bố cục khóa luận

- Chương 1: Trình bày cơ sở lý thuyết về thiết kế trò chơi 2D, khung MDA, nền tảng Unity 6 và khảo sát các sản phẩm cùng thể loại.
- Chương 2: Phân tích yêu cầu, kiến trúc tổng thể, mô hình dữ liệu `ScriptableObject`, hệ thống màn chơi, Boss, vũ khí và giao diện.
- Chương 3: Chi tiết cài đặt kỹ thuật các mô-đun cốt lõi, xử lý các trường hợp biên thực tế và tích hợp đa nền tảng Android.
- Chương 4: Trình bày kế hoạch kiểm thử chức năng, nhật ký các lỗi đã khắc phục, biểu mẫu đo hiệu năng FPS/RAM chờ thực nghiệm và đánh giá ưu nhược điểm.
- Kết luận & Phụ lục: Tổng kết kết quả đạt được, hướng phát triển tiếp theo, tài liệu tham khảo và phụ lục mã nguồn mẫu.

# CHƯƠNG 1: CƠ SỞ LÝ THUYẾT VÀ PHÂN TÍCH ĐỀ TÀI

## 1.1. Tổng quan về thiết kế trò chơi 2D và hệ thống sinh tồn

### 1.1.1. Vòng lặp chơi cốt lõi và đặc trưng thể loại hành động sinh tồn

Khác với nhóm game nhập vai hành động đòi hỏi người chơi bấm phím ra đòn, đỡ đòn (`Parry`) hoặc ngắt nhịp hoạt ảnh theo chuỗi liên hoàn, thể loại hành động sinh tồn tự động bắn chuyển toàn bộ áp lực thao tác sang bài toán định vị không gian. Vũ khí tự động kích hoạt theo bộ đếm hồi chiêu (`Cooldown`) độc lập, còn người chơi liên tục di chuyển để né va chạm, lựa chọn hướng xả đạn hiệu quả nhất cho từng món vũ khí và thu gom ngọc kinh nghiệm `EXP` rơi ra từ quái thường.

Tại mỗi ngưỡng `EXP`, hệ thống tạm dừng thời gian (`Time.timeScale = 0f`), mở bảng chọn nâng cấp vũ khí và áp dụng ngay chỉ số mới khi trận đấu tiếp tục. Sau các đợt quái kéo dài theo cấu hình của màn chơi, thủ lĩnh (gọi tắt là Boss) xuất hiện làm nút thắt kiểm tra khả năng sinh tồn: người chơi phải hạ Boss để chuyển qua màn kế tiếp hoặc hoàn thành Màn 3 để giành chiến thắng. Trong Save Earth, thiết kế này được điều chỉnh thêm hai quy ước: quái Boss khi bị hạ trả về `0 EXP` để tránh tăng cấp bất thường ở ngưỡng chuyển màn, và cấp độ vũ khí của người chơi được khởi tạo lại khi bước sang bản đồ mới (`ResetForNewStage`).

### 1.1.2. Áp dụng khung phân tích MDA trong thiết kế

Khung phân tích MDA chia quá trình thiết kế thành ba lớp liên kết nhân quả gồm Cơ chế, Động lực vận hành và Mỹ học trải nghiệm. Theo chiều thiết kế từ phía lập trình viên, từng lớp dữ liệu và quy tắc vật lý quy định trực tiếp tình huống phát sinh trong trận đấu. Theo chiều tiếp nhận từ phía người chơi, phản hồi thị giác, âm thanh và nhịp tăng sức ép tạo nên cảm giác thử thách khi phải né vòng vây.

![Hình 1.1. Ánh xạ khung phân tích MDA vào cấu trúc trò chơi Save Earth](figures/fig1_1_mda.png)
*Hình 1.1. Ánh xạ khung phân tích MDA vào cấu trúc trò chơi Save Earth*

**Bảng 1.1. Bảng ánh xạ các tầng MDA trong thiết kế hệ thống Save Earth**

| Tầng MDA | Thành phần trong Save Earth | Lớp / Tệp mã nguồn hiện thực |
| --- | --- | --- |
| Cơ chế | Di chuyển 4 hướng, lướt xuyên quái (`Dash`), vũ khí tự bắn theo chu kỳ, thu thập `EXP`, tính sát thương nguyên, lưu phiên dở `PlayerPrefs`. | `PlayerController.cs`, `Weapon.cs`, `DirectionalWeapon.cs`, `SpinWeapon.cs`, `AreaWeapon.cs`, `RunSaveManager.cs` |
| Động lực | Áp lực vây hãm theo wave, hiệu chỉnh chỉ số quái theo độ khó, Boss dùng kỹ năng ép di chuyển (lốc hút, nhảy đáp đất, đảo phím điều khiển). | `EnemySpawner.cs`, `MapDataSO.cs`, `BossController.cs`, `Map2BossController.cs`, `Map3BossController.cs` |
| Mỹ học | Đồ họa 2D Pixel Art giữ nét răng cưa (`FilterMode.Point`), cắt cảnh mở đầu/kết thúc/thất bại, rung camera và chớp đỏ khi trúng đòn. | `ProceduralArtHelper.cs`, `OpeningCutsceneController.cs`, `EndingCutsceneController.cs`, `Game Manager.cs` |

### 1.1.3. Giao diện người dùng và phản hồi chiến đấu

Khi mật độ kẻ địch trên màn hình tăng cao, người chơi rất khó phát hiện khoảnh khắc nhân vật mất máu nếu chỉ nhìn vào thanh trạng thái ở góc màn hình. Do đó, mỗi lần hàm `ApplyHealthDamage` trừ máu nhân vật cần đi kèm đồng bộ nhiều kênh tín hiệu ngắn: đổi sắc đỏ `hurtFlashColor` kèm nhấp nháy theo tần số `hurtBlinkFrequency = 26f` trong `0.22` giây, rung nhẹ camera (`0.14f` trong `0.16s`), nháy viền màn hình trên `UIController` (`0.34s`) và phát âm thanh bị thương có giới hạn tần suất tối thiểu `0.12s` nhằm tránh rè loa khi nhiều quái chạm cùng khung hình.

Ở phần hiển thị số liệu sinh mệnh, hệ thống ban đầu sử dụng phép tính máu dạng số thực khiến chuỗi ký tự hiển thị trên HUD xuất hiện các chữ số lẻ gây rối mắt (ví dụ `9.4475 / 10`). Trong phiên bản hoàn thiện, logic trừ máu và cập nhật HUD đều làm tròn về số nguyên tối thiểu `1` bằng `Mathf.RoundToInt`, giữ định dạng nhất quán dạng `9 / 10` và đồng thời hỗ trợ bảng hướng dẫn tân thủ ngay tại Menu chính để người chơi nắm rõ phím `WASD`, `Space` (`Dash`) và cơ chế `EXP`.

### 1.1.4. Cân bằng thông số theo tiến trình ván chơi

Một ván chơi Save Earth đi qua 3 bản đồ kế tiếp nên chỉ số quái vật phải tăng vừa đủ giữa các giai đoạn và phân tách rõ 3 cấp độ khó. Hệ thống áp dụng công thức nhân hai tầng: lấy thông số gốc từ `EnemyDatabaseSO` nhân với hệ số từng bản đồ trong `MapDataSO` (có thể ghi đè riêng từng loại quái qua `enemyOverrides`), sau đó nhân tiếp với bộ hệ số độ khó từ `MapSelectionManager` (`Easy`, `Normal`, `Hard`).

Việc lưu độ khó và bảng xếp hạng thời gian sinh tồn theo từng độ khó cho phép người mới tiếp cận ở mức `Easy` (`0.65x` máu và sát thương quái, `1.4x EXP`), trong khi người chơi muốn thử thách ở mức `Hard` phải đối mặt với `1.25x` máu và sát thương quái. Tuy vậy, cần lưu ý một đặc điểm hiện tại: `LeaderboardManager` chỉ sắp xếp 5 kỷ lục cao nhất theo thời gian sinh tồn giảm dần (`survivalTime`) chứ chưa phân biệt theo số màn vượt qua hay thời gian về đích nhanh nhất.

## 1.2. Nền tảng công nghệ và công cụ phát triển

### 1.2.1. Tổng quan về Unity 6 và hệ thống kết xuất 2D (URP 2D)

Dự án được phát triển trên nền tảng Unity 6 (dòng `6000.x`) với đường ống kết xuất URP cấu hình cho không gian 2D. Kiến trúc thực thể theo mô hình hợp phần cho phép gắn tách biệt các script xử lý lên từng `GameObject`, như tách rời `Enemy` (di chuyển, nhận sát thương, lật sprite) khỏi các lớp hành vi thủ lĩnh thực thi giao diện `IBossController`. Nhờ giao diện này, mỗi màn chơi sử dụng một bộ điều khiển Boss riêng biệt mà không làm phình to mã nguồn lớp quái thường.

Để đảm bảo hình ảnh Pixel Art không bị mờ nhòe khi phóng to trên các độ phân giải màn hình khác nhau, các tài nguyên tạo từ code trong `ProceduralArtHelper` đều thiết lập chế độ lọc điểm ảnh gần nhất (`FilterMode.Point`) và đóng gói viền `9-slice` (`border = 6, 6, 6, 6`) cho khung hộp thoại kích thước gốc `24x24` pixel.

### 1.2.2. Ngôn ngữ lập trình C# và quản lý bộ nhớ trong Unity

Toàn bộ logic trò chơi viết bằng ngôn ngữ C#, sử dụng các tiện ích bất đồng bộ gọn nhẹ bằng `Coroutine` cho chuỗi chuyển cảnh, kỹ năng Boss nhiều pha và bộ đếm thời gian hồi sinh `Continue` khi `Time.timeScale = 0f`. Để giảm chi phí tìm kiếm thành phần lặp lại mỗi khung hình, các bộ quản lý trung tâm (`GameManager`, `PlayerController`, `AudioController`, `UIController`) áp dụng mẫu `Singleton` tĩnh kèm kiểm tra trùng lặp khi khởi tạo.

Về mặt quản lý bộ nhớ, dự án lựa chọn giải pháp gọi `Instantiate` và `Destroy` trực tiếp cho đạn vũ khí và quái vật thay vì tự xây dựng Object Pool. Cách làm này giúp logic xóa sạch toàn bộ vật thể khi reset màn (`ResetWeaponState`) đơn giản và ít lỗi tham chiếu tồn dư hơn, nhưng đánh đổi bằng áp lực bộ thu gom rác bộ nhớ (GC) khi vũ khí như `DirectionalWeapon` đạt cấp cao nhất (`cooldown = 0.2s`) hoặc khi hàng chục quái xuất hiện đồng thời.

### 1.2.3. Hệ thống âm thanh, xử lý vật lý 2D và camera

Hệ thống âm thanh quản lý qua hai nhóm kênh `AudioMixer` riêng biệt là `MusicVol` (`BGM`) và `SFXVol` (`SFX`). Thay vì ánh xạ tuyến tính từ giá trị giao diện `[0, 1]` sang decibel, `AudioController` sử dụng hàm logarit chuẩn tai người (`Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f`), kèm hiệu ứng chuyển mượt `0.4` giây khi đổi nhạc nền giữa các màn và khi bước vào trận đánh Boss.

Hệ thống vật lý sử dụng `Rigidbody2D` với thuộc tính vận tốc mới trên Unity 6 (`rb.linearVelocity`) kết hợp `Collider2D.excludeLayers` khi người chơi kích hoạt `Dash` nhằm chỉ bỏ qua lớp va chạm `"Enemies"` mà vẫn giữ va chạm tường giới hạn bản đồ. Camera điều khiển thông qua Cinemachine: `GameManager` giữ kích thước nhìn mặc định `baseOrthographicSize = 8f`, nới rộng thêm `bossZoomOutAmount = 2f` với tốc độ `1.8f` khi có Boss xuất hiện và cộng trực tiếp dao động tắt dần lên `CinemachineFollow.FollowOffset` để tạo hiệu ứng rung mặt đất.

### 1.2.4. Định hướng đóng gói đa nền tảng sang Android

Nhằm chuẩn bị cho mục tiêu biên dịch sang tệp cài đặt `.apk` trên Android, dự án tách biệt phần nhận tín hiệu nhập liệu khỏi xử lý di chuyển: cần điều khiển ảo (`MobileTouchControls`, bán kính kéo tối đa `72px`) và nút `Dash` cảm ứng tự động hiển thị khi `Application.isMobilePlatform` đúng, khi biên dịch với cờ `UNITY_ANDROID || UNITY_IOS`, hoặc ngay khi phát hiện thao tác chạm (`Input.touchCount > 0`). `LoadingController` chủ động khóa tốc độ khung hình ở mức `60 FPS` (`Application.targetFrameRate = 60`) và bật `SleepTimeout.NeverSleep` để giữ sáng màn hình.

Điểm cần rà soát bổ sung nằm ở khâu nghiệm thu bản dựng: mã nguồn sẵn sàng hỗ trợ Android nhưng tại thời điểm lập báo cáo chưa ghi nhận hồ sơ kiểm thử vật lý bằng Android Profiler cũng như xác nhận phiên bản `Android SDK/NDK` và tệp `.apk` thực tế trên máy thật `[CẦN BỔ SUNG / RÀ SOÁT: Ghi rõ phiên bản Unity Editor đầy đủ, Android SDK API Level mục tiêu và thông số thiết bị kiểm thử khi hoàn tất build APK]`.

## 1.3. Khảo sát hiện trạng và các sản phẩm tương đồng

### 1.3.1. Phân tích các sản phẩm hành động sinh tồn 2D tiêu biểu

Để định vị rõ phạm vi và đặc trưng kỹ thuật của Save Earth, bảng 1.2 tổng hợp so sánh ngắn gọn giữa hai tựa game hành động sinh tồn tiêu biểu (Vampire Survivors và Brotato), hệ thống tham chiếu Knight of Dungeon trong đề cương mẫu và Save Earth.

**Bảng 1.2. Đối chiếu đặc trưng kỹ thuật giữa các sản phẩm cùng nhóm**

| Tiêu chí so sánh | Vampire Survivors | Brotato | Knight of Dungeon (Mẫu khoa) | Save Earth (Đề tài) |
| --- | --- | --- | --- | --- |
| Góc nhìn & đồ họa | 2D từ trên xuống, Pixel Art | 2D từ trên xuống, Vector/Cartoon | 2D Pixel Art, đấu trường Dungeon | 2D từ trên xuống, Pixel Art |
| Cơ chế tấn công | Tự động hoàn toàn theo chu kỳ | Tự động hoặc ngắm thủ công | Đánh cận chiến 3 nhịp, giữ cự ly | Tự động 3 nhóm vũ khí theo chu kỳ |
| Kỹ năng né tránh | Di chuyển thuần túy | Di chuyển, chỉ số né tránh | `Dash` có dư ảnh + `Parry` phản đòn | `Dash` lướt xuyên quái (`4s` hồi chiêu) |
| Cấu trúc màn chơi | Bản đồ mở 30 phút/ván | Đấu trường cố định 20 wave | Đấu trường phòng nối tiếp + Boss | 3 màn tuyến tính + Boss riêng mỗi màn |
| Dẫn truyện & Cắt cảnh | Tối giản, chủ yếu mô tả vật phẩm | Không có cắt cảnh | Tập trung cơ chế chiến đấu & phản hồi | Mở đầu 4 hồi, chuyển màn, thua, kết thúc |

### 1.3.2. Các giới hạn thường gặp và định hướng giải pháp cho Save Earth

Qua quá trình khảo sát thực tế sản phẩm mẫu và xây dựng bản thử nghiệm đầu tiên của Save Earth, đề tài nhận diện bốn vấn đề kỹ thuật cần xử lý dứt điểm bằng giải pháp mã nguồn cụ thể:

- Mất dấu khi dùng phông chữ Pixel tiếng Anh với lời thoại tiếng Việt: Khắc phục bằng `RuntimeFontHelper` tự tạo phông TextMeshPro động từ chuỗi phông hệ thống (`Segoe UI`, `Roboto`, `Noto Sans`, `Arial`, `Tahoma`) thay vì giữ phông ASCII gốc bị ô vuông.
- Hướng mặt nhân vật và lật sprite quái bị ngược: Chuẩn hóa điều kiện lật theo vị trí X tương đối kết hợp cờ `invertFlipX` trên `Enemy` và giữ nguyên hướng nhìn ngang cuối cùng khi người chơi thả phím di chuyển thay vì ép nhân vật quay mặt xuống dưới.
- Thanh Slider mặc định lệch tông mỹ thuật Pixel Art và số máu thập phân gây nhiễu: Thay thế slider âm lượng bằng thành phần 2 lớp ảnh `FilledVolumeBar` sử dụng `Image.Type.Filled` hỗ trợ kéo-chạm trực tiếp, đồng thời quy đổi sát thương nhận vào sang số nguyên cho cả biến logic và nhãn hiển thị.
- Chuyển cảnh đột ngột và thiếu hướng dẫn tân thủ: Bổ sung màn hình chờ `LoadingController` hai chế độ, cắt cảnh mở đầu tiếng Việt, hiệu ứng cột sáng đón/đáp nhân vật (`SkyBeamTransition`) và hộp thoại hướng dẫn điều khiển hiển thị ngay tại Menu chính.

# CHƯƠNG 2: PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG GAME SAVE EARTH

## 2.1. Ý tưởng cốt lõi và tổng quan thiết kế

Save Earth đặt người chơi vào vai chiến binh bảo vệ Trái Đất đi qua 3 khu vực chiến trường kế tiếp, đối đầu với từng đội quân quái vật và thủ lĩnh đại diện ở cuối mỗi màn chơi. Thay vì dừng lại ở một cảnh đấu duy nhất, cấu trúc trò chơi đóng gói thành một chu trình khép kín từ lúc mở ứng dụng: Loading khởi động -> Cắt cảnh mở đầu (4 hồi) -> Menu chính (kèm Bảng hướng dẫn) -> Chọn độ khó -> Loading vào trận -> Chiến đấu qua 3 màn -> Cắt cảnh chiến thắng kèm thông tin tác giả -> Quay về Menu chính.

> **Điểm sai khác cấu trúc cần lưu ý so với hệ thống tham chiếu của khoa**
> - Hệ thống tham chiếu (Knight of Dungeon) nhấn mạnh chiến đấu cận chiến thủ công, chuỗi 3 đòn đánh, cơ chế Parry, HitStop và cây thẻ nội tại.
> - Save Earth giữ khung điều hướng 2D trên không gian đấu trường nhưng chuyển cơ chế chiến đấu sang bắn/tỏa vũ khí tự động (3 loại vũ khí chính), không sử dụng Parry hay HitStop mà tập trung vào điều hướng, kỹ năng Dash xuyên quái và bộ kỹ năng ép sân riêng biệt cho 3 Boss.
> - Luồng trò chơi bổ sung 3 màn chơi nối tiếp trong cùng cảnh Gameplay thông qua trình quản lý bản đồ, lưu phiên chơi dở cục bộ và chuỗi cắt cảnh hoàn chỉnh.

## 2.2. Kiến trúc hệ thống và mô hình dữ liệu

### 2.2.1. Kiến trúc tổng thể và sơ đồ phụ thuộc mô-đun

Mã nguồn trong thư mục `Assets/Scripts` gồm 48 tệp C# tổ chức theo cấu trúc thư mục: nhóm gốc `Assets/Scripts/` (5 tệp điều khiển lõi `Game Manager.cs`, `PlayerController.cs`, `UIController.cs`, `AudioController.cs`, `AudioSettingsUI.cs`), `Assets/Scripts/Enemy/` (7 tệp quái và Boss) kèm `Enemy/Data/` (2 tệp `EnemyDatabaseSO.cs`, `MapDataSO.cs`), `Assets/Scripts/Weapons/` (8 tệp vũ khí tự động) kèm `Weapons/Data/` (1 tệp `WeaponDataSO.cs`) và `Assets/Scripts/Utils/` (25 tệp cắt cảnh, lưu trữ, bảng xếp hạng, nghệ thuật quy trình và điều khiển cảm ứng).

![Hình 2.1. Kiến trúc tổng thể và phân nhóm 48 tệp mã nguồn C# trong Save Earth](figures/fig2_9_architecture.png)
*Hình 2.1. Kiến trúc tổng thể và phân nhóm 48 tệp mã nguồn C# trong Save Earth*

![Hình 2.2. Vòng lặp chơi cốt lõi 6 bước từ chọn độ khó đến kết thúc trận](figures/fig2_4_core_loop.png)
*Hình 2.2. Vòng lặp chơi cốt lõi 6 bước từ chọn độ khó đến kết thúc trận*

Sự tách bạch giữa dữ liệu tĩnh (`ScriptableObject`) và trạng thái động (`Runtime`) giúp thiết kế giữ được tính an toàn cho tệp tài sản gốc. Khi `EnemySpawner.LoadMap(MapDataSO)` nạp một bản đồ mới, danh sách `WaveConfig` không được sửa trực tiếp mà được sao chép từng phần tử sang danh sách `runtimeWaves` để giảm bộ đếm thời gian (`spawnCounter`, `duration`) trong trận. Bảng 2.1 liệt kê cấu trúc các lớp dữ liệu chính đang vận hành.

**Bảng 2.1. Tổng hợp cấu trúc các lớp dữ liệu và giao diện cốt lõi trong dự án**

| Tên lớp / Kiểu dữ liệu | Vai trò thiết kế | Các trường / Thuộc tính cốt lõi |
| --- | --- | --- |
| `EnemyDatabaseSO` | Từ điển thông số gốc toàn bộ loại quái | Danh sách `EnemyDefinition` (`enemyId`, `enemyName`, `enemyPrefab`, `destroyEffect`, `baseHealth`, `baseMoveSpeed`, `baseDamage`, `baseExperience`, `pushTime`) |
| `MapDataSO` | Cấu hình từng bản đồ và hệ số nhân màn chơi | `mapId`, `mapName`, `healthMultiplier`, `damageMultiplier`, `speedMultiplier`, `expMultiplier`, danh sách `waves` (`WaveConfig`), `enemyOverrides` |
| `WeaponDataSO` | Bảng cấp độ vũ khí dạng tài sản (tùy chọn bổ sung cho `stats` gắn trực tiếp trên scene) | `weaponId`, `weaponName`, `weaponImage`, `basicDescription`, danh sách `stats` (`cooldown`, `duration`, `damage`, `range`, `speed`, `amount`, `description`) |
| `RunSaveData` | Ảnh chụp trạng thái ván đấu đang diễn ra | Vị trí nhân vật, máu hiện tại/tối đa, cấp độ, `EXP`, độ khó, chỉ số màn, `WeaponSaveData[]`, `WaveSaveData[]`, `EnemySaveData[]` |
| `IBossController` | Giao diện chuẩn hóa kích hoạt thủ lĩnh | Phương thức `OnBossActivated(Enemy owner)` cho phép gắn độc lập 3 bộ hành vi Boss theo màn |

### 2.2.2. Quản lý trạng thái trò chơi và lưu phiên chơi dở

Vòng đời một phiên chơi đi qua năm trạng thái chính trong `GameManager` (`Assets/Scripts/Game Manager.cs`): Khởi động/Chơi từ đầu, Đang chiến đấu (`Time.timeScale = 1f`), Tạm dừng hoặc Chọn thẻ nâng cấp (`Time.timeScale = 0f`), Chuyển màn (`IsTransitioningStage = true`), và Kết thúc (Thắng hoặc Thua). Từng trạng thái được bảo vệ bằng cờ khóa tương tác nhằm ngăn xung đột sự kiện, chẳng hạn bỏ qua bộ đếm tự lưu mỗi 5 giây (`AutoSaveInterval = 5f`) nếu nhân vật đang bay lên cột sáng, đã tử vong (`hasDied`), đã thắng (`hasWon`) hoặc đang chơi lại (`isRestarting`).

Khi người chơi mở lại game và nhấn `Continue` ở Menu chính, `RunSaveManager` giải mã chuỗi JSON lưu trong khóa `PlayerPrefs` (`ActiveRunSave_V1`) bao gồm 4 cấu trúc tuần tự hóa (`RunSaveData`, `WeaponSaveData`, `WaveSaveData`, `EnemySaveData`). Khi người chơi kết thúc ván (thất bại ở `GameOver()` hoặc hoàn thành Màn 3 ở `OnStageCleared()`), hệ thống gọi `RunSaveManager.ClearSave()` để xóa dữ liệu ván cũ trước khi ghi điểm vào bảng xếp hạng.

## 2.3. Thiết kế thế giới và hệ thống màn chơi

### 2.3.1. Cấu trúc kịch bản dẫn nhập, 3 màn chơi và cắt cảnh kết thúc

Luồng kịch bản xuyên suốt các cảnh được thiết kế nhằm kết nối ngữ cảnh cốt truyện với nhịp chuyển cảnh mượt mà giữa các bản đồ:

- Cảnh khởi động (`LoadingScene`): Hiển thị thanh tiến trình nạp ở chế độ mở đầu tối thiểu `2.35s` cùng mẹo hệ thống (`BootTips`).
- Cắt cảnh mở đầu (`OpeningCutsceneController`): Gồm 4 hồi tiếng Việt (Hồi I: Bầu trời yên bình; Hồi II: Ba thủ lĩnh hắc ám giáng lâm; Hồi III: Ánh sáng hy vọng; Act 4: Chiến binh xuất trận cùng logo game), cho phép bỏ qua bất cứ lúc nào qua nút UI hoặc phím `Space`/`Return`/`Escape`.
- Menu chính & Chọn độ khó -> Màn chờ trước trận: `LoadingController.RequestGameplayLoading` chuyển sang chế độ nạp `2.5s` hiển thị mẹo tiếng Việt (`GameplayTips`) trước khi nạp cảnh chiến đấu; ngay khi vào trận, `SkyBeamTransition.PlayHeroArrival` tạo hiệu ứng nhân vật đáp từ trên trời xuống đấu trường.
- Chuyển màn Màn 1 -> Màn 2 -> Màn 3: Khi hạ hết Boss cuối màn, `OnStageCleared` kích hoạt `SkyBeamTransition.Play` để thu nhân vật lên không trung, nạp bản đồ tiếp theo trong lúc chớp sáng màn hình và đưa nhân vật đáp xuống vùng chiến đấu mới.
- Cắt cảnh kết thúc & Thất bại: Thất bại chạy `DefeatCutsceneTransition` (`3.35s`, mở nút bỏ qua sau `0.45s`) kèm hiệu ứng tàn lửa/linh hồn trước khi hiện bảng Game Over; chiến thắng Màn 3 chuyển sang `EndingCutscene` 4 pha (`CHAPTER FINALE - DAWN OF PEACE`, cảnh Trái Đất phục hồi cùng 5 chùm pháo hoa, biểu ngữ chiến thắng và phần After Credits ghi tên Đặng Quang Huy cùng giảng viên hướng dẫn Th.S Nguyễn Minh Đức).

![Hình 2.3. Cấu trúc cắt cảnh mở đầu 4 hồi tiếng Việt (OpeningCutsceneController)](figures/fig2_2_opening_cutscene.png)
*Hình 2.3. Cấu trúc cắt cảnh mở đầu 4 hồi tiếng Việt (OpeningCutsceneController)*

![Hình 2.4. Luồng tiến trình 3 màn chơi Green Meadow, Scorching Desert và Abyssal Volcano](figures/fig2_7_level_layout.png)
*Hình 2.4. Luồng tiến trình 3 màn chơi Green Meadow, Scorching Desert và Abyssal Volcano*

### 2.3.2. Thiết kế dữ liệu bản đồ (MapDataSO), sinh quái và quy tắc không cộng EXP từ Boss

Trong hệ thống sinh quái (`EnemySpawner`), việc tính chỉ số thực tế cho mỗi quái vật sinh ra qua hàm `TryBuildScaledEnemy` tuân theo hai bước nhân tuần tự. Trước hết, lớp đọc thông số gốc từ `EnemyDatabase.asset` (`enemy1` Dơi: `4 HP / 1 DMG / 2 EXP`; `enemy2` Bướm: `7 HP / 1 DMG / 3 EXP`; `enemy3` Vỏ Sò: `12 HP / 2 DMG / 4 EXP`; `energy_enemy` Ninjask bắn tầm xa: `10 HP / 1 DMG / 4 EXP`; `boss1`: `650 HP`; `boss2` Gardevoir Boss: `675 HP`; `boss3` Blaziken Boss: `700 HP`), nhân với hệ số từng `MapDataSO` (`Map1.asset` Green Meadow: `0.85x HP / 0.85x DMG / 0.9x Speed / 1.2x EXP`; `Map2.asset` Scorching Desert: `1.05x HP / 1.0x DMG / 1.0x Speed / 1.3x EXP`; `Map3.asset` Abyssal Volcano: `1.25x HP / 1.15x DMG / 1.08x Speed / 1.5x EXP`), sau đó nhân tiếp với bộ hệ số độ khó từ `MapSelectionManager` (`Easy`: máu `0.65`, sát thương `0.65`, tốc độ `0.85`, kinh nghiệm `1.4`; `Normal`: `0.85 / 0.85 / 0.95 / 1.15`; `Hard`: `1.25 / 1.25 / 1.10 / 1.25`).

Cả 3 bản đồ đều cấu hình 6 đợt sinh quái tuần tự (tổng 65 kẻ địch ở Màn 1, 70 kẻ địch ở Màn 2 và 75 kẻ địch ở Màn 3 gồm đợt Boss cuối). Đáng chú ý, trong `EnemyDatabase.asset` ban đầu ba Boss vẫn mang trường `baseExperience` lần lượt là `25`, `30` và `40`. Để xử lý yêu cầu loại bỏ kinh nghiệm khi hạ thủ lĩnh mà không phá hỏng tương thích dữ liệu cũ, mã nguồn đặt hai lớp chặn tại runtime: hàm `SetIsBoss(true)` ép `experienceToGive = 0`, và hàm `Enemy.Init(EnemyRuntimeStats)` gán tường minh `experienceToGive = isBoss ? 0 : stats.experienceToGive`.

![Hình 2.5. Hệ thống thực thể nhân vật chính, 4 loại quái thường và 3 thủ lĩnh trong Save Earth](figures/fig2_3_entities_showcase.png)
*Hình 2.5. Hệ thống thực thể nhân vật chính, 4 loại quái thường và 3 thủ lĩnh trong Save Earth*

![Hình 2.6. Đường cong hệ số máu quái theo bản đồ và 3 mức độ khó (MapDataSO x MapSelectionManager)](figures/fig2_6_difficulty_curve.png)
*Hình 2.6. Đường cong hệ số máu quái theo bản đồ và 3 mức độ khó (MapDataSO x MapSelectionManager)*

### 2.3.3. Thiết kế 3 Boss và bộ kỹ năng phân tầng theo màn

Mỗi màn chơi kết thúc bằng một thủ lĩnh triển khai giao diện `IBossController` với chu kỳ kỹ năng riêng nhằm buộc người chơi thay đổi cách di chuyển:

**Bảng 2.2. Thiết kế bộ kỹ năng phân tầng theo màn chơi cho 3 Boss**

| Thủ lĩnh (Màn) | Bộ điều khiển C# | Thông số thời gian | Danh sách kỹ năng & Cơ chế tác động |
| --- | --- | --- | --- |
| Boss Màn 1 | `BossController` | `initialDelay = 4.5s`<br>`cooldown = 3.2s` | 1. `Teleport`: dịch chuyển trong `0.35s` tới cự ly `2.4–3.6` đơn vị.<br>2. `RadialBarrage`: bắn `12` viên đạn tỏa tròn, tốc độ `4.8`, hệ số sát thương `0.7`.<br>3. `InvulnerableShield`: bật khiên bất tử đường kính `3.05` trong `3.5s`.<br>4. `BlindPlayer`: làm tối tầm nhìn người chơi trong `3.0s`. |
| Boss Màn 2 | `Map2BossController` | `initialDelay = 3.2s`<br>`cooldown = 2.9s` | 1. `GravityPullVortex`: xoáy hút `2.6s`, lực `3.35`, bán kính `3.35`, gây sát thương mỗi `0.42s` (hệ số `0.45`).<br>2. `PurpleEnergyOrb`: tụ năng lượng `1.15s` (`0.25x -> 1.65x`), bắn tốc độ `7.6`, hệ số sát thương `1.3`.<br>3. `SkyDiveSlam`: bay cao `11.5f`, bám mục tiêu `2.0s`, lao xuống trong `0.24s` gây nổ vùng bán kính `2.55f` (hệ số `1.45`), rung camera `0.26f / 0.30s` + xung va chạm `-0.32f / 0.28s`.<br>4. `ReverseControls`: gồng `0.45s` rồi đảo ngược phím điều khiển trong `3.0s`. |
| Boss Màn 3 | `Map3BossController` | `initialDelay = 4.5s`<br>`cooldown = 2.8s` | 1. `FireballVolley`: bắn chùm `3` cầu lửa lệch góc `18°`, tốc độ `5.6`, hệ số `0.75`.<br>2. `ChargeCombo`: lao nhanh tốc độ `16.5f`, tung liên hoàn `3` đòn bán kính `2.6`, hệ số `0.7`.<br>3. `BurnAura`: vòng thiêu đốt `5.0s` bán kính `3.8`, trừ `1 HP` mỗi `0.85s`.<br>4. `IntimidatingRoar`: tiếng gầm làm chậm tốc độ di chuyển còn `0.45x` trong `3.5s`. |

![Hình 2.7. Cơ chế bộ bài kỹ năng không lặp liên tiếp (Skill Deck) và bộ chiêu thức của 3 Boss](figures/fig2_10_boss_ai.png)
*Hình 2.7. Cơ chế bộ bài kỹ năng không lặp liên tiếp (Skill Deck) và bộ chiêu thức của 3 Boss*

## 2.4. Thiết kế cơ chế chiến đấu và tiến trình nâng cấp

### 2.4.1. Điều khiển nhân vật, hướng mặt khi dừng di chuyển và kỹ năng lướt

Nhân vật (`playerMaxHealth = 10`, `moveSpeed = 2.7` trong `Game.unity`) di chuyển tự do trên mặt phẳng 2D thông qua vector đầu vào hợp nhất từ bàn phím (WASD/Mũi tên) hoặc cần điều khiển cảm ứng. Ở bản cài đặt ban đầu, bộ điều khiển Animator đặt lại hướng nhìn xuống dưới khi vector nhập liệu bằng 0. Thiết kế sửa đổi yêu cầu `PlayerController` lưu lại hướng di chuyển cuối cùng khác không mỗi khi người chơi thả phím, giúp nhân vật giữ đúng tư thế đối mặt theo hướng vừa chạy.

Kỹ năng lướt `Dash` có vận tốc `dashSpeed = 11f`, thời gian hiệu lực `0.22s`, thời gian hồi `4.0s` và sinh hạt bụi nền theo chu kỳ `0.03s`. Trong suốt thời gian lướt, thay vì tắt hoàn toàn `Collider2D` (vốn có thể khiến nhân vật văng ra ngoài biên tường bản đồ), hệ thống dùng phép OR bit trên `bodyCollider.excludeLayers` với mặt nạ lớp `"Enemies"` để lướt xuyên thân quái mà vẫn va chạm hợp lệ với tường bao.

### 2.4.2. Hệ thống 3 nhóm vũ khí tự động và nâng cấp bằng EXP

Toàn bộ vũ khí trong Save Earth kế thừa lớp trừu tượng `Weapon` (hỗ trợ đọc `WeaponDataSO` qua `ApplyWeaponData()` và xóa sạch thực thể con qua `ResetWeaponState()`). Trong thực tế `Game.unity`, thông số từng cấp độ của 3 vũ khí được gán trực tiếp trên danh sách `stats` của từng thành phần vũ khí gắn vào nhân vật. Mỗi khi thanh `EXP` đầy, giao diện mở bảng chọn 3 thẻ nâng cấp để người chơi mở khóa hoặc tăng cấp cho:

- Vũ khí định hướng (`DirectionalWeapon` — 11 cấp): Phóng cầu năng lượng theo hướng chỉ định (`Lv1`: `1` cầu, sát thương `4`, `cooldown = 0.9s`, tốc độ `6`; `Lv11`: `4` cầu liên hoàn, `cooldown = 0.2s`, tốc độ `9`).
- Vũ khí xoay quanh thân (`SpinWeapon` — 12 cấp): Tạo các quả cầu quay quanh nhân vật (`Lv1`: `1` cầu, sát thương `2`, bán kính `1.5`, `cooldown = 5s`; `Lv12`: `10` cầu, sát thương `5`, bán kính `4.0`).
- Vũ khí vùng ảnh hưởng (`AreaWeapon` — 11 cấp): Tạo vùng sát thương xung quanh nhân vật (`Lv1`: sát thương `1`, bán kính `0.7`, `cooldown = 5s`, nhịp `0.5s`; `Lv11`: sát thương `4`, bán kính `1.6`, `cooldown = 4s`, nhịp `0.3s`).
Thiết kế đặt `ResetForNewStage()` gọi `ResetWeaponState()` đưa cấp vũ khí về `0` khi bước sang màn mới tạo áp lực nâng cấp lại bộ vũ khí ở đầu màn sau, giúp cân bằng độ khó giữa đầu Màn 2, Màn 3 với lượng quái mở màn còn thưa.

![Hình 2.8. Đặc tả 3 nhóm vũ khí tự động (Directional, Area, Spin) và thông số cấp khởi đầu/tối đa](figures/fig2_5_weapons.png)
*Hình 2.8. Đặc tả 3 nhóm vũ khí tự động (Directional, Area, Spin) và thông số cấp khởi đầu/tối đa*

## 2.5. Thiết kế giao diện người dùng và âm thanh

### 2.5.1. Hệ thống giao diện Pixel Art, thanh máu làm tròn nguyên và bảng hướng dẫn

Hệ thống giao diện được thống nhất bằng `ProceduralArtHelper` dựng trực tiếp kết cấu hộp `24x24` nền tối `#1C263B` viền góc vát 3 bước phong cách máy chơi game cầm tay cổ điển (GBA) và nút bấm nổi khối `24x16` mà không phụ thuộc vào nhiều file ảnh rời. Các thành phần `PauseMenuVisualsController`, `GameOverVisualsController`, `MainMenuModalStyler` và `MainMenuTutorialController` tự động áp dụng bộ khung đồng nhất kèm hai giải pháp sửa lỗi trực quan: bỏ hiển thị dòng tên giảng viên hướng dẫn trên thanh nền màn hình chính theo góp ý phản biện (chuyển thông tin tác giả và giảng viên hướng dẫn vào mục `About` tách biệt cũng như phần After Credits cuối game), và gắn font fallback đầy đủ cho nút đóng trên bảng hướng dẫn tân thủ.

![Hình 2.9. Bố cục màn hình Menu chính đồng bộ khung Pixel Art 9-slice](figures/fig2_1_menu_showcase.png)
*Hình 2.9. Bố cục màn hình Menu chính đồng bộ khung Pixel Art 9-slice*

### 2.5.2. Thành phần điều chỉnh âm lượng Filled Image và âm thanh theo bối cảnh

Để bỏ thanh `Slider` mặc định của Unity vốn khó đồng bộ viền Pixel Art, dự án thiết kế thành phần `FilledVolumeBar` cài đặt sẵn hai giao diện `IPointerDownHandler` và `IDragHandler`. Thành phần xếp chồng hai lớp `Image`: ảnh nền phía sau và ảnh phủ màu phía trước đặt `Image.Type.Filled` theo chiều ngang (`FillMethod.Horizontal`), cho phép người chơi bấm hoặc kéo trực tiếp bằng chuột lẫn ngón tay trên màn hình cảm ứng để chỉnh giá trị `MusicVol` và `SFXVol` (cập nhật qua `AudioSettingsUI`).

![Hình 2.10. Sơ đồ luồng giao diện người dùng từ Loading tới kết thúc](figures/fig2_8_ui_flow.png)
*Hình 2.10. Sơ đồ luồng giao diện người dùng từ Loading tới kết thúc*

## 2.6. Thiết kế tối ưu và kiểm soát rủi ro kỹ thuật

### 2.6.1. Đánh đổi kiến trúc: Instantiate/Destroy so với Object Pooling

Lựa chọn thiết kế tạo mới và hủy trực tiếp đối tượng đạn hoặc hạt bằng `Instantiate`/`Destroy` rút ngắn thời gian lập trình giai đoạn đầu và đảm bảo không bị rò rỉ đối tượng khi reset màn bằng `ResetForNewStage()`. Tuy nhiên, đây là một hạn chế có tính toán: khi tốc độ bắn đạt ngưỡng cao hoặc trong pha pháo hoa/bão đạn ở Màn 3, việc cấp phát bộ nhớ liên tục có thể làm tăng dao động thời gian khung hình trên thiết bị di động cấu hình thấp. Kiến trúc vẫn giữ điểm mở rõ ràng tại hàm sinh đạn của 3 lớp vũ khí để thay bằng kho tái sử dụng `ObjectPool<T>` của `UnityEngine.Pool` ở phiên bản nâng cấp.

### 2.6.2. Xử lý trường hợp biên trên di động và bộ đếm không phụ thuộc Time.timeScale

Nhiều luồng điều khiển quan trọng trong Save Earth diễn ra khi trận đấu đang tạm dừng (`Time.timeScale = 0f`), bao gồm bộ đếm lùi `3..2..1` khi người chơi bấm tiếp tục từ bảng Pause (`ContinueCountdownRoutine`), giới hạn tần suất âm thanh bị thương (`PlayPlayerHurt` dùng `Time.unscaledTime`) và bộ đếm tự lưu ván chơi mỗi 5 giây (`AutoSaveInterval`). Riêng bộ đếm lùi `Continue` áp dụng phép kẹp `Mathf.Min(Time.unscaledDeltaTime, 0.05f)` để tránh tình trạng một khung hình bị khựng khi tắt bảng Pause nhảy cóc hết cả 3 giây đếm ngược.

# CHƯƠNG 3: TRIỂN KHAI XÂY DỰNG TRÒ CHƠI SAVE EARTH

## 3.1. Tổ chức dự án, cấu trúc thư mục và quy ước lập trình

### 3.1.1. Phân tầng thư mục mã nguồn (48 tệp C#) và tài nguyên

Dự án Save Earth được xây dựng trên phiên bản Unity `6000.0.24f1`. Cấu trúc thư mục bên trong `Assets/` tách biệt tài nguyên hình ảnh (`Assets/Art/`), âm thanh, 5 cảnh thực thi khai báo trong `EditorBuildSettings.asset` (`Assets/Scenes/`), 4 tệp tài sản cấu hình `ScriptableObject` (`EnemyDatabase.asset`, `Map1.asset`, `Map2.asset`, `Map3.asset`) và toàn bộ 48 tệp mã nguồn C# (`Assets/Scripts/`).

**Bảng 3.1. Phân bổ 48 tệp mã nguồn C# và tài nguyên theo thư mục trong Save Earth**

| Đường dẫn thư mục / tệp | Thành phần chính | Nhiệm vụ trong hệ thống |
| --- | --- | --- |
| `Assets/Scenes/` | 5 cảnh: `Loading.unity`, `OpeningCutscene.unity`, `Main Menu.unity`, `Game.unity`, `EndingCutscene.unity` | Điều phối luồng hoạt động từ lúc mở ứng dụng tới khi thắng hoặc thua trận. |
| `Assets/Scripts/` (gốc) | 5 tệp: `Game Manager.cs`, `PlayerController.cs`, `UIController.cs`, `AudioController.cs`, `AudioSettingsUI.cs` | Điều phối vòng đời ván chơi, chuyển động nhân vật, HUD và bộ trộn âm thanh. |
| `Assets/Scripts/Enemy/` | 7 tệp (`Enemy.cs`, `EnemySpawner.cs`, `EnemyProjectile.cs`, `BossController.cs`, `Map2BossController.cs`, `Map3BossController.cs`, `MapEnvironmentController.cs`) | Điều khiển quái thường, bộ sinh đợt quái và bộ kỹ năng 3 thủ lĩnh theo màn. |
| `Assets/Scripts/Enemy/Data/` & `Weapons/Data/` | 3 tệp C# (`EnemyDatabaseSO.cs`, `MapDataSO.cs`, `WeaponDataSO.cs`) + 4 tệp `.asset` (`EnemyDatabase`, `Map1..Map3`) | Lưu trữ thông số gốc quái vật, hệ số bản đồ và cấu trúc dữ liệu `ScriptableObject`. |
| `Assets/Scripts/Weapons/` | 8 tệp (`Weapon.cs`, `AreaWeapon*`, `DirectionalWeapon*`, `SpinWeapon*`, `SpinWeaponProjectile.cs`) | Xử lý 3 nhóm vũ khí tự động kích hoạt và nâng cấp theo cấp độ. |
| `Assets/Scripts/Utils/` | 25 tệp: `ProceduralArtHelper.cs`, `RuntimeFontHelper.cs`, `FilledVolumeBar.cs`, `RunSaveManager.cs`, `Leaderboard*`, `MobileTouchControls.cs`, nhóm Cutscene/Visuals... | Sinh khung UI 9-slice, fallback phông chữ tiếng Việt, lưu phiên JSON, bảng xếp hạng, điều khiển cảm ứng và cắt cảnh. |

### 3.1.2. Quy ước đặt tên và giao tiếp giữa các mô-đun

Trong 48 tệp C#, các lớp, phương thức và hằng số sử dụng quy ước PascalCase; biến nội bộ dùng camelCase. Các thành phần giao tiếp liên kết lỏng qua sự kiện (`Action<float> OnValueChanged` ở `FilledVolumeBar`) hoặc giao diện (`IBossController` ở `Enemy.cs`). Một số bộ quản lý lõi (`GameManager`, `PlayerController`, `AudioController`, `UIController`) giữ tham chiếu `Instance` tĩnh để giảm số lần gọi `FindObjectOfType` khi trận đấu có nhiều quái hoạt động đồng thời.

[CẦN BỔ SUNG / RÀ SOÁT: Chưa lập danh mục xuất xứ và giấy phép sử dụng chi tiết cho các gói hình ảnh và tệp âm thanh lưu trong Assets/Art và Audio.]

## 3.2. Hiện thực hóa giao diện Pixel Art, phông tiếng Việt và âm thanh

### 3.2.1. Thuật toán sinh khung 9-slice 24x24 và bộ nút Pixel (ProceduralArtHelper)

Để tránh tình trạng viền hộp thoại bị biến dạng khi giãn ở các tỉ lệ màn hình khác nhau, `ProceduralArtHelper.cs` dựng trực tiếp kết cấu ảnh `24x24` pixel với chế độ lọc `FilterMode.Point` và chế độ lặp `TextureWrapMode.Clamp`. Bốn góc ảnh cắt bậc thang 3 pixel theo tỷ lệ máy chơi game cổ điển GBA, viền trong tạo rãnh phân tách và đóng gói viền co giãn `Vector4(6, 6, 6, 6)` ở phần cứng hiển thị (`SpriteMeshType.FullRect`, `PPU = 24`). Thuật toán tương tự được dùng để sinh các nút nổi `24x16` theo 5 bảng màu.

![Hình 3.1. Kết cấu khung cửa sổ 9-slice 24x24 và 5 tông màu nút bấm sinh bằng ProceduralArtHelper](figures/fig3_1_pokemon_ui.png)
*Hình 3.1. Kết cấu khung cửa sổ 9-slice 24x24 và 5 tông màu nút bấm sinh bằng ProceduralArtHelper*

**Đoạn mã 3.1. Thuật toán sinh Sprite cửa sổ 9-slice 24x24 pixel trong ProceduralArtHelper.cs**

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

### 3.2.2. Nạp phông chữ tiếng Việt động cho TextMeshPro (RuntimeFontHelper)

Phông Pixel mặc định `ThaleahFat_TTF` trong dự án chỉ hỗ trợ bảng mã Latin cơ bản, khiến các chuỗi tiếng Việt ở cắt cảnh mở đầu và hộp thoại hướng dẫn bị lỗi ô vuông hoặc trống chữ (như trường hợp mất chữ trên nút đóng bảng Hướng dẫn). `RuntimeFontHelper.cs` khắc phục lỗi này mà không phải dựng lại atlas tĩnh lớn bằng cách tìm danh sách phông hệ điều hành (`Segoe UI`, `Roboto`, `Noto Sans`, `Arial`, `Tahoma`), sinh tài sản `TMP_FontAsset` động chế độ `GlyphRenderMode.SDFAA` và gắn vào danh sách fallback của phông chính.

Điểm đánh đổi của cách tiếp cận này là phụ thuộc vào việc hệ điều hành đích có cài sẵn ít nhất một trong các phông Unicode nêu trên hoặc có phông dự phòng `bundledFallbackFont`. Khi người chơi mở hộp thoại chứa nhiều ký tự mới lần đầu, Unity cần một khoảng thời gian ngắn để sinh glyph động vào atlas `1024x1024`.

**Đoạn mã 3.2. Cơ chế tạo và lưu đệm TMP_FontAsset tiếng Việt động trong RuntimeFontHelper.cs**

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
```

### 3.2.3. Hệ thống cắt cảnh, điều chỉnh âm lượng Filled Image và bộ trộn âm thanh

Chuỗi cắt cảnh liên kết năm thành phần: `LoadingController` khóa khung hình mục tiêu `60 FPS`, bật `SleepTimeout.NeverSleep` trên thiết bị di động và chuyển đổi giữa chế độ nạp khởi động (`2.35s`, `BootTips`) với chế độ vào trận (`2.5s`, `GameplayTips`). `OpeningCutsceneController` trình chiếu 4 hồi tiếng Việt kèm nút bỏ qua. `SkyBeamTransition` tạo hiệu ứng nhân vật đáp từ độ cao `11.5f` đầu màn và bay lên khi qua màn. `DefeatCutsceneTransition` giữ màn hình chiến đấu tạm ngưng trong `3.35s` (cho phép bỏ qua sau `0.45s`) với tàn lửa trước khi bật bảng Game Over, còn `EndingCutsceneController` chạy 4 pha kết thúc kèm tên tác giả Đặng Quang Huy và giảng viên hướng dẫn Th.S Nguyễn Minh Đức.

Về âm thanh, `FilledVolumeBar.cs` thay thế hoàn toàn thanh `Slider` mặc định bằng hai lớp ảnh xếp chồng (`Image.Type.Filled`, kéo ngang từ trái sang phải). Thay vì tính phần trăm tuyến tính, `AudioController.cs` quy đổi mức âm lượng sang thang decibel bằng hàm `Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f`, chuyển nhạc nền mượt trong `0.4s` giữa Menu, trận đấu, Boss và nhạc chiến thắng, đồng thời giới hạn tần suất phát tiếng bị thương (`minInterval = 0.12s` theo `Time.unscaledTime`).

**Đoạn mã 3.3. Tính toán phần trăm kéo-chạm trên thanh Image.Type.Filled trong FilledVolumeBar.cs**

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
}
```

![Hình 3.2. Giao diện các hộp thoại Hướng dẫn chơi, Chọn độ khó, Tạm dừng và Game Over](figures/fig3_2_modals_overview.png)
*Hình 3.2. Giao diện các hộp thoại Hướng dẫn chơi, Chọn độ khó, Tạm dừng và Game Over*

![Hình 3.3. Cắt cảnh thất bại và cắt cảnh chiến thắng kèm After Credits](figures/fig3_4_cutscenes_victory_defeat.png)
*Hình 3.3. Cắt cảnh thất bại và cắt cảnh chiến thắng kèm After Credits*

## 3.3. Lập trình cơ chế chiến đấu, hành vi Boss và lưu trữ đa nền tảng

### 3.3.1. Điều khiển nhân vật, giữ hướng mặt, lướt xuyên quái và trừ máu số nguyên

Nhân vật trong `PlayerController.cs` sử dụng `Rigidbody2D.linearVelocity` (thuộc tính mới thay thế `velocity` trên Unity 6), cộng dồn thêm vector kéo từ ngoại lực (`pullVel`, phục vụ kỹ năng `GravityPullVortex` của Boss 2). Khi người chơi nhấn `Dash` (tốc độ `11f`, hiệu lực `0.22s`, hồi chiêu `4.0s`), hàm `StartDash()` thao tác mặt nạ bit `bodyCollider.excludeLayers = baseColliderExcludeLayers | enemiesLayerMask` để đi xuyên quái vật mà vẫn giữ va chạm với tường rào bản đồ, sau đó hàm `EndDash()` khôi phục lại mặt nạ ban đầu. Khi vector di chuyển về zero, Animator giữ nguyên hướng quay mặt gần nhất thay vì ép quay xuống dưới.

Hàm `ApplyHealthDamage` xử lý một trường hợp biên dễ gây nhầm lẫn trên HUD: trước đây sát thương kiểu float cộng dồn từ nhiều nguồn tạo ra các giá trị thập phân lẻ như `9.4475 / 10`. Phiên bản sửa lỗi chuyển đổi sát thương về tối thiểu `1` bằng `Mathf.RoundToInt`, trừ trực tiếp trên số máu nguyên hiện tại, rồi đồng bộ chớp đỏ `hurtFlashColor` (`0.22s`), nhấp nháy `26 Hz`, rung camera (`0.14f / 0.16s`), cập nhật `UIController` và bật số sát thương nổi.

**Đoạn mã 3.4. Làm tròn số nguyên khi trừ máu và kích hoạt chuỗi phản hồi trong PlayerController.cs**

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

![Hình 3.4. Minh họa giữ hướng nhìn khi dừng WASD và bố cục điều khiển cảm ứng MobileTouchControls](figures/fig3_3_player_facing_mobile.png)
*Hình 3.4. Minh họa giữ hướng nhìn khi dừng WASD và bố cục điều khiển cảm ứng MobileTouchControls*

### 3.3.2. Bộ điều khiển thủ lĩnh IBossController, Skill Deck và tiếp đất rung màn hình

Lớp `Enemy.cs` giải quyết hai lỗi quan trọng đối với quái và Boss: thứ nhất, sửa chiều lật sprite trong `FixedUpdate()` bằng phép so sánh hoành độ `PlayerController.Instance.transform.position.x > transform.position.x` kết hợp cờ `invertFlipX` (chỉ cập nhật khi `!IsFlipLocked`), giúp Boss luôn hướng mặt về phía người chơi; thứ hai, chặn triệt để phần thưởng kinh nghiệm của Boss bất chấp giá trị `baseExperience` (`25`, `30`, `40`) còn khai báo trong `EnemyDatabase.asset` bằng hai điểm gán tại `SetIsBoss(true)` (`experienceToGive = 0`) và `Init()` (`experienceToGive = isBoss ? 0 : stats.experienceToGive`).

Cả ba lớp `BossController`, `Map2BossController` và `Map3BossController` đều triển khai giao diện `IBossController` và dùng cấu trúc rút bài `SkillDeck` gồm 4 chiêu xáo ngẫu nhiên sao cho không lặp lại chiêu vừa thi triển. Riêng kỹ năng `SkyDiveSlam` ở Màn 2 (`Map2BossController.cs`) cho Boss bay lên độ cao `11.5f`, bám theo người chơi trong `2.0s`, lao xuống trong `0.24s` và gọi đồng thời `TriggerScreenShake(0.26f, 0.30f)` cùng `TriggerImpactPulse(-0.32f, 0.28f)` trước khi xét va chạm vùng `slamRadius = 2.55f` (bỏ qua sát thương nếu người chơi đang trong trạng thái `IsDashing`).

**Đoạn mã 3.5. Khởi tạo bộ bài kỹ năng và điều phối chiêu thức trong BossController.cs**

```csharp
public void OnBossActivated(Enemy owner)
{
    enemyComponent = owner;
    if (rb == null) rb = GetComponent<Rigidbody2D>();
    CaptureBaseVisualState();
    EnsureGoldenShieldVisual();

    isBossReady = true;
    isCastingSkill = false;
    isShieldActive = false;
    skillTimer = initialSkillDelay;
    shieldTimer = 0f;
    enemyComponent?.SetDamageImmune(false);
    if (enemyComponent != null) enemyComponent.IsMovementPaused = false;
    if (shieldRootTransform != null) shieldRootTransform.gameObject.SetActive(false);
    RefillSkillDeck();
}

private void Update()
{
    if (!isBossReady || enemyComponent == null || enemyComponent.IsDead) return;
    if (Time.timeScale <= 0f) return;

    UpdateShieldState();
    if (isCastingSkill) return;
    if (PlayerController.Instance == null || !PlayerController.Instance.gameObject.activeSelf) return;

    skillTimer -= Time.deltaTime;
    if (skillTimer <= 0f)
    {
        BossSkillType nextSkill = DrawNextSkill();
        StartCoroutine(RunSkillRoutine(nextSkill));
    }
}
```

**Đoạn mã 3.6. Xử lý tiếp đất rung camera và kiểm tra Dash khi né đòn của Boss Màn 2 (Map2BossController.cs)**

```csharp
transform.position = shadowPos;
if (activeDiveShadow != null) { Destroy(activeDiveShadow); activeDiveShadow = null; }
SetGroundShadowVisible(true);
SetBossTint(baseSpriteColor);

Vector3 impactCenter = shadowPos + new Vector3(0f, 0.6f, 0f);
GameManager.Instance?.TriggerScreenShake(0.26f, 0.30f);
GameManager.Instance?.TriggerImpactPulse(-0.32f, 0.28f);
SpawnRingBurst(impactCenter, new Color(0.76f, 0.22f, 1f, 0.95f), 0.8f, slamRadius * 2.35f, 0.3f);
SpawnRingBurst(impactCenter, new Color(1f, 0.72f, 1f, 0.9f), 0.5f, slamRadius * 1.65f, 0.22f);

if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf && !PlayerController.Instance.IsDashing)
{
    float hitDist = Vector2.Distance(PlayerController.Instance.BodyCenter, impactCenter);
    if (hitDist <= slamRadius)
    {
        float dmg = Mathf.Max(0.5f, enemyComponent.CombatDamage * slamDamageScale);
        PlayerController.Instance.TakeDamage(dmg);
    }
}
```

### 3.3.3. Lưu trữ ván chơi JSON, bảng xếp hạng thời gian sinh tồn và bộ đếm Continue

Cơ chế lưu tiến trình (`RunSaveManager.cs`, khóa `ActiveRunSave_V1`) đóng gói toàn bộ trạng thái ván chơi thành JSON và tự lưu định kỳ mỗi `5.0s` bằng `Time.unscaledDeltaTime` (hoặc khi người chơi chọn thoát về Menu từ bảng Pause). Đồng thời, khi bấm tiếp tục sau lúc tạm dừng, `GameManager.ContinueCountdownRoutine` đóng băng `Time.timeScale = 0f` và đếm lùi `3..2..1` dùng `Mathf.Min(Time.unscaledDeltaTime, 0.05f)` để tránh tụt khung hình làm bỏ qua bước đếm.

**Bảng 3.2. Cấu trúc dữ liệu lưu trữ ván chơi dở trong RunSaveManager.cs**

| Cấu trúc dữ liệu JSON | Trường dữ liệu thực tế | Mục đích khi khôi phục trận đấu |
| --- | --- | --- |
| `RunSaveData` | `isAlive`, `mapIndex`, `difficulty`, `gameTime`, `waveNumber`, `bossSpawned`, `playerPosX/Y`, `playerHealth/Max`, `experience`, `currentLevel`... | Xác định ván chơi dở hợp lệ, khôi phục vị trí nhân vật, máu, kinh nghiệm và đồng hồ. |
| `WeaponSaveData` | `weaponName`, `isActive`, `weaponLevel` | Bật lại đúng danh sách vũ khí đã mở khóa và cấp độ tương ứng. |
| `WaveSaveData` | `spawnTimer`, `spawnedEnemyCount` | Khôi phục bộ đếm đợt quái đang dở ở `EnemySpawner`. |
| `EnemySaveData` | `enemyId`, `posX/Y`, `health`, `isBoss` | Tái sinh toàn bộ quái thường và Boss kèm phần máu còn lại trước lúc thoát. |

Đối với bảng xếp hạng (`LeaderboardManager.cs`), hệ thống lưu tối đa `5` kỷ lục (`MaxEntriesPerDifficulty = 5`) cho mỗi cấp độ khó (`Easy`, `Normal`, `Hard`) dưới khóa `PlayerPrefs` dạng `Leaderboard_{difficulty}_Time_{index}`. Tại trạng thái mã nguồn hiện tại, danh sách xếp hạng sắp xếp giảm dần thuần túy theo biến `survivalTime` (`b.CompareTo(a)`), hiển thị định dạng `mm:ss`, chưa tách riêng thành tích về đích Màn 3 với kỷ lục sống sót lâu rồi thua ở giữa chừng.

### 3.3.4. Điều khiển cảm ứng di động và cấu hình đóng gói Android

`MobileTouchControls.cs` cung cấp cần gạt ảo (`maxKnobRadius = 72f`) và nút `Dash` hiển thị tiến trình hồi chiêu qua `dashButtonFill.fillAmount`. Bộ điều khiển cảm ứng tự ẩn trên PC để giữ màn hình thoáng và tự kích hoạt khi `Application.isMobilePlatform` đúng, khi biên dịch cờ `UNITY_ANDROID || UNITY_IOS`, hoặc ngay khi người dùng chạm vào màn hình cảm ứng (`Input.touchCount > 0`).

> **Thông số đóng gói Android ghi nhận từ ProjectSettings.asset và EditorBuildSettings.asset**
> - Định danh ứng dụng: Product Name = Save Earth | Package Name (Android) = com.SaveEarth.SaveEarth | Bundle Version = 1.0 (VersionCode = 1).
> - Phiên bản SDK: AndroidMinSdkVersion = 23 (Android 6.0); AndroidTargetSdkVersion = 0 (tự động theo SDK mới nhất cài trên máy).
> - Thứ tự 5 cảnh đóng gói: [0] Loading.unity -> [1] OpeningCutscene.unity -> [2] Main Menu.unity -> [3] Game.unity -> [4] EndingCutscene.unity.
> - [CẦN BỔ SUNG / RÀ SOÁT]: Báo cáo chưa có nhật ký quá trình ký Keystore, phiên bản JDK/NDK cụ thể và chưa có bản APK nghiệm thu thực tế trên điện thoại Android.

## 3.4. Tổng hợp hiện trạng tích hợp và đánh giá giải pháp kỹ thuật

### 3.4.1. Đánh đổi kiến trúc: Instantiate/Destroy so với Object Pooling

Cả ba lớp vũ khí (`DirectionalWeapon`, `SpinWeapon`, `AreaWeapon`) và trình sinh quái (`EnemySpawner`) hiện đều dùng `Instantiate` để tạo mới và `Destroy` để hủy bỏ đối tượng khi hết thời gian tồn tại (`duration`) hoặc khi gọi `ResetWeaponState()` chuyển màn. Cách cài đặt này tránh được tình trạng sót trạng thái cũ trên vật thể tái sử dụng khi reset sang màn mới, nhưng đánh đổi bằng chi phí cấp phát và giải phóng bộ nhớ liên tục trong các đợt quái đông hoặc khi `DirectionalWeapon` đạt cấp 11 (`cooldown = 0.2s`, `4` cầu mỗi lần bắn).

### 3.4.2. Trường hợp biên với EnemyDatabase.asset và dữ liệu Map1–Map3

Trong `Game.unity`, ba thành phần vũ khí sử dụng danh sách `stats` gán trực tiếp trên Inspector thay vì liên kết tệp `WeaponDataSO` tách rời (`weaponData: null`), vì vậy `WeaponDataSO.cs` hiện đóng vai trò khung dữ liệu dự phòng. Ngược lại, hệ thống bản đồ và quái vật đọc trực tiếp từ 4 tệp `.asset`: `Map1.asset` (65 kẻ địch / 6 đợt), `Map2.asset` (70 kẻ địch / 6 đợt) và `Map3.asset` (75 kẻ địch / 6 đợt), kết hợp lớp chặn runtime trong `Enemy.cs` để triệt tiêu trường `baseExperience` còn tồn tại trên `boss1/2/3`.

### 3.4.3. Tổng hợp các hạng mục cần bổ sung trước nghiệm thu

- [CẦN BỔ SUNG / RÀ SOÁT: Biên dịch tệp .apk trên Android Build Support, ghi nhận phiên bản Android SDK API Level, keystore ký gói và thiết bị Android thử nghiệm.]
- [CẦN BỔ SUNG / RÀ SOÁT: Chụp số liệu Unity Profiler trực tiếp khi chạy 3 màn để điền Bảng 4.3 và Hình 4.1.]
- [CẦN BỔ SUNG / RÀ SOÁT: Tổng hợp danh sách nguồn tài nguyên/bản quyền bên thứ ba trong thư mục Assets/Art và Audio.]

# CHƯƠNG 4: KIỂM THỬ VÀ ĐÁNH GIÁ HỆ THỐNG

## 4.1. Kế hoạch, ma trận truy vết và kết quả kiểm thử chức năng

### 4.1.1. Chiến lược kiểm thử và ma trận truy vết yêu cầu

Quá trình kiểm tra sản phẩm kết hợp hai cách tiếp cận: kiểm thử hộp đen trên môi trường Unity Play Mode (kiểm tra luồng cảnh, phím điều khiển, thanh máu HUD, hiệu ứng bị thương, nút đóng hộp thoại và cắt cảnh) và đối chiếu trực tiếp mã nguồn C# (xác minh công thức làm tròn máu nguyên, logic không cộng EXP Boss, dãy `SkillDeck`, hàm chuẩn hóa âm thanh logarit và điều kiện hiển thị điều khiển cảm ứng). Bảng 4.1 ánh xạ các nhóm yêu cầu tới 18 ca kiểm thử.

**Bảng 4.1. Ma trận truy vết yêu cầu sang danh mục 18 kịch bản kiểm thử**

| Nhóm yêu cầu kỹ thuật | Mô-đun phụ trách chính | Mã ca kiểm thử | Trạng thái xác minh hiện tại |
| --- | --- | --- | --- |
| Luồng 5 cảnh & 4 bộ cắt cảnh | `LoadingController`, `OpeningCutsceneController`, `EndingCutsceneController`, `DefeatCutsceneTransition` | TC-01, TC-02, TC-16, TC-17 | Đã kiểm tra luồng & lỗi cảnh (`EndingCutscene.unity`) |
| Giao diện Pixel Art, phông Việt & About | `ProceduralArtHelper`, `RuntimeFontHelper`, `MainMenuTutorialController`, `MainMenuModalStyler` | TC-03, TC-04, TC-05 | Đã sửa các lỗi UI phát hiện qua Play Mode |
| Điều khiển, hướng mặt, Dash & HP nguyên | `PlayerController`, `SkyBeamTransition`, `UIController`, `DamageNumberController` | TC-06, TC-07, TC-08, TC-09 | Đã đối soát mã nguồn & chạy thử nghiệm |
| Vũ khí tự động & 3 Boss theo màn | `Weapon*`, `EnemySpawner`, `BossController`, `Map2BossController`, `Map3BossController` | TC-10, TC-11, TC-12, TC-13 | Đã đối soát công thức & kiểm tra Boss 1–3 |
| Âm thanh, lưu JSON, Xếp hạng & Di động | `FilledVolumeBar`, `RunSaveManager`, `LeaderboardManager`, `MobileTouchControls` | TC-14, TC-15, TC-18 | TC-14/15 đã kiểm tra PC; phần APK cần chạy trên máy Android thật |

### 4.1.2. Kết quả chi tiết 18 kịch bản kiểm thử chức năng (TC-01 đến TC-18)

**Bảng 4.2. Danh mục 18 kịch bản kiểm thử chức năng cho Save Earth (TC-01 đến TC-18)**

| Mã ca | Hạng mục kiểm thử | Kịch bản thao tác | Kết quả quan sát / Điều kiện nghiệm thu | Trạng thái |
| --- | --- | --- | --- | --- |
| TC-01 | Trình tự nạp 5 cảnh | Mở game từ `Loading.unity` và chờ chuyển sang Menu | `Loading` -> `OpeningCutscene` -> `Main Menu` chuyển đúng, không lỗi thiếu GUID ở dòng 303 `EndingCutscene.unity`. | Đạt (PC/Editor) |
| TC-02 | Cắt cảnh mở đầu & Bỏ qua | Theo dõi phụ đề 4 hồi tiếng Việt và bấm `BỎ QUA` / `Space` | Hiển thị đủ dấu tiếng Việt qua `RuntimeFontHelper`; bỏ qua chuyển ngay về Menu chính. | Đạt (PC/Editor) |
| TC-03 | Bảng hướng dẫn & Nút đóng | Mở `Main Menu` và kiểm tra nút đóng trên hộp thoại Hướng dẫn | Hiển thị đầy đủ phím `WASD`/`Space`/`ESC` và chữ trên nút đóng đọc rõ ràng (sửa BUG-08). | Đạt (PC/Editor) |
| TC-04 | Menu chính & Mục About | Kiểm tra thanh chân trang Menu chính và hộp thoại `About` | Đã gỡ chữ GVHD khỏi thanh chân trang Menu theo yêu cầu, giữ thông tin tác giả/hướng dẫn ở phần tách biệt. | Đạt (PC/Editor) |
| TC-05 | Chọn độ khó & Loading vào trận | Chọn `Easy` / `Normal` / `Hard` -> bấm `PLAY` | Chuyển sang `LoadingController.RequestGameplayLoading` trước khi mở cảnh `Game.unity`. | Đạt (PC/Editor) |
| TC-06 | Đáp xuống bằng SkyBeam đầu màn | Quan sát nhân vật ngay khi bắt đầu Map 1, Map 2, Map 3 | Chiến binh hạ từ độ cao `11.5f` xuống sàn thay vì xuất hiện tĩnh tại gốc tọa độ. | Đạt (PC/Editor) |
| TC-07 | Di chuyển & Giữ hướng mặt | Nhấn lần lượt `W/A/S/D` rồi thả phím đứng yên | Nhân vật giữ nguyên hướng mặt cuối cùng khi dừng lại thay vì tự quay xuống dưới (sửa BUG-06). | Đạt (PC/Editor) |
| TC-08 | Lướt xuyên quái (Dash) | Nhấn `Space` khi đang bị quái thường áp sát tường | Lướt tốc độ `11f` xuyên qua collider `Enemies`, không xuyên tường biên và hồi chiêu `4s`. | Đạt (PC/Editor) |
| TC-09 | Trừ máu số nguyên & Phản hồi | Để nhân vật nhận sát thương chạm quái | Máu hiển thị nguyên dạng `9 / 10` (sửa BUG-11), nháy đỏ `0.22s`, rung camera và phát âm thanh bị thương. | Đạt (PC/Editor) |
| TC-10 | 3 Vũ khí tự động & Lên cấp | Diệt quái thường nhặt ngọc `EXP` đến khi đầy thanh | Mở thẻ nâng cấp đúng cấp độ từ `DirectionalWeapon` (11), `SpinWeapon` (12), `AreaWeapon` (11). | Đạt (PC/Editor) |
| TC-11 | Boss 1 & Không cộng EXP Boss | Quan sát hướng quay mặt Boss 1 và thanh `EXP` khi hạ Boss | Boss quay đúng phía người chơi (sửa BUG-01); hạ Boss trả `0 EXP` (sửa BUG-05). | Đạt (PC/Editor) |
| TC-12 | Boss 2 tiếp đất rung mặt đất | Theo dõi chiêu `SkyDiveSlam` và `ReverseControls` ở Map 2 | Boss đáp xuống gọi `TriggerScreenShake` & `TriggerImpactPulse`; vùng đảo phím có hiệu lực `3.0s`. | Đạt (PC/Editor) |
| TC-13 | Boss 3 thiêu đốt & Làm chậm | Tiếp cận `Blaziken Boss` khi kích hoạt `BurnAura` và `IntimidatingRoar` | Trừ `1 HP` mỗi `0.85s` trong bán kính `3.8`; tiếng gầm giảm tốc chạy còn `0.45x` trong `3.5s`. | Đạt (PC/Editor) |
| TC-14 | Pause & Thanh FilledVolumeBar | Nhấn `ESC` mở Pause và kéo 2 thanh âm lượng `Music` / `SFX` | Thanh 2 lớp `Image.Type.Filled` cập nhật ngay cả khi `Time.timeScale = 0f` và lưu `PlayerPrefs`. | Đạt (PC/Editor) |
| TC-15 | Auto-Save & Nút Continue | Thoát về Menu khi đang ở màn chơi giữa chừng và bấm `CONTINUE` | Khôi phục từ `ActiveRunSave_V1`: đúng màn, vị trí, cấp vũ khí và quái đang dở. | Đạt (PC/Editor) |
| TC-16 | Thất bại & DefeatCutscene | Để lượng máu nhân vật về `0` khi đang chiến đấu | Chạy `DefeatCutsceneTransition` (`3.35s`) kèm tàn lửa trước khi hiển thị bảng Game Over. | Đạt (PC/Editor) |
| TC-17 | EndingCutscene & After Credits | Hạ gục Boss Màn 3 (`Abyssal Volcano`) | Xóa save cũ, lưu `survivalTime` và mở `EndingCutscene.unity` ghi tên Đặng Quang Huy và Th.S Nguyễn Minh Đức. | Đạt (PC/Editor) |
| TC-18 | Xếp hạng & Điều khiển Android | Kiểm tra bảng xếp hạng 3 tab; kiểm tra build/chạy `Joystick` trên Android | BXH lưu đúng 5 kỷ lục `survivalTime` mỗi độ khó trên PC; điều khiển chạm trên APK cần kiểm thử trên máy Android thật. | Chưa test APK thật |

## 4.2. Hiệu năng kỹ thuật, khảo sát người dùng và nhật ký sửa lỗi

### 4.2.1. Khung đo hiệu năng FPS/RAM và khảo sát người dùng [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]

Tại thời điểm lập báo cáo, các phép đo định lượng bằng công cụ Unity Profiler trên bản dựng Windows và thiết bị Android thực tế cũng như hoạt động khảo sát người dùng vẫn chưa được triển khai (`[CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]`). Để phục vụ quá trình nghiệm thu trước khi bảo vệ, Bảng 4.3, Hình 4.1 cùng phiếu khảo sát thang điểm Likert 5 mức (`Bảng 4.4` và `Hình 4.2`) định sẵn các chỉ tiêu đo bắt buộc.

**Bảng 4.3. Khung ghi nhận hiệu năng FPS và RAM từ Unity Profiler [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]**

| Cảnh / Trạng thái đo đạc | FPS TB (PC) | FPS Min (PC) | RAM PC (MB) | FPS TB (Android) | RAM Android (MB) |
| --- | --- | --- | --- | --- | --- |
| Main Menu (UI 9-slice) | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] |
| Map 1: Green Meadow + Boss 1 | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] |
| Map 2: Scorching Desert + Boss 2 | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] |
| Map 3: Abyssal Volcano + Boss 3 | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] |

![Hình 4.1. Khung biểu đồ hiệu năng FPS và RAM PC/Android [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]](figures/fig4_1_profiler_template.png)
*Hình 4.1. Khung biểu đồ hiệu năng FPS và RAM PC/Android [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]*

**Bảng 4.4. Biểu mẫu tổng hợp khảo sát trải nghiệm người dùng [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]**

| STT | Tiêu chí khảo sát | Số phiếu (N) | Điểm TB (1–5) | Ghi chú định tính |
| --- | --- | --- | --- | --- |
| 1 | Độ nhạy điều khiển WASD, `Dash` trên PC và `Joystick` trên Android | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] |
| 2 | Độ rõ nét đồ họa Pixel Art, khung `9-slice` và phông chữ tiếng Việt | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] |
| 3 | Nhịp độ chiến đấu với 3 vũ khí tự động và thẻ nâng cấp | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] |
| 4 | Tính đa dạng và phản hồi kỹ năng của 3 Boss theo từng màn | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] |
| 5 | Âm lượng `FilledVolumeBar`, cắt cảnh mở đầu và kết thúc | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] | [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ] |

![Hình 4.2. Khung biểu đồ tổng hợp khảo sát người dùng thang đo Likert [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]](figures/fig4_3_survey_template.png)
*Hình 4.2. Khung biểu đồ tổng hợp khảo sát người dùng thang đo Likert [CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]*

### 4.2.2. Nhật ký 12 lỗi thực tế đã phát hiện và khắc phục (BUG-01 đến BUG-12)

Trong quá trình lập trình và kiểm tra các bản thử nghiệm theo từng giai đoạn góp ý của giảng viên hướng dẫn, 12 lỗi thực tế đã được ghi nhận cùng nguyên nhân trong mã nguồn và giải pháp chỉnh sửa tương ứng (Bảng 4.5 và Hình 4.3).

**Bảng 4.5. Nhật ký 12 lỗi thực tế đã xử lý trong quá trình phát triển Save Earth**

| Mã lỗi | Hiện tượng thực tế | Nguyên nhân kỹ thuật | Hướng xử lý trong mã nguồn | Trạng thái |
| --- | --- | --- | --- | --- |
| BUG-01 | Boss quay lưng thay vì hướng mặt về phía người chơi | Phép kiểm tra dấu hoành độ để lật `spriteRenderer.flipX` bị ngược chiều | Chuẩn hóa điều kiện `playerOnRight ^ invertFlipX` trong `Enemy.FixedUpdate()` khi `!IsFlipLocked` | Đã sửa |
| BUG-02 | Thanh chỉnh âm lượng dùng `Slider` mặc định không hợp phong cách Pixel Art | Tay kéo tròn mặc định của UI Unity lệch khung viền góc vuông | Thay bằng `FilledVolumeBar.cs` gồm 2 `Image` xếp chồng (`Image.Type.Filled` ngang) | Đã sửa |
| BUG-03 | Phông chữ cắt cảnh mở đầu tiếng Việt bị trộn phông hoặc mất dấu | Phông `ThaleahFat_TTF` gốc không chứa bảng ký tự tiếng Việt có dấu | Tạo `RuntimeFontHelper.cs` nạp fallback phông hệ điều hành chuẩn `SDFAA` | Đã sửa |
| BUG-04 | Bảng Pause và Game Over ban đầu sơ sài; chuyển thua trận đột ngột | Chưa tách màn đệm khi thua và chưa đồng bộ viền hộp thoại | Thêm `DefeatCutsceneTransition.cs`, `PauseMenuVisualsController.cs`, `GameOverVisualsController.cs` | Đã sửa |
| BUG-05 | Hạ gục Boss cộng thêm điểm kinh nghiệm | `EnemyDatabase.asset` gán sẵn `baseExperience` là `25/30/40` cho `boss1/2/3` | Ép `experienceToGive = 0` trong `SetIsBoss(true)` và `Enemy.Init()` khi `isBoss` đúng | Đã sửa |
| BUG-06 | Thả nút WASD nhân vật tự xoay mặt xuống dưới | Vector nhập liệu `(0,0)` khi dừng làm Animator rơi về hướng mặc định phía dưới | Lưu lại hướng nhập liệu khác zero cuối cùng trong `PlayerController.cs` để giữ hướng mặt | Đã sửa |
| BUG-07 | Menu chính và hộp thoại Chọn độ khó còn đơn điệu, màu nền gắt | Các bảng đầu dùng khối màu phẳng có độ tương phản cao, thiếu viền phân tầng | Dùng `ProceduralArtHelper.cs` dựng khung `24x24` `9-slice` `#1C263B` và `MainMenuModalStyler.cs` | Đã sửa |
| BUG-08 | Nút đóng trên bảng Hướng dẫn bị trống chữ hoàn toàn | Thành phần `TMP_Text` trên nút đóng chưa nhận phông fallback tiếng Việt hoặc mất tương phản | Áp phông `RuntimeUnicodeSDF` qua `RuntimeFontHelper` và đồng bộ màu chữ cho nút đóng | Đã sửa |
| BUG-09 | Nhân vật xuất hiện đột ngột đầu màn; Boss 2 tiếp đất thiếu phản hồi | Đặt thẳng vị trí vào bàn khi tải cảnh; `SkyDiveSlam` chưa gắn rung camera | Bổ sung `SkyBeamTransition.PlayHeroArrival` và gọi `TriggerScreenShake` / `TriggerImpactPulse` | Đã sửa |
| BUG-10 | Dòng tên GVHD đặt ngay chân trang Menu chính gây rối mắt | Góp ý trực tiếp của GVHD yêu cầu bỏ dòng chữ dưới Menu chính | Gỡ chữ GVHD khỏi chân trang Menu chính; đặt lại vào mục `About` và After Credits cuối game | Đã sửa |
| BUG-11 | Thanh máu bị trừ số thập phân lẻ như `9.4475 / 10` | Sát thương float cộng dồn hiển thị trực tiếp lên nhãn `healthText` | Làm tròn nguyên qua `Mathf.RoundToInt` trong `ApplyHealthDamage`, gắn kèm Hurt Flash & rung camera | Đã sửa |
| BUG-12 | Lỗi Console thiếu GUID tại dòng 303 `EndingCutscene.unity` và điều khiển di động | Cảnh `EndingCutscene.unity` còn tham chiếu tệp không tồn tại sau chỉnh sửa YAML | Dọn sạch tham chiếu lỗi trong `EndingCutscene.unity`; bổ sung `MobileTouchControls.cs` | Đã sửa |

![Hình 4.3. Ảnh chụp ghi nhận các lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi khắc phục](figures/fig4_2_real_bugs.png)
*Hình 4.3. Ảnh chụp ghi nhận các lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi khắc phục*

> **Thống kê phân nhóm nguyên nhân 12 lỗi thực tế**
> - Giao diện và bố cục (4 lỗi – 33.3%): BUG-02 (Slider), BUG-04 (Pause/Game Over), BUG-07 (khung UI), BUG-10 (vị trí ghi tên GVHD).
> - Phông chữ tiếng Việt và chuyển cảnh (3 lỗi – 25.0%): BUG-03 (phông chữ OpeningCutscene), BUG-08 (mất chữ nút đóng), BUG-09 (SkyBeam & rung đất Boss 2).
> - Logic chiến đấu và cân bằng thông số (3 lỗi – 25.0%): BUG-01 (hướng nhìn Boss), BUG-05 (EXP của Boss), BUG-11 (máu số thập phân).
> - Điều khiển và cấu hình cảnh/nền tảng (2 lỗi – 16.7%): BUG-06 (hướng nhìn khi dừng), BUG-12 (GUID dòng 303 & điều khiển chạm).

## 4.3. Đánh giá kết quả thực hiện so với mục tiêu đề tài

### 4.3.1. Các kết quả kỹ thuật đạt được

- **Hoàn thiện luồng 5 cảnh và vòng lặp sinh tồn 3 màn:** Tích hợp đầy đủ `Loading`, `OpeningCutscene` tiếng Việt, `Main Menu`, `Game` qua 3 bản đồ (`Map1`, `Map2`, `Map3`) kèm 3 độ khó và `EndingCutscene` có After Credits.
- **Tách cấu trúc dữ liệu quái và bản đồ:** `EnemyDatabaseSO` và `MapDataSO` nhân hai tầng hệ số mà không làm hỏng tài sản gốc nhờ nhân bản `runtimeWaves`.
- **Chuẩn hóa giao diện và sửa 12 lỗi phát sinh thực tế:** Sinh đồng bộ khung `9-slice` (`ProceduralArtHelper`), khắc phục mất dấu tiếng Việt (`RuntimeFontHelper`), thay thanh slider bằng `FilledVolumeBar`, giữ hướng mặt nhân vật khi thả phím, làm tròn số máu nguyên và chặn phần thưởng `EXP` khi hạ Boss.
- **Sẵn sàng lớp nhập liệu và tự lưu phiên chơi:** Hỗ trợ `RunSaveManager` tuần tự hóa trạng thái trận qua JSON, `LeaderboardManager` giữ 5 kỷ lục mỗi độ khó và `MobileTouchControls` đáp ứng thao tác chạm.

### 4.3.2. Các giới hạn và điểm tồn tại thực tế

- Chưa thực hiện đo Unity Profiler trên bản dựng chạy độc lập hoặc điện thoại Android thực tế và chưa thu thập phiếu khảo sát người dùng (`[CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]`).
- Cơ chế `Instantiate`/`Destroy` trực tiếp cho đạn vũ khí và quái vật dễ gây áp lực thu gom rác khi `DirectionalWeapon` đạt cấp 11 (`cooldown = 0.2s`), chưa áp dụng `ObjectPool<T>`.
- `LeaderboardManager` mới sắp xếp kỷ lục giảm dần theo thời gian sinh tồn (`survivalTime`), chưa phân tách trường hợp sống dai nhưng thua ở Màn 1/2 với trường hợp phá đảo Màn 3 nhanh hơn.
- Ba vũ khí hiện đọc bảng `stats` gắn trực tiếp trong `Game.unity` thay vì tách tệp `WeaponDataSO` riêng; đồng thời chưa xây dựng cơ chế hợp nhất tiến hóa vũ khí khi đạt cấp tối đa.
- Chức năng lưu trữ chạy cục bộ trong `PlayerPrefs` trên từng thiết bị và chưa kiểm tra đầy đủ bản quyền sử dụng từng tệp sprite/âm thanh bên thứ ba.

# KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN

## 1. Kết luận

Trong khuôn khổ đề tài “Nghiên cứu, thiết kế và xây dựng trò chơi hành động sinh tồn 2D Pixel Art: Save Earth trên Unity 6”, báo cáo đã trình bày đầy đủ quá trình phân tích cơ sở lý thuyết theo khung MDA, thiết kế kiến trúc dữ liệu, cài đặt hoàn chỉnh trò chơi gồm 5 cảnh và 48 tệp mã nguồn C# trên Unity `6000.0.24f1`, cũng như ghi nhận trung thực 18 ca kiểm thử chức năng và nhật ký 12 lỗi thực tế đã chỉnh sửa.

Quá trình kiểm thử đối chiếu giữa bản thiết kế, góp ý của Th.S Nguyễn Minh Đức và mã nguồn thực tế cho thấy trò chơi đã đáp ứng phần lớn các yêu cầu về vòng lặp sinh tồn 3 màn, điều khiển hai nền tảng, giao diện Pixel Art tiếng Việt và các cắt cảnh dẫn truyện. Đồng thời, báo cáo cũng chỉ rõ những phần việc chưa hoàn tất định lượng gồm đo hiệu năng `FPS`/`RAM` trên thiết bị Android thật, khảo sát người dùng và các điểm hạn chế trong kiến trúc cấp phát bộ nhớ của vũ khí.

## 2. Hướng phát triển tiếp theo

- **Hoàn tất đóng gói APK và đo hiệu năng thực nghiệm:** Biên dịch tệp `.apk` từ cấu hình `com.SaveEarth.SaveEarth`, gắn Unity Profiler trên thiết bị Android thật và thu thập phiếu khảo sát để hoàn chỉnh dữ liệu Chương 4.
- **Áp dụng Object Pooling cho đạn, hạt và số sát thương:** Thay thế lời gọi `Instantiate`/`Destroy` trong `DirectionalWeapon`, `SpinWeapon`, `EnemySpawner` và `DamageNumberController` bằng kho tái sử dụng nhằm ổn định thời gian khung hình.
- **Hoàn thiện bảng xếp hạng và tách dữ liệu vũ khí:** Mở rộng `LeaderboardManager` theo cặp tiêu chí (số màn vượt qua, thời gian hoàn thành) và chuyển toàn bộ dữ liệu `stats` của 3 vũ khí sang tệp `WeaponDataSO` độc lập.
- **Bổ sung cơ chế tiến hóa vũ khí và lưu trữ đám mây:** Xây dựng công thức kết hợp vũ khí ở cấp tối đa và cân nhắc tích hợp dịch vụ đồng bộ bảng điểm trực tuyến khi cần mở rộng.

# TÀI LIỆU THAM KHẢO

[1] R. Hunicke, M. LeBlanc, and R. Zubek, “MDA: A Formal Approach to Game Design and Game Research,” Proceedings of the Challenges in Game AI Workshop, AAAI, 2004.

[2] Unity Technologies, “Unity 6 User Manual (Version 6000.0): 2D Game Development, Physics2D & ScriptableObjects,” Unity Documentation, 2024–2026.

[3] Unity Technologies, “Universal Render Pipeline (URP) 2D Renderer and Sprite Rendering Guide,” Unity Documentation, 2025.

[4] Unity Technologies, “TextMeshPro Documentation: Signed Distance Field (SDF) and Dynamic OS Fallback Font Assets,” Unity Manual, 2025.

[5] Unity Technologies, “Android Player Settings, EventSystems & Mobile APK Build Pipeline,” Unity Manual, 2025.

[6] J. Schell, The Art of Game Design: A Book of Lenses, 3rd Edition. Boca Raton, FL: CRC Press, 2019.

[7] Poncle, “Vampire Survivors – Arena Survival Action Mechanics Reference,” Case Study, 2022–2025.

[8] Blobfish, “Brotato – Top-Down Arena Wave & Weapon Upgrade Design Reference,” Release Documentation, 2023.

[9] Khoa Công nghệ Thông tin – Đại học Duy Tân, “Đề cương mẫu báo cáo Khóa luận tốt nghiệp ngành CNTT (tham chiếu cấu trúc từ tài liệu Knight of Dungeon),” Đà Nẵng, 2025–2026.

# PHỤ LỤC: ĐẶC TẢ THIẾT KẾ GAME (GDD) – SAVE EARTH

Phụ lục hệ thống hóa toàn bộ thông số thiết kế thực tế đang vận hành trong dự án Save Earth theo 4 nhóm Phụ lục A – D (gồm 12 mục), đối chiếu trực tiếp với các tệp cấu hình `.asset` và cảnh `Game.unity`.

![Hình PL.1. Trang tóm tắt định danh Tài liệu Thiết kế Game (GDD) Save Earth](figures/figPL_1_gdd_cover.png)
*Hình PL.1. Trang tóm tắt định danh Tài liệu Thiết kế Game (GDD) Save Earth*

## Phụ lục A. Tổng quan và bối cảnh sản phẩm (Mục 1 – 3)

**Bảng PL.1. Phụ lục A – Thông tin tổng quan, 3 bản đồ và cơ chế điều khiển**

| Mục | Thành phần thiết kế | Thông số chuẩn hóa từ mã nguồn & ProjectSettings |
| --- | --- | --- |
| Mục 1 | Định danh & Nền tảng | Save Earth \| Thể loại hành động sinh tồn 2D \| Unity `6000.0.24f1` \| Windows & Android (`com.SaveEarth.SaveEarth`, `MinSdk = 23`) |
| Mục 2 | Cốt truyện & 3 Bản đồ | `OpeningCutscene` (4 hồi tiếng Việt) -> `Green Meadow` (65 quái), `Scorching Desert` (70 quái), `Abyssal Volcano` (75 quái) -> `EndingCutscene` |
| Mục 3 | Điều khiển & Hướng dẫn | PC (`WASD`/Mũi tên, `Space` Dash 4s, `ESC/P` Pause) & Di động (`MobileTouchControls`, `maxKnobRadius = 72f`) + Bảng hướng dẫn tân thủ |

## Phụ lục B. Nhân vật, vũ khí và vòng lặp chơi (Mục 4 – 6)

![Hình PL.2. Hồ sơ Chiến binh Trái Đất (10 HP, MoveSpeed 2.7) và 3 vũ khí tự động](figures/figPL_2_hero_weapons.png)
*Hình PL.2. Hồ sơ Chiến binh Trái Đất (10 HP, MoveSpeed 2.7) và 3 vũ khí tự động*

![Hình PL.3. Sơ đồ tiến trình 3 màn chơi – Auto-Save Continue và Bảng xếp hạng](figures/figPL_3_game_loop.png)
*Hình PL.3. Sơ đồ tiến trình 3 màn chơi – Auto-Save Continue và Bảng xếp hạng*

**Bảng PL.2. Phụ lục B – Đặc tả nhân vật, vũ khí, hệ thống quái và lưu trữ**

| Mục | Hệ thống đặc tả | Quy tắc thực tế trong Save Earth |
| --- | --- | --- |
| Mục 4 | Nhân vật & 3 Vũ khí | `10 HP` làm tròn nguyên, `moveSpeed = 2.7`, giữ hướng mặt cuối; `DirectionalWeapon` (11 Lv), `AreaWeapon` (11 Lv), `SpinWeapon` (12 Lv), reset về Lv 0 khi qua màn. |
| Mục 5 | Quái vật & Boss AI | 4 quái thường (`doi` 4 HP, `buom` 7 HP, `Vo So` 12 HP, `Ninjask` 10 HP bắn xa) + 3 Boss (`Boss 1` 650 HP, `Gardevoir Boss` 675 HP, `Blaziken Boss` 700 HP); mọi Boss đều ép trả `0 EXP`. |
| Mục 6 | Lưu trữ & Xếp hạng | `RunSaveManager` tuần tự hóa `ActiveRunSave_V1` trong `PlayerPrefs`; `LeaderboardManager` giữ tối đa 5 kỷ lục `survivalTime` giảm dần theo 3 độ khó (`Easy`, `Normal`, `Hard`). |

## Phụ lục C. Giao diện Pixel Art, âm thanh và cắt cảnh (Mục 7 – 9)

**Bảng PL.3. Phụ lục C – Tiêu chuẩn đồ họa giao diện, âm thanh và cắt cảnh**

| Mục | Thành phần giao diện / âm thanh | Chuẩn cài đặt kỹ thuật |
| --- | --- | --- |
| Mục 7 | Khung UI `9-slice` | Sinh kết cấu `24x24` `FilterMode.Point` bo góc 3 bước GBA, nền `#1C263B`, 5 tông nút `24x16` (`ProceduralArtHelper.cs`). |
| Mục 8 | Âm thanh & `FilledVolumeBar` | `AudioController` trộn `MusicVol`/`SFXVol` theo hàm `Log10 * 20`, chuyển nhạc `0.4s`; `FilledVolumeBar` 2 lớp ảnh thay `Slider`. |
| Mục 9 | Phông chữ & Cắt cảnh | `RuntimeFontHelper` nạp động `RuntimeVietnameseUnicodeSDF`; đồng bộ cắt cảnh mở đầu, đáp đất `SkyBeam`, thất bại (`3.35s`) và chiến thắng + After Credits. |

## Phụ lục D. Kế hoạch kiểm thử, đo lường và lộ trình phát triển (Mục 10 – 12)

![Hình PL.4. Lộ trình phát triển sản phẩm Save Earth qua 4 giai đoạn](figures/figPL_4_roadmap.png)
*Hình PL.4. Lộ trình phát triển sản phẩm Save Earth qua 4 giai đoạn*

**Bảng PL.4. Phụ lục D – Kế hoạch kiểm thử, đo lường thực nghiệm và phát hành**

| Mục | Hạng mục quản trị | Trạng thái bàn giao thực tế |
| --- | --- | --- |
| Mục 10 | Kiểm thử chức năng & Nhật ký lỗi | 18 kịch bản kiểm thử (`TC-01..TC-18`) và nhật ký 12 lỗi thực tế đã sửa (`BUG-01..BUG-12`). |
| Mục 11 | Khung đo hiệu năng & Khảo sát | Khung Bảng 4.3, 4.4 và Hình 4.1, 4.2 đang chờ số liệu thực nghiệm (`[CHƯA CÓ SỐ LIỆU / CẦN ĐO THỰC TẾ]`). |
| Mục 12 | Phát hành Windows & Android | Đóng gói chạy thử nghiệm Editor/PC; cấu hình `com.SaveEarth.SaveEarth` (`MinSdk 23`) sẵn sàng nhưng `[CẦN BỔ SUNG / RÀ SOÁT]` bản APK nghiệm thu trên máy thật. |
