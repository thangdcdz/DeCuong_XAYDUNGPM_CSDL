Create database De4
Go
Use De4
Go
Create table LoaiHang (
	MaLoaiHang int identity primary key,
	TenLoaiHang nvarchar(30) unique not null
)
Go
Create table HangHoa (
	MaHangHoa int identity primary key,
	TenHangHoa nvarchar(30) unique not null,
	MaLoaiHang int foreign key references LoaiHang(MaLoaiHang)
)
Go
Create table NhaCungCap (
	MaNhaCungCap int identity primary key,
	HoTen nvarchar(30) not null,
	DiaChi nvarchar(100) not null
)
Go
Create table HangHoaNhaCungCap (
	MaNhaCungCap int foreign key references NhaCungCap(MaNhaCungCap),
	MaHangHoa int foreign key references HangHoa(MaHangHoa),
	GhiChu nvarchar(100),
	Primary key (MaNhaCungCap, MaHangHoa)
)
Go
--Câu 2 (0.5 điểm): Tạo view vChiTietHangHoaNhaCungCap gồm các thông tin sau: Mã nhà cung cấp, họ tên, tên hàng hóa, tên loại hàng
Create view vChiTietHangHoaNhaCungCap as
Select HHNCC.MaNhaCungCap, HoTen, TenHangHoa, TenLoaiHang, GhiChu
from HangHoaNhaCungCap HHNCC inner join NhaCungCap NCC on HHNCC.MaNhaCungCap = NCC.MaNhaCungCap
inner join HangHoa HH on HHNCC.MaHangHoa = HH.MaHangHoa
inner join LoaiHang LH on HH.MaLoaiHang = LH.MaLoaiHang
Go
/*Câu 3 (0.75 điểm): Tạo thủ tục XoaHangHoa nhận tham số là mã hàng hóa và thực hiện các công việc sau:
+ Xóa dữ liệu liên quan bên bảng HangHoaNhaCungCap
+ Xóa hàng hóa có mã tương ứng*/
Create procedure XoaHangHoa (@mahh int) as
begin
	Delete from HangHoaNhaCungCap where MaHangHoa = @mahh
	Delete from HangHoa where MaHangHoa = @mahh
end
Go
/*Câu 4(0.75 điểm): Tạo hàm TimKiemHangHoa nhận tham số đầu vào là mã hàng hóa, tên hàng hóa, tên loại hàng.
- nếu ko muốn tìm theo mã hàng hóa thì đưa mã hàng hóa là NULL vào
- nếu ko muốn tìm theo tên hàng hóa thì đưa tên hàng hóa là NULL vào (có thể tìm kiếm gần đúng)
- nếu ko muốn tìm theo tên hàng hóa thì đưa tên hàng hóa là NULL vào (có thể tìm kiếm gần đúng)
- Trả về danh sách hàng hóa thỏa mãn điều kiện*/
Create function TimKiemHangHoa (@mahh int, @tenhh nvarchar(30), @tenlh nvarchar(30))
returns table as
return (Select HH.*
		from HangHoa HH inner join LoaiHang LH on HH.MaLoaiHang = LH.MaLoaiHang
		where MaHangHoa = @mahh 
		or TenHangHoa like N'%' + @tenhh + N'%' 
		or TenLoaiHang like N'%' + @tenlh + N'%')