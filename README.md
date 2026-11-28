# HƯỚNG DẪN CÀI ĐẶT VÀ CHẠY GAME SPACESHOOTER2D

## 1. Yêu cầu
- Máy tính đã cài đặt Unity Hub.
- Đã cài đặt Unity 6 hoặc phiên bản Unity tương thích.
- Giải nén project SpaceShooter2D vào thư mục trên máy tính.

## 2. Các bước mở chương trình

**Bước 1:** Giải nén file `SpaceShooter2D.rar` vào một thư mục bất kỳ trên máy tính.

**Bước 2:** Mở phần mềm Unity Hub, chọn **Add → Add project from disk**.

**Bước 3:** Chọn thư mục `SpaceShooter2D` vừa giải nén để thêm project vào Unity Hub.

**Bước 4:** Nhấn vào tên project để mở bằng Unity Editor. Trong lần mở đầu tiên, Unity sẽ tự động import các tài nguyên và thiết lập lại dữ liệu cần thiết. Vui lòng chờ quá trình này hoàn tất.

**Bước 5:** Sau khi project được mở, tìm Scene có tên `MainScene` trong cửa sổ Project và nhấp đúp để mở màn chơi chính.

**Bước 6:** Nhấn nút **Play** (biểu tượng hình tam giác) ở phía trên cửa sổ Unity để bắt đầu chạy game.

## 3. Hướng dẫn điều khiển

- **W / ↑:** Di chuyển phi thuyền lên trên.
- **S / ↓:** Di chuyển phi thuyền xuống dưới.
- **A / ←:** Di chuyển phi thuyền sang trái.
- **D / →:** Di chuyển phi thuyền sang phải.
- **Space:** Bắn đạn tiêu diệt kẻ địch (có thể giữ phím để bắn liên tục).
- **R:** Chơi lại khi trò chơi kết thúc (Game Over).

## 4. Quy tắc chơi

Người chơi bắt đầu với 3 mạng. Điều khiển phi thuyền né tránh kẻ địch và sử dụng vũ khí để tiêu diệt chúng. Mỗi kẻ địch bị tiêu diệt sẽ được cộng 10 điểm. Khi phi thuyền va chạm với kẻ địch, người chơi bị mất một mạng. Khi số mạng giảm về 0, màn hình Game Over xuất hiện. Nhấn phím R để bắt đầu lại trò chơi.
