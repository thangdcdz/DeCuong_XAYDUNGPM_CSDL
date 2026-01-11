Create database De2
Go
Use De2
Go
Create table NgoaiNgu (
	MaNgoaiNgu int identity primary key,
	TenNgoaiNgu nvarchar(30) unique not null
)
Go
Create table NhanVien (
	MaNhanVien int identity primary key,
	HoTen nvarchar(30) not null,
	NgaySinh date check ((year(getdate()) - year(NgaySinh)) >= 18)
)
Go
Create table NgoaiNguNhanVien (
	MaNhanVien int foreign key references NhanVien(MaNhanVien),
	MaNgoaiNgu int foreign key references NgoaiNgu(MaNgoaiNgu),
	GhiChu nvarchar(100)
)
Go
--Cau 2
Create view vChiTietNgoaiNguNhanVien as
Select NNNV.MaNhanVien, HoTen, TenNgoaiNgu, GhiChu
from NgoaiNguNhanVien NNNV inner join NhanVien NV on NNNV.MaNhanVien = NV.MaNhanVien
inner join NgoaiNgu NN on NNNV.MaNgoaiNgu = NN.MaNgoaiNgu
Go
--Cau 3
Create procedure spThemNgoaiNguNhanVien (@manv int, @tennn nvarchar(30), @ghichu nvarchar(100)) as
begin
	Declare @mann int
	if not exists (Select * from NhanVien where MaNhanVien = @manv) return
	if not exists (Select * from NgoaiNgu where TenNgoaiNgu = @tennn) return
	Select @mann = MaNgoaiNgu from NgoaiNgu where TenNgoaiNgu = @tennn
	if exists (Select * from NgoaiNguNhanVien where MaNhanVien = @manv and MaNgoaiNgu = @mann) return
	Insert into NgoaiNguNhanVien values (@manv, @mann, @ghichu)
end
Go
--Cau 4
Create function TimKiemNgoaiNgu (@mann int, @tennn nvarchar(30))
returns table as
return (Select * from NgoaiNgu where MaNgoaiNgu = @mann or TenNgoaiNgu like N'%' + @tennn + N'%')
Go