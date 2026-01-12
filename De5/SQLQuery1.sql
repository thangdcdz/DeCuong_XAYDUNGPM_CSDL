/*Câu 1(0.75 điểm) : Tạo CSDL BaiKiemTraSo3
Gồm các bảng sau:
Kho(MaKho,TenKho)
- MaKho là số nguyên, tự tăng, khóa chính
- Tên kho tối đa 30 ký tự có dấu, không để trống và là duy nhất
DonViTinh(MaDonViTinh,TenDonViTinh)
- MaDonViTinh là số nguyên, tự tăng, khóa chính
- Tên đơn vị tính tối đa 30 ký tự có dấu, không để trống và là duy nhất
HangHoa(MaHangHoa,TenHangHoa,MaDonViTinh,GhiChu)
- MaHangHoa là số nguyên, tự tăng, khóa chính
- Tên hàng hóa tối đa 30 ký tự có dấu, không để trống và là duy nhất
- Ghi chú tối đa 100 ký tự có dấu, không để trống
- MaDonViTinh tham chiếu sang bảng đơn vị tính
LuuKho(MaHangHoa,MaKho,SoLuong)
- MaHangHoa,MaKho tham chiếu sang bảng hàng hóa, bảng kho và là khóa chính
- SoLuong là 1 số thực không âm*/
Create database De5
Go
Use De5
Go
Create table Kho (
	MaKho int identity primary key,
	TenKho nvarchar(30) unique not null
)
Go
Create table DonViTinh (
	MaDonViTinh int identity primary key,
	TenDonViTinh nvarchar(30) unique not null
)
Go
Create table HangHoa (
	MaHangHoa int identity primary key,
	TenHangHoa nvarchar(30) unique not null,
	MaDonViTinh int foreign key references DonViTinh (MaDonViTinh),
	GhiChu nvarchar(100) not null
)
Go
Create table LuuKho (
	MaHangHoa int foreign key references HangHoa(MaHangHoa),
	MaKho int foreign key references Kho(MaKho),
	SoLuong float check (SoLuong >= 0)
)
Go
--Câu 2 (0.5 điểm): Tạo view vChiTietLuuKho gồm các thông tin sau: Mã hàng hóa, tên hàng hóa, tên đơn vị tính, tên kho, số lượng
Create view vChiTietLuuKho as
Select LK.MaHangHoa, TenHangHoa, TenDonViTinh, TenKho, SoLuong
from LuuKho LK inner join HangHoa HH on LK.MaHangHoa = HH.MaHangHoa
inner join DonViTinh DVT on HH.MaDonViTinh = DVT.MaDonViTinh
inner join Kho K on K.MaKho = LK.MaKho
Go
/*Câu 3 (0.75 điểm): Tạo thủ tục spThemHangHoa nhận 3 tham số tên hàng hóa, tên đơn vị tính, ghi chú
- Kiểm tra xem tên hàng hóa bị trùn không
- Kiểm tra xem tên đơn vị tính có tồn tại không
- Nếu tất cả đều ổn thì thêm vào bảng HangHoa*/
Create procedure spThemHangHoa (@tenhh nvarchar(30), @tendvt nvarchar(30), @ghichu nvarchar(100)) as
begin
	if exists (Select * from HangHoa where TenHangHoa = @tenhh) return
	if not exists (Select * from DonViTinh where TenDonViTinh = @tendvt) return
	Declare @madvt int
	Select @madvt = MaDonViTinh from DonViTinh where TenDonViTinh = @tendvt
	Insert into HangHoa values (@tenhh, @madvt, @ghichu)
end
Go
/*Câu 4(0.75 điểm): Tạo hàm TimKiemLuuKho nhận tham số đầu vào là tên hàng hóa, tên kho, số lượng.
- nếu ko muốn tìm theo tên hàng hóa thì đưa tên hàng hóa là NULL vào
- nếu ko muốn tìm theo tên kho thì đưa tên kho là NULL vào (có thể tìm kiếm gần đúng)
- nếu ko muốn tìm theo số lượng thì đưa số lượng là NULL vào
- Trả về danh sách lưu kho thỏa mãn điều kiện*/
Create function TimKiemLuuKho (@tenhh nvarchar(30), @tenkho nvarchar(30), @soluong float)
returns table
as
return (Select LK.*
		from LuuKho LK inner join HangHoa HH on LK.MaHangHoa = HH.MaHangHoa
		inner join Kho K on LK.MaKho = K.MaKho
		where TenHangHoa like N'%' + @tenhh + N'%' or
		TenKho like N'%' + @tenkho + N'%' or 
		SoLuong = @soluong)
Go
INSERT INTO DonViTinh (TenDonViTinh)
VALUES 
    (N'Cái'),
    (N'Chiếc'),
    (N'Hộp'),
    (N'Kg'),
    (N'Gram'),
    (N'Lit'),
    (N'Mét'),
    (N'Bộ'),
    (N'Thùng'),
    (N'Túi');
INSERT INTO Kho (TenKho)
VALUES 
    (N'Kho Hà Nội'),
    (N'Kho Hải Phòng'),
    (N'Kho Đà Nẵng'),
    (N'Kho TP.HCM');
INSERT INTO HangHoa (TenHangHoa, MaDonViTinh, GhiChu)
VALUES
    (N'Bàn học', 1, N'Hàng nội thất'),
    (N'Ghế xoay', 1, N'Hàng nội thất'),
    (N'Gạo ST25', 2, N'Gạo đặc sản'),
    (N'Sữa hộp Vinamilk', 3, N'Sữa dinh dưỡng'),
    (N'Nước suối Lavie', 4, N'Nước uống đóng chai');
INSERT INTO LuuKho (MaHangHoa, MaKho, SoLuong)
VALUES
    (1, 1, 50),   -- Bàn học ở Kho Hà Nội
    (2, 1, 100),  -- Ghế xoay ở Kho Hà Nội
    (3, 2, 2000), -- Gạo ST25 ở Kho Hải Phòng
    (4, 3, 500),  -- Sữa hộp Vinamilk ở Kho Đà Nẵng
    (5, 4, 1000); -- Nước suối Lavie ở Kho TP.HCM