--Cau 1
Create database De1
Go
Use De1
Go
Create table PhimDienAnh (
	MaPhimDienAnh int identity primary key,
	TenPhimDienAnh nvarchar(30) unique not null
)
Go
Create table DienVien (
	MaDienVien int identity primary key,
	HoTen nvarchar(30) not null,
	NgaySinh date check ((year(getdate()) - year(NgaySinh)) >= 18)
)
Go
Create table PhimDienAnhDienVien (
	MaDienVien int foreign key references DienVien(MaDienVien),
	MaPhimDienAnh int foreign key references PhimDienAnh(MaPhimDienAnh),
	ThuLao int check (ThuLao >= 0),
	GhiChu nvarchar(100),
	Primary key (MaDienVien, MaPhimDienAnh)
)
Go
 --Cau 2
 Create view vChiTietPhimDienAnhDienVien as
 Select PDADV.MaDienVien, HoTen, TenPhimDienAnh, ThuLao, GhiChu
 from PhimDienAnhDienVien PDADV inner join DienVien DV on PDADV.MaDienVien = DV.MaDienVien
 inner join PhimDienAnh PDA on PDADV.MaPhimDienAnh = PDA.MaPhimDienAnh
 Go
 --Cau 3
 Create procedure spThemPhimDienAnhDienVien (@madv int, @tenpda nvarchar(30), @thulao int, @ghichu nvarchar(100)) as
 begin
	Declare @mapda int
	if not exists (Select * from DienVien where MaDienVien = @madv) return
	if not exists (Select * from PhimDienAnh where TenPhimDienAnh = @tenpda) return
	if (@thulao < 0) return
	Select @mapda = MaPhimDienAnh from PhimDienAnh where TenPhimDienAnh = @tenpda
	if exists (Select * from PhimDienAnhDienVien where MaDienVien = @madv and MaPhimDienAnh = @mapda) return
	Insert into PhimDienAnhDienVien values (@madv, @mapda, @thulao, @ghichu)
 end
 Go
 --Cau 4
 Create function TimKiemPhimDienAnh (@mapda int, @tenpda nvarchar(30))
 returns table as
 return (Select * from PhimDienAnh where MaPhimDienAnh = @mapda or TenPhimDienAnh like N'%' + @tenpda + N'%')
 Go