BỘ GIÁO DỤC VÀ ĐÀO TẠO

TRƯỜNG ĐẠI HỌC CMC

[Logo Trường]

ĐỒ ÁN CHUYÊN NGÀNH

Tên đề tài: Xây dựng website quản lý kho tổng (nhiều kho) tích hợp gợi ý bằng AI

Nhóm sinh viên: Lê Đức Anh (BIT240021), Nguyễn Văn Duy (BIT240081), Phạm Thế Cường (BIT240049)

Giảng viên hướng dẫn: Ngô Việt Anh

Hà Nội, tháng 12 - 2026

# MỤC LỤC

- MỞ ĐẦU
    - Lý do chọn đề tài
    - Mục tiêu
    - Đối tượng và phạm vi
    - Phương pháp thực hiện
    - Bố cục báo cáo
- CHƯƠNG 1. GIỚI THIỆU BÀI TOÁN
    - 1.1. Giới thiệu tổng quan
    - 1.2. Bài toán đề xuất
    - 1.3. Kế hoạch thực hiện
- CHƯƠNG 2. GIẢI PHÁP THỰC HIỆN
    - 2.1. Các phân hệ chức năng
    - 2.2. Khảo sát người dùng
    - 2.3. Phân loại yêu cầu chức năng, phi chức năng và mức ưu tiên MoSCoW
    - 2.4. Thiết kế hệ thống
- CHƯƠNG 3. KẾT QUẢ THỰC NGHIỆM
    - 3.1. Môi trường và công nghệ
    - 3.2. Kết quả cài đặt các chức năng
    - 3.3. Kiểm thử
    - 3.4. Nghiệm thu theo tiêu chí ở Bảng 1.3
    - 3.5. Thời gian tải trang
- CHƯƠNG 4. KẾT LUẬN
    - 4.1 Những kết quả đã thực hiện
    - 4.2 Hướng phát triển tiếp theo
- TÀI LIỆU THAM KHẢO

# MỞ ĐẦU

## Lý do chọn đề tài

Nhiều doanh nghiệp vừa và nhỏ ở Việt Nam có từ hai kho trở lên nhưng vẫn quản lý tồn bằng sổ tay, file Excel riêng của từng kho và tin nhắn giữa thủ kho, quản lý kho và nhân viên bán hàng. Cách làm này dẫn tới ba lỗi lặp lại: số tồn trên sổ lệch với hàng thật trên kệ, hai đơn cùng hứa một số hàng, và hàng sắp hết hạn bị bỏ quên ở góc kho. Các nghiên cứu về độ chính xác của số liệu tồn kho (DeHoratius và Raman, 2008) cho thấy sai lệch tồn là phổ biến và làm mất doanh thu ngay cả ở các chuỗi bán lẻ lớn. Phần mềm kho thương mại thường đắt, nặng và gắn với bán hàng, kế toán, trong khi doanh nghiệp chỉ cần một công cụ gọn để nhập, xuất, kiểm kê và chuyển hàng giữa các kho.

Vì vậy nhóm chọn đề tài xây dựng website quản lý kho tổng, quản lý tập trung nhiều kho của cùng một doanh nghiệp, có hai gợi ý bằng AI hỗ trợ người dùng ở hai điểm hay sai nhất: lấy lô nào, ở kệ nào khi xuất (G1) và khi nào cần nhập bổ sung, nhập bao nhiêu (G3).

## Mục tiêu

Mục tiêu đầu tiên là số tồn phải đúng. Tồn được theo dõi theo kho, lô và vị trí; mọi thay đổi tồn đi qua một cổng duy nhất trong một transaction, không để tồn âm và bấm lặp không bị ghi hai lần.

Hệ thống cần làm được các nghiệp vụ kho chính: lập hóa đơn nhập từ đơn mua, xếp hàng vào vị trí có kiểm tra sức chứa, đơn đặt hàng và giữ hàng, lệnh xuất có quét mã và kiểm tra chéo, chuyển kho hai bước và kiểm kê theo vị trí. Quyền được chia theo vai (quản trị viên, quản lý kho, thủ kho, nhân viên bán hàng) và theo kho được giao, kiểm tra ở máy chủ.

Hai gợi ý AI chỉ đưa ra đề xuất, không tự ghi tồn: G1 gợi ý lấy hàng theo hạn dùng và số kệ phải ghé, G3 đề xuất nhập bổ sung theo tồn khả dụng và nhu cầu của từng kho. Giao diện bằng tiếng Việt, dùng được trên máy tính bảng và điện thoại, mỗi trang tải dưới 3 giây.

## Đối tượng và phạm vi

Đối tượng là hoạt động kho của một doanh nghiệp có nhiều kho, với bốn vai người dùng nêu trên. Phạm vi gồm nhập kho, xuất kho, kiểm kê, chuyển kho, danh mục hàng hóa có biến thể và đơn vị quy đổi một tầng, vị trí 7 cấp, cảnh báo, báo cáo tồn, nhật ký thao tác và nhập Excel. Không làm bán hàng, thanh toán, kế toán hay website bán hàng; các phần đã phân tích nhưng hoãn được ghi ở mục 1.2.4 và mục 4.2. Dữ liệu thử gồm 2 kho, 50 biến thể hàng và 3 tháng lịch sử xuất.

## Phương pháp thực hiện

Nhóm khảo sát người dùng theo từng vai (mục 2.2), phân loại yêu cầu theo MoSCoW (mục 2.3), rồi làm theo Scrum trong 7 sprint, 8 tuần (mục 1.3). Hệ thống dùng ASP.NET Core MVC trên .NET 10, Entity Framework Core và PostgreSQL. Mỗi quy tắc nghiệp vụ ở Bảng 1.2 có test tự động; test tích hợp chạy trên PostgreSQL thật và chạy lại trên GitHub Actions mỗi lần đẩy mã.

## Bố cục báo cáo

Ngoài phần mở đầu, kết luận, tài liệu tham khảo và phụ lục, báo cáo gồm bốn chương. Chương 1 giới thiệu bài toán: hiện trạng, các vai người dùng, bài toán đề xuất, hai gợi ý AI, phạm vi, tiêu chí đánh giá và kế hoạch thực hiện. Chương 2 trình bày chức năng từng phân hệ, kết quả khảo sát người dùng, phân loại yêu cầu và thiết kế hệ thống. Chương 3 trình bày kết quả cài đặt, kiểm thử, nghiệm thu theo Bảng 1.3 và đo thời gian tải trang. Chương 4 là kết luận và hướng phát triển.

# CHƯƠNG 1. GIỚI THIỆU BÀI TOÁN

## 1.1. Giới thiệu tổng quan

Đề tài xây dựng phần mềm quản lý kho theo hướng kho tổng: một hệ thống chung quản lý tập trung nhiều kho (từ hai kho trở lên; đồ án thử nghiệm với hai kho) của cùng một doanh nghiệp, nhận và lưu trữ mọi loại sản phẩm doanh nghiệp cần nhập từ nhà cung cấp, rồi xuất đi cho các nơi nhận như cửa hàng, đại lý hoặc khách hàng. Danh mục sản phẩm dùng chung cho mọi kho; mỗi kho có vị trí và tồn riêng và có thể chuyên theo loại hàng (ví dụ kho hàng hóa, kho nguyên vật liệu, kho thành phẩm); quản lý xem được tồn của từng kho và tồn tổng hợp. Phần mềm chỉ làm quản lý kho, gồm ba phân hệ nhập kho, xuất kho và kiểm tra hàng hoá, cùng việc chuyển hàng giữa các kho (dựng trên nhập và xuất); không gồm bán hàng, thanh toán hay website bán hàng. Vì kho chứa nhiều ngành hàng nên mỗi ngành có đặc điểm riêng: quần áo có size và màu, điện thoại có dung lượng và màu, thực phẩm có quy cách và hạn dùng, văn phòng phẩm gần như không có thuộc tính. Hàng được quản lý theo ba tầng: sản phẩm, biến thể (một tổ hợp thuộc tính cụ thể) và lô (một lần nhập, có nhà cung cấp, giá nhập, mức chất lượng và hạn dùng nếu có). Trong mỗi kho, hàng nằm ở các khu khác nhau: khu tiếp nhận cho hàng mới về chưa kiểm, khu lưu trữ trên kệ cho hàng xuất được, khu cách ly cho hàng lỗi và khu xuất cho hàng chuẩn bị giao.

Hệ thống phục vụ bốn nhóm người dùng. Thủ kho trực tiếp nhận, xếp, lấy và đếm hàng, thường thao tác khi đang đứng tại kệ nên cần quét mã và được chặn ngay khi sai. Quản lý kho duyệt phiếu, kiểm tra hàng đã lấy, xử lý chênh lệch kiểm kê và quyết định nhập thêm hay chuyển hàng giữa các kho, nên cần số tồn đáng tin đến từng lô và vị trí. Nhân viên bán hàng không bán hàng trên hệ thống mà chỉ xem tồn khả dụng của từng kho và tạo đơn đặt hàng, nên cần biết chính xác số hàng xuất được. Quản trị viên quản lý tài khoản, quyền theo kho, danh mục hàng và danh sách kho, nên cần thêm được ngành hàng hay kho mới mà không phải sửa phần mềm. Lỗi hay gặp nhất nằm ở chỗ bàn giao giữa các vai: hứa hàng đã được giữ cho đơn khác, duyệt mà không giữ hàng, lấy lô hết hạn sau trước lô hết hạn trước, bỏ qua bước kiểm tra, quên trừ tồn hoặc trừ hai lần.

Từ bốn nhóm người dùng, có thể rút ra ba nhu cầu chung: (1) số tồn đúng và truy vết được đến từng kho, lô và vị trí, vì cả bốn vai trò đều dựa vào nó; (2) quy trình có kiểm soát, bàn giao rõ giữa các vai trò, và đủ linh hoạt để nhận mọi loại hàng; (3) gợi ý minh bạch cho các quyết định lặp lại trước mắt là lấy hàng ở đâu và nhập thêm gì; xếp hàng ở đâu và chuyển hàng giữa các kho thế nào được hoãn sang giai đoạn sau.


## 1.2. Bài toán đề xuất

### 1.2.1. Phát biểu bài toán

Cho một doanh nghiệp có K kho (K ≥ 2; dữ liệu thử dùng K = 2) cùng dùng một hệ thống quản lý tập trung, gọi là kho tổng. Mỗi kho có nhiều vị trí (khu, dãy, kệ, tầng) thuộc các loại: tiếp nhận, lưu trữ, cách ly, xuất, và có thể chuyên theo loại hàng. Mỗi sản phẩm thuộc một danh mục dùng chung cho mọi kho; mỗi danh mục có các thuộc tính riêng cấu hình được (size, màu, dung lượng, quy cách…). Hàng được quản lý theo sản phẩm, biến thể và lô; lô có hạn dùng nếu sản phẩm được theo dõi hạn dùng; tồn được ghi riêng theo từng kho, lô và vị trí. Bốn nhóm người dùng cùng thao tác trên một dữ liệu chung, mỗi người chỉ thao tác trên các kho được giao. Cần xây dựng một website quản lý kho sao cho:

Thủ kho hoàn thành việc nhập hàng, lấy hàng, đếm hàng và nhận hàng chuyển đến ở kho được giao nhanh hơn và ít nhầm hơn, nhờ quét mã, được hệ thống chặn khi sai và được gợi ý lấy ở đâu.

Quản lý kho duyệt, kiểm tra và xử lý chênh lệch dựa trên số tồn đúng đến từng kho, lô và vị trí, biết khi nào cần nhập thêm hàng, nhập bao nhiêu, và chuyển hàng giữa các kho với chi phí thấp.

Nhân viên bán hàng biết ngay số lượng thật sự xuất được của từng biến thể ở từng kho và theo dõi được phiếu của mình.

Quản trị viên thêm được ngành hàng mới mà không sửa phần mềm, thêm được kho mới, kiểm soát được tài khoản và quyền theo từng kho, và truy được ai đã làm gì, vào lúc nào.

Nói cách khác, bài toán gồm hai phần gắn với nhau. Phần thứ nhất là quản lý đúng: thực hiện ba nghiệp vụ nhập kho, xuất kho, kiểm tra hàng hoá và việc chuyển hàng giữa các kho theo quy trình có trạng thái, bảo đảm số tồn theo từng kho, lô và vị trí luôn chính xác và truy vết được từ sổ ghi biến động. Phần thứ hai là hỗ trợ quyết định: dùng trí tuệ nhân tạo gợi ý hai quyết định lặp lại (lấy hàng từ lô và kệ nào; nhập bổ sung mặt hàng nào, bao nhiêu); hai quyết định còn lại của đề tài ban đầu (xếp hàng nhập vào đâu; luân chuyển hàng giữa các kho thế nào để chi phí thấp nhất) được hoãn sang giai đoạn sau. Gợi ý chỉ mang tính đề xuất: người dùng chấp nhận hoặc chọn phương án khác.

### 1.2.2. Hai bài toán gợi ý bằng AI

Ký hiệu: v là biến thể; l là lô; p là vị trí; a(l, p) là tồn khả dụng của lô l tại vị trí p (số lượng trừ số đang giữ); q là số lượng yêu cầu; A là tổng tồn khả dụng của biến thể; d là nhu cầu trung bình mỗi ngày; L là thời gian chờ hàng; m là tồn tối thiểu; các đại lượng A, d, m được tính riêng cho từng kho. Bảng 1.1 phát biểu hai bài toán gợi ý theo dạng đầu vào, ràng buộc cứng, mục tiêu và đầu ra; mỗi bài toán gắn với người dùng sẽ nhận gợi ý. Khi nộp đồ án, hệ thống chắc chắn có G1 và G3 (mức Should ở mục 2.3). Hai bài toán còn lại của đề tài ban đầu là G2 (xếp hàng nhập vào đâu) và G4 (luân chuyển hàng giữa các kho với chi phí thấp nhất) được hoãn sang giai đoạn sau vì nhóm giảm từ 5 xuống 3 người.

Bảng 1.1. Hai bài toán gợi ý

| Bài toán (người dùng) | Đầu vào | Ràng buộc cứng | Mục tiêu | Đầu ra |
| --- | --- | --- | --- | --- |
| G1. Lấy hàng từ lô, kệ nào(thủ kho) | Kho xuất, biến thể v, số lượng q, tồn a(l, p) theo lô và kệ của kho đó, hạn dùng của lô | Tổng số lấy x(l, p) bằng q; x(l, p) không vượt a(l, p); chỉ lấy lô đúng chất lượng và chưa hết hạn; vị trí thuộc khu lưu trữ và không bị khoá kiểm kê | Theo thứ tự ưu tiên: hàng có hạn dùng thì hết hạn trước (FEFO), hàng còn lại thì nhập trước (FIFO); ít kệ phải ghé, ưu tiên kệ lấy đủ một lần; sắp thứ tự ghé theo khu, dãy, kệ | Danh sách (lô, kệ, số lượng, thứ tự) kèm lý do |
| G3. Nhập bổ sung mặt hàng nào, bao nhiêu(quản lý kho) | A, m, d của từng kho (d tính từ các phiếu xuất đã hoàn tất của kho đó), L, phần chưa nhận của các đơn mua chưa hoàn thành (kể cả đơn nháp) | Chỉ đề xuất khi d > 0 và có ít nhất 14 ngày lịch sử xuất; số lượng đề xuất là số nguyên dương | Không để tồn khả dụng xuống dưới m trong thời gian chờ hàng nhưng không nhập thừa: đề xuất khi A không lớn hơn d × L + m, với số lượng d × (L + 30) − A − số đang chờ nhập, làm tròn lên | Danh sách (kho, biến thể) cần nhập kèm số lượng và lý do |

Trong G3, hằng số 30 là số ngày muốn đủ hàng và có thể đổi; khi nhu cầu bằng 0 hoặc lịch sử xuất quá ít, hệ thống không đề xuất.

### 1.2.3. Nguyên tắc bắt buộc xuất phát từ thực tế vận hành

Các nguyên tắc ở Bảng 1.2 không phải ràng buộc kỹ thuật tuỳ ý: mỗi nguyên tắc có mặt để bảo vệ một vai trò khỏi một lỗi cụ thể đã nêu ở mục 1.1.

Bảng 1.2. Nguyên tắc bắt buộc và lý do

| Nguyên tắc | Bảo vệ ai | Lý do thực tế |
| --- | --- | --- |
| Mọi thay đổi tồn chỉ đi qua một cổng duy nhất, ghi vào sổ biến động, nằm trong một transaction; không cho tồn âm; chứng từ đã hoàn tất không sửa | Quản lý kho, nhân viên bán hàng | Số tồn đúng và truy vết được; hai người lấy cùng lúc không làm tồn âm; bấm hai lần không ghi sổ hai lần |
| Tồn ghi riêng theo từng kho, lô và vị trí; chuyển kho đi qua hai bước (kho đi xuất, kho đến nhận) nên tổng tồn của toàn hệ thống được bảo toàn | Quản lý kho | Hàng không biến mất hoặc bị tính hai lần khi chuyển giữa các kho |
| Mỗi người dùng chỉ thấy và thao tác trên các kho được giao; quản trị viên gán kho | Quản trị viên, quản lý kho | Nhân viên kho này không sửa được số liệu của kho kia |
| Hàng ở khu tiếp nhận, khu cách ly và hàng đang vận chuyển giữa các kho không tính vào tồn khả dụng của kho nào | Nhân viên bán hàng, thủ kho | Tránh hứa hoặc xuất nhầm hàng chưa kiểm, hàng lỗi, hàng chưa tới nơi |
| Hàng có hạn dùng xuất theo hết hạn trước; lô đã hết hạn không xuất được | Thủ kho, quản lý kho | Tránh giao hàng quá hạn và để hàng cũ tồn đọng |
| Mọi chênh lệch kiểm kê phải có người duyệt và sinh điều chỉnh có lý do; không sửa trực tiếp số tồn | Quản lý kho, quản trị viên | Không “xoá” sai lệch mà không biết nguyên nhân |
| Người kiểm tra phiếu xuất khác người lấy hàng | Quản lý kho | Kiểm soát chéo ở bước dễ sai nhất |
| Danh mục và thuộc tính cấu hình được trên giao diện; thêm ngành hàng mới không phải sửa mã nguồn | Quản trị viên | Kho tổng phải nhận được mọi loại hàng, không gắn cứng vào một ngành |
| AI chỉ gợi ý; không tự ghi tồn, tự tạo hay tự duyệt phiếu; AI lỗi thì vẫn thao tác tay được | Thủ kho, quản lý kho | Người chịu trách nhiệm vẫn là người; công việc không đình trệ khi AI sai |
| Mỗi vai trò chỉ có quyền của vai đó, kiểm tra ở phía máy chủ; thao tác quan trọng được ghi nhật ký | Quản trị viên | Không ai sửa được số liệu ngoài quy trình |
| Giao diện tiếng Việt, ít bước, dùng được trên máy tính bảng, trang tải dưới 3 giây | Thủ kho, nhân viên bán hàng | Thao tác khi đứng tại kệ hoặc khi đang trả lời nơi nhận |

### 1.2.4. Phạm vi và giả định

Trong phạm vi: ba phân hệ nhập kho, xuất kho, kiểm tra hàng hoá; chuyển hàng giữa các kho theo hai bước; hai gợi ý G1 và G3 (mục 1.2.2); quản lý kho, vị trí, tài khoản và quyền theo kho; danh mục, thuộc tính, biến thể và đơn vị quy đổi một tầng (ví dụ 1 thùng = 24 chai); nhập danh mục và tồn đầu kỳ từ file Excel theo mẫu; tra cứu tồn, thẻ kho, cảnh báo hạn dùng, nhật ký thao tác. Ngoài phạm vi: G2 và G4; nhập hàng trả lại; sơ đồ mặt bằng kho, phân loại ABC; bán hàng, thanh toán, website bán hàng; quản lý đội xe vận chuyển; quy đổi nhiều tầng; dự báo bằng học máy; quét mã bằng camera; lắp ráp, tháo dỡ, combo; kết nối kế toán và CRM; theo dõi serial. Giả định: doanh nghiệp có từ 2 kho trở lên dùng chung một danh mục; dữ liệu thử gồm 2 kho, khoảng 40 vị trí, khoảng 50 biến thể thuộc ít nhất 4 ngành hàng, 3 tháng lịch sử xuất và một file Excel mẫu khoảng 300 dòng có cả dòng lỗi; tồn kho và sổ biến động chỉ tính theo đơn vị tính chính.

### 1.2.5. Tiêu chí đánh giá theo vai trò

Bài toán được xem là giải xong khi mỗi vai trò làm được việc của mình đúng như phát biểu ở mục 1.2.1. Bảng 1.3 nêu tiêu chí và cách kiểm chứng cho từng vai trò.

Bảng 1.3. Tiêu chí đánh giá theo vai trò

| Vai trò | Hệ thống đạt khi | Cách kiểm chứng |
| --- | --- | --- |
| Thủ kho | Chạy trọn vòng nhập hàng, lấy hàng và nhận hàng chuyển đến bằng ô quét mã; gợi ý lấy hàng (G1) không vi phạm ràng buộc cứng, không bao giờ gợi ý lô đã hết hạn và ưu tiên lô hết hạn trước; quét sai bị chặn | Test tự động; thử trên máy tính bảng với một kịch bản mẫu; so số kệ phải ghé khi có và không có gợi ý |
| Quản lý kho | Tổng biến động trên thẻ kho luôn bằng số tồn của từng kho; chuyển kho không làm mất hay nhân đôi hàng (tổng tồn toàn hệ thống trước và sau chuyển bằng nhau); hai phiếu không giữ trùng hàng; mọi chênh lệch có người duyệt; nhập 10 thùng (1 thùng = 24 chai) rồi xuất 5 chai thì tồn còn 235 chai và tổng biến động vẫn bằng tồn; đề xuất nhập bổ sung (G3) không bỏ sót mặt hàng có tồn khả dụng dưới điểm đặt hàng lại trong dữ liệu mẫu | Unit test và integration test trên PostgreSQL, gồm kịch bản hai người lấy cùng lúc; đối chiếu danh sách đề xuất G3 với tính tay trên dữ liệu mẫu; kịch bản chuyển kho có nhận thiếu; ca quy đổi đơn vị (nhập 10 thùng, xuất 5 chai) |
| Nhân viên bán hàng | Tồn khả dụng của từng kho hiển thị khớp với số có thể xuất; trạng thái phiếu luôn xem được | Test case đối chiếu tồn khả dụng với dữ liệu mẫu |
| Quản trị viên | Thêm được một ngành hàng mới (danh mục, thuộc tính mới) mà không sửa mã, rồi nhập và xuất được hàng đó; mỗi vai, và mỗi người theo kho được giao, chỉ làm được việc của mình; nhật ký ghi đủ các thao tác quan trọng; nhập được file Excel mẫu khoảng 300 dòng (danh mục, tồn đầu kỳ): dòng lỗi được báo đúng số dòng và không ghi gì, nhập lại cùng file không nhân đôi tồn | Kịch bản thêm ngành hàng mới trên bản đang chạy; test phân quyền theo từng vai và theo kho; kiểm tra nhật ký sau mỗi kịch bản; thử nhập file mẫu có dòng lỗi và nhập lại cùng file |
| Chung | Không có tồn âm; trang tải dưới 3 giây; thống kê được tỷ lệ gợi ý AI được chấp nhận; hoàn thành các mục Must và Should ở mục 2.3 trong 8 tuần | Đo thời gian tải; bảng lịch sử gợi ý; burndown chart, sprint review |

Kế hoạch thực hiện để giải bài toán này được trình bày ở mục 1.3.

## 1.3. Kế hoạch thực hiện

Nhóm 3 người làm theo Scrum, 7 sprint trong 8 tuần: Sprint 1 dài 2 tuần cho thiết kế, các sprint sau mỗi sprint 1 tuần và đều giao được một phần chạy được. Thứ tự làm theo mức ưu tiên ở mục 2.3 và theo luồng nghiệp vụ: hóa đơn nhập kho trước, rồi xếp hàng vào vị trí, sau đó xuất kho, chuyển kho, kiểm kê; nhập Excel và quy đổi đơn vị tính làm ở Sprint 6 và 7 vì bám vào các chứng từ đã có. Mỗi mảng chức năng do một người làm trọn cả API lẫn màn hình, người khác duyệt mã. Bảng 1.4 là phân vai và Bảng 1.5 là lộ trình sprint.

Bảng 1.4. Phân vai nhóm

| Thành viên | Vai trò | Phụ trách chính |
| --- | --- | --- |
| TV1 – Lê Đức Anh (GitHub: leducanh352006) | Trưởng nhóm, BA, Scrum Master, UI/UX | Backlog, tiêu chí chấp nhận, điều phối Scrum; design system, bộ thành phần giao diện dùng chung và duyệt giao diện của cả nhóm; tự làm trọn (API và màn hình) các mảng danh mục, đơn mua, quản lý vị trí, đặt hàng và giữ hàng, duyệt điều chỉnh tồn, nhật ký, bàn làm việc (nếu kịp), nhập Excel danh mục, đơn vị quy đổi ở danh mục, đơn mua và đơn đặt hàng; kiểm thử chéo, báo cáo kiểm thử |
| TV2 – Nguyễn Văn Duy | Backend nghiệp vụ, CSDL | ERD và CSDL, duyệt thay đổi bảng dùng chung; tự làm trọn (API và màn hình) các mảng hóa đơn nhập, sức chứa và ô phù hợp, danh mục kho, gợi ý lấy hàng (G1), kiểm kê, đề xuất nhập bổ sung (G3), chuyển vị trí trong kho, nền quy đổi đơn vị tính (bảng, dịch vụ), quy đổi ở hóa đơn nhập và kiểm kê, dữ liệu thử và tệp Excel mẫu |
| TV3 – Phạm Thế Cường | Backend lõi, tích hợp | Kiến trúc, khung dự án, phân quyền, cổng ghi tồn, interface giữa các mảng; tự làm trọn (API và màn hình) các mảng đăng nhập và tài khoản, xếp hàng, xuất kho, chuyển kho, cảnh báo và báo cáo tồn, nhập tồn đầu kỳ từ Excel, quy đổi đơn vị ở xuất kho, chuyển kho và báo cáo tồn; duyệt mã backend |

Bảng 1.5. Lộ trình sprint

| Sprint | Tuần | Mục tiêu sprint | Yêu cầu (mục 2.3) | Kết quả demo |
| --- | --- | --- | --- | --- |
| S1 | 1–2 | Hoàn tất thiết kế CSDL, giao diện và hệ thống | Toàn bộ Must | ERD 3NF, từ điển dữ liệu, wireframe, kiến trúc, kế hoạch kiểm thử |
| S2 | 3 | Hóa đơn nhập kho chạy từ đơn mua đến phiếu nhập hoàn tất | FR01, FR09, FR10 | Lập hóa đơn nhập có đơn giá, thành tiền, tổng tiền; nhận hàng, ghi lô, hạn dùng, xác nhận; hàng nằm ở khu tiếp nhận (Hình 2.5) |
| S3 | 4 | Xếp hàng vào vị trí có kiểm tra sức chứa | FR11, FR12 | Cây vị trí 7 cấp; xếp từ khu tiếp nhận vào ô, chặn khi không vừa hoặc vượt tải (Hình 2.8) |
| S4 | 5 | Xuất kho có giữ hàng và gợi ý G1 | FR02 đến FR06, FR20 | Đơn đặt hàng, giữ hàng, lấy hàng, kiểm tra, xác nhận xuất (Hình 2.6) |
| S5 | 6 | Chuyển kho và kiểm kê | FR07, FR08 | Chuyển kho hai bước, kiểm kê theo vị trí |
| S6 | 7 | Hoàn thiện Should (đề xuất nhập bổ sung G3, cảnh báo, báo cáo, nhật ký), nhập Excel danh mục, nền quy đổi đơn vị tính; Could nếu kịp | FR13, FR14, FR16, FR17 (danh mục), FR18, FR21; FR19 nếu kịp | Đề xuất nhập bổ sung (Hình 2.7); nhập file Excel danh mục có báo lỗi từng dòng |
| S7 | 8 | Quy đổi đơn vị tính ở các chứng từ, nhập tồn đầu kỳ từ Excel, kiểm thử tổng, báo cáo | FR17 (tồn đầu kỳ), FR28 | Nhập 10 thùng, xuất 5 chai ra tồn đúng; nhập tồn đầu kỳ từ tệp mẫu 300 dòng; bản chạy đủ Must và Should; báo cáo kiểm thử |

# CHƯƠNG 2. GIẢI PHÁP THỰC HIỆN

## 2.1. Các phân hệ chức năng

Chức năng được phân tích theo cách chia phân hệ của phần mềm AMIS Kho hàng, rồi lược bớt cho đúng phạm vi ở mục 1.2.4.

Phân hệ Nhập kho bắt đầu từ đơn mua do quản lý kho lập theo nhà cung cấp và kho nhận; đơn mua đóng vai trò lệnh nhập. Khi hàng về, thủ kho lập hóa đơn nhập từ đơn mua, đếm số thực nhận, tạo lô mới cho từng dòng, ghi hạn dùng nếu hàng có theo dõi hạn và phân loại chất lượng. Quản lý kho xác nhận thì hàng đạt vào khu tiếp nhận, hàng không đạt vào khu cách ly. Sau đó thủ kho xếp hàng từ khu tiếp nhận vào ô lưu trữ; hệ thống kiểm tra ô còn đủ chỗ và đủ tải trọng trước khi ghi.

Phân hệ Xuất kho bắt đầu từ đơn đặt hàng do nhân viên bán hàng tạo, chọn kho xuất và nơi nhận. Quản lý kho duyệt đơn; hệ thống kiểm tra tồn khả dụng và giữ hàng theo lô, ô ngay khi duyệt, thiếu thì báo dạng “Cần X, còn Y”. Từ đơn đã duyệt, quản lý kho lập lệnh xuất giao cho một thủ kho. Thủ kho lấy hàng theo gợi ý, quét mã ô và mã lô; một quản lý kho khác người lấy kiểm tra hàng đã lấy rồi xác nhận, lúc đó phiếu xuất được ghi sổ.

Phân hệ Điều chuyển kho chuyển hàng giữa hai kho theo hai bước: kho đi lưu phiếu thì hàng rời ô và chuyển sang trạng thái đang vận chuyển; kho đến quét nhận, ghi số thực nhận, hàng vào khu tiếp nhận rồi được xếp như hàng nhập. Phần nhận thiếu hoặc thừa thành chênh lệch chờ quản lý kho xử lý. Chuyển vị trí trong cùng một kho đi qua cùng phần kiểm tra sức chứa như khi xếp hàng.

Phân hệ Kiểm tra hàng hóa (kiểm kê) lập phiếu theo một nhóm vị trí. Khi bắt đầu kiểm, các vị trí đó bị khóa, không nhập, xuất, chuyển hay xếp vào được. Thủ kho đếm và ghi số thực tế; mỗi chênh lệch được phân loại (thiếu, thừa, hư hỏng, hết hạn, sai vị trí, sai biến thể), có lý do và người duyệt, rồi hệ thống sinh chứng từ điều chỉnh.

Các phần còn lại phục vụ theo dõi và cấu hình. Trang Tổng quan hiện cảnh báo tồn dưới mức tối thiểu, vượt mức tối đa, hàng sắp hết hạn và quá hạn; phần Báo cáo có tồn tổng hợp, tồn theo lô, theo vị trí, nhập xuất tồn theo kỳ và thẻ kho. Danh mục gồm nhóm hàng, thuộc tính, sản phẩm, biến thể sinh từ tổ hợp thuộc tính, đơn vị quy đổi, nhà cung cấp và nơi nhận; danh mục và tồn đầu kỳ nhập được từ tệp Excel theo mẫu. Danh mục kho và vị trí quản lý cây vị trí 7 cấp của từng kho. Quản lý người dùng tạo, khóa tài khoản, gán vai và gán kho; nhật ký ghi lại các thao tác quan trọng.

Các chứng từ dùng chung một bộ trạng thái (Bảng 2.1); trạng thái do hệ thống tính, người dùng không đánh dấu tay.

Bảng 2.1. Trạng thái chứng từ dùng chung

| STT | Chứng từ | Trạng thái theo thứ tự | Ghi chú |
| --- | --- | --- | --- |
| 1 | Đơn mua hàng | Nháp → Chưa thực hiện → Đang thực hiện (Chờ nhận hàng, Chờ kiểm đếm) → Hoàn thành | Đóng vai trò lệnh nhập; Hoàn thành khi tổng số thực nhập của các phiếu Hoàn tất đủ số đặt; xếp hàng không đổi trạng thái; Nháp chỉ có khi tạo từ G3, thành đơn chính thức khi quản lý kho xác nhận |
| 2 | Đơn đặt hàng | Nháp → Chờ duyệt → Đã duyệt (đã giữ hàng) → Đang xuất → Hoàn thành; Hủy trước khi xuất | Người duyệt giữ hàng ngay khi duyệt |
| 3 | Lệnh xuất kho | Chưa thực hiện → Đang thực hiện (Chờ lấy hàng, Chờ kiểm tra, Chờ xác nhận) → Hoàn thành | Người kiểm tra khác người lấy |
| 4 | Phiếu nhập, phiếu xuất (ghi sổ) | Lưu tạm → Hoàn tất → Đã hủy | Chỉ khi Hoàn tất mới ghi tồn; hủy bằng bút toán đảo trong sổ biến động, không xóa |
| 5 | Yêu cầu kiểm kê, yêu cầu điều chuyển | Chưa thực hiện → Đang thực hiện → Hoàn thành | Hoàn thành khi số đã lập đủ số yêu cầu |
| 6 | Phiếu kiểm kê | Chưa thực hiện → Đang kiểm kê → Hoàn thành | Vị trí bị khóa từ Đang kiểm kê đến Hoàn thành |
| 7 | Phiếu điều chuyển | Lưu tạm → Chờ nhập kho → Nhận một phần → Hoàn thành; Hủy khi chưa nhận | Hàng đang vận chuyển từ lúc Chờ nhập kho |

## 2.2. Khảo sát người dùng

Trước khi thiết kế, nhóm lập phiếu khảo sát riêng cho từng vai trò (thủ kho, quản lý kho, nhân viên bán hàng, quản trị viên) gồm câu hỏi mở về lần gần nhất gặp sự cố, phần chấm mức độ gặp các khó khăn ở mục 1.1 và phần chọn tối đa 5 chức năng phải có. Vì chưa phỏng vấn được đủ người dùng thật, các điểm còn mở được quyết định dựa trên khảo sát tài liệu (các nguồn ở phần Tài liệu tham khảo). Kết quả chính: sai lệch tồn và hàng để sai chỗ là vấn đề phổ biến nên tồn phải ghi theo lô và vị trí, có kiểm kê theo vị trí; giữ hàng ngay khi duyệt đơn giúp không hứa trùng; quét mã vạch ít sai và nhanh hơn gõ tay nhiều lần nên mọi thao tác tại kệ đều có ô quét mã; hàng trả lại, combo và sơ đồ mặt bằng kho để giai đoạn sau. Các kết quả này là căn cứ để xếp mức ưu tiên ở mục 2.3.

## 2.3. Phân loại yêu cầu chức năng, phi chức năng và mức ưu tiên MoSCoW

Từ các chức năng ở mục 2.1 và kết quả khảo sát ở mục 2.2, yêu cầu được chia thành yêu cầu chức năng (hệ thống phải làm gì) và yêu cầu phi chức năng (hệ thống phải làm tốt đến mức nào). Yêu cầu chức năng viết theo dạng câu chuyện người dùng của product backlog: “Là [vai trò], tôi cần [chức năng], để [lợi ích]”. Yêu cầu phi chức năng xếp theo nhóm đặc tính chất lượng của ISO/IEC 25010, kèm tiêu chí đo được.

Mức ưu tiên theo MoSCoW: Must là thiếu thì vai trò không làm được việc chính hoặc vi phạm nguyên tắc ở Bảng 1.2; Should là quan trọng nhưng tạm có cách làm thay; Could là có thì tốt; Won’t là không làm trong giai đoạn này. Theo Bảng 1.3, nhóm hoàn thành các mục Must và Should trong 8 tuần; Could làm khi còn thời gian.

Bảng 2.2. Yêu cầu chức năng và mức ưu tiên MoSCoW

| Mã | Câu chuyện người dùng | MoSCoW |
| --- | --- | --- |
| FR01 | Là thủ kho, tôi cần lập hóa đơn nhập kho từ đơn mua, ghi số thực nhận, lô và hạn dùng, hệ thống tự tính thành tiền và tổng tiền theo đơn giá, để tồn và giá trị nhập đúng ngay khi nhận hàng. | Must |
| FR02 | Là quản lý kho, tôi cần duyệt đơn và giữ hàng theo lô, kệ, để hai đơn không hứa trùng một số hàng. | Must |
| FR03 | Là thủ kho, tôi cần quét mã khi lấy hàng và bị chặn khi sai hàng hoặc lấy vượt số, để không giao nhầm. | Must |
| FR04 | Là quản lý kho, tôi cần kiểm tra hàng đã lấy trước khi xác nhận xuất, người kiểm khác người lấy, để bắt lỗi trước khi giao. | Must |
| FR05 | Là nhân viên bán hàng, tôi cần xem tồn khả dụng của từng kho (đã trừ hàng đã giữ), để hứa đúng với khách. | Must |
| FR06 | Là nhân viên bán hàng, tôi cần tạo đơn đặt hàng và theo dõi trạng thái đơn, để không phải hỏi qua tin nhắn. | Must |
| FR07 | Là quản lý kho, tôi cần chuyển hàng giữa các kho theo hai bước và theo dõi hàng đang vận chuyển, để không mất dấu hàng trên đường. | Must |
| FR08 | Là quản lý kho, tôi cần kiểm kê theo vị trí, khóa vị trí đang kiểm và duyệt từng chênh lệch, để không sửa thẳng số tồn. | Must |
| FR09 | Là quản trị viên, tôi cần tạo, khóa tài khoản và gán vai, kho, để người đã nghỉ không còn truy cập. | Must |
| FR10 | Là quản trị viên, tôi cần thêm sản phẩm, biến thể theo thuộc tính, cờ hạn dùng và điều kiện bảo quản, để kho nhận được mọi loại hàng. | Must |
| FR11 | Là quản trị viên, tôi cần khai báo vị trí theo 7 cấp (kho, tòa, tầng, phòng – dãy, hàng, kệ, ô), loại vị trí, kích thước và tải trọng của ô, để hàng được xếp đúng chỗ. | Must |
| FR12 | Là thủ kho, tôi cần hệ thống kiểm tra ô còn vừa kích thước, đủ không gian và tải trọng trước khi xếp hàng, để không xếp quá sức chứa của ô. | Must |
| FR13 | Là quản lý kho, tôi cần cảnh báo hàng sắp hết hạn, quá hạn và tồn dưới mức tối thiểu, để xử lý trước khi thiệt hại. | Should |
| FR14 | Là quản lý kho, tôi cần báo cáo tồn tổng hợp và chi tiết theo kho, lô, vị trí, để không phải gom từ nhiều file mỗi sáng. | Should |
| FR16 | Là thủ kho, tôi cần chuyển hàng giữa các vị trí trong cùng kho, để sửa hàng để sai chỗ. | Should |
| FR17 | Là quản trị viên, tôi cần nhập danh mục sản phẩm, biến thể, đơn vị quy đổi, nhà cung cấp và tồn đầu kỳ từ file Excel theo mẫu của hệ thống, hệ thống báo lỗi từng dòng trước khi ghi, để đưa dữ liệu có sẵn vào mà không phải gõ lại từng mã hàng. | Should |
| FR18 | Là quản trị viên, tôi cần tra nhật ký thao tác theo người, kho, thời gian, để biết ai đã sửa số liệu. | Should |
| FR19 | Là thủ kho hoặc quản lý kho, tôi cần bàn làm việc liệt kê việc cần làm theo trạng thái, để không sót việc. | Could |
| FR20 | Là thủ kho, tôi cần hệ thống gợi ý lấy lô, kệ nào (hết hạn trước, ít kệ phải ghé), để lấy đúng và nhanh. | Should |
| FR21 | Là quản lý kho, tôi cần đề xuất nhập bổ sung theo tồn khả dụng, tồn tối thiểu và nhu cầu của từng kho, tạo được đơn mua nháp, để không nhập theo cảm tính. | Should |
| FR28 | Là thủ kho, tôi cần nhập hàng theo thùng và xuất theo chai (quy đổi đơn vị tính), để tồn không lệch khi nhà cung cấp và nơi nhận dùng đơn vị khác nhau. | Should |

Bảng 2.3. Yêu cầu phi chức năng và mức ưu tiên MoSCoW

| Mã | Nhóm chất lượng (ISO/IEC 25010) | Yêu cầu và tiêu chí đo | MoSCoW |
| --- | --- | --- | --- |
| NFR01 | Tin cậy, toàn vẹn dữ liệu | Mọi thay đổi tồn đi qua một cổng, trong một transaction; không tồn âm; bấm lặp không ghi hai lần. Đo: tổng biến động trên thẻ kho bằng số tồn của từng kho. | Must |
| NFR02 | Bảo mật | Quyền theo vai và theo kho được kiểm tra ở máy chủ; tài khoản bị khóa mất quyền ngay; mật khẩu không hiển thị. Đo: test phân quyền theo từng vai, từng kho đều đạt. | Must |
| NFR03 | Bảo mật, truy vết | Ghi nhật ký mọi thao tác quan trọng, chỉ thêm, không sửa; không xóa cứng dữ liệu đã có biến động tồn. Đo: nhật ký đủ sau mỗi kịch bản kiểm thử. | Must |
| NFR04 | Hiệu năng | Trang tải dưới 3 giây trên dữ liệu thử ở mục 1.2.4; kiểm thêm ở quy mô khoảng 1.500 mã hàng. | Must |
| NFR05 | Khả dụng (dễ dùng) | Giao diện tiếng Việt, ít bước; ô quét mã tự nhận con trỏ; dùng được trên máy tính bảng. Đo: chạy trọn kịch bản nhập và lấy hàng trên máy tính bảng. | Must |
| NFR06 | Bảo trì, mở rộng | Thêm ngành hàng, thuộc tính, kho mới trên giao diện, không sửa mã nguồn. Đo: kịch bản thêm ngành hàng mới trên bản đang chạy. | Must |
| NFR07 | Khả chuyển | Màn hình tra tồn và trạng thái đơn hiển thị tốt trên điện thoại. | Should |
| NFR08 | Tương thích | Xuất Excel cho báo cáo tồn kho (phần nhập Excel đã chuyển thành FR17). | Could |
| NFR09 | Tin cậy | Sao lưu dữ liệu hằng ngày và khôi phục được bản gần nhất. | Could |

Bảng 2.2 chỉ liệt kê các yêu cầu trong phạm vi; 7 yêu cầu chức năng mức Won’t (nhập hàng trả lại, sơ đồ mặt bằng kho, đóng combo, gợi ý xếp hàng G2, luân chuyển kho G4, quét mã bằng camera, kết nối kế toán và theo dõi serial) để giai đoạn sau. Tổng cộng có 28 yêu cầu chức năng (12 Must, 8 Should, 1 Could, 7 Won’t) và 9 yêu cầu phi chức năng (6 Must, 1 Should, 2 Could).

## 2.4. Thiết kế hệ thống

Phần thiết kế chuyển 21 yêu cầu chức năng còn trong phạm vi ở Bảng 2.2 thành 28 use case cho 4 tác nhân (Bảng 2.4, Hình 2.1 đến 2.4) và sơ đồ hoạt động cho bốn luồng chính (Hình 2.5, Hình 2.6, Hình 2.7 và Hình 2.8); mục 2.4.3 nêu mã vị trí, bảng dữ liệu và quy tắc kiểm tra sức chứa; mục 2.4.4 nêu ERD và từ điển dữ liệu. Trạng thái trong sơ đồ hoạt động dùng đúng Bảng 2.1.

### 2.4.1. Tác nhân và sơ đồ use case

Bảng 2.4. Tác nhân của hệ thống

| STT | Tác nhân | Vai trò trong hệ thống | Use case chính |
| --- | --- | --- | --- |
| 1 | Quản trị viên | Quản lý danh mục sản phẩm, kho, vị trí, tài khoản, phân quyền, nhập danh mục và tồn đầu kỳ từ Excel, tra nhật ký | UC24 đến UC28 |
| 2 | Quản lý kho | Tạo đơn mua, duyệt và giữ hàng, kiểm tra hàng đã lấy, lập phiếu chuyển kho, kiểm kê, xử lý chênh lệch, xác nhận phiếu nhập kể cả phiếu tồn đầu kỳ, theo dõi tồn; nhận đề xuất G3 | UC01, UC04, UC08, UC10, UC13, UC15, UC17, UC19, UC21 đến UC23, UC30 |
| 3 | Thủ kho | Nhận hàng, xếp kệ, lấy hàng, quét mã, xác nhận xuất, nhận hàng chuyển đến, đếm kiểm kê; dùng gợi ý G1 | UC02, UC03, UC09, UC11, UC14, UC16, UC18, UC21, UC29 |
| 4 | Nhân viên bán hàng | Xem tồn khả dụng, tạo và theo dõi đơn đặt hàng | UC06, UC07, UC21 |

Quan hệ «include» chỉ bước bắt buộc dùng chung: nhận hàng, xếp hàng, lấy hàng, nhận hàng chuyển đến và nhập số đếm đều gọi UC12 Quét mã vạch. Quan hệ «extend» chỉ phần mở rộng tùy chọn: hai gợi ý AI (UC29, UC30).

![hinh-01.png](images/hinh-01.png)

Hình 2.1. Sơ đồ use case phân hệ Nhập kho

![hinh-02.png](images/hinh-02.png)

Hình 2.2. Sơ đồ use case phân hệ Xuất kho

![hinh-03.png](images/hinh-03.png)

Hình 2.3. Sơ đồ use case Điều chuyển và Kiểm kê

![hinh-04.png](images/hinh-04.png)

Hình 2.4. Sơ đồ use case Theo dõi, Danh mục và Hệ thống

### 2.4.2. Sơ đồ hoạt động

Các sơ đồ hoạt động chia làn theo vai trò; làn Hệ thống thể hiện các bước tự động như kiểm tra ràng buộc, ghi sổ biến động và đổi trạng thái. Trạng thái ghi trong ngoặc vuông hoặc sau chữ Phiếu, Lệnh, Đơn lấy theo Bảng 2.1. Hình thoi chỉ dùng cho điều kiện đúng hoặc sai, mỗi nhánh ra có nhãn điều kiện trong ngoặc vuông; các luồng nối thẳng vào khung hành động, không dùng hình thoi để gộp luồng.

![hinh-05.png](images/hinh-05.png)

Hình 2.5. Sơ đồ hoạt động nhập kho

![hinh-06.png](images/hinh-06.png)

Hình 2.6. Sơ đồ hoạt động xuất kho

![hinh-09.png](images/hinh-09.png)

Hình 2.7. Sơ đồ hoạt động đề xuất nhập bổ sung (G3)

![hinh-10.png](images/hinh-10.png)

Hình 2.8. Sơ đồ hoạt động xếp hàng vào vị trí

### 2.4.3. Mã vị trí 7 cấp và quy tắc kiểm tra sức chứa khi xếp hàng

Mỗi vị trí có mã 7 cấp ghép từ kho đến ô, ví dụ K01-TA02-TG03-P04-H05-KE06-O07, tức Kho 1, Tòa 2, Tầng 3, Phòng – dãy 4, Hàng 5, Kệ 6, Ô 7. Hàng chỉ nằm ở cấp ô; mỗi ô có kích thước trong và tải trọng tối đa, mỗi biến thể có kích thước đóng gói và khối lượng một đơn vị tính chính (số đơn vị q ở Bảng 2.5 cũng tính theo đơn vị này, sau khi quy đổi). Bảng 2.5 là quy tắc hệ thống áp dụng ở hai hình thoi “Đơn vị hàng vừa kích thước ô?” và “Đủ thể tích và tải trọng cho q?” của Hình 2.8.

Bảng 2.5. Quy tắc kiểm tra sức chứa khi xếp q đơn vị vào một ô

| STT | Kiểm tra | Cách tính | Khi không đạt |
| --- | --- | --- | --- |
| 1 | Vừa kích thước | Ba chiều đóng gói của một đơn vị, xếp tăng dần, không lớn hơn ba chiều bên trong của ô, xếp tăng dần (cho phép xoay hàng) | Chặn, chọn ô khác |
| 2 | Đủ không gian | Ô chỉ có một biến thể: số đơn vị xếp được theo lưới, thử 6 cách xoay, lấy cách xếp được nhiều nhất, trừ số đang có. Ô có nhiều biến thể: (thể tích ô × hệ số lấp đầy − thể tích đang dùng) chia thể tích một đơn vị; hệ số lấp đầy mặc định 0,85, cấu hình theo kho | Báo số tối đa còn xếp được |
| 3 | Đủ tải trọng | Khối lượng đang có + q × khối lượng một đơn vị không lớn hơn tải trọng tối đa của ô | Báo số tối đa còn xếp được |
| 4 | Số tối đa còn xếp | q_max = nhỏ nhất của (số theo không gian, phần nguyên của (tải trọng còn lại chia khối lượng một đơn vị)); tính bằng kiểu decimal để tránh sai số làm tròn | Xếp q_max, phần còn lại chọn ô khác |
| 5 | Điều kiện khác | Ô thuộc khu lưu trữ, đúng điều kiện bảo quản, không bị khóa kiểm kê | Chặn |
| 6 | Ghi an toàn | Khóa dòng ô, kiểm tra lại các điều kiện 1 đến 5 và ghi sổ trong cùng một transaction, để hai thủ kho không cùng xếp vượt một ô | Hủy giao dịch, trả mã 409 “Ô vừa được cập nhật, vui lòng thử lại” |

Ví dụ: ô trống 1 m × 1 m × 1 m, tải trọng 50 kg; thùng 0,5 × 0,5 × 0,4 m, 12 kg. Theo không gian xếp được 2 × 2 × 2 = 8 thùng, theo tải trọng chỉ được 4 thùng (48 kg), nên q_max = 4 và lệnh xếp 5 thùng (60 kg) bị chặn. Thanh dài 1,2 m không vừa ô dù thể tích nhỏ, bị chặn ở kiểm tra 1. Kiện 0,4 × 1 × 0,5 m nếu chỉ chia thể tích sẽ ra 5 kiện, nhưng xếp theo lưới chỉ được 4, nên không dùng thể tích đơn thuần cho ô một biến thể. Các ca này đã được chạy thử với hàm kiểm tra, cho kết quả đúng như trên.

### 2.4.4. Thiết kế dữ liệu cho hóa đơn nhập kho và xếp hàng

Hình 2.9 là ERD cho hai phần làm đầu tiên, gồm 13 bảng; nền xanh là bảng của hóa đơn nhập kho, nền xanh lá là bảng của vị trí và tồn kho. Ký hiệu ở hai đầu đường nối: hai vạch là đúng một, vòng tròn và vạch là không hoặc một, vạch và chân chim là một hoặc nhiều, vòng tròn và chân chim là không hoặc nhiều.

![hinh-11.png](images/hinh-11.png)

Hình 2.9. ERD cho hóa đơn nhập kho và xếp hàng vào vị trí

Thiết kế đạt dạng chuẩn 3: ChiTietPhieuNhap không lưu mã biến thể vì đã suy ra được từ lô; ThanhTien là cột tính, TongTien tính khi truy vấn nên không thể lệch với các dòng. Riêng TonKho là bảng tổng hợp có chủ đích để tra tồn nhanh, được cập nhật trong cùng transaction với SoBienDong và kiểm chứng bằng tiêu chí tổng biến động bằng tồn ở Bảng 1.3. Một đơn mua có thể nhận nhiều đợt nên có nhiều hóa đơn nhập; hóa đơn nhập khác không cần đơn mua. Đơn vị quy đổi chỉ là hệ số nhân ở tầng dòng chứng từ: TonKho và SoBienDong vẫn tính theo đơn vị tính chính nên cổng ghi tồn không đổi; dòng chứng từ lưu thêm TenDonVi và HeSo tại thời điểm lập vì đó là dữ liệu lịch sử, đổi hệ số về sau không được làm đổi chứng từ cũ. Bảng 2.6 là kiểu dữ liệu và ràng buộc chính (kiểu của PostgreSQL).

Bảng 2.6. Từ điển dữ liệu chính

| STT | Nhóm cột | Cột | Kiểu (PostgreSQL) | Ràng buộc |
| --- | --- | --- | --- | --- |
| 1 | Mã danh mục, chứng từ | MaNhaCungCap, MaSanPham, MaBienThe, MaDonMua, MaPhieuNhap, MaLo | varchar(20) | Khóa chính, không trùng |
| 2 | Mã vị trí | MaViTri, MaCha, MaKho | varchar(40) | Dạng K01-TA02-TG03-P04-H05-KE06-O07; Cap từ 1 đến 7; MaCha chỉ rỗng ở cấp kho; MaKho phải là vị trí cấp 1 |
| 3 | Kích thước | Dai, Rong, Cao, DaiDongGoi, RongDongGoi, CaoDongGoi | numeric(8,3), mét | Lớn hơn 0; kích thước ô bắt buộc khi Cap = 7 |
| 4 | Khối lượng | KhoiLuong, TaiTrongToiDa | numeric(10,3), kg | Lớn hơn 0; tải trọng bắt buộc khi Cap = 7 |
| 5 | Số lượng | SoLuongGoc, SoLuongDat, SoLuongThucNhan, SoLuong, SoLuongDaGiu, SoLuongThayDoi | numeric(14,3) | Số đặt, số nhận lớn hơn 0; tồn không âm; số đã giữ không lớn hơn tồn; số thay đổi khác 0; SoLuongGoc và SoLuongDat theo đơn vị đã chọn trên dòng chứng từ, các số còn lại luôn theo đơn vị tính chính (SoLuongThucNhan = SoLuongGoc × HeSo) |
| 6 | Tiền | DonGia | numeric(18,2), đồng | Không âm; DonGia theo đơn vị đã chọn trên dòng (giá một đơn vị tính chính = DonGia ÷ HeSo) |
| 7 | Cột tính | ThanhTien = SoLuongGoc × DonGia; TongTien = tổng ThanhTien của phiếu | numeric(18,2) | ThanhTien là cột tính lưu sẵn; TongTien tính khi truy vấn; không sửa tay |
| 8 | Trạng thái | TrangThai | varchar(20) | Chỉ nhận giá trị ở Bảng 2.1 |
| 9 | Ngày giờ | NgayTao, NgayNhap, ThoiDiem; HanDung | timestamptz; date | Hạn dùng bắt buộc khi biến thể theo dõi hạn dùng (kiểm tra ở tầng dịch vụ) |
| 10 | Chống ghi lặp | MaKhoaChongLap | varchar(64) | Không trùng; mỗi lần ghi tồn một mã |
| 11 | Kho của phiếu nhập | PhieuNhap.MaKho | varchar(40) | Nếu có MaDonMua thì phải trùng DonMua.MaKho |
| 12 | Đơn vị quy đổi | TenDonVi, HeSo, MaVach | varchar(20); integer; varchar(64) | HeSo là số nguyên lớn hơn 1; (MaBienThe, TenDonVi) không trùng và không trùng tên đơn vị tính chính; MaVach không trùng nếu có; đơn vị đã có dòng chứng từ dùng thì không sửa, không xóa, chỉ ngừng sử dụng |

# CHƯƠNG 3. KẾT QUẢ THỰC NGHIỆM

Chương này trình bày môi trường cài đặt, các màn hình chính của hệ thống đã làm theo thiết kế ở Chương 2, kết quả kiểm thử tự động, kết quả nghiệm thu theo tiêu chí ở Bảng 1.3 và kết quả đo thời gian tải trang. Mọi hình trong chương được chụp từ bản chạy thật trên dữ liệu thử của nhóm.

## 3.1. Môi trường và công nghệ

Bảng 3.1. Công nghệ sử dụng

| Thành phần | Công nghệ, phiên bản | Vai trò |
| --- | --- | --- |
| Nền tảng | ASP.NET Core MVC trên .NET 10 | Controller trang, controller API REST, Razor view, đăng nhập bằng cookie |
| Truy cập dữ liệu | Entity Framework Core 10, Npgsql 10 | Ánh xạ bảng bằng Fluent API, migration, transaction và khóa dòng khi ghi tồn |
| Cơ sở dữ liệu | PostgreSQL 17 chạy bằng Docker Compose | Lưu dữ liệu; ràng buộc CHECK chống tồn âm; trigger chặn sửa, xóa nhật ký và sổ biến động; sequence sinh mã chứng từ |
| Giao diện | Bootstrap 5.3, JavaScript thuần | Một tệp CSS dùng chung, một _Layout, partial view và View Component dùng lại |
| Quét mã | Ô quét mã nhận máy quét cầm tay; ZXing đọc mã vạch, mã QR qua camera | Quét ô, lô, mã hàng, mã thùng khi nhập, xếp, lấy, kiểm kê |
| Excel | ClosedXML 0.104 | Đọc tệp mẫu danh mục và tồn đầu kỳ, báo lỗi từng dòng |
| Kiểm thử | xUnit 2.9, Microsoft.AspNetCore.Mvc.Testing, Testcontainers.PostgreSql 4.16, FakeTimeProvider | Test đơn vị, test tích hợp trên PostgreSQL thật, test màn hình và API |
| Tích hợp liên tục | GitHub Actions | Build và chạy toàn bộ test khi đẩy nhánh develop, main và khi có pull request |
| Quản lý mã nguồn | Git, GitHub (nhánh main, develop, feature) | Mỗi việc một nhánh feature, gộp vào develop, bản ổn định ở main |

Môi trường chạy thử: máy Windows 11, Docker Desktop, .NET SDK 10. Dữ liệu thử gồm 2 kho K01 (Hà Nội) và K02, mỗi kho 19 ô (có khu tiếp nhận, khu lưu trữ, khu cách ly, khu xuất), 4 nhóm hàng, 50 biến thể, 3 nhà cung cấp, 2 nơi nhận, 7 tài khoản đủ bốn vai. Dữ liệu thử còn có 3 tháng lịch sử xuất bán (182 phiếu xuất) để G3 có số liệu nhu cầu, và dữ liệu demo: hàng đóng theo thùng, lô sắp hết hạn và đã hết hạn, hàng ở khu cách ly, đơn mua, đơn đặt hàng chờ duyệt, phiếu chuyển kho chờ nhận.

## 3.2. Kết quả cài đặt các chức năng

### 3.2.1. Đăng nhập và tổng quan

Người dùng đăng nhập bằng email và mật khẩu. Menu bên trái chỉ hiện các mục đúng với vai của người dùng; mọi trang và API đều kiểm tra lại quyền theo vai và theo kho ở máy chủ. Tài khoản bị khóa hoặc bị đổi vai, đổi kho mất phiên ngay ở lần gửi yêu cầu kế tiếp.

Trang Tổng quan (Hình 3.1) là trang đầu tiên sau khi đăng nhập, gồm bốn thẻ cảnh báo: tồn dưới mức tối thiểu, tồn vượt mức tối đa, hàng sắp hết hạn (số ngày chọn được) và hàng quá hạn, tính riêng cho các kho người dùng được giao (FR13).

![hinh-3-02.png](images/hinh-3-02.png)

Hình 3.1. Trang Tổng quan của quản lý kho K01 với các thẻ cảnh báo

### 3.2.2. Nhập kho

Quản lý kho lập đơn mua (lệnh nhập) theo nhà cung cấp. Thủ kho lập hóa đơn nhập từ đơn mua, ghi số thực nhận, số lô, hạn dùng (bắt buộc với hàng có theo dõi hạn dùng) và kết quả kiểm tra chất lượng; có thể nhập theo thùng hoặc quét mã thùng, hệ thống tự quy về đơn vị chính. Khi quản lý kho xác nhận, hóa đơn chuyển sang Hoàn tất và cổng ghi tồn ghi hàng vào ô khu tiếp nhận (hàng đạt) hoặc khu cách ly (hàng không đạt). Đơn giá, thành tiền và tổng tiền chỉ hiện cho quản lý kho và quản trị viên; API không trả các trường này cho thủ kho (FR01, FR28).

![hinh-3-03.png](images/hinh-3-03.png)

Hình 3.2. Chi tiết hóa đơn nhập đã hoàn tất

### 3.2.3. Vị trí và xếp hàng

Màn hình Xếp hàng (Hình 3.3) liệt kê các lô đang ở khu tiếp nhận. Thủ kho quét mã lô rồi quét mã ô, hoặc chọn từ danh sách ô phù hợp. Trước khi ghi, hệ thống kiểm tra theo Bảng 2.5: hàng vừa kích thước trong của ô (có xoay), số kiện xếp được theo lưới 6 cách xoay khi ô chỉ chứa một biến thể, thể tích nhân hệ số lấp đầy 0,85 khi ô chứa nhiều biến thể, và tải trọng tối đa của ô. Khi bị chặn, hệ thống báo lý do và số lượng tối đa còn xếp được (FR12). Màn hình chạy được trên máy tính bảng; nút Camera dùng camera của thiết bị để đọc mã khi không có máy quét.

![hinh-3-04.png](images/hinh-3-04.png)

Hình 3.3. Màn hình Xếp hàng trên máy tính bảng (thủ kho)

Vị trí được khai báo dạng cây 7 cấp: kho, tòa, tầng, phòng – dãy, hàng, kệ, ô (Hình 3.4). Loại khu (tiếp nhận, lưu trữ, cách ly, xuất) và điều kiện bảo quản khai ở cấp phòng – dãy; mỗi ô có kích thước trong và tải trọng tối đa. Khi tạo kho mới, hệ thống tự tạo sẵn bốn khu mặc định để kho dùng được ngay (FR11).

![hinh-3-05.png](images/hinh-3-05.png)

Hình 3.4. Cây vị trí 7 cấp của kho K01

### 3.2.4. Tồn khả dụng, đơn đặt hàng và giữ hàng

Nhân viên bán hàng tra tồn khả dụng của từng kho trên điện thoại (Hình 3.5). Tồn khả dụng đã loại trừ hàng ở khu tiếp nhận, khu cách ly, lô hết hạn, hàng đang vận chuyển và hàng đã giữ cho đơn khác; số lượng hiện kèm cách quy ra đơn vị lớn nhất, ví dụ 118 hộp = 2 thùng 22 hộp (FR05, FR28).

![hinh-3-06.png](images/hinh-3-06.png)

Hình 3.5. Tra tồn khả dụng trên điện thoại (nhân viên bán hàng)

Nhân viên bán hàng tạo đơn đặt hàng và gửi duyệt. Khi quản lý kho duyệt, hệ thống giữ hàng theo lô và ô do gợi ý G1 chọn, trong cùng transaction có khóa dòng tồn, nên hai đơn duyệt cùng lúc không giữ trùng một số hàng (FR02, FR06). Hình 3.6 là đơn DD000003 đặt 5 áo thun và 1 thùng sữa (48 hộp): phần Hàng đã giữ cho thấy sữa được giữ ở lô L000010 hạn dùng 01/12/2026, lô sữa còn hạn gần nhất trong kho.

![hinh-3-07.png](images/hinh-3-07.png)

Hình 3.6. Đơn đặt hàng đã duyệt và hàng đã giữ theo gợi ý G1

### 3.2.5. Lệnh xuất và gợi ý lấy hàng G1

Quản lý kho lập lệnh xuất từ đơn đã duyệt và giao cho một thủ kho của kho đó. Thủ kho thấy danh sách gợi ý lấy theo thứ tự ghé ô (Hình 3.7), quét mã ô rồi quét mã lô; hệ thống chặn khi quét sai hàng, lô hết hạn, ô không có hàng hoặc lấy vượt số yêu cầu (FR03). Sau khi lấy đủ, một quản lý kho khác người lấy kiểm tra hàng đã lấy, rồi xác nhận xuất; lúc đó phiếu xuất được lập ở trạng thái Hoàn tất và cổng ghi tồn trừ tồn (FR04).

![hinh-3-08.png](images/hinh-3-08.png)

Hình 3.7. Lệnh xuất với gợi ý lấy hàng theo thứ tự ghé (thủ kho, máy tính bảng)

G1 chỉ chọn lô đạt chất lượng, chưa hết hạn, nằm ở khu lưu trữ và không bị khóa kiểm kê; tổng lấy đúng bằng số cần và không vượt tồn khả dụng của từng (lô, ô). Thứ tự ưu tiên là hết hạn trước xuất trước (FEFO) với hàng có hạn dùng, nhập trước xuất trước (FIFO) với hàng không có hạn dùng, rồi ít kệ phải ghé; các ô được sắp theo mã vị trí để đi một lượt. Mỗi lần gợi ý được lưu lại cùng kết quả người dùng có làm theo hay không, để thống kê tỷ lệ chấp nhận ở báo cáo /BaoCao/GoiY.

### 3.2.6. Đề xuất nhập bổ sung G3

Màn hình Đề xuất nhập bổ sung (Hình 3.8) tính riêng cho từng kho. Với mỗi biến thể có ít nhất 14 ngày lịch sử xuất và nhu cầu d > 0, hệ thống đề xuất nhập khi A ≤ d × L + m, với số lượng ceil(d × (L + 30) − A − số đang chờ nhập), trong đó số đang chờ nhập là phần chưa nhận của các đơn mua chưa hoàn thành, kể cả đơn nháp. Trên dữ liệu thử, giấy A4 ở K01 có tồn khả dụng A = 7 ram, nhu cầu d = 109 / 90 ≈ 1,21 ram mỗi ngày, thời gian chờ hàng L = 5 ngày, tồn tối thiểu m = 10 ram. Điểm đặt hàng là 1,21 × 5 + 10 ≈ 16,1 ram, lớn hơn A nên hệ thống đề xuất nhập ceil(1,21 × 35 − 7 − 0) = 36 ram. Quản lý kho chọn nhà cung cấp để tạo đơn mua nháp, hoặc bỏ qua kèm lý do; G3 không tự tạo hay tự duyệt đơn (FR21).

![hinh-3-09.png](images/hinh-3-09.png)

Hình 3.8. Đề xuất nhập bổ sung (G3) của kho K01

### 3.2.7. Chuyển kho, chuyển vị trí và kiểm kê

Chuyển kho làm theo hai bước (Hình 3.9). Kho đi lưu phiếu thì cổng ghi tồn trừ hàng ở ô của kho đi và ghi vào hàng đang vận chuyển, phiếu ở trạng thái Chờ nhập kho. Kho đến quét nhận từng dòng; hàng nhận được vào khu tiếp nhận của kho đến rồi xếp như hàng nhập. Nhận thiếu thì phiếu ở trạng thái Nhận một phần và phần chênh lệch phải được quản lý kho phân loại, duyệt. Tổng tồn toàn hệ thống cộng hàng đang vận chuyển không đổi trước và sau khi chuyển (FR07).

![hinh-3-10.png](images/hinh-3-10.png)

Hình 3.9. Phiếu chuyển kho chờ nhập ở kho đến (thủ kho K02)

Chuyển vị trí trong cùng kho dùng lại màn hình quét của xếp hàng và cùng kiểm tra sức chứa (FR16). Kiểm kê theo vị trí: khi phiếu kiểm kê bắt đầu, các ô được kiểm bị khóa, không nhập, xuất, chuyển hay xếp vào được. Thủ kho đếm và ghi số thực tế; mỗi chênh lệch phải được phân loại (thiếu, thừa, hư hỏng, hết hạn, sai vị trí, sai biến thể), có lý do và người duyệt, rồi hệ thống sinh chứng từ điều chỉnh qua cổng ghi tồn, không sửa thẳng số tồn (FR08).

### 3.2.8. Báo cáo, nhật ký, danh mục và nhập Excel

Báo cáo tồn tổng hợp (Hình 3.10) cho từng kho tách rõ tồn khả dụng, hàng ở khu tiếp nhận, khu cách ly và hàng đang vận chuyển; còn có báo cáo theo lô, theo vị trí, nhập – xuất – tồn theo kỳ, thẻ kho từng biến thể và thống kê tỷ lệ chấp nhận gợi ý AI (FR14).

![hinh-3-11.png](images/hinh-3-11.png)

Hình 3.10. Báo cáo tồn kho tổng hợp

Nhật ký thao tác (Hình 3.11) ghi các thao tác duyệt, hủy, hoàn thành, điều chỉnh tồn, phân quyền và khóa tài khoản, cùng transaction với thao tác đó. Trigger trong CSDL chặn UPDATE, DELETE và TRUNCATE trên bảng nhật ký và sổ biến động; quản trị viên tra cứu theo người, kho, loại thao tác và thời gian (FR18).

![hinh-3-12.png](images/hinh-3-12.png)

Hình 3.11. Tra cứu nhật ký thao tác (quản trị viên)

Quản trị viên thêm nhóm hàng, thuộc tính và giá trị thuộc tính trên giao diện; biến thể sinh từ tổ hợp thuộc tính, mỗi biến thể có kích thước, khối lượng, cờ hạn dùng, điều kiện bảo quản và đơn vị quy đổi một tầng (FR10). Danh mục, nhà cung cấp và tồn đầu kỳ nhập được từ tệp Excel theo mẫu; hệ thống kiểm tra toàn bộ tệp và báo lỗi theo từng dòng trước khi ghi, nhập lại cùng tệp bị chặn (FR17).

### 3.2.9. Mức hoàn thành yêu cầu

Bảng 3.2. Mức hoàn thành các yêu cầu ở mục 2.3

| Nhóm yêu cầu | Đã làm | Chưa làm |
| --- | --- | --- |
| Must (FR01 đến FR12, NFR01 đến NFR06) | Tất cả | Không |
| Should (FR13, FR14, FR16, FR17, FR18, FR20, FR21, FR28, NFR07) | Tất cả | Không |
| Could (FR19, NFR08, NFR09) | Không | Bàn làm việc (FR19), xuất Excel báo cáo tồn (NFR08), sao lưu hằng ngày (NFR09) |
| Won’t | Quét mã bằng camera điện thoại (FR26) | Các mục còn lại, xem mục 4.2 |

## 3.3. Kiểm thử

Mỗi quy tắc ở Bảng 1.2 và mỗi tiêu chí ở Bảng 1.3 có ít nhất một test tự động. Bộ test gồm 239 test xUnit. Test đơn vị kiểm tra phần tính toán thuần: sức chứa ô (vừa kích thước có xoay, xếp lưới, hệ số lấp đầy, tải trọng), gợi ý G1, công thức G3 và quy đổi đơn vị.

Test tích hợp chạy trên PostgreSQL thật. Mỗi lớp test tạo một database riêng đã migrate trên container của Testcontainers, nhờ đó ràng buộc CHECK, trigger, khóa dòng và transaction được kiểm tra như khi chạy thật. Nhóm có viết các ca ghi đồng thời như hai người cùng trừ tồn vượt tổng, hai lần duyệt cùng lúc, hay bấm lặp với cùng khóa chống ghi lặp. Test màn hình và API dựng toàn bộ ứng dụng trong bộ nhớ, đăng nhập theo từng vai rồi kiểm tra mã HTTP 401, 403, 409, 422 và việc API không trả đơn giá cho thủ kho.

Toàn bộ 239 test đạt, chạy hết khoảng 6 phút trên máy phát triển. GitHub Actions chạy lại build và toàn bộ test mỗi lần đẩy nhánh develop, main và mỗi pull request; nhánh main chỉ nhận mã đã qua CI.

## 3.4. Nghiệm thu theo tiêu chí ở Bảng 1.3

Bảng 3.3 tóm tắt kết quả nghiệm thu; bằng chứng chi tiết (tên từng test, kịch bản thử tay) ghi ở tệp docs/NGHIEM_THU.md trong kho mã nguồn.

Bảng 3.3. Kết quả nghiệm thu theo vai trò

| Vai trò | Tiêu chí ở Bảng 1.3 | Kết quả | Cách kiểm chứng |
| --- | --- | --- | --- |
| Thủ kho | Nhập hàng, lấy hàng, nhận hàng chuyển đến bằng ô quét mã; G1 không gợi ý lô hết hạn, ưu tiên hết hạn trước; quét sai bị chặn | Đạt | Thử tay trên khung máy tính bảng; test luồng phiếu nhập, xếp hàng, lệnh xuất, điều chuyển và test G1 |
| Quản lý kho | Tổng biến động bằng tồn từng kho; chuyển kho không mất hàng; không giữ trùng; mọi chênh lệch có người duyệt; 10 thùng xuất 5 chai còn 235 chai; G3 không bỏ sót | Đạt | Test cổng ghi tồn, duyệt song song, điều chuyển nhận thiếu, quy đổi đơn vị; đối chiếu G3 với tính tay |
| Nhân viên bán hàng | Tồn khả dụng khớp số xuất được; luôn xem được trạng thái đơn | Đạt | Test tồn khả dụng loại trừ đúng các loại hàng; thử tay trên khung điện thoại |
| Quản trị viên | Thêm ngành hàng mới không sửa mã; phân quyền đúng; nhật ký đủ; nhập Excel 300 dòng báo lỗi đúng dòng | Đạt | Kịch bản ngành Đồ gia dụng; ma trận phân quyền; test nhật ký; tệp mẫu có 5 dòng lỗi |
| Chung | Không tồn âm; trang tải dưới 3 giây; thống kê được tỷ lệ chấp nhận gợi ý AI | Đạt | Ràng buộc CHECK và test trừ tồn đồng thời; mục 3.5; báo cáo /BaoCao/GoiY |

## 3.5. Thời gian tải trang

Đo trên bản Release, PostgreSQL 17 chạy trong Docker cùng máy, CSDL đã nạp đủ dữ liệu thử (182 phiếu xuất, 450 dòng sổ biến động). Mỗi trang được đo từ lúc gửi yêu cầu tới khi trình duyệt tải xong HTML, CSS và JavaScript, hai lần liên tiếp. Bảng 3.4 là một số trang tiêu biểu; toàn bộ 27 trang đã đo đều dưới 0,2 giây, đạt yêu cầu dưới 3 giây (NFR04).

Bảng 3.4. Thời gian tải một số trang (mili giây)

| Trang | Lần đầu | Lần sau |
| --- | ---: | ---: |
| Tổng quan | 43 | 46 |
| Xếp hàng | 89 | 51 |
| Đề xuất nhập bổ sung (G3) | 138 | 48 |
| Báo cáo tồn tổng hợp | 122 | 51 |
| Nhật ký | 77 | 48 |

Kết quả này đo trên dữ liệu thử nhỏ và trên máy phát triển. Báo cáo nhập – xuất – tồn và G3 gom số liệu sau vài truy vấn nên thời gian tăng theo số dòng sổ biến động trong kỳ; khi dữ liệu thật lớn cần đo lại hai trang này trước. Trên máy tính bảng qua Wi-Fi cần cộng thêm độ trễ mạng.

Mã nguồn của đồ án để công khai tại github.com/duyxl56785/Project_quanlykho, kèm hướng dẫn chạy và kịch bản trình diễn theo từng vai.

# CHƯƠNG 4. KẾT LUẬN

## 4.1 Những kết quả đã thực hiện

Nhóm đã xây dựng xong website quản lý kho tổng cho nhiều kho của một doanh nghiệp, làm đủ các yêu cầu Must và Should ở mục 2.3 và đạt các tiêu chí nghiệm thu ở Bảng 1.3 (mục 3.4).

Về nghiệp vụ, hệ thống có đơn mua, hóa đơn nhập qua khu tiếp nhận, xếp hàng vào ô có kiểm tra kích thước, thể tích và tải trọng, đơn đặt hàng có giữ hàng, lệnh xuất có quét mã và kiểm tra chéo bởi người khác người lấy, chuyển kho hai bước có theo dõi hàng đang vận chuyển, chuyển vị trí trong kho và kiểm kê theo vị trí có duyệt từng chênh lệch.

Số tồn được giữ đúng nhờ một cổng ghi tồn duy nhất: tồn và sổ biến động được cập nhật trong cùng transaction, có khóa dòng, có khóa chống ghi lặp, CSDL chặn tồn âm, và chứng từ đã hoàn tất chỉ hủy được bằng bút toán đảo. Quyền được kiểm tra ở máy chủ theo vai và theo kho; tài khoản bị khóa mất quyền ngay; nhật ký thao tác chỉ thêm, không sửa được.

Danh mục cấu hình được trên giao diện, gồm nhóm hàng, thuộc tính, biến thể, hạn dùng, điều kiện bảo quản và đơn vị quy đổi một tầng (nhập 10 thùng 24 chai, xuất 5 chai thì còn 235 chai, hiển thị 9 thùng 19 chai). Kho mới và vị trí 7 cấp thêm được mà không sửa mã nguồn. Hai gợi ý G1 và G3 chạy được trên dữ liệu thử, người dùng vẫn thao tác tay được và có báo cáo tỷ lệ chấp nhận gợi ý. Hệ thống còn có cảnh báo, các báo cáo tồn, nhập Excel danh mục và tồn đầu kỳ, quét mã bằng máy quét hoặc camera. Toàn bộ 239 test tự động đều đạt và mọi trang tải dưới 0,2 giây trên dữ liệu thử.

Đồ án vẫn còn hạn chế. Nhóm chưa làm bàn làm việc liệt kê việc cần làm (FR19), xuất Excel báo cáo tồn (NFR08) và sao lưu hằng ngày (NFR09), đều ở mức Could. Dữ liệu thử còn nhỏ (2 kho, 50 biến thể), nhóm chưa đo hiệu năng ở quy mô khoảng 1.500 mã hàng và chưa thử với người dùng thật tại kho. G1 chưa tính khoảng cách thật tới cửa xuất vì chưa có sơ đồ mặt bằng kho.

## 4.2 Hướng phát triển tiếp theo

Trước hết nhóm sẽ làm các phần Could chưa kịp làm: bàn làm việc liệt kê việc cần làm theo trạng thái cho thủ kho và quản lý kho (FR19), xuất Excel cho báo cáo tồn và các danh sách (NFR08), sao lưu CSDL hằng ngày và khôi phục bản gần nhất (NFR09).

Đồ án được thu hẹp cho vừa sức nhóm 3 người trong 8 tuần. Các phần dưới đây đã được phân tích nhưng hoãn sang giai đoạn sau; đặc tả được giữ ở các mục đã chỉ ra: (1) gợi ý xếp hàng vào vị trí (G2, FR24, UC31) và báo cáo phân loại hàng tồn kho theo tần suất xuất đi kèm; (2) gợi ý luân chuyển hàng giữa các kho với chi phí thấp nhất (G4, FR25, UC32) cùng khai báo chi phí vận chuyển giữa các kho; (3) sơ đồ mặt bằng kho và hộp “Chọn trong sơ đồ kho” (FR22), từ đó G1 mới tính được khoảng cách tới cửa xuất; (4) nhập hàng trả lại do nhân viên bán hàng đề nghị (FR15, UC05); (5) lắp ráp, tháo dỡ và đóng combo (FR23, UC20); (6) mở rộng dữ liệu thử từ 2 lên 3 kho để kiểm chứng G4. Kết nối phần mềm kế toán và CRM, theo dõi số serial (FR27), đơn vị quy đổi nhiều tầng hoặc hệ số thay đổi theo lô vẫn ở mức Won’t như ban đầu. Riêng quét mã bằng camera điện thoại (FR26), ban đầu xếp Won’t, đã làm được trong đồ án (mục 3.2.3).

Để dùng được cho nhiều doanh nghiệp có kho khác nhau, hệ thống có thể mở rộng thêm: cho cấu hình số cấp vị trí và tên từng cấp theo từng kho thay vì cố định 7 cấp; cho khai báo thêm điều kiện bảo quản ngoài thường và lạnh (đông lạnh, hàng dễ cháy) trên giao diện thay vì cố định trong mã; tách dữ liệu theo từng doanh nghiệp để chạy một bản phục vụ nhiều khách hàng; in tem mã vạch cho lô và ô ngay trên hệ thống; và thử nghiệm với người dùng thật ở kho trên dữ liệu khoảng 1.500 mã hàng để đo lại hiệu năng và tỷ lệ chấp nhận gợi ý AI.

# TÀI LIỆU THAM KHẢO

- DeHoratius, N., Raman, A. (2008). Inventory record inaccuracy: An empirical analysis. Management Science, tr. 627–641. DOI: 10.1287/mnsc.1070.0789.

- Raman, A., DeHoratius, N., Ton, Z. (2001). Execution: The missing link in retail operations. California Management Review, 43(3).

- Kang, Y., Gershwin, S. B. (2004). Information inaccuracy in inventory systems. Massachusetts Institute of Technology (dspace.mit.edu).

- Apache OFBiz Wiki. Company Approves Sales Order. cwiki.apache.org.

- Odoo Community Association. Stock Inter-Warehouse Transfer (phiên bản 17.0). apps.odoo.com.

- MISA. Nhập kho hàng bán bị trả lại. helpact.misa.vn.

- Microsoft. Take returned items through inspection (Microsoft Dynamics AX 2012). technet.microsoft.com.

- Google for Developers. Storage locations, Logistics WMS specification v1. developers.google.com.

- Warehouse News. How to increase warehouse storage capacity. warehousenews.co.uk.

- Emergent Cold LatAm (2025). Dairy logistics: challenges in transportation and storage. emergentcoldlatam.com.

- Wasp Barcode Technologies. Why barcodes almost never fail. waspbarcode.com.

- Sapo. Tính thuế combo theo từng mặt hàng thành phần. sapo.vn.

- VnEconomy. Lẻ bóng mạng xã hội Việt (dẫn báo cáo The Connected Consumer quý II/2024 của Decision Lab). vneconomy.vn.

- Tạp chí Công Thương. Sẵn sàng với chuyển đổi số của người lao động trong các doanh nghiệp nhỏ và vừa (SMEs): thực trạng và giải pháp. tapchicongthuong.vn.

- MISA AMIS (2026). Chuyển đổi số doanh nghiệp vừa và nhỏ nên bắt đầu từ đâu? amis.misa.vn.
