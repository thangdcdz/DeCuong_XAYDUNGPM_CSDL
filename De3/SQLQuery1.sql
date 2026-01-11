Create database De3
Go
Use De3
Go
Create table BangCap (
	MaBangCap int identity primary key,
	TenBangCap nvarchar(30) unique not null
)
Go
Create table NgoaiNgu (
	MaNgoaiNgu int identity primary key,
	TenNgoaiNgu nvarchar(30) unique not null
)
Go
Create table SinhVien (
	MaSinhVien int identity primary key,
	HoTen nvarchar(30) not null,
	DienThoai varchar(30) not null
)
Go
Create table NgoaiNguSinhVien (
	MaSinhVien int foreign key references SinhVien(MaSinhVien),
	MaNgoaiNgu int foreign key references NgoaiNgu(MaNgoaiNgu),
	MaBangCap int foreign key references BangCap(MaBangCap)
)
Go
--cau 2
Create view vChiTietNgoaiNguSinhVien as
Select NNSV.MaSinhVien, HoTen, TenNgoaiNgu, TenBangCap
from NgoaiNguSinhVien NNSV inner join SinhVien SV on NNSV.MaSinhVien = SV.MaSinhVien
inner join NgoaiNgu NN on NNSV.MaNgoaiNgu = NN.MaNgoaiNgu
inner join BangCap BC on NNSV.MaBangCap = BC.MaBangCap
Go
--Cau 3
Create procedure spThemNgoaiNguSinhVien (@masv int, @mann int, @mabc int) as
begin
	if not exists (Select * from SinhVien where MaSinhVien = @masv) return
	if not exists (Select * from NgoaiNgu where MaNgoaiNgu = @mann) return
	if not exists (Select * from BangCap where MaBangCap = @mabc) return
	Insert into NgoaiNguSinhVien values (@masv, @mann, @mabc)
end
Go
--Cau 4
Create function TimKiemSinhVien (@masv int, @hoten nvarchar(30), @dienthoai varchar(30))
returns table as
return (Select * from SinhVien where MaSinhVien = @masv	or HoTen like N'%' + @hoten + N'%' or DienThoai like N'%' + @dienthoai + N'%')
Go