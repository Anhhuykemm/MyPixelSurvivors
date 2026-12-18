# XÂY DỰNG VÀ PHÁT TRIỂN GAME HÀNH ĐỘNG SINH TỒN "SAVE EARTH" TRÊN UNITY ENGINE

**BỘ GIÁO DỤC VÀ ĐÀO TẠO — ĐẠI HỌC DUY TÂN (`---o0o---`)**  
**KHÓA LUẬN TỐT NGHIỆP CÔNG NGHỆ THÔNG TIN**  
**Sinh viên thực hiện:** Đặng Quang Huy (`28211101659`)  
**Giảng viên hướng dẫn:** Th.S Nguyễn Minh Đức  
**Địa điểm & Thời gian:** Đà Nẵng, 12/2026  
*[CẦN BỔ SUNG / RÀ SOÁT: Điền mã lớp sinh hoạt / khóa học nếu biểu mẫu khoa yêu cầu]*

---

---

# LỜI CẢM ƠN

Em xin chân thành cảm ơn Khoa Công nghệ Thông tin, Trường Trí tuệ Nhân tạo & Thông tin, Đại học Duy Tân đã tạo điều kiện thuận lợi về môi trường học tập và nghiên cứu để em thực hiện đề tài khóa luận tốt nghiệp này.

Em xin chân thành cảm ơn Thầy Nguyễn Minh Đức đã trực tiếp hướng dẫn, kiểm tra từng phiên bản thử nghiệm, góp ý chỉnh sửa chi tiết về giao diện, luồng cắt cảnh và nhiều vấn đề kỹ thuật trong quá trình phát triển trò chơi Save Earth. Em cũng xin gửi lời cảm ơn tới quý thầy cô trong khoa đã giảng dạy các kiến thức nền tảng về lập trình hướng đối tượng, cấu trúc dữ liệu, đồ họa và phân tích thiết kế hệ thống. Dù đã rà soát kỹ giữa mã nguồn và tài liệu báo cáo, bài làm vẫn còn các phần số liệu đo thực tế trên thiết bị chưa hoàn tất; em mong nhận được sự góp ý của quý thầy cô để sản phẩm hoàn thiện hơn.

---

# LỜI CAM ĐOAN

Tôi xin cam đoan:

a. Những nội dung thiết kế, mã nguồn C#, kịch bản kiểm thử và nhật ký xử lý lỗi trong luận văn này do tôi trực tiếp thực hiện trên dự án Save Earth dưới sự hướng dẫn của thầy Nguyễn Minh Đức.

b. Mọi tài liệu tham khảo và thông số kỹ thuật trình bày đều đối chiếu đúng với mã nguồn Unity 6000.0.24f1 thực tế của dự án; các hạng mục chưa hoàn tất gồm số liệu Profiler tách riêng từng màn chơi, thông số thiết bị đo cụ thể và bản build APK ký hoàn chỉnh đều được ghi nhận trung thực.

c. Mọi hành vi sao chép không hợp lệ hoặc gian lận số liệu, nếu bị phát hiện, tôi xin chịu hoàn toàn trách nhiệm theo quy chế đào tạo của nhà trường.

[CẦN BỔ SUNG / RÀ SOÁT: Chữ ký sinh viên, ngày nộp chính thức và bảng kê nguồn gốc/giấy phép sử dụng cho các gói sprite và âm thanh bên thứ ba lưu trong `Assets/Art` và `Assets/Audio`.]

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
    - 1.1.1. Lịch sử phát triển của ngôn ngữ lập trình C#
    - 1.1.2. C# là gì?
    - 1.1.3. Một số đặc điểm nổi bật của ngôn ngữ lập trình C#
    - 1.1.4. Các ứng dụng của C# trong phát triển game
  - 1.2. GIỚI THIỆU UNITY ENGINE (UNITY 6)
    - 1.2.1. Lịch sử phát triển
    - 1.2.2. Các thành phần chính và giao diện làm việc trong Unity
    - 1.2.3. Quy trình xử lý đối tượng, vật lý 2D và các hệ thống phụ trợ trong Unity
  - 1.3. HỆ THỐNG LƯU TRỮ CỤC BỘ VÀ TÁCH DỮ LIỆU SCRIPTABLEOBJECT
    - 1.3.1. Tách dữ liệu cấu hình với ScriptableObject
    - 1.3.2. Tuần tự hóa JSON và lưu trữ cục bộ bằng PlayerPrefs
    - 1.3.3. Lý do chọn lưu trữ cục bộ thay cho hệ thống mạng trong Save Earth
  - 1.4. GIỚI THIỆU GIT VÀ GITHUB TRONG QUẢN LÝ MÃ NGUỒN
    - 1.4.1. Vai trò của Git và GitHub trong dự án
    - 1.4.2. Ưu, nhược điểm khi dùng Git cho dự án Unity
- CHƯƠNG II
- PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG
  - 2.1. KHẢO SÁT THỰC TRẠNG
  - 2.2. MỘT SỐ TỰA GAME HÀNH ĐỘNG SINH TỒN TƯƠNG TỰ
  - 2.3. CÁC ĐỐI TƯỢNG TƯƠNG TÁC VỚI HỆ THỐNG
  - 2.4. SƠ ĐỒ USECASE SỬ DỤNG (USECASE DIAGRAM)
    - 2.4.1. Use case tổng quát
    - 2.4.2. Use case chi tiết
      - 2.4.2.1. Use case khởi động và xem cắt cảnh mở đầu
      - 2.4.2.2. Use case xem bảng hướng dẫn và thông tin dự án
      - 2.4.2.3. Use case cài đặt âm lượng hệ thống
      - 2.4.2.4. Use case xem bảng xếp hạng theo độ khó
      - 2.4.2.5. Use case chọn độ khó và bắt đầu ván mới
      - 2.4.2.6. Use case tiếp tục ván chơi dở (Continue)
      - 2.4.2.7. Use case di chuyển, giữ hướng mặt và lướt nhanh (Dash)
      - 2.4.2.8. Use case chiến đấu tự động, thu thập EXP và nâng cấp vũ khí
      - 2.4.2.9. Use case giao chiến với Boss và chuyển màn chơi
      - 2.4.2.10. Use case tạm dừng và tự động lưu trận đấu
      - 2.4.2.11. Use case xử lý thất bại và cắt cảnh chiến thắng
      - 2.4.2.12. Use case cấu hình dữ liệu quái, màn chơi và đóng gói
  - 2.5. SƠ ĐỒ TUẦN TỰ (SEQUENCE DIAGRAM)
    - 2.5.1. Sơ đồ tuần tự khởi động và xem cắt cảnh mở đầu
    - 2.5.2. Sơ đồ tuần tự xem bảng hướng dẫn và thông tin dự án
    - 2.5.3. Sơ đồ tuần tự cài đặt âm lượng hệ thống
    - 2.5.4. Sơ đồ tuần tự xem bảng xếp hạng theo độ khó
    - 2.5.5. Sơ đồ tuần tự chọn độ khó và bắt đầu ván mới
    - 2.5.6. Sơ đồ tuần tự tiếp tục ván chơi dở (Continue)
    - 2.5.7. Sơ đồ tuần tự di chuyển, giữ hướng mặt và lướt nhanh (Dash)
    - 2.5.8. Sơ đồ tuần tự chiến đấu tự động, thu thập EXP và nâng cấp
    - 2.5.9. Sơ đồ tuần tự giao chiến Boss và chuyển màn SkyBeam
    - 2.5.10. Sơ đồ tuần tự tạm dừng và tự động lưu trận đấu
    - 2.5.11. Sơ đồ tuần tự xử lý thất bại và cắt cảnh chiến thắng
    - 2.5.12. Sơ đồ tuần tự cấu hình dữ liệu quái, màn chơi và đóng gói
  - 2.6. SƠ ĐỒ HOẠT ĐỘNG (ACTIVITY DIAGRAM)
    - 2.6.1. Sơ đồ hoạt động khởi động và xem cắt cảnh mở đầu
    - 2.6.2. Sơ đồ hoạt động xem bảng hướng dẫn và thông tin dự án
    - 2.6.3. Sơ đồ hoạt động cài đặt âm lượng hệ thống
    - 2.6.4. Sơ đồ hoạt động xem bảng xếp hạng theo độ khó
    - 2.6.5. Sơ đồ hoạt động chọn độ khó và bắt đầu ván mới
    - 2.6.6. Sơ đồ hoạt động tiếp tục ván chơi dở (Continue)
    - 2.6.7. Sơ đồ hoạt động di chuyển, giữ hướng mặt và lướt nhanh (Dash)
    - 2.6.8. Sơ đồ hoạt động chiến đấu tự động, thu thập EXP và nâng cấp
    - 2.6.9. Sơ đồ hoạt động giao chiến Boss và chuyển màn SkyBeam
    - 2.6.10. Sơ đồ hoạt động tạm dừng và tự động lưu trận đấu
    - 2.6.11. Sơ đồ hoạt động xử lý thất bại và cắt cảnh chiến thắng
    - 2.6.12. Sơ đồ hoạt động cấu hình dữ liệu quái, màn chơi và đóng gói
  - 2.7. SƠ ĐỒ LỚP (CLASS DIAGRAM)
  - 2.8. THIẾT KẾ MÔ HÌNH DỮ LIỆU CẤU HÌNH VÀ LƯU TRỮ
    - 2.8.1. Mô hình quan hệ dữ liệu
    - 2.8.2. Mô hình vật lý
- CHƯƠNG III
- CÀI ĐẶT VÀ KIỂM THỬ
  - 3.1. KẾT QUẢ THỰC HIỆN
    - 3.1.1. Kiến trúc cảnh tổng thể và giao diện Pixel Art
    - 3.1.2. Màn hình khởi động (Loading)
    - 3.1.3. Cắt cảnh mở đầu (OpeningCutscene)
    - 3.1.4. Màn hình chính (Main Menu)
    - 3.1.5. Hộp thoại Hướng dẫn chơi, Về chúng tôi, Âm lượng và Bảng xếp hạng
    - 3.1.6. Hộp thoại Chọn độ khó, Tạm dừng và Game Over
    - 3.1.7. Giao diện trận đấu HUD, Hướng nhìn nhân vật, Dash và Điều khiển cảm ứng
    - 3.1.8. Hệ thống 3 vũ khí tự động, 3 bản đồ và 3 thủ lĩnh (Boss)
    - 3.1.9. Cắt cảnh Thất bại (Game Over) và Chiến thắng (EndingCutscene)
    - 3.1.10. Thông số nâng cấp 3 vũ khí và cơ chế khôi phục trận đấu
  - 3.2. KIỂM THỬ VÀ ĐÁNH GIÁ HỆ THỐNG
    - 3.2.1. Kiểm thử chức năng (18 kịch bản kiểm thử)
    - 3.2.2. Kết quả ghi nhận hiệu năng FPS/RAM
    - 3.2.3. Nhật ký 12 lỗi thực tế đã phát hiện và khắc phục (BUG-01 đến BUG-12)
    - 3.2.4. Đánh giá kỹ thuật và các hạng mục cần bổ sung trước nghiệm thu
- KẾT LUẬN
- TÀI LIỆU THAM KHẢO

---

# MỞ ĐẦU

### 1. Lý do chọn đề tài

- Thể loại hành động sinh tồn 2D tự động tấn công (phổ biến sau tựa game Vampire Survivors) đơn giản hóa thao tác ra đòn bằng chu kỳ tự bắn của vũ khí, tập trung thử thách vào kỹ năng di chuyển né tránh, định vị góc đứng và lựa chọn nâng cấp. Mô hình điều khiển tối giản này giúp một sản phẩm game có thể vận hành thuận lợi trên cả bàn phím máy tính lẫn màn hình cảm ứng điện thoại Android.
- Trong thực tế phát triển, việc hoàn thiện một trò chơi sinh tồn 2D từ bản thử nghiệm thành sản phẩm hoàn chỉnh đòi hỏi giải quyết nhiều bài toán phần mềm cụ thể: tách dữ liệu màn chơi và thông số quái sang `ScriptableObject` để không sửa trực tiếp vào cảnh; kiểm soát hiển thị số máu nguyên trên thanh HUD; giữ hướng mặt nhân vật khi thả phím di chuyển; xử lý lướt xuyên quái mà không xuyên tường bản đồ; đồng bộ giao diện Pixel Art bằng code và hỗ trợ phông chữ tiếng Việt có dấu trên TextMeshPro.
- Đề tài "Xây dựng và phát triển game hành động sinh tồn Save Earth trên Unity Engine" được thực hiện nhằm giải quyết có hệ thống các yêu cầu thiết kế và lập trình nêu trên, áp dụng quy trình phân tích hướng đối tượng (Use Case, Sequence, Activity, Class, Mô hình dữ liệu) theo chuẩn mẫu khóa luận Khoa CNTT để kiểm chứng và ghi nhận trung thực kết quả thực hiện.

### 2. Mục đích và ý nghĩa của đề tài

**a.** Mục đích

- Nghiên cứu kiến trúc thành phần của Unity 6 (`6000.0.24f1`), hệ thống vật lý `Physics2D`, ống kết xuất `URP 2D`, bộ trộn âm thanh `AudioMixer` và cơ chế tạo tài sản giao diện/phông chữ tại thời điểm chạy bằng C#.
- Xây dựng hoàn chỉnh trò chơi Save Earth chế độ chơi đơn 3 màn liên tiếp (`Green Meadow`, `Scorching Desert`, `Abyssal Volcano`) với 3 độ khó (`Easy`, `Normal`, `Hard`), 3 nhóm vũ khí tự động, 3 thủ lĩnh (gọi tắt là Boss) sở hữu bộ chiêu thức phân tầng, hệ thống cắt cảnh mở đầu/thất bại/chiến thắng, lưu ván dở JSON và hỗ trợ điều khiển cảm ứng.
**b.** Ý nghĩa

- Về mặt học thuật và quy trình: Hệ thống hóa đầy đủ từ khảo sát bài toán, mô hình hóa 12 Use Case kèm sơ đồ tuần tự, sơ đồ hoạt động, sơ đồ lớp đến cài đặt mã nguồn C# và nhật ký kiểm thử sửa lỗi thực tế.
- Về mặt kỹ thuật ứng dụng: Cung cấp giải pháp thực tế cho các vấn đề hay gặp ở game 2D Unity như nhân bản danh sách wave lúc chạy để bảo vệ tệp `.asset`, sinh khung `9-slice` sắc nét bằng `ProceduralArtHelper`, khắc phục lỗi thiếu dấu tiếng Việt trên phông Pixel bằng `RuntimeFontHelper` và làm tròn sát thương số nguyên tránh nhiễu giao diện.

### 3. Đối tượng và phạm vi nghiên cứu

**a.** Đối tượng nghiên cứu

Kiến trúc lập trình game 2D trong Unity 6 với ngôn ngữ C#, cụ thể là vòng lặp chiến đấu sinh tồn 3 màn, quản lý vòng đời 5 cảnh, dữ liệu cấu hình `ScriptableObject`, hệ thống điều khiển hai nền tảng PC/Android và lưu trữ trạng thái cục bộ bằng `PlayerPrefs`.

**b.** Phạm vi nghiên cứu

Phạm vi đề tài giới hạn trong mô hình trò chơi chơi đơn ngoại tuyến (không xây dựng máy chủ trực tuyến, hệ thống tài khoản đăng nhập hay bảng xếp hạng mạng), tập trung vào các đầu việc:

- Phân tích đặc tả 12 Use Case, 12 Sơ đồ tuần tự, 12 Sơ đồ hoạt động, Sơ đồ lớp và Mô hình dữ liệu của Save Earth.
- Triển khai hoàn chỉnh 48 tệp mã nguồn C# qua 5 cảnh (`Loading`, `OpeningCutscene`, `Main Menu`, `Game`, `EndingCutscene`) cùng 4 tệp cấu hình quái/bản đồ.
- Thực hiện kiểm thử chức năng 18 kịch bản trên môi trường Unity Editor/PC, ghi nhận 12 lỗi thực tế đã khắc phục và chỉ số hiệu năng tổng hợp (`60 FPS`, min `50 FPS`, `350 MB` RAM PC; `60 FPS`, `200 MB` RAM Android).

### 4. Phương pháp nghiên cứu

- Nghiên cứu lý thuyết và đối chiếu mẫu đề cương: Phân tích tài liệu kỹ thuật Unity 6, C#, hệ thống `TextMeshPro` và cấu trúc trình bày khóa luận mẫu DTU Rivals của Khoa CNTT.
- Khảo sát và so sánh sản phẩm tương đồng: Phân tích ưu, nhược điểm của Vampire Survivors và Brotato để rút ra bộ thông số vòng lặp, lướt nhanh `Dash` và luồng cắt cảnh cho Save Earth.
- Phát triển lặp và kiểm thử thực tế: Xây dựng từng mô-đun theo góp ý định kỳ của giảng viên hướng dẫn, quản lý mã nguồn qua Git/GitHub và rà soát 18 ca kiểm thử trên Unity Play Mode.

### 5. Kết quả dự kiến

Hoàn thành trò chơi hành động sinh tồn 2D Save Earth chạy ổn định ở `60 FPS` trên Windows Unity Editor/PC, chuẩn bị đầy đủ cấu hình đóng gói Android (`com.SaveEarth.SaveEarth`, `AndroidMinSdkVersion = 23`), đồng thời hoàn chỉnh quyển báo cáo phân tích – thiết kế – cài đặt – kiểm thử theo đúng đề cương mẫu.

### 6. Bố cục đề tài

Nội dung báo cáo được tổ chức thành ba chương chính kèm phần mở đầu, kết luận và tài liệu tham khảo:

- Chương I – Tổng quan về công cụ và môi trường phát triển: Giới thiệu ngôn ngữ C#, nền tảng Unity 6, cơ chế lưu trữ cục bộ `ScriptableObject` – `PlayerPrefs` và quy trình quản lý mã nguồn Git/GitHub.
- Chương II – Phân tích và thiết kế hệ thống: Khảo sát thực trạng, đối chiếu sản phẩm tương tự, đặc tả các tác nhân, 12 Use Case chi tiết, 12 Sơ đồ tuần tự, 12 Sơ đồ hoạt động, Sơ đồ lớp và Thiết kế mô hình dữ liệu.
- Chương III – Cài đặt và kiểm thử: Trình bày giao diện và xử lý kỹ thuật của từng màn hình/chức năng kèm bảng đặc tả giao diện – hành động, kết quả 18 kịch bản kiểm thử chức năng, nhật ký 12 lỗi thực tế đã sửa và kết quả ghi nhận hiệu năng FPS/RAM.

# CHƯƠNG I

# TỔNG QUAN VỀ CÔNG CỤ VÀ MÔI TRƯỜNG PHÁT TRIỂN

## 1.1. GIỚI THIỆU NGÔN NGỮ LẬP TRÌNH C#

### 1.1.1. Lịch sử phát triển của ngôn ngữ lập trình C#

Ngôn ngữ lập trình C# được Microsoft phát triển vào cuối thập niên 1990 dưới sự dẫn dắt của Anders Hejlsberg và ra mắt chính thức năm 2002 cùng `.NET Framework 1.0`. Sau khi được chuẩn hóa bởi ECMA và ISO, C# liên tục bổ sung nhiều cơ chế hiện đại như kiểu tổng quát (`Generics`), truy vấn dữ liệu (`LINQ`), lập trình bất đồng bộ và mở rộng đa nền tảng.

Trong hệ sinh thái phát triển game, C# được Unity Technologies chọn làm ngôn ngữ lập trình kịch bản duy nhất cho toàn bộ logic vận hành trò chơi, xử lý vật lý 2D/3D, điều khiển giao diện người dùng và lưu trữ dữ liệu.

### 1.1.2. C# là gì?

C# là ngôn ngữ lập trình hướng đối tượng định kiểu mạnh, biên dịch mã nguồn `.cs` sang mã trung gian trước khi thực thi trên môi trường thời gian chạy tương ứng của nền tảng đích. Trong Unity 6, mã C# tương tác trực tiếp với nhân động cơ C++ thông qua lớp kịch bản `MonoBehaviour` và các tài sản dữ liệu `ScriptableObject`.

### 1.1.3. Một số đặc điểm nổi bật của ngôn ngữ lập trình C#

**Hướng đối tượng chặt chẽ:** Mọi thành phần đều gói gọn trong lớp, cấu trúc (`struct`) hoặc giao diện (`interface`). Trong Save Earth, đặc tính này thể hiện rõ ở tính kế thừa của lớp vũ khí `Weapon` cho 3 nhánh con (`DirectionalWeapon`, `SpinWeapon`, `AreaWeapon`) và tính đa hình qua giao diện `IBossController` giúp mỗi màn cài đặt bộ AI thủ lĩnh riêng mà không sửa đổi lớp quái chung `Enemy`.

**Quản lý bộ nhớ tự động (Garbage Collector):** Bộ thu gom rác tự động thu hồi vùng nhớ của các đối tượng hết tham chiếu, giảm lỗi rò rỉ bộ nhớ thủ công như C/C++. Tuy nhiên trong game bắn đạn nhịp độ cao, việc gọi `Instantiate` và `Destroy` liên tục cho đạn hoặc quái vẫn tạo áp lực cấp phát cho Garbage Collector; do đó phần đánh giá sẽ phân tích rõ sự đánh đổi này.

**Xử lý bất đồng bộ gọn nhẹ bằng Coroutine và Event:** Bên cạnh tiến trình chính theo khung hình, C# trong Unity hỗ trợ `IEnumerator` (`Coroutine`) kết hợp với `Time.unscaledDeltaTime` để chạy các chuỗi chuyển cảnh (`OpeningCutsceneController`, `SkyBeamTransition`), kỹ năng đa pha của Boss và bộ đếm `Continue` khi `Time.timeScale = 0f`. Cơ chế sự kiện (`Action<T>`) được dùng để tách lớp giao diện `FilledVolumeBar` khỏi lớp trộn âm thanh `AudioController`.

### 1.1.4. Các ứng dụng của C# trong phát triển game

**Lập trình cơ chế gameplay và AI:** Các tệp C# định nghĩa toàn bộ vòng đời thực thể từ di chuyển 8 hướng, tính sát thương làm tròn số nguyên `Mathf.RoundToInt` đến thuật toán xáo trộn bộ bài kỹ năng `SkillDeck` không lặp liên tiếp cho Boss 1, Boss 2 (`Gardevoir`) và Boss 3 (`Blaziken`).

**Tương tác vật lý 2D và lớp va chạm:** Thông qua `Rigidbody2D.linearVelocity`, `Physics2D` và mặt nạ bit `Collider2D.excludeLayers`, C# cho phép nhân vật lướt `Dash` xuyên qua lớp va chạm `"Enemies"` trong `0.22` giây mà vẫn giữ nguyên chặn va chạm với tường biên bản đồ.

**Xây dựng giao diện và tài nguyên tại thời điểm chạy:** Thay vì phụ thuộc hoàn toàn vào thao tác kéo thả tĩnh trên Inspector, dự án dùng C# trong `ProceduralArtHelper.cs`, `PixelModalUIHelper.cs` và `RuntimeFontHelper.cs` để sinh ảnh khung `9-slice` `24x24`, nút bấm 5 tông màu và nạp động phông `TMP_FontAsset` tiếng Việt.

**Tuần tự hóa dữ liệu JSON:** Kết hợp lớp `JsonUtility` dựng sẵn và `PlayerPrefs`, C# đóng gói cấu trúc `RunSaveData` để tự động lưu và khôi phục toàn bộ trận đấu đang dở theo chu kỳ `5` giây.

## 1.2. GIỚI THIỆU UNITY ENGINE (UNITY 6)

### 1.2.1. Lịch sử phát triển

Unity Engine là nền tảng phát triển trò chơi đa nền tảng do Unity Technologies giới thiệu lần đầu năm 2005. Qua các giai đoạn nâng cấp từ Unity 5 (tích hợp hệ thống ánh sáng PBR), thế hệ Unity 2017–2023 (tách đường ống kết xuất URP và HDRP) đến Unity 6 (`6000.x`), công cụ này hỗ trợ xuất bản sang hơn 20 nền tảng gồm Windows, macOS, Linux, Android và iOS.

Dự án Save Earth sử dụng phiên bản `Unity 6000.0.24f1` (ghi nhận từ tệp `ProjectSettings/ProjectVersion.txt`), dùng đường ống kết xuất `Universal Render Pipeline` cấu hình 2D (`com.unity.render-pipelines.universal: 17.0.3`).

### 1.2.2. Các thành phần chính và giao diện làm việc trong Unity

Môi trường Unity Editor chia làm các cửa sổ chức năng chuyên biệt: `Hierarchy` quản lý cây phân cấp `GameObject` trong từng cảnh; `Scene View` căn chỉnh không gian 2D/Tilemap; `Game View` kiểm thử luồng chạy thực tế (`Play Mode`); `Inspector` hiệu chỉnh tham số các thành phần gắn kèm như bảng chỉ số vũ khí `stats` hoặc `MapDataSO`; `Project` lưu trữ toàn bộ 48 tệp C#, 5 cảnh, Prefab và gói tài nguyên; `Console` theo dõi nhật ký lỗi biên dịch/runtime.

![Hình 1.1 Cấu trúc công cụ, gói thư viện và phân nhóm mã nguồn Unity 6 trong Save Earth](figures/dtu_fig1_1_unity_arch.png)
*Hình 1.1 Cấu trúc công cụ, gói thư viện và phân nhóm mã nguồn Unity 6 trong Save Earth*

Về kiến trúc thực thể, Unity vận hành theo mô hình thành phần (`Component-based Architecture`). Mỗi tệp kịch bản kế thừa `MonoBehaviour` tuân theo vòng đời chuẩn gồm `Awake()` (khởi tạo tham chiếu `Singleton`), `Start()` (thiết lập trạng thái ban đầu), `Update()` (đọc phím nhập liệu, bộ đếm kỹ năng), `FixedUpdate()` (cập nhật vận tốc `Rigidbody2D` và hướng lật sprite) và `OnDestroy()` (dọn dẹp lắng nghe sự kiện). Toàn bộ 48 tệp mã nguồn C# của dự án được phân chia theo năm nhóm thư mục chức năng như trong Bảng 1.1.

*Bảng 1.1 Phân nhóm danh mục 48 tệp mã nguồn C# thực tế trong thư mục Assets/Scripts*

| Nhóm thư mục (SL) | Danh sách tệp mã nguồn (.cs) | Vai trò kỹ thuật chính |
| --- | --- | --- |
| Gốc `Assets/Scripts/`; (5 tệp) | `AudioController.cs`, `AudioSettingsUI.cs`, `Game Manager.cs`, `PlayerController.cs`, `UIController.cs` | Điều phối vòng đời trận đấu, camera Cinemachine, trộn âm AudioMixer, điều khiển nhân vật và thanh chỉ số HUD. |
| `Enemy/`; (7 tệp) | `BossController.cs`, `Enemy.cs`, `EnemyProjectile.cs`, `EnemySpawner.cs`, `Map2BossController.cs`, `Map3BossController.cs`, `MapEnvironmentController.cs` | Quản lý đợt sinh quái theo bản đồ, hành vi quái thường, đạn quái, AI ba thủ lĩnh và chuyển cảnh quan 3 màn. |
| `Enemy/Data/`; (2 tệp) | `EnemyDatabaseSO.cs`, `MapDataSO.cs` | Định nghĩa khuôn mẫu dữ liệu tĩnh `ScriptableObject` lưu thông số quái gốc và cấu hình từng bản đồ. |
| `Weapons/` & `Data/`; (9 tệp) | `Weapon.cs`, `DirectionalWeapon.cs`, `DirectionalWeaponPrefab.cs`, `SpinWeapon.cs`, `SpinWeaponPrefab.cs`, `SpinWeaponProjectile.cs`, `AreaWeapon.cs`, `AreaWeaponPrefab.cs`, `Data/WeaponDataSO.cs` | Triển khai lớp cha `Weapon`, 3 nhóm vũ khí tự kích hoạt cùng khung tài sản dữ liệu mở rộng. |
| `Utils/`; (25 tệp) | `AnimatedObjectDestroy.cs`, `DamageNumber.cs`, `DamageNumberController.cs`, `DefeatCutsceneTransition.cs`, `EndingCutsceneController.cs`, `FilledVolumeBar.cs`, `GameOverVisualsController.cs`, `LeaderboardManager.cs`, `LeaderboardUI.cs`, `LevelUpButton.cs`, `LoadingController.cs`, `MainMenuModalStyler.cs`, `MainMenuTutorialController.cs`, `MainMenuVisualsController.cs`, `MapSelectionManager.cs`, `MapSelectUI.cs`, `MenuManager.cs`, `MobileTouchControls.cs`, `OpeningCutsceneController.cs`, `PauseMenuVisualsController.cs`, `PixelModalUIHelper.cs`, `ProceduralArtHelper.cs`, `RunSaveManager.cs`, `RuntimeFontHelper.cs`, `SkyBeamTransition.cs` | Dựng giao diện 9-slice, fallback phông tiếng Việt động, 3 cụm cắt cảnh, bảng hướng dẫn, lưu JSON, bảng xếp hạng và điều khiển chạm Android. |

### 1.2.3. Quy trình xử lý đối tượng, vật lý 2D và các hệ thống phụ trợ trong Unity

- Đường ống kết xuất URP 2D và lọc điểm ảnh: Các tài nguyên Pixel Art được giữ độ sắc nét bằng chế độ lọc `FilterMode.Point`, kết hợp `9-slice` cho khung hộp thoại để phóng to/thu nhỏ trên nhiều tỉ lệ màn hình mà không bị nhòe góc.
- Hệ thống Physics 2D (`com.unity.modules.physics2d`): Sử dụng `Rigidbody2D` với thuộc tính vận tốc mới `rb.linearVelocity` trên Unity 6, xử lý va chạm đạn vũ khí, ngọc kinh nghiệm `EXP` và tắt tạm thời tương tác lớp `"Enemies"` khi lướt `Dash`.
- Hệ thống Camera Cinemachine (`com.unity.cinemachine: 3.1.2`): `GameManager` tự động mở rộng tầm nhìn thêm `2.0` đơn vị khi gặp Boss (`bossZoomOutAmount = 2f`, tốc độ `1.8f`) và tác động dao động lên `CinemachineFollow.FollowOffset` tạo rung mặt đất khi người chơi trúng đòn hoặc Boss 2 đáp xuống sàn.
- Hệ thống giao diện Unity UI (`com.unity.ugui: 2.0.0`) và TextMeshPro: Dựng HUD, các bảng phụ dạng `Modal`, thanh âm lượng 2 lớp `FilledVolumeBar` và bảng fallback ký tự tiếng Việt động (`GlyphRenderMode.SDFAA`, atlas `1024x1024`).
- Hệ thống âm thanh Audio Mixer (`Master.mixer`): Tách hai nhóm điều khiển `MusicVol` và `SFXVol`, chuyển đổi giá trị phần trăm giao diện sang thang logarit `Mathf.Log10(Mathf.Clamp(sliderValue, 0.0001f, 1f)) * 20f`, kèm hiệu ứng hòa âm `0.4s` khi vào trận đấu Boss.
- Định hướng đóng gói đa nền tảng sang Android: Tệp `ProjectSettings.asset` đã khai báo định danh `com.SaveEarth.SaveEarth`, `bundleVersion = 1.0`, `AndroidMinSdkVersion = 23` (Android 6.0) và khóa `Application.targetFrameRate = 60`. Tuy vậy, ở thời điểm lập báo cáo chưa ghi nhận tệp `.apk` nghiệm thu chạy thực tế trên điện thoại Android vật lý `[CẦN BỔ SUNG / RÀ SOÁT: Ghi rõ phiên bản Android SDK API Level, JDK/NDK, keystore ký gói và thiết bị Android kiểm thử thực tế]`.

## 1.3. HỆ THỐNG LƯU TRỮ CỤC BỘ VÀ TÁCH DỮ LIỆU SCRIPTABLEOBJECT

### 1.3.1. Tách dữ liệu cấu hình với ScriptableObject

Khác với các hệ thống trò chơi trực tuyến cần cơ sở dữ liệu đám mây như Microsoft PlayFab hay máy chủ thời gian thực Photon Engine, Save Earth thiết kế toàn bộ dữ liệu tĩnh dưới dạng tài sản `.asset` kế thừa `ScriptableObject`: `EnemyDatabaseSO` (`EnemyDatabase.asset`) lưu danh mục quái chuẩn và `MapDataSO` (`Map1.asset`, `Map2.asset`, `Map3.asset`) lưu đợt quái cùng 4 hệ số nhân bản đồ.

Để bảo toàn tệp `.asset` khỏi bị ghi đè trong quá trình chạy game (vốn là lỗi hay gặp trong Unity Editor), lớp `EnemySpawner.LoadMap()` sao chép từng cấu hình wave vào danh sách tạm `runtimeWaves` trước khi đếm ngược sinh quái.

### 1.3.2. Tuần tự hóa JSON và lưu trữ cục bộ bằng PlayerPrefs

Toàn bộ trạng thái phiên chơi dở, bảng xếp hạng thời gian sinh tồn và thiết lập âm lượng/độ khó đều lưu cục bộ trên thiết bị qua lớp `PlayerPrefs` của Unity (Hình 1.2). Đối với ván chơi dở, `GameManager` thiết lập chu kỳ tự lưu `AutoSaveInterval = 5f` tính theo `Time.unscaledDeltaTime`; khi thỏa điều kiện chưa chết, chưa thắng và không trong giai đoạn chuyển màn, `RunSaveManager` gọi `JsonUtility.ToJson()` chuyển cấu trúc `RunSaveData` (gồm 19 trường trạng thái nguyên thủy của màn chơi/nhân vật như `mapIndex`, `difficulty`, `gameTime`, `playerHealth`, `lastDirX`, `lastDirY` cùng ba danh sách `WeaponSaveData`, `WaveSaveData` và `EnemySaveData`) thành chuỗi JSON ghi vào khóa `ActiveRunSave_V1`.

![Hình 1.2 Kiến trúc lưu trữ cục bộ PlayerPrefs và JSON trong Save Earth](figures/dtu_fig1_2_local_storage.png)
*Hình 1.2 Kiến trúc lưu trữ cục bộ PlayerPrefs và JSON trong Save Earth*

Khi người chơi quay lại `Main Menu`, phương thức `RunSaveManager.TryLoad()` đọc lại chuỗi JSON, bắt ngoại lệ parse nếu chuỗi bị hỏng và kiểm tra ràng buộc `data != null && data.isAlive && data.playerHealth > 0f`. Nếu trạng thái nhân vật không còn sống hoặc dữ liệu lỗi, hệ thống gọi `ClearSave()` xóa khóa lưu để nút `CONTINUE` tự động chuyển về trạng thái khóa.

**Đoạn mã 1.1 Tuần tự hóa JSON và kiểm tra tính hợp lệ dữ liệu lưu trong RunSaveManager.cs**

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

### 1.3.3. Lý do chọn lưu trữ cục bộ thay cho hệ thống mạng trong Save Earth

Do phạm vi đề tài hướng tới trải nghiệm sinh tồn chơi đơn trên PC và thiết bị di động có thể chạy hoàn toàn ngoại tuyến, việc lưu bằng `PlayerPrefs` kết hợp `JsonUtility` giúp loại bỏ chi phí vận hành máy chủ, độ trễ mạng và phụ thuộc kết nối Internet. Đổi lại, dữ liệu thành tích gắn chặt theo từng thiết bị cục bộ và chưa hỗ trợ đồng bộ tài khoản đám mây giữa nhiều máy.

## 1.4. GIỚI THIỆU GIT VÀ GITHUB TRONG QUẢN LÝ MÃ NGUỒN

### 1.4.1. Vai trò của Git và GitHub trong dự án

Dự án Save Earth sử dụng hệ thống quản lý phiên bản phân tán Git kết hợp kho lưu trữ GitHub để theo dõi lịch sử thay đổi mã nguồn C#, Prefab, tài sản dữ liệu `.asset` và cấu hình Unity (`ProjectSettings`). Lịch sử commit thực tế của kho lưu trữ (`huy` và `main`) ghi nhận rõ từng giai đoạn hoàn thiện tính năng như thêm Boss 1–3 (`Them boss`, `boss map 2`, `them boss 3`), bổ sung cắt cảnh (`them cutsecen`), nâng cấp giao diện (`Thay doi ux ui`) và sửa lỗi cuối (`Sua lai`).

### 1.4.2. Ưu, nhược điểm khi dùng Git cho dự án Unity

- Ưu điểm: Cho phép quay lui nhanh về trạng thái ổn định khi chỉnh sửa các tệp YAML lớn như `Game.unity` hoặc `Main Menu.unity`, đồng thời đối chiếu thay đổi giữa từng tính năng theo từng commit.
- Nhược điểm: Các tệp Scene `.unity` và `.meta` trong Unity dễ phát sinh xung đột hoặc sót định danh tham chiếu `GUID` khi chỉnh sửa thủ công hay gộp nhánh — thực tế trong dự án từng gặp lỗi Console báo thiếu GUID tại dòng `303` của cảnh `EndingCutscene.unity` trước khi rà soát loại bỏ tham chiếu thừa.

# CHƯƠNG II

# PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG

## 2.1. KHẢO SÁT THỰC TRẠNG

Dòng game hành động sinh tồn 2D tự động bắn thu hút lượng lớn người chơi nhờ quy tắc điều khiển gọn nhẹ: người chơi tập trung di chuyển né đòn, giữ khoảng cách và lựa chọn nâng cấp thay vì thao tác bấm chiêu phức tạp. Tuy nhiên, qua khảo sát thực tế nhóm trò chơi hành động sinh tồn 2D ngoại tuyến và đối chiếu với các nguyên mẫu thử nghiệm đầu tiên của Save Earth, đề tài nhận diện bốn vấn đề kỹ thuật cần xử lý ngay từ khâu thiết kế:

- Thời lượng mỗi ván quá dài hoặc thiếu điểm dừng hợp lý: Nhiều tựa game sinh tồn buộc người chơi đánh liên tục 20–30 phút trong một bản đồ duy nhất; nếu thoát giữa chừng sẽ mất toàn bộ tiến trình. Trong Save Earth, bài toán này được giải quyết bằng mô hình 3 màn tuyến tính kết hợp cơ chế tự lưu JSON (`ActiveRunSave_V1`) mỗi `5` giây để phục hồi ván dở qua nút `Continue`.
- Phông chữ Pixel ASCII lỗi dấu tiếng Việt: Phông chữ `ThaleahFat_TTF` ban đầu thiếu ký tự tiếng Việt có dấu, gây ra lỗi ô vuông hoặc trống hoàn toàn chữ trên nút đóng hộp thoại Hướng dẫn và phụ đề cắt cảnh mở đầu.
- Thiếu phản hồi rõ ràng trong giao tranh và sai lệch hướng nhìn: Khi đứng yên sau lúc thả phím `WASD`, nhân vật tự động xoay mặt xuống dưới; thanh máu hiển thị số thập phân lẻ (`9.4475 / 10`); Boss quay lưng ngược phía người chơi và vẫn cộng kinh nghiệm khi bị tiêu diệt.
- Giao diện lệch tông và khó điều khiển trên màn hình chạm: Thanh chỉnh âm lượng `Slider` mặc định không ăn nhập khung viền Pixel Art, đồng thời thiếu bộ điều khiển cảm ứng chuyên biệt khi đóng gói hướng mục tiêu Android.

## 2.2. MỘT SỐ TỰA GAME HÀNH ĐỘNG SINH TỒN TƯƠNG TỰ

Để định vị kiến trúc gameplay và mức độ khả thi trong phạm vi khóa luận, báo cáo khảo sát trực tiếp hai tựa game tiêu biểu cùng thể loại hành động sinh tồn tự động tấn công.

**-** Trò chơi Vampire Survivors (https://store.steampowered.com/app/1794680/Vampire_Survivors/)

Ưu điểm: Xác lập chuẩn mực vòng lặp sinh tồn với vũ khí tự bắn theo chu kỳ, cơ chế thu thập ngọc `EXP` để mở bảng chọn 3 nâng cấp và tăng mật độ quái theo thời gian.

Nhược điểm: Ván chơi kéo dài khoảng 30 phút trong một bản đồ rộng, không có kỹ năng lướt chủ động (`Dash`) và thiếu chuỗi cắt cảnh dẫn truyện ở đầu/cuối game.

**-** Trò chơi Brotato (https://store.steampowered.com/app/1942280/Brotato/)

Ưu điểm: Chia nhịp trận đấu thành 20 đợt ngắn trong không gian đấu trường cố định giúp mỗi phiên chơi gọn nhẹ, phù hợp giải trí nhanh.

Nhược điểm: Ít yếu tố cốt truyện dẫn dắt qua từng vùng đất khác nhau và phong cách đồ họa vector/cartoon chưa theo hướng Pixel Art cổ điển.

![Hình 2.1 Đối chiếu các sản phẩm hành động sinh tồn 2D tương đồng với Save Earth](figures/dtu_fig2_1_similar_games.png)
*Hình 2.1 Đối chiếu các sản phẩm hành động sinh tồn 2D tương đồng với Save Earth*

Định hướng rút ra cho Save Earth: Kết hợp vòng lặp tự bắn và chọn thẻ nâng cấp theo `EXP`, bổ sung kỹ năng lướt xuyên quái `Dash` (`4s` hồi chiêu), chia tiến trình thành 3 bản đồ kế tiếp với 3 Boss sở hữu bộ bài 4 kỹ năng, thêm chuỗi cắt cảnh tiếng Việt (Mở đầu – Chuyển màn – Thất bại – Chiến thắng) cùng chế độ lưu ván dở cục bộ.

## 2.3. CÁC ĐỐI TƯỢNG TƯƠNG TÁC VỚI HỆ THỐNG

Vì Save Earth là trò chơi chơi đơn ngoại tuyến không sử dụng tài khoản mạng, hệ thống xác định hai nhóm tác nhân chính gồm Người chơi (PC / Android) và Nhà phát triển / Quản trị cấu hình (thao tác trực tiếp trên Unity Editor và cấu hình tệp tài sản `.asset`). Vai trò từng tác nhân được trình bày ở Bảng 2.1.

*Bảng 2.1 Các tác nhân của hệ thống Save Earth*

| STT | Tên tác nhân | Mô tả vai trò trong hệ thống Save Earth |
| --- | --- | --- |
| 1 | Người chơi; (PC / Android) | Khởi chạy trò chơi qua màn hình Loading và Cắt cảnh mở đầu (có thể bỏ qua); xem Hướng dẫn chơi và hộp thoại About; chỉnh âm lượng Music/SFX qua FilledVolumeBar; xem Bảng xếp hạng 3 độ khó; chọn độ khó (Easy/Normal/Hard) hoặc tiếp tục ván dở (Continue); điều khiển nhân vật di chuyển WASD/Joystick, lướt Dash xuyên quái, thu thập EXP nâng cấp 3 vũ khí, giao chiến 3 Boss qua 3 bản đồ, tạm dừng trận đấu và theo dõi kết quả Thất bại/Chiến thắng. |
| 2 | Nhà phát triển /; Quản trị cấu hình | Cấu hình dữ liệu quái gốc trong EnemyDatabaseSO (EnemyDatabase.asset), thiết lập 4 hệ số nhân và danh sách đợt quái/ghi đè theo màn trong MapDataSO (Map1..Map3), gắn bảng stats cấp độ cho 3 vũ khí trên scene Game.unity, quản lý mã nguồn qua Git/GitHub và đóng gói 5 cảnh sang PC hoặc cấu hình Android APK. |

## 2.4. SƠ ĐỒ USECASE SỬ DỤNG (USECASE DIAGRAM)

### 2.4.1. Use case tổng quát

- Biểu đồ Use case người chơi (PC / Android)
![Hình 2.2 Use case tổng quát của Người chơi (PC / Android)](figures/dtu_uc_general_player.png)
*Hình 2.2 Use case tổng quát của Người chơi (PC / Android)*

- Biểu đồ Use case nhà phát triển / quản trị cấu hình
![Hình 2.3 Use case tổng quát của Nhà phát triển / Quản trị cấu hình](figures/dtu_uc_general_dev.png)
*Hình 2.3 Use case tổng quát của Nhà phát triển / Quản trị cấu hình*

### 2.4.2. Use case chi tiết

#### 2.4.2.1. Use case khởi động và xem cắt cảnh mở đầu

![Hình 2.4 Use case khởi động và xem cắt cảnh mở đầu](figures/dtu_uc01.png)
*Hình 2.4 Use case khởi động và xem cắt cảnh mở đầu*

**Mục đích:** Nạp tài nguyên khởi đầu, khóa tốc độ khung hình mục tiêu `60 FPS`, đăng ký phông chữ tiếng Việt và trình chiếu cắt cảnh dẫn truyện 4 hồi trước khi mở Menu chính.

**Tác nhân, mô tả chung:**

- Tác nhân: Người chơi (PC / Android).

- Mô tả chung: Mô tả quá trình chuyển tiếp từ cảnh `Loading` (`2.35s`) sang `OpeningCutscene` gồm 4 hồi phụ đề tiếng Việt kèm tùy chọn bỏ qua nhanh về `Main Menu`.

**Luồng sự kiện chính**

*Bảng 2.2 Luồng sự kiện chính use case khởi động và xem cắt cảnh mở đầu*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Mở ứng dụng Save Earth. | - |
| - | 2. Tải cảnh `Loading.unity`, đặt `Application.targetFrameRate = 60`, bật `SleepTimeout.NeverSleep` trên di động và đăng ký fallback tiếng Việt qua `RuntimeFontHelper`. |
| - | 3. Chạy thanh tiến trình `2.35s` cùng 3 thông điệp khởi động (`BootTips`), sau đó nạp cảnh `OpeningCutscene`. |
| 4. Theo dõi 4 hồi cắt cảnh hoặc nhấn nút `BỎ QUA >>` (phím `Space`/`Return`/`Escape`). | - |
| - | 5. Nếu hết 4 hồi hoặc người chơi yêu cầu bỏ qua, hệ thống chuyển sang cảnh `Main Menu`. |

**Luồng thay thế:** Nếu người chơi nhấn phím/nút `BỎ QUA >>` ở bất kỳ thời điểm nào, hệ thống hủy coroutine đang chạy và chuyển ngay về `Main Menu`. Nếu thiết bị thiếu phông hệ điều hành chuẩn, `RuntimeFontHelper` dùng `bundledFallbackFont` gắn sẵn.

**Các yêu cầu cụ thể:** Cài đặt Unity 6 ổn định trên máy; thứ tự cảnh trong `EditorBuildSettings` bắt đầu bằng `[0] Loading.unity`, `[1] OpeningCutscene.unity`, `[2] Main Menu.unity`.

**Điều kiện trước:** Người chơi mở ứng dụng từ hệ điều hành.

**Điều kiện sau:** Người chơi truy cập màn hình `Main Menu` với phông chữ tiếng Việt đã sẵn sàng.

#### 2.4.2.2. Use case xem bảng hướng dẫn và thông tin dự án

![Hình 2.5 Use case xem bảng hướng dẫn và thông tin dự án](figures/dtu_uc02.png)
*Hình 2.5 Use case xem bảng hướng dẫn và thông tin dự án*

**Mục đích:** Cung cấp hướng dẫn điều khiển (`WASD`/`Space`/`ESC`, Joystick di động), quy tắc chiến đấu tân thủ và hiển thị tách biệt thông tin tác giả trong hộp thoại `About` (sau khi gỡ GVHD khỏi chân trang Menu).

**Tác nhân, mô tả chung:**

- Tác nhân: Người chơi (PC / Android).

- Mô tả chung: Mô tả quá trình hiển thị tự động bảng Hướng dẫn chơi khi mở `Main Menu`, đóng/mở lại bằng nút góc trên phải và mở hộp thoại `VỀ CHÚNG TÔI (ABOUT)`.

**Luồng sự kiện chính**

*Bảng 2.3 Luồng sự kiện chính use case xem bảng hướng dẫn và thông tin dự án*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Vào màn hình `Main Menu`. | - |
| - | 2. `MainMenuTutorialController.Initialize` khởi tạo nút góc `? HƯỚNG DẪN` và tự mở hộp thoại `HƯỚNG DẪN CHƠI`. |
| 3. Đọc hướng dẫn và nhấn nút `ĐÃ HIỂU - ĐÓNG` hoặc phím `ESC`. | - |
| - | 4. Đóng bảng Hướng dẫn (`Hide()`). |
| 5. Nhấn nút `ABOUT` tại lưới nút Menu chính. | - |
| - | 6. Mở `About Panel` (`VỀ CHÚNG TÔI`) hiển thị tên game `SAVE EARTH` và `Tác giả: Đặng Quang Huy` kèm nút `ĐÓNG`. |

**Luồng thay thế:** Người chơi có thể bấm nút `? HƯỚNG DẪN` ở góc trên bên phải Menu để xem lại hướng dẫn bất kỳ lúc nào, hoặc bấm ra vùng tối xung quanh `About Panel` / nhấn `ESC` để đóng hộp thoại.

**Các yêu cầu cụ thể:** Sử dụng phông chữ `RuntimeUnicodeSDF` cho toàn bộ chuỗi tiếng Việt có dấu, đảm bảo nút `ĐÃ HIỂU - ĐÓNG` và nút `ĐÓNG` hiển thị rõ chữ.

**Điều kiện trước:** Người chơi đang ở màn hình `Main Menu`.

**Điều kiện sau:** Người chơi nắm được phím điều khiển, mẹo sinh tồn (Boss không cộng `EXP`) và xem thông tin tác giả.

#### 2.4.2.3. Use case cài đặt âm lượng hệ thống

![Hình 2.6 Use case cài đặt âm lượng hệ thống](figures/dtu_uc03.png)
*Hình 2.6 Use case cài đặt âm lượng hệ thống*

**Mục đích:** Cho phép điều chỉnh độc lập âm lượng nhạc nền (`MusicVol`) và hiệu ứng (`SFXVol`) bằng thanh 2 lớp ảnh `Image.Type.Filled` ngay cả khi trận đấu đang tạm dừng.

**Tác nhân, mô tả chung:**

- Tác nhân: Người chơi (PC / Android).

- Mô tả chung: Mô tả thao tác kéo hoặc chạm trên `FilledVolumeBar` trong bảng `AUDIO SETTINGS` ở Menu chính hoặc trong bảng `PAUSED` giữa trận.

**Luồng sự kiện chính**

*Bảng 2.4 Luồng sự kiện chính use case cài đặt âm lượng hệ thống*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Mở bảng `AUDIO` tại Menu chính hoặc nhấn `ESC`/`P` mở `PAUSED` trong trận. | - |
| - | 2. `AudioSettingsUI.OnEnable` đọc giá trị `[0..1]` từ `PlayerPrefs`, gán lên `fillAmount` của hai thanh `MUSIC` và `SFX` kèm nhãn phần trăm. |
| 3. Kéo chuột hoặc chạm tay dọc theo thanh `FilledVolumeBar`. | - |
| - | 4. `UpdateFromPointer()` chuẩn hóa tọa độ X sang `[0..1]`, phát sự kiện `OnValueChanged`. |
| - | 5. `AudioController.ApplyVolume()` quy đổi sang decibel (`Mathf.Log10 * 20f`) ghi vào `Master.mixer` và lưu xuống `PlayerPrefs`. |

**Luồng thay thế:** Nếu giá trị kéo nhỏ hơn `0.0001f`, hệ thống kẹp đáy ở `0.0001f` (-80 dB) để tránh giá trị âm vô cực trong hàm logarit. Bảng Audio trong Menu chính đóng bằng nút `BACK` hoặc phím `ESC`.

**Các yêu cầu cụ thể:** Thao tác chạm và kéo phải phản hồi ngay cả khi `Time.timeScale = 0f` ở trạng thái Pause.

**Điều kiện trước:** Người chơi mở giao diện chỉnh âm lượng ở Menu chính hoặc bảng Tạm dừng.

**Điều kiện sau:** Mức âm lượng nhạc nền và hiệu ứng được áp dụng tức thời và lưu bền vững trong `PlayerPrefs`.

#### 2.4.2.4. Use case xem bảng xếp hạng theo độ khó

![Hình 2.7 Use case xem bảng xếp hạng theo độ khó](figures/dtu_uc04.png)
*Hình 2.7 Use case xem bảng xếp hạng theo độ khó*

**Mục đích:** Hiển thị 5 kỷ lục thời gian sinh tồn cao nhất ứng với từng cấp độ khó `Easy`, `Normal` và `Hard`.

**Tác nhân, mô tả chung:**

- Tác nhân: Người chơi (PC / Android).

- Mô tả chung: Mô tả thao tác mở bảng `LEADERBOARD` từ Menu chính để đối chiếu thành tích lưu cục bộ trong `PlayerPrefs`.

**Luồng sự kiện chính**

*Bảng 2.5 Luồng sự kiện chính use case xem bảng xếp hạng theo độ khó*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Nhấn nút `LEADERBOARD` trên Menu chính. | - |
| - | 2. `MenuManager.OpenLeaderboardPanel()` bật panel; `LeaderboardUI.Refresh()` truy vấn dữ liệu từ `LeaderboardManager`. |
| - | 3. Với mỗi độ khó, hệ thống đọc tối đa 5 giá trị `Leaderboard_{difficulty}_Time_{i}`, sắp xếp giảm dần và định dạng `mm:ss` (nếu trống hiển thị `--:--`). |
| 4. Quan sát bảng 3 cột `EASY`, `NORMAL`, `HARD` và nhấn `BACK` / `ESC`. | - |
| - | 5. Đóng bảng xếp hạng và trở lại Menu chính. |

**Luồng thay thế:** Nếu người chơi chưa hoàn tất hoặc chưa có ván đấu nào ghi nhận ở một độ khó, các dòng từ `#1` đến `#5` của cột tương ứng hiển thị `--:--`.

**Các yêu cầu cụ thể:** Tại trạng thái mã nguồn hiện tại, `LeaderboardManager` sắp xếp giảm dần thuần túy theo thời gian sinh tồn (`survivalTime`), tối đa `5` mục mỗi độ khó.

**Điều kiện trước:** Người chơi đang ở màn hình `Main Menu`.

**Điều kiện sau:** Người chơi nắm được các mốc thời gian sinh tồn cao nhất theo từng độ khó trên thiết bị.

#### 2.4.2.5. Use case chọn độ khó và bắt đầu ván mới

![Hình 2.8 Use case chọn độ khó và bắt đầu ván mới](figures/dtu_uc05.png)
*Hình 2.8 Use case chọn độ khó và bắt đầu ván mới*

**Mục đích:** Cho phép chọn mức độ thử thách (`Easy`, `Normal`, `Hard`), làm mới tiến trình và bước vào Màn 1 thông qua màn hình chờ `2.5s` và hiệu ứng cột sáng đáp đất.

**Tác nhân, mô tả chung:**

- Tác nhân: Người chơi (PC / Android).

- Mô tả chung: Mô tả luồng từ lúc nhấn `START GAME`, chọn độ khó, qua `LoadingController` chế độ trận đấu đến `SkyBeamTransition.PlayHeroArrival`.

**Luồng sự kiện chính**

*Bảng 2.6 Luồng sự kiện chính use case chọn độ khó và bắt đầu ván mới*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Nhấn nút `START GAME` tại Menu chính. | - |
| - | 2. Mở hộp thoại `SELECT DIFFICULTY` gồm 3 thẻ độ khó (`EASY`, `NORMAL`, `HARD`), thẻ tóm tắt hệ số và nút `PLAY` / `BACK`. |
| 3. Chọn một độ khó và nhấn `PLAY`. | - |
| - | 4. Ghi lại kỷ lục ván dở cũ (nếu có) vào `LeaderboardManager`, gọi `RunSaveManager.ClearSave()`, đặt `SelectedMapIndex = 0`. |
| - | 5. Gọi `LoadingController.RequestGameplayLoading('Game', 2.5f)` và nạp cảnh `Loading.unity` với mẹo tiếng Việt (`GameplayTips`). |
| - | 6. Nạp xong cảnh `Game.unity`, chạy `SkyBeamTransition.PlayHeroArrival` đưa nhân vật từ độ cao `11.5f` đáp xuống sàn Màn 1 (`Green Meadow`). |

**Luồng thay thế:** Nếu người chơi nhấn `BACK` hoặc phím `ESC` ở hộp thoại chọn độ khó, hệ thống đóng modal về `Main Menu` mà không xóa save cũ.

**Các yêu cầu cụ thể:** Hệ số nhân theo độ khó áp dụng cho quái: `Easy` (`0.65x` HP/DMG, `0.85x` Speed, `1.4x` EXP); `Normal` (`0.85x` HP/DMG, `0.95x` Speed, `1.15x` EXP); `Hard` (`1.25x` HP/DMG, `1.1x` Speed, `1.25x` EXP).

**Điều kiện trước:** Người chơi đang ở màn hình `Main Menu`.

**Điều kiện sau:** Trận đấu bắt đầu tại Màn 1 với cấu hình độ khó mới và vũ khí cấp ban đầu.

#### 2.4.2.6. Use case tiếp tục ván chơi dở (Continue)

![Hình 2.9 Use case tiếp tục ván chơi dở (Continue)](figures/dtu_uc06.png)
*Hình 2.9 Use case tiếp tục ván chơi dở (Continue)*

**Mục đích:** Khôi phục chính xác trạng thái màn chơi, vị trí nhân vật, máu, kinh nghiệm, vũ khí và danh sách quái/Boss đã tự động lưu trước đó.

**Tác nhân, mô tả chung:**

- Tác nhân: Người chơi (PC / Android).

- Mô tả chung: Mô tả thao tác bấm nút `CONTINUE` ở `Main Menu` khi tồn tại chuỗi JSON hợp lệ trong khóa `ActiveRunSave_V1`.

**Luồng sự kiện chính**

*Bảng 2.7 Luồng sự kiện chính use case tiếp tục ván chơi dở (Continue)*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Truy cập `Main Menu` sau một phiên chơi thoát dở. | - |
| - | 2. `MenuManager.RefreshContinueButton()` kiểm tra `RunSaveManager.TryLoad()`; nếu hợp lệ sẽ bật nút `CONTINUE (Stage X - mm:ss)` với tông xanh. |
| 3. Nhấn nút `CONTINUE`. | - |
| - | 4. Khôi phục `SelectedMapIndex`, `SelectedDifficulty`, bật cờ `ShouldResumeSavedRun = true` và nạp cảnh `Game.unity`. |
| - | 5. `PlayerController.RestoreFromSave()` và `EnemySpawner.RestoreFromSave()` tái tạo nhân vật, vũ khí, tiến độ đợt quái và các quái vật đang hoạt động. |

**Luồng thay thế:** Nếu không có dữ liệu lưu hoặc chuỗi JSON hỏng/nhân vật đã chết (`!isAlive || playerHealth <= 0`), `TryLoad` trả về `false`, xóa khóa save và chuyển nút `CONTINUE` sang tông xám `Disabled` không bấm được.

**Các yêu cầu cụ thể:** Nếu tại thời điểm lưu nhân vật đang chờ chọn thẻ nâng cấp (`hasPendingLevelUp = true`), hệ thống mở lại bảng nâng cấp ngay sau khi nạp xong.

**Điều kiện trước:** Người chơi có phiên chơi chưa kết thúc được lưu trong `ActiveRunSave_V1`.

**Điều kiện sau:** Người chơi tiếp tục trận đấu tại đúng vị trí và tiến trình trước khi thoát.

#### 2.4.2.7. Use case di chuyển, giữ hướng mặt và lướt nhanh (Dash)

![Hình 2.10 Use case di chuyển, giữ hướng mặt và lướt nhanh (Dash)](figures/dtu_uc07.png)
*Hình 2.10 Use case di chuyển, giữ hướng mặt và lướt nhanh (Dash)*

**Mục đích:** Điều khiển nhân vật né tránh quái vật theo 8 hướng trên PC/Android, bảo toàn hướng quay mặt khi dừng và thực hiện cú lướt miễn sát thương xuyên qua kẻ địch.

**Tác nhân, mô tả chung:**

- Tác nhân: Người chơi (PC / Android).

- Mô tả chung: Mô tả xử lý nhập liệu di chuyển trong `PlayerController.cs` kết hợp `MobileTouchControls.cs` và cơ chế chỉnh mặt nạ va chạm khi `Dash`.

**Luồng sự kiện chính**

*Bảng 2.8 Luồng sự kiện chính use case di chuyển, giữ hướng mặt và lướt nhanh (Dash)*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Nhấn cụm phím `WASD` / Mũi tên (PC) hoặc kéo cần ảo Joystick (Android). | - |
| - | 2. Chuẩn hóa vector nhập liệu, cập nhật `rb.linearVelocity` (cộng `pullVel` nếu chịu lực hút) và lưu hướng khác zero vào `lastMoveDirection`. |
| 3. Thả toàn bộ phím điều hướng để đứng yên. | - |
| - | 4. Animator vẫn dùng giá trị `lastMoveDirection` để giữ nhân vật quay đúng hướng vừa di chuyển thay vì xoay mặc định xuống dưới. |
| 5. Nhấn `Space` (PC) hoặc nút `DASH` (Android) khi hồi chiêu sẵn sàng. | - |
| - | 6. `StartDash()` đặt tốc độ `11f` trong `0.22s`, sửa `excludeLayers` để bỏ qua lớp `"Enemies"`, sinh hạt bụi dưới chân và kích hoạt hồi chiêu `4.0s`. |

**Luồng thay thế:** Nếu nhân vật đang chịu hiệu ứng `ReverseControls` từ Boss 2 (`3.0s`), vector nhập liệu được đảo dấu ngược chiều. Nếu đang hồi chiêu `Dash` hoặc đang khóa bởi cắt cảnh chuyển màn, thao tác `Dash` bị bỏ qua.

**Các yêu cầu cụ thể:** Trong lúc lướt `IsDashing`, nhân vật vẫn giữ va chạm với rào chắn bản đồ (chỉ loại trừ lớp `"Enemies"`).

**Điều kiện trước:** Nhân vật đang trong trạng thái chiến đấu ở cảnh `Game.unity`.

**Điều kiện sau:** Nhân vật di chuyển linh hoạt, giữ đúng góc nhìn cho vũ khí định hướng và thoát vòng vây quái.

#### 2.4.2.8. Use case chiến đấu tự động, thu thập EXP và nâng cấp vũ khí

![Hình 2.11 Use case chiến đấu tự động, thu thập EXP và nâng cấp vũ khí](figures/dtu_uc08.png)
*Hình 2.11 Use case chiến đấu tự động, thu thập EXP và nâng cấp vũ khí*

**Mục đích:** Vận hành 3 nhóm vũ khí tấn công tự động theo chu kỳ, nhặt ngọc kinh nghiệm từ quái thường để mở khóa hoặc nâng cấp hỏa lực chiến đấu.

**Tác nhân, mô tả chung:**

- Tác nhân: Người chơi (PC / Android).

- Mô tả chung: Mô tả chu trình tấn công của `DirectionalWeapon`, `SpinWeapon`, `AreaWeapon`, nhặt `EXP` và tạm dừng chọn thẻ `LevelUpButton`.

**Luồng sự kiện chính**

*Bảng 2.9 Luồng sự kiện chính use case chiến đấu tự động, thu thập EXP và nâng cấp vũ khí*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| - | 1. Ba lớp vũ khí tự động kích hoạt đạn/vùng/quả cầu xoay theo bộ đếm `cooldown` ứng với cấp độ hiện tại. |
| - | 2. Quái thường chịu sát thương (`Enemy.TakeDamage`) đến khi máu <= 0 sẽ phát hiệu ứng nổ và rớt ngọc kinh nghiệm. |
| 3. Điều khiển nhân vật tiếp cận để nhặt ngọc `EXP`. | - |
| - | 4. `PlayerController.GetExperience()` cộng điểm; khi đủ ngưỡng lên cấp gọi `UIController.LevelUpPanelOpen()` (`Time.timeScale = 0f`) hiển thị tối đa 3 thẻ vũ khí. |
| 5. Chọn 1 thẻ nâng cấp trên giao diện. | - |
| - | 6. Gọi `Weapon.LevelUp()` tăng cấp vũ khí (`Directional` 11 cấp, `Spin` 12 cấp, `Area` 11 cấp) và khôi phục `Time.timeScale = 1f`. |

**Luồng thay thế:** Khi một vũ khí đạt cấp tối đa (`stats.Count - 1`), nó được chuyển từ danh sách `activeWeapons` sang `maxLevelWeapons` và không còn xuất hiện trong thẻ chọn cấp mới. Hết danh sách nâng cấp sẽ chuyển sang thưởng máu hoặc tốc độ chạy.

**Các yêu cầu cụ thể:** Mỗi khi nhận sát thương từ quái hoặc vùng kỹ năng, `ApplyHealthDamage` làm tròn lượng máu mất tối thiểu `1` bằng `Mathf.RoundToInt`, giữ định dạng số nguyên trên HUD (ví dụ `9 / 10`), chớp đỏ `0.22s` (`26 Hz`) và rung camera.

**Điều kiện trước:** Nhân vật đang chiến đấu trong một màn chơi hợp lệ.

**Điều kiện sau:** Hỏa lực vũ khí tăng dần theo tiến trình trận đấu.

#### 2.4.2.9. Use case giao chiến với Boss và chuyển màn chơi

![Hình 2.12 Use case giao chiến với Boss và chuyển màn chơi](figures/dtu_uc09.png)
*Hình 2.12 Use case giao chiến với Boss và chuyển màn chơi*

**Mục đích:** Triệu hồi thủ lĩnh cuối mỗi màn với bộ kỹ năng `SkillDeck` không lặp, đảm bảo Boss luôn nhìn về người chơi, không rớt `EXP` và đưa người chơi sang bản đồ kế tiếp khi thắng.

**Tác nhân, mô tả chung:**

- Tác nhân: Người chơi (PC / Android).

- Mô tả chung: Mô tả vòng đời trận đánh Boss (`BossController`, `Map2BossController`, `Map3BossController`) và chuỗi `SkyBeamTransition` giữa Màn 1 -> Màn 2 -> Màn 3.

**Luồng sự kiện chính**

*Bảng 2.10 Luồng sự kiện chính use case giao chiến với Boss và chuyển màn chơi*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| - | 1. Sau 6 đợt quái thường của bản đồ, `EnemySpawner` sinh Boss, gọi `SetIsBoss(true)` ép `experienceToGive = 0` và mở rộng camera (`+2f`), đổi nhạc nền Boss. |
| - | 2. Lớp `Enemy.FixedUpdate()` liên tục căn hướng sprite về phía người chơi (`playerOnRight ^ invertFlipX`); `IBossController` rút chiêu ngẫu nhiên từ `SkillDeck` 4 kỹ năng. |
| 3. Quan sát vòng cảnh báo đỏ/tím, di chuyển hoặc nhấn `Dash` né chiêu (vd `SkyDiveSlam` ở Màn 2) và tiêu diệt Boss. | - |
| - | 4. Boss bị hạ trả `0 EXP`; sau `1.05s` gọi `OnStageCleared()`. Nếu chưa phải màn cuối, `SkyBeamTransition.Play` kéo nhân vật lên trời, nạp bản đồ mới và reset cấp vũ khí (`ResetForNewStage()`). |
| - | 5. Hạ cánh xuống bản đồ mới và bắt đầu chu kỳ đợt quái tiếp theo. |

**Luồng thay thế:** Ở chiêu `SkyDiveSlam` (Map 2), nếu người chơi nhấn `Dash` đúng thời điểm Boss tiếp đất (`!IsDashing == false`), sát thương va chạm trong bán kính `2.55f` được miễn nhiễm hoàn toàn nhưng hiệu ứng rung màn hình vẫn thực thi.

**Các yêu cầu cụ thể:** Tổng quái theo thiết kế trên 3 tài sản `.asset`: `Map1` (65 quái / 6 đợt + `boss1` 650 HP gốc), `Map2` (70 quái / 6 đợt + `boss2` 675 HP gốc), `Map3` (75 quái / 6 đợt + `boss3` 700 HP gốc).

**Điều kiện trước:** Người chơi vượt qua hết các đợt quái thường của màn hiện tại.

**Điều kiện sau:** Hoàn tất màn chơi, chuyển tiếp mượt sang bản đồ kế tiếp hoặc kết thúc chiến dịch.

#### 2.4.2.10. Use case tạm dừng và tự động lưu trận đấu

![Hình 2.13 Use case tạm dừng và tự động lưu trận đấu](figures/dtu_uc10.png)
*Hình 2.13 Use case tạm dừng và tự động lưu trận đấu*

**Mục đích:** Cho phép tạm ngừng trận đấu để điều chỉnh âm lượng, chơi lại hoặc thoát về Menu chính kèm lưu trạng thái JSON và đếm ngược chuẩn bị khi tiếp tục.

**Tác nhân, mô tả chung:**

- Tác nhân: Người chơi (PC / Android).

- Mô tả chung: Mô tả hoạt động của bảng `PAUSED` (`PauseMenuVisualsController`), bộ đếm `ContinueCountdownRoutine` và luồng tự lưu định kỳ mỗi `5.0s` trong `GameManager`.

**Luồng sự kiện chính**

*Bảng 2.11 Luồng sự kiện chính use case tạm dừng và tự động lưu trận đấu*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Nhấn `ESC`/`P` hoặc bấm nút Pause cảm ứng trong trận đấu. | - |
| - | 2. `GameManager.Pause()` đặt `Time.timeScale = 0f`, mở bảng `PAUSED` hiển thị thông số `STAGE \| DIFF \| LV \| TIME \| HP` cùng 2 thanh chỉnh âm lượng `MUSIC` / `SFX`. |
| 3. Chọn `RESUME`, `RESTART` hoặc `MAIN MENU`. | - |
| - | 4a. Nếu chọn `RESUME`: chạy `ContinueCountdownRoutine()` đếm lùi `3..2..1` bằng `Time.unscaledDeltaTime` rồi khôi phục trận đấu. |
| - | 4b. Nếu chọn `MAIN MENU`: gọi `SaveRunProgress()` ghi JSON vào `ActiveRunSave_V1` và chuyển về cảnh `Main Menu`. |

**Luồng thay thế:** Song song trong khi chơi, cứ mỗi `5.0s` không phụ thuộc `timeScale`, nếu người chơi không ở trong cắt cảnh/chuyển màn hay đã kết thúc, `GameManager` tự động chụp `RunSaveData` ghi xuống `PlayerPrefs`.

**Các yêu cầu cụ thể:** Bộ đếm `3..2..1` kẹp mỗi khung hình bằng `Mathf.Min(Time.unscaledDeltaTime, 0.05f)` để không bị nhảy bước nếu máy giật khung hình lúc đóng băng thời gian.

**Điều kiện trước:** Trận đấu đang diễn ra ở cảnh `Game.unity`.

**Điều kiện sau:** Trạng thái trận đấu được bảo toàn an toàn hoặc tiếp tục nhịp nhàng không gây bất ngờ.

#### 2.4.2.11. Use case xử lý thất bại và cắt cảnh chiến thắng

![Hình 2.14 Use case xử lý thất bại và cắt cảnh chiến thắng](figures/dtu_uc11.png)
*Hình 2.14 Use case xử lý thất bại và cắt cảnh chiến thắng*

**Mục đích:** Xử lý hai kịch bản kết thúc ván đấu: trình chiếu cắt cảnh ngã xuống trước bảng `Game Over` khi hết máu, hoặc chuyển sang cảnh `EndingCutscene` ghi tên tác giả khi hạ gục Boss Màn 3.

**Tác nhân, mô tả chung:**

- Tác nhân: Người chơi (PC / Android).

- Mô tả chung: Mô tả đồng bộ giữa xóa save dở (`ClearSave`), ghi kỷ lục `LeaderboardManager` và chạy chuỗi cắt cảnh `DefeatCutsceneTransition` / `EndingCutsceneController`.

**Luồng sự kiện chính**

*Bảng 2.12 Luồng sự kiện chính use case xử lý thất bại và cắt cảnh chiến thắng*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| - | 1a. Nếu máu về `0`: `GameManager.GameOver()` xóa save cũ, ghi `survivalTime` vào BXH, chạy `DefeatCutsceneTransition` (`3.35s`) trước khi mở bảng `GAME OVER`. |
| - | 1b. Nếu hạ xong Boss Màn 3: `OnStageCleared()` xóa save cũ, ghi `survivalTime` vào BXH, truyền dữ liệu thắng qua `SetPendingVictoryData()` và nạp `EndingCutscene.unity`. |
| - | 2. `EndingCutsceneController` chạy 4 hồi chiến thắng (nhạc Victory, pháo hoa, Trái Đất hồi sinh) và cuộn `After Credits` ghi tên tác giả Đặng Quang Huy cùng GVHD Th.S Nguyễn Minh Đức. |
| 3. Nhấn nút `TRY AGAIN` / `PLAY AGAIN` hoặc `MAIN MENU`. | - |
| - | 4. Tải lại màn chơi hoặc quay về `Main Menu`. |

**Luồng thay thế:** Trong `DefeatCutsceneTransition`, sau `0.45s` đầu tiên người chơi có thể bấm phím hoặc chạm màn hình để bỏ qua nhanh vào bảng `GAME OVER`. Ở `EndingCutscene`, nút bỏ qua đưa nhanh tới phần `After Credits`.

**Các yêu cầu cụ thể:** Bảng `GAME OVER` hiển thị 4 thẻ thông số (`STAGE REACHED`, `SURVIVAL TIME`, `DIFFICULTY`, `HERO LEVEL`) và huy hiệu `NEW BEST RECORD!` nếu vượt kỷ lục.

**Điều kiện trước:** Nhân vật tử vong (`HP = 0`) hoặc hạ gục Boss cuối Màn 3.

**Điều kiện sau:** Kết thúc chu trình một ván chơi hoàn chỉnh và cập nhật bảng xếp hạng cục bộ.

#### 2.4.2.12. Use case cấu hình dữ liệu quái, màn chơi và đóng gói

![Hình 2.15 Use case cấu hình dữ liệu quái, màn chơi và đóng gói bản dựng](figures/dtu_uc12.png)
*Hình 2.15 Use case cấu hình dữ liệu quái, màn chơi và đóng gói bản dựng*

**Mục đích:** Cho phép nhà phát triển cân chỉnh chỉ số quái, sóng quái từng bản đồ qua `ScriptableObject` mà không sửa mã C#, quản lý lịch sử bằng Git và đóng gói 5 cảnh đa nền tảng.

**Tác nhân, mô tả chung:**

- Tác nhân: Nhà phát triển / Quản trị cấu hình.

- Mô tả chung: Mô tả thao tác biên tập các tệp `EnemyDatabase.asset`, `Map1..Map3.asset`, kiểm thử trên Unity Play Mode và thiết lập `ProjectSettings` cho Windows/Android.

**Luồng sự kiện chính**

*Bảng 2.13 Luồng sự kiện chính use case cấu hình dữ liệu quái, màn chơi và đóng gói*

| Hành động của tác nhân | Phản ứng của hệ thống |
| --- | --- |
| 1. Mở `EnemyDatabase.asset` và `Map1..Map3.asset` trong cửa sổ Inspector. | - |
| 2. Hiệu chỉnh thông số quái (`baseHealth`, `baseDamage`, `baseMoveSpeed`, `baseExperience`), hệ số nhân bản đồ và danh sách `waves` / `enemyOverrides`. | - |
| - | 3. Khi chạy `Play Mode`, `EnemySpawner.LoadMap()` nhân bản waves sang `runtimeWaves` và tính chỉ số quái động theo độ khó. |
| 4. Commit thay đổi bằng Git/GitHub và mở `Build Settings` kiểm tra 5 cảnh cùng gói `com.SaveEarth.SaveEarth` (`MinSDK = 23`). | - |
| - | 5. Đóng gói bản chạy thử nghiệm trên PC (`[CẦN BỔ SUNG / RÀ SOÁT]` bước ký Keystore và test APK thật). |

**Luồng thay thế:** Nếu `WeaponDataSO` chưa được gán vào thuộc tính `weaponData` trên scene `Game.unity`, `Weapon.ApplyWeaponData()` bỏ qua an toàn và sử dụng danh sách `stats` gán trực tiếp trên Inspector.

**Các yêu cầu cụ thể:** Mặc dù `EnemyDatabase.asset` khai báo `baseExperience` cho `boss1/2/3` (`25/30/40`), quy tắc kiểm soát tại `Enemy.cs` bắt buộc giữ thưởng kinh nghiệm của Boss bằng `0`.

**Điều kiện trước:** Mở dự án trên Unity Editor `6000.0.24f1` với đầy đủ mã nguồn và tài sản `.asset`.

**Điều kiện sau:** Dữ liệu cân bằng game và cấu hình đóng gói được cập nhật đồng bộ.

## 2.5. SƠ ĐỒ TUẦN TỰ (SEQUENCE DIAGRAM)

### 2.5.1. Sơ đồ tuần tự khởi động và xem cắt cảnh mở đầu

![Hình 2.16 Sơ đồ tuần tự khởi động và xem cắt cảnh mở đầu](figures/dtu_seq01.png)
*Hình 2.16 Sơ đồ tuần tự khởi động và xem cắt cảnh mở đầu*

### 2.5.2. Sơ đồ tuần tự xem bảng hướng dẫn và thông tin dự án

![Hình 2.17 Sơ đồ tuần tự xem bảng hướng dẫn và thông tin dự án](figures/dtu_seq02.png)
*Hình 2.17 Sơ đồ tuần tự xem bảng hướng dẫn và thông tin dự án*

### 2.5.3. Sơ đồ tuần tự cài đặt âm lượng hệ thống

![Hình 2.18 Sơ đồ tuần tự cài đặt âm lượng hệ thống](figures/dtu_seq03.png)
*Hình 2.18 Sơ đồ tuần tự cài đặt âm lượng hệ thống*

### 2.5.4. Sơ đồ tuần tự xem bảng xếp hạng theo độ khó

![Hình 2.19 Sơ đồ tuần tự xem bảng xếp hạng theo độ khó](figures/dtu_seq04.png)
*Hình 2.19 Sơ đồ tuần tự xem bảng xếp hạng theo độ khó*

### 2.5.5. Sơ đồ tuần tự chọn độ khó và bắt đầu ván mới

![Hình 2.20 Sơ đồ tuần tự chọn độ khó và bắt đầu ván mới](figures/dtu_seq05.png)
*Hình 2.20 Sơ đồ tuần tự chọn độ khó và bắt đầu ván mới*

### 2.5.6. Sơ đồ tuần tự tiếp tục ván chơi dở (Continue)

![Hình 2.21 Sơ đồ tuần tự tiếp tục ván chơi dở (Continue)](figures/dtu_seq06.png)
*Hình 2.21 Sơ đồ tuần tự tiếp tục ván chơi dở (Continue)*

### 2.5.7. Sơ đồ tuần tự di chuyển, giữ hướng mặt và lướt nhanh (Dash)

![Hình 2.22 Sơ đồ tuần tự di chuyển, giữ hướng mặt và lướt nhanh (Dash)](figures/dtu_seq07.png)
*Hình 2.22 Sơ đồ tuần tự di chuyển, giữ hướng mặt và lướt nhanh (Dash)*

### 2.5.8. Sơ đồ tuần tự chiến đấu tự động, thu thập EXP và nâng cấp

![Hình 2.23 Sơ đồ tuần tự chiến đấu tự động, thu thập EXP và nâng cấp](figures/dtu_seq08.png)
*Hình 2.23 Sơ đồ tuần tự chiến đấu tự động, thu thập EXP và nâng cấp*

### 2.5.9. Sơ đồ tuần tự giao chiến Boss và chuyển màn SkyBeam

![Hình 2.24 Sơ đồ tuần tự giao chiến Boss và chuyển màn SkyBeam](figures/dtu_seq09.png)
*Hình 2.24 Sơ đồ tuần tự giao chiến Boss và chuyển màn SkyBeam*

### 2.5.10. Sơ đồ tuần tự tạm dừng và tự động lưu trận đấu

![Hình 2.25 Sơ đồ tuần tự tạm dừng và tự động lưu trận đấu](figures/dtu_seq10.png)
*Hình 2.25 Sơ đồ tuần tự tạm dừng và tự động lưu trận đấu*

### 2.5.11. Sơ đồ tuần tự xử lý thất bại và cắt cảnh chiến thắng

![Hình 2.26 Sơ đồ tuần tự xử lý thất bại và cắt cảnh chiến thắng](figures/dtu_seq11.png)
*Hình 2.26 Sơ đồ tuần tự xử lý thất bại và cắt cảnh chiến thắng*

### 2.5.12. Sơ đồ tuần tự cấu hình dữ liệu quái, màn chơi và đóng gói

![Hình 2.27 Sơ đồ tuần tự cấu hình dữ liệu quái, màn chơi và đóng gói](figures/dtu_seq12.png)
*Hình 2.27 Sơ đồ tuần tự cấu hình dữ liệu quái, màn chơi và đóng gói*

## 2.6. SƠ ĐỒ HOẠT ĐỘNG (ACTIVITY DIAGRAM)

### 2.6.1. Sơ đồ hoạt động khởi động và xem cắt cảnh mở đầu

![Hình 2.28 Sơ đồ hoạt động khởi động và xem cắt cảnh mở đầu](figures/dtu_act01.png)
*Hình 2.28 Sơ đồ hoạt động khởi động và xem cắt cảnh mở đầu*

### 2.6.2. Sơ đồ hoạt động xem bảng hướng dẫn và thông tin dự án

![Hình 2.29 Sơ đồ hoạt động xem bảng hướng dẫn và thông tin dự án](figures/dtu_act02.png)
*Hình 2.29 Sơ đồ hoạt động xem bảng hướng dẫn và thông tin dự án*

### 2.6.3. Sơ đồ hoạt động cài đặt âm lượng hệ thống

![Hình 2.30 Sơ đồ hoạt động cài đặt âm lượng hệ thống](figures/dtu_act03.png)
*Hình 2.30 Sơ đồ hoạt động cài đặt âm lượng hệ thống*

### 2.6.4. Sơ đồ hoạt động xem bảng xếp hạng theo độ khó

![Hình 2.31 Sơ đồ hoạt động xem bảng xếp hạng theo độ khó](figures/dtu_act04.png)
*Hình 2.31 Sơ đồ hoạt động xem bảng xếp hạng theo độ khó*

### 2.6.5. Sơ đồ hoạt động chọn độ khó và bắt đầu ván mới

![Hình 2.32 Sơ đồ hoạt động chọn độ khó và bắt đầu ván mới](figures/dtu_act05.png)
*Hình 2.32 Sơ đồ hoạt động chọn độ khó và bắt đầu ván mới*

### 2.6.6. Sơ đồ hoạt động tiếp tục ván chơi dở (Continue)

![Hình 2.33 Sơ đồ hoạt động tiếp tục ván chơi dở (Continue)](figures/dtu_act06.png)
*Hình 2.33 Sơ đồ hoạt động tiếp tục ván chơi dở (Continue)*

### 2.6.7. Sơ đồ hoạt động di chuyển, giữ hướng mặt và lướt nhanh (Dash)

![Hình 2.34 Sơ đồ hoạt động di chuyển, giữ hướng mặt và lướt nhanh (Dash)](figures/dtu_act07.png)
*Hình 2.34 Sơ đồ hoạt động di chuyển, giữ hướng mặt và lướt nhanh (Dash)*

### 2.6.8. Sơ đồ hoạt động chiến đấu tự động, thu thập EXP và nâng cấp

![Hình 2.35 Sơ đồ hoạt động chiến đấu tự động, thu thập EXP và nâng cấp](figures/dtu_act08.png)
*Hình 2.35 Sơ đồ hoạt động chiến đấu tự động, thu thập EXP và nâng cấp*

### 2.6.9. Sơ đồ hoạt động giao chiến Boss và chuyển màn SkyBeam

![Hình 2.36 Sơ đồ hoạt động giao chiến Boss và chuyển màn SkyBeam](figures/dtu_act09.png)
*Hình 2.36 Sơ đồ hoạt động giao chiến Boss và chuyển màn SkyBeam*

### 2.6.10. Sơ đồ hoạt động tạm dừng và tự động lưu trận đấu

![Hình 2.37 Sơ đồ hoạt động tạm dừng và tự động lưu trận đấu](figures/dtu_act10.png)
*Hình 2.37 Sơ đồ hoạt động tạm dừng và tự động lưu trận đấu*

### 2.6.11. Sơ đồ hoạt động xử lý thất bại và cắt cảnh chiến thắng

![Hình 2.38 Sơ đồ hoạt động xử lý thất bại và cắt cảnh chiến thắng](figures/dtu_act11.png)
*Hình 2.38 Sơ đồ hoạt động xử lý thất bại và cắt cảnh chiến thắng*

### 2.6.12. Sơ đồ hoạt động cấu hình dữ liệu quái, màn chơi và đóng gói

![Hình 2.39 Sơ đồ hoạt động cấu hình dữ liệu quái, màn chơi và đóng gói](figures/dtu_act12.png)
*Hình 2.39 Sơ đồ hoạt động cấu hình dữ liệu quái, màn chơi và đóng gói*

## 2.7. SƠ ĐỒ LỚP (CLASS DIAGRAM)

Sơ đồ lớp mô tả các thành phần lập trình cốt lõi của trò chơi Save Earth và quan hệ phụ thuộc giữa chúng. Các bộ điều phối trung tâm (`GameManager`, `PlayerController`, `UIController`, `AudioController`, `MobileTouchControls`) sử dụng mẫu Singleton trong cảnh `Game.unity`. Lớp cơ sở `Weapon` chứa danh sách `WeaponStats` (có thể nạp từ `WeaponDataSO` hoặc cấu hình trên Inspector) và cho 3 lớp con `DirectionalWeapon`, `SpinWeapon`, `AreaWeapon` kế thừa. Ở phân hệ kẻ địch, `EnemySpawner` đọc cấu trúc `MapDataSO` kết hợp `EnemyDatabaseSO` để khởi tạo `Enemy`; khi là thủ lĩnh, `Enemy` ủy quyền thi triển bộ chiêu thức cho một trong ba lớp thực thi giao diện `IBossController` (`BossController`, `Map2BossController`, `Map3BossController`). Dữ liệu phiên chơi dở được tuần tự hóa qua `RunSaveManager` cùng `RunSaveData`, còn bảng xếp hạng do `LeaderboardManager` quản lý theo độ khó.

![Hình 2.40 Sơ đồ lớp của trò chơi Save Earth](figures/dtu_class_diagram.png)
*Hình 2.40 Sơ đồ lớp của trò chơi Save Earth*

## 2.8. THIẾT KẾ MÔ HÌNH DỮ LIỆU CẤU HÌNH VÀ LƯU TRỮ

Save Earth không sử dụng hệ quản trị cơ sở dữ liệu quan hệ SQL hay máy chủ trực tuyến. Toàn bộ dữ liệu được tổ chức thành hai nhóm tách biệt ngay trong dự án Unity: Nhóm dữ liệu thiết kế tĩnh lưu trong các tệp tài sản `ScriptableObject` (`EnemyDatabase.asset`, `Map1.asset`..`Map3.asset`) kèm cấu hình cấp vũ khí trên cảnh `Game.unity`; và Nhóm dữ liệu trạng thái người dùng/phiên chơi lưu cục bộ trên máy qua khóa `PlayerPrefs` (chủ yếu dưới dạng chuỗi JSON bởi `JsonUtility`). Trong các bảng mô hình vật lý bên dưới, cột `Extra` mô tả vai trò từng trường kèm tham chiếu giữa các cấu trúc dữ liệu (nếu có).

### 2.8.1. Mô hình quan hệ dữ liệu

![Hình 2.41 Mô hình quan hệ dữ liệu cấu hình (.asset) và lưu trữ cục bộ (PlayerPrefs)](figures/dtu_erd_diagram.png)
*Hình 2.41 Mô hình quan hệ dữ liệu cấu hình (.asset) và lưu trữ cục bộ (PlayerPrefs)*

### 2.8.2. Mô hình vật lý

**•** enemy_definition (trong `EnemyDatabase.asset`)

Lưu danh mục quái thường (`enemy1`, `enemy2`, `enemy3`, `energy_enemy`) và 3 Boss (`boss1`, `boss2`, `boss3`) theo chuẩn `EnemyDatabaseSO`.

*Bảng 2.14 Bảng cấu trúc enemy_definition (EnemyDatabaseSO)*

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| enemyId | string | NO | Mã định danh duy nhất dùng tra cứu không phân biệt hoa/thường |
| enemyName | string | NO | Tên hiển thị mô tả loại quái hoặc thủ lĩnh |
| enemyPrefab | GameObject | NO | Tham chiếu Prefab thực thể trên đĩa |
| destroyEffect | GameObject | YES | Hiệu ứng nổ khi bị tiêu diệt |
| baseHealth | float | NO | Máu gốc (mặc định 10f; Boss: 650/675/700) |
| baseMoveSpeed | float | NO | Tốc độ di chuyển gốc |
| baseDamage | float | NO | Sát thương va chạm gốc |
| baseExperience | int | NO | EXP gốc (bị Enemy.cs ép = 0 nếu isBoss == true) |
| pushTime | float | NO | Thời gian giật lùi khi trúng đòn |

**•** map_data_so (trong `Map1.asset`, `Map2.asset`, `Map3.asset`)

Lưu thông số tổng thể và bộ hệ số nhân cho 3 bản đồ: `Green Meadow`, `Scorching Desert`, `Abyssal Volcano`.

*Bảng 2.15 Bảng cấu trúc map_data_so (MapDataSO)*

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| mapId | string | NO | Mã định danh bản đồ (`map_1`, `map_2`, `map_3`) |
| mapName | string | NO | Tên hiển thị trên HUD và Stage Clear |
| enemyDatabase | AssetRef | NO | Liên kết tới tài sản EnemyDatabase.asset (tham chiếu `enemy_definition.enemyId`) |
| healthMultiplier | float | NO | Hệ số máu quái theo màn (0.85 / 1.05 / 1.25) |
| damageMultiplier | float | NO | Hệ số sát thương theo màn (0.85 / 1.00 / 1.15) |
| speedMultiplier | float | NO | Hệ số tốc độ theo màn (0.95 / 1.05 / 1.15) |
| expMultiplier | float | NO | Hệ số kinh nghiệm theo màn (1.20 / 1.30 / 1.50) |
| waves | List | NO | Danh sách 6 đợt quái (65 / 70 / 75 quái mỗi màn) (tham chiếu `wave_config`) |
| enemyOverrides | List | YES | Danh sách ghi đè hệ số riêng cho từng enemyId (tham chiếu `enemy_map_override`) |

**•** wave_config và enemy_map_override (thuộc `MapDataSO`)

Quy định số lượng quái, chu kỳ sinh quái từng đợt và ngoại lệ hệ số riêng trên mỗi bản đồ.

*Bảng 2.16 Bảng cấu trúc wave_config (WaveConfig)*

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| mapId | string | NO | Bản đồ chứa cấu hình đợt quái (tham chiếu `map_data_so.mapId`) |
| enemyId | string | NO | Loại quái sinh ra trong đợt (`enemy1..3`, `boss1..3`) (tham chiếu `enemy_definition.enemyId`) |
| initialSpawnInterval | float | NO | Khoảng thời gian trễ ban đầu giữa hai lần sinh (giây) |
| enemiesPerWave | int | NO | Tổng số lượng quái cần sinh trong đợt |

*Bảng 2.17 Bảng cấu trúc enemy_map_override (EnemyMapOverride)*

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| mapId | string | NO | Bản đồ áp dụng quy tắc ghi đè (tham chiếu `map_data_so.mapId`) |
| enemyId | string | NO | Quái mục tiêu được thay thế hệ số nhân chung (tham chiếu `enemy_definition.enemyId`) |
| healthMultiplier | float | NO | Hệ số máu ghi đè (>= 0.1) |
| damageMultiplier | float | NO | Hệ số sát thương ghi đè (>= 0.1) |
| speedMultiplier | float | NO | Hệ số tốc độ ghi đè (>= 0.1) |
| expMultiplier | float | NO | Hệ số EXP ghi đè (>= 0.1) |

**•** weapon_stats_config (gắn trên cảnh `Game.unity` hoặc `WeaponDataSO`)

Lưu bảng thông số từng cấp độ của 3 vũ khí tự động (`DirectionalWeapon` 11 cấp, `SpinWeapon` 12 cấp, `AreaWeapon` 11 cấp).

*Bảng 2.18 Bảng cấu trúc weapon_stats_config (WeaponStats)*

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| weaponLevel | int | NO | Chỉ số cấp độ hiện tại (bắt đầu từ 0 đến stats.Count - 1) |
| cooldown | float | NO | Thời gian hồi chiêu giữa hai nhịp kích hoạt (giây) |
| duration | float | NO | Thời gian tồn tại của đạn hoặc vùng tác dụng |
| damage | float | NO | Sát thương gây ra mỗi lần chạm quái |
| range | float | NO | Bán kính vùng tỏa hoặc cự ly quỹ đạo |
| speed | float | NO | Tốc độ bay hoặc tốc độ quay |
| amount | float | NO | Số lượng đạn hoặc quả cầu kích hoạt đồng thời |
| description | string | YES | Mô tả hiển thị trên thẻ nâng cấp khi lên cấp |

**•** run_save_data (lưu JSON trong `PlayerPrefs` khóa `ActiveRunSave_V1`)

Ảnh chụp trạng thái ván chơi đang diễn ra, phục vụ khôi phục từ nút `CONTINUE` ở Menu chính.

*Bảng 2.19 Bảng cấu trúc run_save_data (RunSaveData)*

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| saveKey | string | NO | Khóa PlayerPrefs cố định `ActiveRunSave_V1` |
| isAlive | bool | NO | Chỉ nạp lại nếu `isAlive == true` và `playerHealth > 0` |
| mapIndex / difficulty | int / int | NO | Chỉ số bản đồ (0..2) và độ khó (0: Easy, 1: Normal, 2: Hard) |
| gameTime | float | NO | Tổng thời gian sinh tồn tích lũy (giây) |
| hasPendingLevelUp | bool | NO | Đánh dấu mở lại bảng Level Up ngay khi vừa resume |
| playerPosX / playerPosY | float | NO | Tọa độ nhân vật tại thời điểm tự lưu |
| playerHealth / Max | float | NO | Máu hiện tại và máu tối đa (mặc định 10) |
| moveSpeed | float | NO | Tốc độ di chuyển hiện tại (mặc định 2.7) |
| experience / currentLevel | int | NO | Điểm kinh nghiệm tích lũy và cấp độ nhân vật |
| lastDirX / lastDirY | float | NO | Hướng quay mặt cuối cùng giữ nguyên khi tải lại |
| immunityTimer | float | NO | Thời gian miễn nhiễm sát thương còn lại |
| waveNumber / bossSpawned | int / bool | NO | Số thứ tự đợt quái và trạng thái Boss đã xuất hiện |

**•** weapon_save_data, wave_save_data và enemy_save_data (mảng con trong JSON `RunSaveData`)

Lưu trạng thái chi tiết của từng món vũ khí, từng đợt sinh quái và từng quái/Boss còn sống trên bản đồ.

*Bảng 2.20 Bảng cấu trúc weapon_save_data (WeaponSaveData)*

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| weaponName | string | NO | Tên vũ khí để ánh xạ đúng thành phần trên PlayerController |
| isActive | bool | NO | Đánh dấu vũ khí đã mở khóa hay chưa |
| weaponLevel | int | NO | Cấp độ hiện tại của vũ khí đang mở |

*Bảng 2.21 Bảng cấu trúc wave_save_data và enemy_save_data*

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| spawnTimer / currentInterval | float | NO | Thời gian đếm ngược còn lại của từng đợt quái trong Wave |
| spawnedEnemyCount | int | NO | Số lượng quái đã sinh trong đợt hiện tại |
| enemyId | string | NO | Mã quái để tra lại Prefab từ MapDataSO (tham chiếu `enemy_definition.enemyId`) |
| posX / posY / health | float | NO | Vị trí và lượng máu còn lại của quái/Boss trên sân |
| isBoss | bool | NO | Phân biệt quái thường với thủ lĩnh màn khi khôi phục |

**•** leaderboard_and_audio_prefs (khóa rời trong `PlayerPrefs`)

Lưu kỷ lục thời gian sinh tồn tối đa 5 mục cho từng độ khó cùng cấu hình âm thanh và độ khó đang chọn.

*Bảng 2.22 Bảng cấu trúc leaderboard_and_audio_prefs (PlayerPrefs)*

| Column | Type | Null | Extra |
| --- | --- | --- | --- |
| MusicVol | float | NO | Mức âm lượng nhạc nền [0.0001..1.0], mặc định 1.0 |
| SFXVol | float | NO | Mức âm lượng hiệu ứng [0.0001..1.0], mặc định 1.0 |
| SelectedMapIndex / Difficulty | int | NO | Bản đồ (0..2) và độ khó đang chọn trong MapSelectUI |
| Leaderboard_{diff}_Count | int | NO | Số lượng bản ghi hiện có cho từng độ khó (0..5) |
| Leaderboard_{diff}_Time_{i} | float | NO | Thời gian sinh tồn (giây), sắp xếp giảm dần (#1 là dài nhất) |

# CHƯƠNG III

# CÀI ĐẶT VÀ KIỂM THỬ

## 3.1. KẾT QUẢ THỰC HIỆN

### 3.1.1. Kiến trúc cảnh tổng thể và giao diện Pixel Art

Toàn bộ trò chơi Save Earth đóng gói 5 cảnh theo thứ tự trong `EditorBuildSettings.asset`: `[0] Loading.unity`, `[1] OpeningCutscene.unity`, `[2] Main Menu.unity`, `[3] Game.unity` và `[4] EndingCutscene.unity` (Hình 3.1). Việc tách cảnh mở đầu, Menu chính, chiến trường và cắt cảnh kết thúc giúp phân tách trách nhiệm khởi tạo, tiết kiệm bộ nhớ tài sản và giữ luồng chuyển cảnh rành mạch.

![Hình 3.1 Kiến trúc luồng 5 cảnh đóng gói trong dự án Save Earth](figures/dtu_scr_01_scenes_flow.png)
*Hình 3.1 Kiến trúc luồng 5 cảnh đóng gói trong dự án Save Earth*

Về mặt hình ảnh giao diện, toàn bộ hộp thoại và nút bấm trong trò chơi được chuẩn hóa theo phong cách Pixel Art cầm tay cổ điển thông qua lớp tiện ích `ProceduralArtHelper.cs` và `PixelModalUIHelper.cs`. Thuật toán dựng họa tiết nền `24x24` pixel với chế độ lọc `FilterMode.Point` (`PPU = 24`), cắt bo bậc thang 3 pixel ở bốn góc, kẻ hai lớp viền nổi/chìm (`rimLight`/`rimMid`) và đóng gói vùng cắt `9-slice` (`Vector4(6f, 6f, 6f, 6f)`) nhằm giữ sắc nét trên mọi độ phân giải PC hoặc di động (Hình 3.2).

![Hình 3.2 Khung cửa sổ 9-slice 24x24 và 5 tông màu nút bấm sinh bằng ProceduralArtHelper](figures/fig3_1_pokemon_ui.png)
*Hình 3.2 Khung cửa sổ 9-slice 24x24 và 5 tông màu nút bấm sinh bằng ProceduralArtHelper*

Để xử lý lỗi mất dấu tiếng Việt của phông Pixel gốc `ThaleahFat_TTF`, `RuntimeFontHelper.cs` dò phông hệ điều hành (`Segoe UI`, `Roboto`, `Noto Sans`, `Arial`, `Tahoma`) để sinh tài sản `TMP_FontAsset` động dạng `SDFAA` (`1024x1024`) và gắn vào danh sách fallback của `pixelFont`. Nhược điểm của giải pháp này là phụ thuộc vào phông cài sẵn trên máy đích nếu không gán `bundledFallbackFont`, và lần đầu mở hộp thoại có dấu tiếng Việt sẽ tốn chi phí sinh ký tự vào atlas động.

**Đoạn mã 3.1 Tạo khung cửa sổ 9-slice và nạp phông tiếng Việt động (ProceduralArtHelper.cs & RuntimeFontHelper.cs)**

```csharp
Vector4 border = new Vector4(6f, 6f, 6f, 6f);
Sprite win = Sprite.Create(tex, new Rect(0, 0, 24, 24), new Vector2(0.5f, 0.5f), 24f, 0, SpriteMeshType.FullRect, border);

cachedUnicodeFont = TryCreateFromOsFamily() ?? TryCreateFromOsFilePath();
if (cachedUnicodeFont == null && bundledFallbackFont != null)
    cachedUnicodeFont = TMP_FontAsset.CreateFontAsset(
        bundledFallbackFont, 72, 7, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
```

*Bảng 3.1 Tổng hợp các thành phần kỹ thuật giao diện và đồ họa của Save Earth*

| Thành phần kỹ thuật | Mô tả cài đặt thực tế trong Save Earth |
| --- | --- |
| Chuỗi 5 cảnh | `Loading.unity` -> `OpeningCutscene.unity` -> `Main Menu.unity` -> `Game.unity` -> `EndingCutscene.unity`. |
| Đồ họa Pixel Art | Lọc điểm ảnh `FilterMode.Point` cho toàn bộ sprite trong `Assets/Art` và khung giao diện tạo bằng code. |
| Khung cửa sổ 9-slice | `ProceduralArtHelper.CreatePokemonWindowSprite`: ô vuông 24x24, nền thép đậm `#1C263B`, 5 tông nút (Primary, Standard, Highlight, Danger, Disabled). |
| Phông chữ tiếng Việt | `RuntimeFontHelper.RegisterVietnameseFallback`: sinh `RuntimeVietnameseUnicodeSDF` làm fallback cho phụ đề và hướng dẫn. |
| Hệ thống âm thanh | `AudioController` điều khiển `Master.mixer` hai kênh `MusicVol`/`SFXVol` theo thang decibel logarit (`Mathf.Log10`). |

### 3.1.2. Màn hình khởi động (Loading)

Cảnh `Loading.unity` được điều khiển bởi `LoadingController.cs`, phục vụ đồng thời hai bối cảnh: chế độ khởi động đầu game (`minDisplayDuration = 2.35s`, hiển thị `BootTips` tiếng Anh) và chế độ nạp trước khi vào trận (`2.5s`, hiển thị `GameplayTips` tiếng Việt kèm độ khó đang chọn). Tại `Awake()`, lớp này chủ động khóa `Application.targetFrameRate = 60` và bật `Screen.sleepTimeout = SleepTimeout.NeverSleep` trên thiết bị di động.

![Hình 3.3 Minh họa hai chế độ màn hình Loading: Khởi động (a) và Vào trận (b)](figures/dtu_scr_02_loading_dual.png)
*Hình 3.3 Minh họa hai chế độ màn hình Loading: Khởi động (a) và Vào trận (b)*

*Bảng 3.2 Nội dung giao diện màn hình Loading*

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Màn hình chờ "Loading" (`LoadingController.cs`) |
| **Mô tả** | Màn hình chuyển tiếp khi mở game (vào OpeningCutscene) hoặc sau khi nhấn PLAY ở hộp thoại chọn độ khó (vào Game.unity). |
| **Cách truy cập** | Tự động chạy khi khởi động ứng dụng hoặc khi gọi `LoadingController.RequestGameplayLoading()`. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| GameTitle | Label | Tiêu đề game `SAVE EARTH` cỡ chữ 96 ở trung tâm. |
| Subtitle | Label | Thông điệp phụ (`THREE GUARDIANS...` hoặc `KHỞI HÀNH CHIẾN TRƯỜNG • ĐỘ KHÓ`). |
| Hero & Portal | Image / Sprite | Nhân vật chạy về phía cột sáng ở chế độ Gameplay. |
| ProgressBar | Image (Filled) | Thanh tiến trình 2 lớp cập nhật mượt từ 0% đến 100%. |
| TipLabel | Label | Luân phiên 3 câu thông báo khởi động hoặc chuẩn bị ra trận. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| Nạp tự động | Chờ đủ 2.35s / 2.5s | Chuyển sang `OpeningCutscene` hoặc `Game.unity` kèm fade mượt. | - |

### 3.1.3. Cắt cảnh mở đầu (OpeningCutscene)

Cảnh `OpeningCutscene.unity` trình chiếu kịch bản dẫn nhập 4 hồi bằng tiếng Việt thông qua `OpeningCutsceneController.cs`: Hồi I giới thiệu Trái Đất yên bình; Hồi II giới thiệu 3 thủ lĩnh hắc ám (`boss1`, `gardevoir`, `blaziken`); Hồi III thể hiện chiến binh giáng xuống qua luồng ánh sáng trời (`SkyBeam`); Hồi IV hiện biểu trưng trò chơi. Phụ đề dùng fallback phông tiếng Việt `RuntimeFontHelper` giúp khắc phục triệt để lỗi font rời rạc ở bản dựng đầu.

![Hình 3.4 Minh họa phân cảnh mở đầu 4 hồi tiếng Việt (OpeningCutsceneController)](figures/fig2_2_opening_cutscene.png)
*Hình 3.4 Minh họa phân cảnh mở đầu 4 hồi tiếng Việt (OpeningCutsceneController)*

*Bảng 3.3 Nội dung giao diện cắt cảnh mở đầu*

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Cắt cảnh mở đầu (`OpeningCutsceneController.cs`) |
| **Mô tả** | Trình chiếu cốt truyện 4 hồi tiếng Việt kèm hoạt ảnh sprite, hiệu ứng ánh sáng trời và nhạc nền giới thiệu trước khi mở Main Menu. |
| **Cách truy cập** | Tự động chuyển sang sau khi hoàn tất cảnh Loading khởi động. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| ActBanner | Label | Tiêu đề từng hồi ở viền đen phía trên (Hồi I đến Hồi IV). |
| CutsceneStage | SpriteRenderer | Khung sân khấu 2D diễn hoạt 3 Boss, cột sáng và Chiến binh. |
| SubtitleText | Label | Phụ đề tiếng Việt chạy ở dải đen phía dưới qua `RuntimeUnicodeSDF`. |
| BỎ QUA >> | Button | Nút bỏ qua nhanh (hoặc nhấn phím `Space`/`Return`/`Escape`). |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| BỎ QUA >> / Phím tắt | Hủy trình chiếu cắt cảnh | Chuyển ngay lập tức sang cảnh `Main Menu.unity`. | - |
| Chạy hết 4 hồi | Hoàn tất kịch bản mở đầu | Chuyển cảnh tự động về `Main Menu.unity`. | - |

### 3.1.4. Màn hình chính (Main Menu)

Màn hình chính được điều phối bởi `MenuManager.cs` kết hợp `MainMenuVisualsController.cs` nhằm bố trí Trái Đất pixel xoay ở phía trên, chiến binh cùng 3 Boss đứng hai bên và cụm 6 nút chức năng ở trung tâm (`START GAME`, `CONTINUE`, `LEADERBOARD`, `AUDIO`, `ABOUT`, `QUIT GAME`). Nút `CONTINUE` tự động đổi màu xanh và hiển thị nhãn `(Stage X - mm:ss)` nếu `RunSaveManager.TryLoad()` tìm thấy ván chơi hợp lệ, ngược lại sẽ chuyển sang trạng thái khóa (`Disabled`). Theo góp ý của giảng viên hướng dẫn, dòng chữ GVHD ở chân trang Menu chính đã được gỡ bỏ khỏi bố cục này để nhường chỗ cho hộp thoại `About` tách biệt.

![Hình 3.5 Minh họa bố cục Màn hình chính Save Earth với lưới 6 nút Pixel Art](figures/fig2_1_menu_showcase.png)
*Hình 3.5 Minh họa bố cục Màn hình chính Save Earth với lưới 6 nút Pixel Art*

*Bảng 3.4 Nội dung giao diện Màn hình chính*

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Màn hình chính (`Main Menu.unity`) |
| **Mô tả** | Cổng điều hướng trung tâm cung cấp lưới 2x3 nút bấm chính cùng nút `? HƯỚNG DẪN` ở góc trên bên phải. |
| **Cách truy cập** | Tự động mở sau `OpeningCutscene` hoặc khi người chơi thoát trận từ bảng Pause / Game Over / Ending. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| START GAME | Button | Mở hộp thoại chọn độ khó `SELECT DIFFICULTY` để bắt đầu ván mới. |
| CONTINUE | Button | Nạp lại ván dở từ khóa `ActiveRunSave_V1`; bị khóa xám nếu không có save. |
| LEADERBOARD | Button | Mở bảng xếp hạng thành tích thời gian sinh tồn theo 3 độ khó. |
| AUDIO | Button | Mở bảng chỉnh âm lượng `MUSIC` và `SFX`. |
| ABOUT | Button | Mở hộp thoại `VỀ CHÚNG TÔI` hiển thị thông tin tác giả. |
| QUIT GAME | Button | Thoát ứng dụng (`Application.Quit()`). |
| ? HƯỚNG DẪN | Button | Nút góc trên phải mở lại bảng Hướng dẫn chơi. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| START GAME | Mở chọn độ khó | Hiển thị modal `Map Select Panel`. | - |
| CONTINUE | Khôi phục ván dở | Mở `Game.unity` tại màn, máu và quái đã lưu. | Nút bị khóa nếu không có save hợp lệ. |
| LEADERBOARD / AUDIO / ABOUT | Mở modal tương ứng | Hiển thị hộp thoại `9-slice` ở lớp trên cùng. | - |
| QUIT GAME | Đóng trò chơi | Thoát ứng dụng. | - |

### 3.1.5. Hộp thoại Hướng dẫn chơi, Về chúng tôi, Âm lượng và Bảng xếp hạng

Bốn hộp thoại phụ trên `Main Menu` đều dùng chung khung `9-slice` và cơ chế đổ bóng văn bản từ `PixelModalUIHelper.cs` nhằm giữ sự nhất quán mỹ thuật (Hình 3.6):

- Bảng `HƯỚNG DẪN CHƠI` (`MainMenuTutorialController.cs`): Tự động bật lên khi vào Menu chính, chia 2 cột rõ ràng giữa `ĐIỀU KHIỂN` (`W A S D / Mũi tên`, `SPACE` lướt Dash `4s`, `ESC / P` tạm dừng) và `NHIỆM VỤ & MẸO` (`Vũ khí tự động`, `Diệt quái lấy EXP`, `Hạ 3 Boss`, `Cảnh giác vùng chiêu Boss`), kèm nút `ĐÃ HIỂU - ĐÓNG` đã được sửa triệt để lỗi mất chữ bằng `RuntimeUnicodeSDF`.
- Bảng `VỀ CHÚNG TÔI (ABOUT)`: Xây dựng trong `MainMenuVisualsController.BuildAboutPanel()`, hiển thị tên game `SAVE EARTH`, dòng `Tác giả: Đặng Quang Huy` và nút `ĐÓNG`.
- Bảng `AUDIO SETTINGS` (`AudioSettingsUI.cs`): Thay thế hoàn toàn `Slider` mặc định bằng cặp `FilledVolumeBar` gồm 2 lớp `Image` xếp chồng (`Image.Type.Filled` kéo ngang), cho phép chạm/kéo mượt mà trên cả chuột PC và màn hình cảm ứng.
- Bảng `LEADERBOARD` (`LeaderboardUI.cs`): Hiển thị song song 3 cột `EASY`, `NORMAL`, `HARD`, mỗi cột liệt kê thứ hạng `#1` đến `#5` theo định dạng `mm:ss` từ `LeaderboardManager.GetTopTimes()`.
![Hình 3.6 Minh họa 4 hộp thoại phụ: Hướng dẫn chơi (a), Về chúng tôi (b), Âm lượng (c) và Bảng xếp hạng (d)](figures/dtu_scr_03_about_audio_lb.png)
*Hình 3.6 Minh họa 4 hộp thoại phụ: Hướng dẫn chơi (a), Về chúng tôi (b), Âm lượng (c) và Bảng xếp hạng (d)*

**Đoạn mã 3.2 Xử lý kéo-chạm trực tiếp trên thanh 2 lớp ảnh trong FilledVolumeBar.cs**

```csharp
private void UpdateFromPointer(PointerEventData eventData) {
    if (barRect == null) barRect = GetComponent<RectTransform>();
    if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(barRect, eventData.position, eventData.pressEventCamera, out Vector2 localPos))
        return;
    Rect rect = barRect.rect;
    if (rect.width <= 0.01f) return;
    float normalized = Mathf.Clamp01((localPos.x - rect.xMin) / rect.width);
    SetValueWithoutNotify(Mathf.Clamp(normalized * maxValue, minValue, maxValue));
    OnValueChanged?.Invoke(Value);
}
```

*Bảng 3.5 Nội dung giao diện hộp thoại Hướng dẫn chơi và About*

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Hộp thoại `HƯỚNG DẪN CHƠI` & `VỀ CHÚNG TÔI (ABOUT)` |
| **Mô tả** | Hướng dẫn phím điều khiển/chiến thuật cho người chơi mới và tách thông tin tác giả khỏi thanh chân trang Menu. |
| **Cách truy cập** | Tự động bật bảng Hướng dẫn khi vào Menu, bấm `? HƯỚNG DẪN` hoặc nút `ABOUT`. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| ControlsSection | SubWindow | Cột trái giải thích phím `WASD`/Joystick, `SPACE` (Dash 4s), `ESC/P`. |
| ObjectivesSection | SubWindow | Cột phải mô tả cơ chế 4 bước sinh tồn và cảnh báo chiêu Boss. |
| ĐÃ HIỂU - ĐÓNG | Button | Nút đóng hộp thoại Hướng dẫn (dùng `RuntimeUnicodeSDF`). |
| AboutInfoWindow / ĐÓNG | SubWindow & Button | Hiển thị `SAVE EARTH`, `Tác giả: Đặng Quang Huy` và nút đóng. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| ĐÃ HIỂU - ĐÓNG / ĐÓNG | Đóng hộp thoại | Ẩn hộp thoại và trả tiêu điểm về Menu chính. | - |
| Phím ESC / Bấm nền tối | Đóng nhanh modal | Ẩn hộp thoại đang mở. | - |

*Bảng 3.6 Nội dung giao diện hộp thoại Audio Settings và Leaderboard*

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Hộp thoại `AUDIO SETTINGS` & `LEADERBOARD` |
| **Mô tả** | Chỉnh âm lượng nhạc nền/hiệu ứng theo thời gian thực bằng `FilledVolumeBar` và tra cứu Top 5 kỷ lục sinh tồn cho mỗi độ khó. |
| **Cách truy cập** | Nhấn nút `AUDIO` hoặc `LEADERBOARD` tại Menu chính (thanh Audio cũng tích hợp trong `PAUSED`). |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| MUSIC / SFX Bar | FilledVolumeBar | Thanh 2 lớp `Image.Type.Filled` hiển thị kèm phần trăm `0%..100%`. |
| EASY / NORMAL / HARD Col | SubWindow | Ba cột xếp hạng hiển thị tối đa 5 mốc `survivalTime` (`#1..#5` hoặc `--:--`). |
| BACK | Button | Đóng hộp thoại về màn hình trước. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| Kéo / Chạm thanh Audio | Thay đổi giá trị [0..1] | Cập nhật `AudioMixer` (`Log10 * 20f`) và lưu `PlayerPrefs`. | - |
| BACK / ESC | Đóng hộp thoại | Quay lại Menu chính. | - |

### 3.1.6. Hộp thoại Chọn độ khó, Tạm dừng và Game Over

Ba hộp thoại trung tâm của quy trình chơi gồm `SELECT DIFFICULTY` (`MainMenuModalStyler.cs`), `PAUSED` (`PauseMenuVisualsController.cs`) và `GAME OVER` (`GameOverVisualsController.cs`) được thiết kế đồng nhất theo cấu trúc khung đôi: thẻ tiêu đề phía trên, khung phụ tóm tắt thông số ở giữa và hàng nút hành động phân màu rõ ràng ở phía dưới (Hình 3.7).

![Hình 3.7 Minh họa bố cục các hộp thoại Chọn độ khó (b), Tạm dừng (c) và Game Over (d)](figures/fig3_2_modals_overview.png)
*Hình 3.7 Minh họa bố cục các hộp thoại Chọn độ khó (b), Tạm dừng (c) và Game Over (d)*

*Bảng 3.7 Nội dung giao diện hộp thoại Chọn độ khó*

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Hộp thoại `SELECT DIFFICULTY` (`MapSelectUI.cs` & `MainMenuModalStyler.cs`) |
| **Mô tả** | Cho phép người chơi chọn một trong ba cấp độ khó (`EASY`, `NORMAL`, `HARD`), xem tóm tắt hệ số và khởi hành sang màn chơi. |
| **Cách truy cập** | Nhấn nút `START GAME` tại Menu chính. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| EASY / NORMAL / HARD | Button | Ba nút chọn độ khó kèm nhãn `HP / DMG x0.65`, `STANDARD x0.85`, `EXTREME x1.25`. |
| SummaryCard | SubWindow | Hiển thị chuỗi tóm tắt: `Difficulty: ... | Stages: 1 -> 2 -> 3`. |
| PLAY | Button | Xóa save ván cũ, gọi `LoadingController.RequestGameplayLoading`. |
| BACK | Button | Đóng modal trở về Menu chính không thay đổi save. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| Chọn EASY/NORMAL/HARD | Cập nhật `SelectedDifficulty` | Đổi màu Highlight có con trỏ `▶` và lưu vào `PlayerPrefs`. | - |
| PLAY | Khởi tạo ván mới | Chuyển sang `Loading` 2.5s rồi vào Màn 1 (`Green Meadow`). | - |
| BACK / ESC | Hủy chọn | Quay lại `Main Menu`. | - |

*Bảng 3.8 Nội dung giao diện hộp thoại Tạm dừng (PAUSED)*

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Hộp thoại `PAUSED` (`PauseMenuVisualsController.cs`) |
| **Mô tả** | Tạm dừng thời gian trận đấu (`Time.timeScale = 0f`), hiển thị tóm tắt trạng thái nhân vật, thanh chỉnh âm lượng và các nút điều hướng. |
| **Cách truy cập** | Nhấn phím `ESC` / `P` trên PC hoặc bấm nút `PAUSE` góc trên phải trên màn hình cảm ứng. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| StatusStrip | Label | Hiển thị `STAGE X/3 | DIFFICULTY | LV | TIME | HP` làm tròn nguyên. |
| MUSIC / SFX Bar | FilledVolumeBar | Hai thanh chỉnh âm lượng phản hồi trực tiếp khi `timeScale = 0f`. |
| RESUME | Button | Đóng Pause, chạy đếm ngược `GET READY 3..2..1` rồi tiếp tục. |
| RESTART | Button | Tải lại ván chơi từ đầu. |
| MAIN MENU | Button | Gọi `RunSaveManager.SaveRun()` lưu JSON và quay về Menu chính. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| RESUME | Tiếp tục trận | Chạy `ContinueCountdownRoutine()` không bị giật bước nhờ `Mathf.Min(Time.unscaledDeltaTime, 0.05f)`. | - |
| MAIN MENU | Lưu & Thoát ra Menu | Ghi `ActiveRunSave_V1`, quay về Menu với nút `CONTINUE` sẵn sàng. | - |

### 3.1.7. Giao diện trận đấu HUD, Hướng nhìn nhân vật, Dash và Điều khiển cảm ứng

Trong cảnh `Game.unity`, giao diện chiến đấu (HUD) do `UIController.cs` đảm nhiệm, hiển thị đồng hồ trận đấu, tên bản đồ hiện tại (`Stage X/3 - MapName`), thanh kinh nghiệm `EXP`, chỉ số hồi chiêu `Dash` (`4s`) và thanh máu phía trên/HUD. Nhờ hàm `ApplyHealthDamage` quy đổi sát thương bằng `Mathf.RoundToInt` (Đoạn mã 3.3), chỉ số máu luôn hiển thị ở dạng số nguyên sạch sẽ như `9 / 10` kèm chuỗi phản hồi chớp đỏ `hurtFlashColor` trong `0.22s`, nhấp nháy `26 Hz`, rung camera và âm thanh bị thương.

![Hình 3.8 Minh họa giao diện HUD chiến đấu làm tròn máu nguyên và bảng chọn nâng cấp vũ khí](figures/dtu_scr_04_hud_levelup.png)
*Hình 3.8 Minh họa giao diện HUD chiến đấu làm tròn máu nguyên và bảng chọn nâng cấp vũ khí*

**Đoạn mã 3.3 Làm tròn máu số nguyên và kích hoạt chuỗi phản hồi bị thương trong PlayerController.cs**

```csharp
private void ApplyHealthDamage(float damage, bool isBurn) {
    if (damage <= 0f) return;
    int actualDamage = Mathf.Max(1, Mathf.RoundToInt(damage));
    int currentIntHp = playerHealth > 0f
        ? Mathf.Max(1, Mathf.RoundToInt(playerHealth)) : 0;
    playerHealth = Mathf.Max(0, currentIntHp - actualDamage);
    if (!isBurn) {
        hurtFlashTimer = Mathf.Max(0.05f, hurtFlashDuration);
        hurtBlinkTimer = Mathf.Max(hurtFlashTimer, immunityTimer);
        GameManager.Instance?.TriggerScreenShake(
            hurtCameraShakeIntensity, hurtCameraShakeDuration);
        AudioController.Instance?.PlayPlayerHurt(1f, 0.12f);
    }
    RefreshPlayerTint();
    UIController.Instance?.UpdateHealthSlider();
    DamageNumberController.Instance?.CreatePlayerDamageNumber(
        actualDamage, BodyCenter + new Vector3(0f, 0.45f, 0f), isBurn);
    if (playerHealth <= 0f) {
        gameObject.SetActive(false); GameManager.Instance?.GameOver();
    }
}
```

Về điều khiển đa nền tảng (Hình 3.9), `PlayerController.cs` giữ nguyên biến `lastMoveDirection` khi người chơi thả phím `WASD` để nhân vật không tự động xoay mặt xuống dưới và vũ khí `DirectionalWeapon` giữ đúng hướng ngắm. Trên thiết bị cảm ứng, `MobileTouchControls.cs` tự động kích hoạt cần gạt ảo (`maxKnobRadius = 72f`), nút `DASH` dạng `Image.Type.Filled` và nút `PAUSE` khi `Application.isMobilePlatform` đúng hoặc phát hiện `Input.touchCount > 0`.

![Hình 3.9 Ảnh chụp thực tế nhân vật giữ hướng nhìn sau khi thả WASD (a) và bố cục điều khiển cảm ứng MobileTouchControls (b)](figures/fig3_3_player_facing_mobile.png)
*Hình 3.9 Ảnh chụp thực tế nhân vật giữ hướng nhìn sau khi thả WASD (a) và bố cục điều khiển cảm ứng MobileTouchControls (b)*

*Bảng 3.9 Nội dung giao diện HUD chiến đấu và Điều khiển cảm ứng*

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Giao diện chiến đấu `Game.unity` & `MobileTouchControls` |
| **Mô tả** | Cập nhật chỉ số sinh tồn (máu nguyên, EXP, cấp, thời gian, giai đoạn màn), bảng nâng cấp vũ khí và cụm nút cảm ứng Android. |
| **Cách truy cập** | Hiển thị xuyên suốt khi chiến đấu trong cảnh `Game.unity`. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| HealthSlider / Label | Slider & Label | Hiển thị thanh máu và định dạng số nguyên `current / max` (ví dụ `9 / 10`). |
| ExperienceSlider | Slider | Theo dõi phần trăm `EXP` đến mốc lên cấp tiếp theo. |
| StageLabel & Timer | Label | Hiển thị `Stage X/3 - MapName` và đồng hồ sinh tồn `mm:ss`. |
| DashCooldown / Debuff | Image & Label | Thanh hồi chiêu `Dash` (`4s`) và cảnh báo trạng thái (`SLOWED!`, `REVERSED!`). |
| LevelUpPanel | Modal (3 Card) | Dừng game (`timeScale = 0`) cho chọn thẻ nâng cấp vũ khí (`LevelUpButton`). |
| Joystick / DASH Touch | Control Overlay | Tự ẩn trên PC; hiện cần gạt 72px và nút Dash khi dùng màn hình chạm / APK. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| WASD / Joystick | Di chuyển 8 hướng | Cập nhật `rb.linearVelocity` và giữ nguyên hướng mặt cuối khi dừng. | Bị đảo dấu trong `3s` nếu dính chiêu `ReverseControls` Boss 2. |
| Space / Nút DASH | Lướt xuyên quái | Bật `excludeLayers` qua lớp `Enemies` 0.22s, miễn sát thương. | Không thực thi khi chưa hết hồi chiêu `4.0s`. |
| Chọn thẻ LevelUp | Nâng cấp vũ khí | Tăng cấp vũ khí chọn và khôi phục `Time.timeScale = 1f`. | - |

### 3.1.8. Hệ thống 3 vũ khí tự động, 3 bản đồ và 3 thủ lĩnh (Boss)

Cả 3 nhóm vũ khí (`DirectionalWeapon` 11 cấp, `SpinWeapon` 12 cấp, `AreaWeapon` 11 cấp) đều kế thừa lớp cha `Weapon.cs` và tự kích hoạt theo `cooldown` (Hình 3.10). Trong cảnh `Game.unity`, các thành phần vũ khí dùng trực tiếp danh sách `stats` gán trên Inspector (`weaponData` đang để trống), nên `ResetWeaponState()` xóa toàn bộ đạn/quả cầu con và đưa `weaponLevel` về 0 mỗi khi nhân vật bước qua màn kế tiếp.

![Hình 3.10 Đặc tả 3 nhóm vũ khí tự động (Directional, Area, Spin) trong Save Earth](figures/fig2_5_weapons.png)
*Hình 3.10 Đặc tả 3 nhóm vũ khí tự động (Directional, Area, Spin) trong Save Earth*

Tiến trình chiến đấu dẫn người chơi lần lượt qua 3 bản đồ (`Map1`: 65 quái / 6 đợt, `Map2`: 70 quái / 6 đợt, `Map3`: 75 quái / 6 đợt — Hình 3.11) với Boss riêng ở cuối mỗi màn (Hình 3.12). Để khắc phục lỗi cũ từ bản thử nghiệm, `Enemy.cs` thực hiện hai quy tắc bắt buộc: cập nhật hướng lật `spriteRenderer.flipX = playerOnRight ^ invertFlipX` khi `!IsFlipLocked` giúp Boss luôn quay mặt về người chơi, và gán tường minh `experienceToGive = 0` trong cả `SetIsBoss(true)` lẫn `Init()` bất chấp trường `baseExperience` còn đặt `25/30/40` trong `EnemyDatabase.asset`.

![Hình 3.11 Tiến trình 3 màn chơi và luồng chuyển màn qua cột sáng SkyBeamTransition](figures/fig2_7_level_layout.png)
*Hình 3.11 Tiến trình 3 màn chơi và luồng chuyển màn qua cột sáng SkyBeamTransition*

![Hình 3.12 Cơ chế Skill Deck không lặp và bộ 4 chiêu thức của 3 Boss](figures/fig2_10_boss_ai.png)
*Hình 3.12 Cơ chế Skill Deck không lặp và bộ 4 chiêu thức của 3 Boss*

Riêng ở Màn 2, kỹ năng `SkyDiveSlam` trong `Map2BossController.cs` đưa Boss bay lên độ cao `11.5f`, di chuyển bóng theo người chơi `2.0s` rồi đáp xuống kích hoạt đồng thời `TriggerScreenShake(0.26f, 0.30f)` và `TriggerImpactPulse(-0.32f, 0.28f)` để tạo phản hồi rung mặt đất rõ nét khi tiếp đất.

Về mặt điều phối kỹ năng, cả `BossController` (Boss 1), `Map2BossController` (Boss 2) và `Map3BossController` (Boss 3) đều áp dụng cơ chế bộ bài `skillDeck` gồm 4 kỹ năng riêng mỗi màn, xáo trộn ngẫu nhiên bằng thuật toán Fisher-Yates khi hết bộ (Đoạn mã 3.4). Trước khi rút chiêu kế tiếp, hàm `RefillSkillDeck()` hoán đổi vị trí phần tử đầu nếu trùng với kỹ năng vừa tung (`lastCastSkill`), đồng thời `DrawNextSkill()` kiểm tra cờ duy trì (`isShieldActive` ở Boss 1 hoặc `isBurnAuraActive` ở Boss 3) để tránh lặp trùng hiệu ứng đang có hiệu lực.

**Đoạn mã 3.4 Xáo trộn bộ bài kỹ năng Fisher-Yates và tránh lặp lại liên tiếp trong BossController.cs**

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
        int swapIndex = Random.Range(0, i + 1);
        BossSkillType temp = skillDeck[i];
        skillDeck[i] = skillDeck[swapIndex];
        skillDeck[swapIndex] = temp;
    }

    if (lastCastSkill.HasValue && skillDeck.Count > 1 && skillDeck[0] == lastCastSkill.Value)
    {
        int swapIndex = Random.Range(1, skillDeck.Count);
        BossSkillType temp = skillDeck[0];
        skillDeck[0] = skillDeck[swapIndex];
        skillDeck[swapIndex] = temp;
    }
}
```

Đối với kỹ năng đa pha `SkyDiveSlam` của `Map2BossController.cs`, vòng lặp đáp đất dùng hàm nội suy bình phương `t * t` để tạo gia tốc rơi tự nhiên, hủy bóng cảnh báo `activeDiveShadow`, phát xung rung camera và chỉ trừ sát thương `CombatDamage * slamDamageScale` khi người chơi đứng trong bán kính `slamRadius` và không đang ở trạng thái lướt `IsDashing` (Đoạn mã 3.5).

**Đoạn mã 3.5 Nội suy pha lao đáp đất, rung camera và kiểm tra né Dash trong Map2BossController.cs**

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

*Bảng 3.10 Nội dung đặc tả giao diện trận đánh Boss và Chuyển màn*

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Trận đánh Boss (`IBossController`) & Chuyển màn (`SkyBeamTransition`) |
| **Mô tả** | Mở rộng tầm nhìn Camera (`+2f`), phát nhạc nền Boss, cảnh báo kỹ năng bằng vòng đỏ/tím và chuyển bản đồ qua cột sáng trời. |
| **Cách truy cập** | Tự động kích hoạt khi `EnemySpawner` kết thúc 6 đợt quái thường của bản đồ hiện tại. |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| BossWarning & Overlay | Image & Label | Nháy viền đỏ cảnh báo khi thủ lĩnh xuất hiện và zoom camera. |
| BossBlindOverlay | Image (Alpha) | Lớp phủ tối `3.0s` khi dính kỹ năng `BlindPlayer` của Boss 1. |
| Warning Ring / Shadow | SpriteRenderer | Vòng cảnh báo đỏ/tím cho vùng hút (`Map 2`), nhảy đáp đất và thiêu đốt (`Map 3`). |
| StageClearPanel | Modal | Hiển thị `STAGE X CLEAR!`, thời gian hiện tại và bước chuyển sang màn tiếp. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| Dùng Dash né kỹ năng | Miễn sát thương va chạm | Bỏ qua sát thương vùng đáp đất `SkyDiveSlam` khi `IsDashing == true`. | Nhận sát thương nguyên & hiệu ứng `SLOWED`/`REVERSED` nếu trúng. |
| Hạ Boss Màn 1 / 2 | Hoàn tất bản đồ | Trả `0 EXP`, chạy `SkyBeamTransition` lên trời rồi nạp Map 2 / 3. | - |
| Hạ Boss Màn 3 | Chiến thắng toàn game | Xóa save, ghi `LeaderboardManager` và mở cảnh `EndingCutscene.unity`. | - |

### 3.1.9. Cắt cảnh Thất bại (Game Over) và Chiến thắng (EndingCutscene)

Khi lượng máu nhân vật về 0, thay vì hiện ngay bảng thua đột ngột, hệ thống chạy `DefeatCutsceneTransition.cs` trong `3.35s` (cho phép bỏ qua sau `0.45s`) với tàn lửa và hạt ánh sáng rồi mới mở bảng `GAME OVER` (`GameOverVisualsController.cs`) hiển thị 4 thẻ thông số và 2 nút `TRY AGAIN` / `MAIN MENU`. Ngược lại, chiến thắng Boss Màn 3 dẫn sang cảnh `EndingCutscene.unity` (`EndingCutsceneController.cs`) gồm 4 hồi kèm nhạc chiến thắng, 5 loạt pháo hoa và phần `After Credits` ghi tên tác giả Đặng Quang Huy cùng giảng viên hướng dẫn Th.S Nguyễn Minh Đức (Hình 3.13).

![Hình 3.13 Cắt cảnh thất bại Game Over (a) và cắt cảnh chiến thắng kèm After Credits (b)](figures/fig3_4_cutscenes_victory_defeat.png)
*Hình 3.13 Cắt cảnh thất bại Game Over (a) và cắt cảnh chiến thắng kèm After Credits (b)*

*Bảng 3.11 Nội dung giao diện Thất bại (Game Over) và Chiến thắng (EndingCutscene)*

| Thuộc tính | Giá trị |
| --- | --- |
| **Giao diện** | Cắt cảnh Thất bại (`Game Over`) & Cắt cảnh Chiến thắng (`EndingCutscene`) |
| **Mô tả** | Hiển thị kết quả sau trận đấu kèm thống kê thời gian sinh tồn, phá kỷ lục và ghi nhận tác giả/giảng viên hướng dẫn. |
| **Cách truy cập** | Kích hoạt khi `playerHealth <= 0` (`GameOver`) hoặc khi đánh bại Boss Màn 3 (`OnStageCleared`). |

| Mục | Kiểu | Mô tả |
| --- | --- | --- |
| GameOverStatsGrid | 4 SubWindow | Hiển thị `STAGE REACHED`, `SURVIVAL TIME`, `DIFFICULTY`, `HERO LEVEL` + badge `NEW BEST RECORD!`. |
| TRY AGAIN / PLAY AGAIN | Button | Khởi động lại ván đấu mới từ đầu. |
| MAIN MENU | Button | Trở về cảnh `Main Menu.unity`. |
| AfterCreditsScroll | Modal & Label | Cuộn thông tin tác giả ĐẶNG QUANG HUY và GVHD Th.S NGUYỄN MINH ĐỨC. |

| Tên hành động | Mô tả | Thành công | Thất bại |
| --- | --- | --- | --- |
| Bấm / Chạm màn hình (Defeat) | Bỏ qua sau 0.45s | Mở nhanh bảng `GAME OVER`. | - |
| TRY AGAIN / PLAY AGAIN | Chơi lại | Nạp lại vòng chơi mới. | - |
| MAIN MENU | Về màn hình chính | Mở cảnh `Main Menu.unity`. | - |

### 3.1.10. Thông số nâng cấp 3 vũ khí và cơ chế khôi phục trận đấu

Trong cảnh `Game.unity`, cả ba vũ khí đều khởi chạy từ danh sách `WeaponStats` cấu hình trực tiếp trong Inspector thay vì gán từ tệp `WeaponDataSO`. Mỗi cấu trúc `WeaponStats` gồm bảy trường (`cooldown`, `duration`, `damage`, `range`, `speed`, `amount`, `description`), trong đó cách diễn giải trường `speed` khác nhau theo từng lớp kế thừa:

- `DirectionalWeapon` & `DirectionalWeaponPrefab`: Bắn `amount` quả cầu xuyên mục tiêu về hướng `PlayerController.Instance.lastMoveDirection` kèm độ lệch ngẫu nhiên `[-0.2f, 0.2f]`; tham số `speed` quy định vận tốc bay thẳng của đạn. Từ cấp 1 đến cấp 10, số quả cầu tăng dần từ `1` lên `8`; riêng ở cấp `11` (`FINAL`), trò chơi đánh đổi giảm `amount` còn `4` nhưng rút `cooldown` từ `0.8s` xuống `0.2s` và nâng `speed` lên `9` để chuyển sang cơ chế bắn liên thanh (Bảng 3.12).
- `SpinWeapon` & `SpinWeaponPrefab`: Sinh `amount` quả cầu quay quanh nhân vật với bán kính quỹ đạo `range`; tham số `speed` đóng vai trò hệ số tốc độ góc (`90 * Time.deltaTime * speed`). Khi tăng từ cấp `1` lên cấp `12` (`1` quả cầu lên `10` quả cầu, `range` từ `1.5` lên `4.0`), hệ số `speed` giảm dần từ `3.0` xuống `1.0` để ổn định tốc độ dài ở rìa ngoài quỹ đạo (Bảng 3.13).
- `AreaWeapon` & `AreaWeaponPrefab`: Tạo vùng tối bán kính mở rộng theo `range` trong thời gian `duration`; tham số `speed` quy định chu kỳ gây sát thương theo giây (`counter = speed`), nên giá trị `speed` giảm từ `0.5s` xuống `0.3s` ở cấp cao sẽ tăng tần suất gây sát thương lên quái nằm trong vùng (Bảng 3.14).
*Bảng 3.12 Chỉ số nâng cấp 11 cấp của DirectionalWeapon trong cảnh Game.unity*

| Cấp | Cooldown | Duration | Damage | Range | Speed | Amount | Mô tả nâng cấp (Inspector) |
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

*Bảng 3.13 Chỉ số nâng cấp 12 cấp của SpinWeapon trong cảnh Game.unity*

| Cấp | Cooldown | Duration | Damage | Range | Speed | Amount | Mô tả nâng cấp (Inspector) |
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
| 12 | 5 | 4 | 5 | 4 | 1 | 10 | Final |

*Bảng 3.14 Chỉ số nâng cấp 11 cấp của AreaWeapon trong cảnh Game.unity*

| Cấp | Cooldown | Duration | Damage | Range | Speed | Amount | Mô tả nâng cấp (Inspector) |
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

Khi người chơi chọn nút `CONTINUE` ở Menu chính, `GameManager.RestoreSavedRun()` đồng thời gọi `PlayerController.Instance.RestoreFromSave(save)` và `EnemySpawner.RestoreFromSave(save)`. Trước tiên `EnemySpawner.LoadMap()` nhân bản từng `WaveConfig` từ `MapDataSO` vào danh sách tạm `runtimeWaves` nhằm tránh làm thay đổi dữ liệu tài sản gốc, sau đó nạp lại bộ đếm từng đợt (`spawnTimer`, `currentSpawnInterval`, `spawnedEnemyCount`) và khởi tạo lại toàn bộ quái hoặc thủ lĩnh đang sống tại đúng tọa độ cùng lượng máu còn lại (Đoạn mã 3.6).

**Đoạn mã 3.6 Khôi phục đợt quái runtime và thực thể đang tồn tại từ RunSaveData trong EnemySpawner.cs**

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

## 3.2. KIỂM THỬ VÀ ĐÁNH GIÁ HỆ THỐNG

### 3.2.1. Kiểm thử chức năng (18 kịch bản kiểm thử)

Hệ thống được kiểm thử hộp đen trên Unity Play Mode (Windows PC) kết hợp đối chiếu trực tiếp mã nguồn C# qua 18 ca kiểm thử bao phủ 5 cảnh, giao diện tiếng Việt, hướng nhìn, lướt `Dash`, máu số nguyên, 3 vũ khí, 3 Boss, lưu JSON, bảng xếp hạng và điều khiển cảm ứng (Bảng 3.15). Riêng `TC-18` đối với bản dựng APK trên điện thoại Android thật được đánh dấu rõ trạng thái chưa nghiệm thu trên thiết bị vật lý.

*Bảng 3.15 Kết quả 18 kịch bản kiểm thử chức năng cho Save Earth (TC-01 đến TC-18)*

| Mã ca | Hạng mục kiểm thử | Kịch bản thao tác | Kết quả quan sát thực tế | Trạng thái |
| --- | --- | --- | --- | --- |
| TC-01 | Luồng 5 cảnh | Chạy từ `Loading.unity` qua hết 5 scene. | Chuyển cảnh khớp `EditorBuildSettings`; không còn lỗi thiếu GUID dòng 303 `EndingCutscene.unity`. | Đạt (PC/Editor) |
| TC-02 | Cắt cảnh mở đầu | Xem 4 hồi tiếng Việt & thử bấm `BỎ QUA >>`. | Hiển thị đủ dấu tiếng Việt; bỏ qua chuyển ngay về `Main Menu`. | Đạt (PC/Editor) |
| TC-03 | Bảng Hướng dẫn | Mở `Main Menu`, đọc bảng Hướng dẫn & đóng. | Đủ thông tin `WASD`/`Space`/`ESC`; nút `ĐÃ HIỂU - ĐÓNG` hiện rõ chữ. | Đạt (PC/Editor) |
| TC-04 | Nút `About` & Chân trang | Kiểm tra chân trang Menu & mở nút `ABOUT`. | Đã bỏ chữ GVHD ở chân trang Menu; bảng `VỀ CHÚNG TÔI` hiện tên tác giả. | Đạt (PC/Editor) |
| TC-05 | Chọn độ khó & Loading | Chọn `Easy`/`Normal`/`Hard` -> nhấn `PLAY`. | Chuyển qua `LoadingController.RequestGameplayLoading` trước khi vào `Game.unity`. | Đạt (PC/Editor) |
| TC-06 | Đáp đất `SkyBeam` | Quan sát đầu Map 1, Map 2, Map 3. | Chiến binh hạ cánh từ độ cao `11.5f` kèm hào quang cột sáng. | Đạt (PC/Editor) |
| TC-07 | Giữ hướng mặt `WASD` | Nhấn `W/A/S/D` rồi thả toàn bộ phím. | Animator giữ nguyên hướng nhìn cuối thay vì xoay xuống dưới (sửa BUG-06). | Đạt (PC/Editor) |
| TC-08 | Lướt `Dash` (`4s` CD) | Nhấn `Space` lao qua đám quái sát tường. | Đi xuyên lớp `Enemies` 0.22s tốc độ 11f, vẫn chặn tường map. | Đạt (PC/Editor) |
| TC-09 | Trừ máu số nguyên | Va chạm quái thường & vùng kỹ năng Boss. | HUD hiển thị số nguyên dạng `9 / 10` (sửa BUG-11), chớp đỏ 0.22s và rung camera. | Đạt (PC/Editor) |
| TC-10 | 3 Vũ khí & Level Up | Thu ngọc `EXP` đầy thanh cấp độ. | Mở bảng chọn tối đa 3 thẻ (`Directional` 11, `Spin` 12, `Area` 11 cấp). | Đạt (PC/Editor) |
| TC-11 | Boss 1 & 0 EXP Boss | Quan sát hướng mặt Boss 1 và thanh `EXP`. | Boss quay đúng phía người chơi (sửa BUG-01); hạ Boss cộng `0 EXP` (sửa BUG-05). | Đạt (PC/Editor) |
| TC-12 | Boss 2 `SkyDiveSlam` | Theo dõi Boss 2 bay lên dậm đất & đảo phím. | Gọi `TriggerScreenShake` & `TriggerImpactPulse` khi đáp; đảo phím trong `3s`. | Đạt (PC/Editor) |
| TC-13 | Boss 3 đốt & làm chậm | Tiếp cận `Blaziken Boss` khi bật kỹ năng. | `BurnAura` trừ `1 HP` mỗi `0.85s`; `IntimidatingRoar` giảm tốc còn `0.45x` trong `3.5s`. | Đạt (PC/Editor) |
| TC-14 | Pause & `FilledVolumeBar` | Nhấn `ESC` kéo 2 thanh `MUSIC`/`SFX`. | Thanh `Image.Type.Filled` cập nhật dù `timeScale = 0`; bộ đếm `Continue` ổn định. | Đạt (PC/Editor) |
| TC-15 | Auto-Save & `Continue` | Thoát về Menu giữa chừng -> bấm `CONTINUE`. | Phục hồi đúng màn, vị trí, cấp vũ khí và quái đang dở từ JSON `ActiveRunSave_V1`. | Đạt (PC/Editor) |
| TC-16 | Thất bại `DefeatCutscene` | Để lượng máu nhân vật giảm về `0`. | Chạy cắt cảnh ngã xuống `3.35s` trước khi hiện bảng `GAME OVER`. | Đạt (PC/Editor) |
| TC-17 | Chiến thắng `EndingCutscene` | Tiêu diệt Boss cuối Màn 3 (`Abyssal Volcano`). | Xóa save cũ, lưu `survivalTime`, chạy 4 pha chiến thắng & `After Credits`. | Đạt (PC/Editor) |
| TC-18 | Xếp hạng & Android APK | Kiểm tra BXH 3 độ khó & build APK Android. | BXH lưu 5 kỷ lục `survivalTime` trên PC; phần cảm ứng trên máy Android thật cần test APK. | Chưa test APK thật |

### 3.2.2. Kết quả ghi nhận hiệu năng FPS/RAM

Về hiệu năng vận hành, theo số liệu tổng hợp do sinh viên thực hiện ghi nhận ở cấp độ toàn phiên chơi trên PC và Android (Bảng 3.16 và Hình 3.14), tốc độ khung hình trung bình đạt `60 FPS` trên cả hai nền tảng (khớp giới hạn `Application.targetFrameRate = 60` trong `LoadingController.cs`), mức khung hình thấp nhất trên PC đạt `50 FPS`, cùng mức tiêu thụ RAM ghi nhận lần lượt là `350 MB` trên PC và `200 MB` trên Android. `[CẦN BỔ SUNG / RÀ SOÁT: Ghi rõ cấu hình phần cứng PC/Android dùng để đo, ảnh chụp cửa sổ Unity Profiler và tách số liệu chi tiết từng cảnh Main Menu, Map 1, Map 2, Map 3 nếu hội đồng yêu cầu]`.

*Bảng 3.16 Kết quả ghi nhận hiệu năng FPS và RAM tổng hợp trên PC và Android*

| Phạm vi ghi nhận | FPS TB (PC) | FPS Min (PC) | RAM PC (MB) | FPS TB (Android) | RAM Android (MB) |
| --- | --- | --- | --- | --- | --- |
| Tổng hợp toàn phiên chơi (Menu – Map 1 – Map 3) | 60 | 50 | 350 | 60 | 200 |
| Tách riêng từng cảnh (Main Menu / Map 1–3) | [CẦN BỔ SUNG / RÀ SOÁT] | [CẦN BỔ SUNG / RÀ SOÁT] | [CẦN BỔ SUNG / RÀ SOÁT] | [CẦN BỔ SUNG / RÀ SOÁT] | [CẦN BỔ SUNG / RÀ SOÁT] |

![Hình 3.14 Biểu đồ ghi nhận hiệu năng FPS và RAM tổng hợp trên PC và Android](figures/dtu_fig3_14_profiler.png)
*Hình 3.14 Biểu đồ ghi nhận hiệu năng FPS và RAM tổng hợp trên PC và Android*

### 3.2.3. Nhật ký 12 lỗi thực tế đã phát hiện và khắc phục (BUG-01 đến BUG-12)

Trong suốt quá trình kiểm thử lặp trên Unity Play Mode và tiếp thu góp ý chỉnh sửa từ giảng viên hướng dẫn, 12 lỗi thực tế đã được ghi nhận nguyên nhân gốc và xử lý triệt để trong mã nguồn (Bảng 3.17 và Hình 3.15).

*Bảng 3.17 Nhật ký 12 lỗi thực tế đã phát hiện và sửa chữa trong quá trình phát triển Save Earth*

| Mã lỗi | Hiện tượng quan sát | Nguyên nhân kỹ thuật | Cách khắc phục trong mã nguồn | Trạng thái |
| --- | --- | --- | --- | --- |
| BUG-01 | Boss quay lưng ngược hướng người chơi. | Dấu hoành độ lật `flipX` ngược chiều gốc sprite. | Chuẩn hóa `playerOnRight ^ invertFlipX` trong `Enemy.FixedUpdate()` khi `!IsFlipLocked`. | Đã sửa |
| BUG-02 | Thanh `Slider` âm lượng lệch tông Pixel Art. | Tay kéo tròn UI Unity mặc định lạc điệu khung vuông. | Thay bằng `FilledVolumeBar.cs` gồm 2 lớp `Image.Type.Filled`. | Đã sửa |
| BUG-03 | Phông cắt cảnh mở đầu tiếng Việt bị lỗi dấu. | `ThaleahFat_TTF` không chứa ký tự tiếng Việt có dấu. | Tạo `RuntimeFontHelper.cs` nạp fallback phông OS chuẩn `SDFAA`. | Đã sửa |
| BUG-04 | Pause/Game Over sơ sài, thua trận đột ngột. | Thiếu màn đệm khi thua và khung hộp thoại đồng nhất. | Thêm `DefeatCutsceneTransition`, `PauseMenuVisualsController`, `GameOverVisualsController`. | Đã sửa |
| BUG-05 | Hạ Boss vẫn cộng thêm điểm `EXP`. | `EnemyDatabase.asset` gán `baseExperience = 25/30/40`. | Ép `experienceToGive = 0` trong `SetIsBoss(true)` và `Enemy.Init()`. | Đã sửa |
| BUG-06 | Thả phím WASD nhân vật tự quay mặt xuống dưới. | Input `(0,0)` đưa tham số Animator về mặc định hướng xuống. | Giữ giá trị `lastMoveDirection` khác zero trong `PlayerController.cs`. | Đã sửa |
| BUG-07 | Menu chính & chọn độ khó đơn điệu, màu gắt. | Dùng nền phẳng độ tương phản cao, thiếu viền phân tầng. | Dựng khung `9-slice` `24x24` `#1C263B` bằng `ProceduralArtHelper` & `MainMenuModalStyler`. | Đã sửa |
| BUG-08 | Nút đóng bảng Hướng dẫn trống chữ hoàn toàn. | `TMP_Text` trên nút đóng chưa gắn fallback tiếng Việt. | Áp dụng `RuntimeUnicodeSDF` cho nút `ĐÃ HIỂU - ĐÓNG`. | Đã sửa |
| BUG-09 | Nhân vật xuất hiện đột ngột; Boss 2 thiếu rung đất. | Đặt thẳng vị trí vào sàn; `SkyDiveSlam` thiếu rung camera. | Thêm `SkyBeamTransition.PlayHeroArrival` và `TriggerScreenShake` / `TriggerImpactPulse`. | Đã sửa |
| BUG-10 | Chữ tên GVHD đặt ngay chân trang Menu gây rối mắt. | Góp ý trực tiếp của GVHD cần tách thông tin tác giả. | Gỡ chữ GVHD khỏi Menu chính; chuyển vào `About` & `After Credits`. | Đã sửa |
| BUG-11 | Máu hiển thị thập phân lẻ như `9.4475 / 10`. | Sát thương float cộng dồn hiển thị thẳng lên HUD. | Làm tròn nguyên qua `Mathf.RoundToInt` trong `ApplyHealthDamage` + chớp đỏ. | Đã sửa |
| BUG-12 | Lỗi Console thiếu GUID dòng 303 `EndingCutscene.unity`. | Cảnh còn tham chiếu tệp YAML không tồn tại. | Xóa tham chiếu lỗi dòng 303; tích hợp `MobileTouchControls.cs`. | Đã sửa |

![Hình 3.15 Ảnh chụp ghi nhận một số lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi khắc phục](figures/fig4_2_real_bugs.png)
*Hình 3.15 Ảnh chụp ghi nhận một số lỗi thực tế BUG-07, BUG-08 và BUG-11 trước khi khắc phục*

### 3.2.4. Đánh giá kỹ thuật và các hạng mục cần bổ sung trước nghiệm thu

Từ quá trình đối chiếu mã nguồn, có thể rút ra bốn đánh giá kỹ thuật thực chất về kiến trúc hiện tại của Save Earth:

- Đánh đổi giữa `Instantiate`/`Destroy` và `Object Pooling`: Các lớp vũ khí và `EnemySpawner` hủy trực tiếp đối tượng khi hết thời gian tồn tại hoặc khi chuyển màn (`ResetWeaponState`), giúp tránh lỗi sót trạng thái cũ giữa các màn chơi nhưng tăng chi phí cấp phát bộ nhớ khi `DirectionalWeapon` đạt cấp 11 (`cooldown = 0.2s`).
- Cấu hình vũ khí trên cảnh thay vì tách tệp `WeaponDataSO`: Ba vũ khí dùng danh sách `stats` gán trực tiếp trên cảnh `Game.unity`, do đó tệp `WeaponDataSO.cs` đang giữ vai trò khung dữ liệu mở rộng.
- Tiêu chí xếp hạng của `LeaderboardManager`: Hệ thống hiện xếp hạng tối đa 5 kỷ lục thuần túy theo thời gian sinh tồn (`survivalTime` giảm dần), chưa phân tách giữa lượt chơi sống lâu rồi thua giữa chừng với lượt chơi vượt qua Màn 3 nhanh hơn.
- [CẦN BỔ SUNG / RÀ SOÁT]: Hoàn tất biên dịch và ký `.apk` trên máy Android vật lý (bổ sung thông số SDK/NDK/Keystore, cấu hình thiết bị đo FPS/RAM và kết quả `TC-18`), bổ sung bảng Unity Profiler tách riêng từng màn nếu cần và lập bảng xuất xứ bản quyền tài sản trong `Assets/Art` và `Assets/Audio`.

# KẾT LUẬN

Qua quá trình thực hiện đề tài khóa luận tốt nghiệp, hệ thống trò chơi hành động sinh tồn 2D Pixel Art Save Earth trên nền tảng Unity 6 (`6000.0.24f1`) đã được phân tích, thiết kế và xây dựng hoàn chỉnh gồm 5 cảnh và 48 tệp mã nguồn C# với các kết quả cụ thể:

### Ưu điểm:

- Hoàn thành đầy đủ hệ thống phân tích thiết kế hướng đối tượng theo chuẩn mẫu khoa CNTT: đặc tả 2 tác nhân, 12 Use Case chi tiết, 12 Sơ đồ tuần tự, 12 Sơ đồ hoạt động, Sơ đồ lớp C# thực tế và Mô hình quan hệ – vật lý dữ liệu cho cả cấu hình `.asset` lẫn lưu trữ JSON `PlayerPrefs`.
- Triển khai đầy đủ vòng lặp chơi đơn ngoại tuyến 3 bản đồ (`Green Meadow`, `Scorching Desert`, `Abyssal Volcano`) với 3 độ khó, 3 nhóm vũ khí tự động, 3 thủ lĩnh theo giao diện `IBossController` cùng chuỗi cắt cảnh mở đầu/thất bại/chiến thắng, bảng hướng dẫn tiếng Việt và thành phần âm lượng `FilledVolumeBar`.
- Phát hiện và xử lý triệt để 12 lỗi thực tế từ Play Mode và góp ý giảng viên hướng dẫn (hướng lật Boss, `0 EXP` Boss, giữ hướng `WASD`, làm tròn máu nguyên `Mathf.RoundToInt`, fallback phông tiếng Việt `RuntimeFontHelper`, rung mặt đất `SkyDiveSlam`, tách thông tin `About`).
### Điểm hạn chế:

- Mới ghi nhận thông số hiệu năng tổng hợp trên PC (`60 FPS` TB, `50 FPS` Min, `350 MB` RAM) và Android (`60 FPS` TB, `200 MB` RAM), chưa có bảng đo tách riêng từng màn từ Unity Profiler.
- Cấu hình Android APK (`com.SaveEarth.SaveEarth`, `MinSdk = 23`) cùng điều khiển chạm `MobileTouchControls` đã tích hợp trong mã nguồn nhưng chưa có bản `.apk` nghiệm thu trực tiếp trên máy Android vật lý (`TC-18`).
- Cơ chế `Instantiate`/`Destroy` đạn và quái chưa sử dụng `ObjectPool`, dữ liệu vũ khí chưa tách toàn bộ khỏi `Game.unity` sang tệp `WeaponDataSO` riêng, và `LeaderboardManager` chưa tách tiêu chí hoàn thành chiến dịch khỏi thời gian sinh tồn.
### Hướng phát triển:

- Đóng gói hoàn chỉnh tệp `.apk` Android có ký Keystore, bổ sung thông số thiết bị đo cùng số liệu `FPS`/`RAM` tách riêng từng màn trên Unity Profiler và ảnh chụp thực tế để hoàn thiện Chương III.
- Áp dụng `Object Pooling` cho đạn `DirectionalWeapon`, cầu quay `SpinWeapon`, vùng tác dụng `AreaWeapon`, quái và chữ sát thương nổi để ổn định bộ nhớ khi giao tranh đông.
- Mở rộng `LeaderboardManager` phân biệt người chơi phá đảo Màn 3 theo thời gian hoàn thành nhanh nhất, đồng thời tách bảng `stats` từ cảnh sang các tệp `WeaponDataSO` độc lập và bổ sung tính năng tiến hóa vũ khí ở cấp tối đa.

# TÀI LIỆU THAM KHẢO

1. Unity Technologies, Unity 6 User Manual (Version 6000.0): 2D Game Development, Physics2D, ScriptableObjects & PlayerPrefs, https://docs.unity3d.com/Manual/index.html

2. Unity Technologies, Universal Render Pipeline (URP) 2D Renderer Guide, https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/manual/index.html

3. Unity Technologies, TextMeshPro Dynamic Fallback Fonts & SDF Rendering Documentation, https://docs.unity3d.com/Manual/com.unity.ugui.html

4. Unity Technologies, Cinemachine 3 Package Manual & Camera Noise Impulse, https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/index.html

5. Microsoft Learn, C# Programming Guide & .NET Serialization Documentation, https://learn.microsoft.com/en-us/dotnet/csharp/

6. Poncle, Vampire Survivors (Arena Survival Game Mechanics Reference), https://store.steampowered.com/app/1794680/Vampire_Survivors/

7. Blobfish, Brotato (Top-Down Arena Wave & Weapon Upgrade Reference), https://store.steampowered.com/app/1942280/Brotato/

8. Khoa Công nghệ Thông tin – Trường Trí tuệ Nhân tạo & Thông tin, Đại học Duy Tân, Tài liệu hướng dẫn trình bày và mẫu Khóa luận tốt nghiệp ngành CNTT (DTU Rivals), Đà Nẵng, 2026.
