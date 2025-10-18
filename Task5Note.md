# Ưu điểm
Tổ chức chia scripts mạch lạc dễ tìm

Các logic khó hình dung có comment example để dễ hiểu hơn (ở hàm GetPotentialMatches của class Board) -> tuyệt vời nhất cái này 👌



# Nhược điểm

Folder Resources không nên chứa prefabs vì tất cả mọi thứ nằm trong folder Resources đều sẽ include vào bản build => gây ra build size to hơn thực tế sử dụng

Dùng đường dẫn file làm Constants => rất dễ xảy ra bug khi thay đổi/dọn lại assets

# Đóng góp ý kiến
Nếu mà các class mà state hoặc value của nó thay đổi nhiều mà các class khác có thể sẽ theo dõi (VD như Cell, Item..) thì nên thêm cho nó các event => sau mở rộng sẽ dễ dàng và gọn gàng hơn cho những người sau