USE QL_TiemChung;
GO



INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive)
VALUES
('an.nv', '123456', 1),          -- NV0001 Nguyễn Văn An
('bich.tt', '123456', 1),        -- NV0002 Trần Thị Bích
('cuong.lv', '123456', 1),       -- NV0003 Lê Văn Cường
('dung.pt', '123456', 1),        -- NV0004 Phạm Thị Dung
('dong.hv', '123456', 1),        -- NV0005 Hoàng Văn Đông
('hanh.vt', '123456', 1),        -- NV0006 Võ Thị Hạnh
('hoa.dv', '123456', 1),         -- NV0007 Đặng Văn Hòa
('huong.nt', '123456', 1),       -- NV0008 Ngô Thị Hương
('khanh.bv', '123456', 1),       -- NV0009 Bùi Văn Khánh
('lan.dt', '123456', 1),         -- NV0010 Đỗ Thị Lan

('long.nv', '123456', 1),        -- NV0011 Nguyễn Văn Long
('mai.tt', '123456', 1),         -- NV0012 Trần Thị Mai
('manh.pv', '123456', 1),        -- NV0013 Phan Văn Mạnh
('minh.lt', '123456', 1),        -- NV0014 Lê Thị Minh
('nam.hv', '123456', 1),         -- NV0015 Hoàng Văn Nam
('ngoc.vt', '123456', 1),        -- NV0016 Vũ Thị Ngọc
('phat.dv', '123456', 1),        -- NV0017 Đinh Văn Phát
('phuong.nt', '123456', 1),      -- NV0018 Nguyễn Thị Phương
('quan.pv', '123456', 1),        -- NV0019 Phạm Văn Quân
('quynh.tt', '123456', 1),       -- NV0020 Trương Thị Quỳnh

('tram.db', '123456', 1),        -- NV0021 Đỗ Bảo Trâm
('quan.vv', '123456', 1),        -- NV0022 Võ Văn Quân
('lan.lt', '123456', 1),         -- NV0023 Lý Thị Lan
('tu.tt', '123456', 1),          -- NV0024 Trần Thanh Tú
('dung.hm', '123456', 1),        -- NV0025 Hoàng Mỹ Dung
('thinh.dq', '123456', 1),       -- NV0026 Đinh Quốc Thịnh
('hieu.nn', '123456', 1),        -- NV0027 Nguyễn Ngọc Hiếu
('phuc.th', '123456', 1),        -- NV0028 Trương Hồng Phúc
('linh.nt', '123456', 1),        -- NV0029 Nguyễn Thuỳ Linh
('vu.ph', '123456', 1),          -- NV0030 Phạm Hoàng Vũ

('quynh.ntq', '123456', 1),      -- NV0031 Ngô Thị Quỳnh
('tam.lm', '123456', 1),         -- NV0032 Lương Minh Tâm
('ngoc.tb', '123456', 1),        -- NV0033 Tạ Thị Bích Ngọc
('khoi.pv', '123456', 1),        -- NV0034 Phan Văn Khôi
('mai.th', '123456', 1),         -- NV0035 Trần Hồng Mai
('thanh.bv', '123456', 1),       -- NV0036 Bùi Văn Thành
('bao.ln', '123456', 1),         -- NV0037 Lê Ngọc Bảo
('huong.ht', '123456', 1),       -- NV0038 Huỳnh Thị Hương
('phu.dv', '123456', 1),         -- NV0039 Đỗ Văn Phú
('an.nk', '123456', 1),          -- NV0040 Nguyễn Khánh An

('thanh.vt', '123456', 1),       -- NV0041 Vũ Thị Thanh
('duc.nm', '123456', 1),         -- NV0042 Nguyễn Minh Đức
('tai.hv', '123456', 1),         -- NV0043 Hồ Văn Tài
('thuy.pt', '123456', 1),        -- NV0044 Phạm Thị Thuỷ
('viet.tq', '123456', 1),        -- NV0045 Trần Quốc Việt
('son.lh', '123456', 1),         -- NV0046 Lê Hồng Sơn
('cuc.nt', '123456', 1),         -- NV0047 Nguyễn Thị Cúc
('thang.vv', '123456', 1),       -- NV0048 Võ Văn Thắng
('hong.nt', '123456', 1),        -- NV0049 Nguyễn Thị Hồng
('lam.pv', '123456', 1),         -- NV0050 Phan Văn Lâm

('hatracngon', '123456', 1),  -- NV051
('lamvinhhai', '123456', 1),   -- NV052
('phamngocvananh', '123456', 1), -- NV053
('lequanbao', '123456', 1),    -- NV054
('dinhdoquynhnhu', '123456', 1), -- NV055
('phamxuanmanh', '123456', 1), -- NV056
('phamngocquynh', '123456', 1), -- NV057
('nguyenminhtam', '123456', 1),   -- NV058
('nguyenngochan', '123456', 1),   -- NV059
('nguyenminhquoc', '123456', 1),  -- NV060

('nguyenphinhung', '123456', 1),  -- NV061
('nguyenminhha', '123456', 1),    -- NV062
('nguyenngocchau', '123456', 1),  -- NV063
('nguyenminhhoang', '123456', 1);  -- NV064

INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive)
VALUES
(N'nguyet.lta', N'123456', 1), -- 115 (NV065 - KSL CS1)
(N'quan.tm', N'123456', 1),   -- 116 (NV066 - Tiem CS1)
(N'thao.ht', N'123456', 1),   -- 117 (NV067 - KSL CS2)
(N'trung.dq', N'123456', 1),  -- 118 (NV068 - Tiem CS2)
(N'anh.bp', N'123456', 1),    -- 119 (NV069 - KSL CS3)
(N'thang.vd', N'123456', 1),  -- 120 (NV070 - Tiem CS3)
(N'huong.mtl', N'123456', 1), -- 121 (NV071 - KSL CS4)
(N'tuan.pa', N'123456', 1),   -- 122 (NV072 - Tiem CS4)
(N'diep.tn', N'123456', 1),   -- 123 (NV073 - KSL CS5)
(N'hieu.tm', N'123456', 1),   -- 124 (NV074 - Tiem CS5)
(N'trang.nk', N'123456', 1),  -- 125 (NV075 - KSL CS6)
(N'kiet.ht', N'123456', 1),   -- 126 (NV076 - Tiem CS6)
(N'my.vh', N'123456', 1),     -- 127 (NV077 - KSL CS7)
(N'vinh.lt', N'123456', 1),   -- 128 (NV078 - Tiem CS7)
(N'linh.dm', N'123456', 1),   -- 129 (NV079 - KSL CS8)
(N'bao.ng', N'123456', 1),    -- 130 (NV080 - Tiem CS8)
(N'hang.lt', N'123456', 1),   -- 131 (NV081 - KSL CS9)
(N'quang.td', N'123456', 1),  -- 132 (NV082 - Tiem CS9)
(N'anh.cd', N'123456', 1),    -- 133 (NV083 - KSL CS10)
(N'long.th', N'123456', 1),   -- 134 (NV084 - Tiem CS10)
(N'ngoc.hb', N'123456', 1),   -- 135 (NV085 - KSL CS11)
(N'khoi.dm', N'123456', 1);   -- 136 (NV086 - Tiem CS11)
GO

-- KHÁCH HÀNG (Username = SDT)
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive)
VALUES
('0908000001', '123456', 1),      -- Nguyễn Văn Hùng
('0908000002', '123456', 1),      -- Trần Thị Lan
('0908000003', '123456', 1),      -- Lê Văn Minh
('0908000004', '123456', 1),      -- Phạm Thị Hoa
('0908000005', '123456', 1),      -- Hoàng Văn Tuấn
('0908000006', '123456', 1),      -- Võ Thị Hạnh
('0908000007', '123456', 1),      -- Đặng Văn Long
('0908000008', '123456', 1),      -- Ngô Thị Mai
('0908000009', '123456', 1),      -- Bùi Văn Khánh
('0908000010', '123456', 1),      -- Đỗ Thị Yến

('0908000011', '123456', 1),      -- Nguyễn Thị Hương
('0908000012', '123456', 1),      -- Trần Văn Nam
('0908000013', '123456', 1),      -- Lê Thị Thu
('0908000014', '123456', 1),      -- Phạm Văn Hoàng
('0908000015', '123456', 1),      -- Hoàng Thị Mai
('0908000016', '123456', 1),      -- Vũ Văn Dũng
('0908000017', '123456', 1),      -- Đinh Thị Hòa
('0908000018', '123456', 1),      -- Nguyễn Văn Lâm
('0908000019', '123456', 1),      -- Trần Thị Ngọc
('0908000020', '123456', 1),      -- Lê Văn Thành

('0915789456', '123456', 1),      -- Đoàn Minh Phúc
('0902349876', '123456', 1),      -- Lê Hải Yến
('0984563217', '123456', 1),      -- Trần Nhật Nam
('0932145896', '123456', 1),      -- Nguyễn Thị Mỹ Duyên
('0916325478', '123456', 1),      -- Phạm Văn Khánh
('0978456321', '123456', 1),      -- Hoàng Lan Chi
('0931458796', '123456', 1),      -- Nguyễn Quang Huy
('0907856321', '123456', 1),      -- Lý Thị Bảo Ngọc
('0917458963', '123456', 1),      -- Phan Hoàng Long
('0932147856', '123456', 1),      -- Vũ Thu Trang

('0987456321', '123456', 1),      -- Nguyễn Hữu Toàn
('0978562143', '123456', 1),      -- Trịnh Mai Phương
('0912348756', '123456', 1),      -- Tạ Văn Cường
('0907854213', '123456', 1),      -- Nguyễn Kim Oanh
('0914789562', '123456', 1),      -- Đỗ Quang Minh
('0932654789', '123456', 1),      -- Lưu Thanh Hà
('0907896541', '123456', 1),      -- Ngô Văn An
('0978456213', '123456', 1),      -- Trần Thị Thu Hằng
('0912354789', '123456', 1),      -- Nguyễn Đức Mạnh
('0932145879', '123456', 1),      -- Phạm Thị Hòa

('0914785963', '123456', 1),      -- Nguyễn Văn Thắng
('0901452369', '123456', 1),      -- Trần Ngọc Ánh
('0987451236', '123456', 1),      -- Lê Minh Quân
('0932147852', '123456', 1),      -- Nguyễn Thanh Mai
('0912564789', '123456', 1),      -- Phan Văn Đức
('0903248756', '123456', 1),      -- Hồ Thị Yến Nhi
('0978563214', '123456', 1),      -- Nguyễn Văn Hải
('0914785632', '123456', 1),      -- Đinh Thị Thảo
('0902147856', '123456', 1),      -- Võ Quang Khải
('0987456325', '123456', 1);      -- Lê Mỹ Linh

-- KHÁCH HÀNG (Username = SDT)
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive)
VALUES
('0383156689', '1', 1),      -- Lê Quân Bảo
('0976865715', '1', 1),      -- Đinh Đỗ Quỳnh Như
('0978610519', '1', 1);      -- Lại Phước Thịnh





-- ===========================================================================================================================
---------------------------------------------------- THÔNG TIN KHÁCH HÀNG ----------------------------------------------------
-- ===========================================================================================================================
INSERT INTO NGUOIGIAMHO (MaNGH, HoTen, NgaySinh, GioiTinh, SDT, DiaChi, MoiQuanHe)
VALUES
('GH001', N'Nguyễn Văn Hùng', '1980-03-15', N'Nam', '0909123456', N'Quận 1, TP.HCM', N'Cha'),
('GH002', N'Trần Thị Lan', '1982-07-22', N'Nữ', '0912345678', N'Hà Đông, Hà Nội', N'Mẹ'),
('GH003', N'Lê Văn Dũng', '1979-11-10', N'Nam', '0987654321', N'Hải Châu, Đà Nẵng', N'Cha'),
('GH004', N'Phạm Thị Hạnh', '1983-05-18', N'Nữ', '0908765432', N'Ngô Quyền, Hải Phòng', N'Mẹ'),
('GH005', N'Hoàng Văn Nam', '1981-01-30', N'Nam', '0910987654', N'Bình Thủy, Cần Thơ', N'Cha'),
('GH006', N'Võ Thị Mai', '1985-02-14', N'Nữ', '0909876543', N'TP. Vinh, Nghệ An', N'Mẹ'),
('GH007', N'Đặng Văn Hùng', '1980-12-05', N'Nam', '0912340987', N'Thủ Dầu Một, Bình Dương', N'Cha'),
('GH008', N'Ngô Thị Bích', '1982-06-20', N'Nữ', '0901234567', N'TP. Nha Trang, Khánh Hòa', N'Mẹ'),
('GH009', N'Bùi Văn Quang', '1981-09-15', N'Nam', '0913456789', N'TP. Huế, Thừa Thiên Huế', N'Cha'),
('GH010', N'Đỗ Thị Lan', '1984-04-25', N'Nữ', '0902345678', N'TP. Biên Hòa, Đồng Nai', N'Mẹ'),
('GH011', N'Phan Văn Tuấn', '1978-05-12', N'Nam', '0903456789', N'Quận 3, TP.HCM', N'Cha'),
('GH012', N'Nguyễn Thị Hồng', '1980-09-20', N'Nữ', '0914567890', N'Hà Đông, Hà Nội', N'Mẹ'),
('GH013', N'Lê Thị Kim', '1983-11-05', N'Nữ', '0905678901', N'Hải Châu, Đà Nẵng', N'Mẹ'),
('GH014', N'Đinh Văn Phúc', '1979-07-30', N'Nam', '0916789012', N'Ngô Quyền, Hải Phòng', N'Cha'),
('GH015', N'Hoàng Thị Lan', '1982-03-18', N'Nữ', '0907890123', N'Bình Thủy, Cần Thơ', N'Mẹ');




-- ================== NGƯỜI LỚN ==================
INSERT INTO KHACHHANG (MaKH, HoTen, NgaySinh, GioiTinh, CCCD, SDT, Email, DiaChi, MaTK, MaNGH)
VALUES
-- NGƯỜI LỚN
('KH0001', N'Nguyễn Văn Hùng', '1985-03-12', N'Nam', '012345678901', '0908000001', 'hung.nguyen@vnvc.vn', N'Quận 1, TP.HCM', 87, null),
('KH0002', N'Trần Thị Lan', '1990-07-22', N'Nữ', '012345678902', '0908000002', 'lan.tran@vnvc.vn', N'Quận Hai Bà Trưng, Hà Nội', 88, null),
('KH0003', N'Lê Văn Minh', '1982-11-10', N'Nam', '012345678903', '0908000003', 'minh.le@vnvc.vn', N'Hải Châu, Đà Nẵng', 89, null),
('KH0004', N'Phạm Thị Hoa', '1995-05-09', N'Nữ', '012345678904', '0908000004', 'hoa.pham@vnvc.vn', N'Bình Thủy, Cần Thơ', 90, null),
('KH0005', N'Hoàng Văn Tuấn', '1989-09-15', N'Nam', '012345678905', '0908000005', 'tuan.hoang@vnvc.vn', N'Ngô Quyền, Hải Phòng', 91, null),
('KH0006', N'Võ Thị Hạnh', '1987-12-01', N'Nữ', '012345678906', '0908000006', 'hanh.vo@vnvc.vn', N'TP. Vinh, Nghệ An', 92, null),
('KH0007', N'Đặng Văn Long', '1984-04-18', N'Nam', '012345678907', '0908000007', 'long.dang@vnvc.vn', N'Thủ Dầu Một, Bình Dương', 93, null),
('KH0008', N'Ngô Thị Mai', '1991-06-25', N'Nữ', '012345678908', '0908000008', 'mai.ngo@vnvc.vn', N'TP. Nha Trang, Khánh Hòa', 94, null),
('KH0009', N'Bùi Văn Khánh', '1986-08-30', N'Nam', '012345678909', '0908000009', 'khanh.bui@vnvc.vn', N'TP. Huế, Thừa Thiên Huế', 95, null),
('KH0010', N'Đỗ Thị Yến', '1993-01-19', N'Nữ', '012345678910', '0908000010', 'yen.do@vnvc.vn', N'TP. Biên Hòa, Đồng Nai', 96, null),

('KH0011', N'Nguyễn Thị Hương', '1988-06-14', N'Nữ', '012345678911', '0908000011', 'huong.nguyen@vnvc.vn', N'Nam Từ Liêm, Hà Nội', 97, null),
('KH0012', N'Trần Văn Nam', '1981-02-21', N'Nam', '012345678912', '0908000012', 'nam.tran@vnvc.vn', N'Quận 3, TP.HCM', 98, null),
('KH0013', N'Lê Thị Thu', '1996-08-09', N'Nữ', '012345678913', '0908000013', 'thu.le@vnvc.vn', N'Quận 7, TP.HCM', 99, null),
('KH0014', N'Phạm Văn Hoàng', '1983-04-27', N'Nam', '012345678914', '0908000014', 'hoang.pham@vnvc.vn', N'Hồng Bàng, Hải Phòng', 100, null),
('KH0015', N'Hoàng Thị Mai', '1989-10-13', N'Nữ', '012345678915', '0908000015', 'mai.hoang@vnvc.vn', N'Thanh Khê, Đà Nẵng', 101, null),
('KH0016', N'Vũ Văn Dũng', '1986-07-19', N'Nam', '012345678916', '0908000016', 'dung.vu@vnvc.vn', N'Thủ Đức, TP.HCM', 102, null),
('KH0017', N'Đinh Thị Hòa', '1992-03-05', N'Nữ', '012345678917', '0908000017', 'hoa.dinh@vnvc.vn', N'Hồng Bàng, Hải Phòng', 103, null),
('KH0018', N'Nguyễn Văn Lâm', '1987-09-11', N'Nam', '012345678918', '0908000018', 'lam.nguyen@vnvc.vn', N'Cẩm Lệ, Đà Nẵng', 104, null),
('KH0019', N'Trần Thị Ngọc', '1994-05-24', N'Nữ', '012345678919', '0908000019', 'ngoc.tran@vnvc.vn', N'Cầu Giấy, Hà Nội', 105, null),
('KH0020', N'Lê Văn Thành', '1985-12-30', N'Nam', '012345678920', '0908000020', 'thanh.le@vnvc.vn', N'Huế', 106, null),

('KH0021', N'Đoàn Minh Phúc', '1985-11-20', N'Nam', '026985001234', '0915789456', 'minhphuc.doan@example.com', N'25 Lê Lợi, Hà Nội', 107, NULL),
('KH0022', N'Lê Hải Yến', '1991-04-10', N'Nữ', '034896752134', '0902349876', 'haiyen.le@example.com', N'88 Nguyễn Văn Cừ, Bắc Ninh', 108, NULL),
('KH0023', N'Trần Nhật Nam', '1978-07-05', N'Nam', '021548963215', '0984563217', 'nhatnam.tran@example.com', N'15 Lạch Tray, Hải Phòng', 109, NULL),
('KH0024', N'Nguyễn Thị Mỹ Duyên', '1989-12-12', N'Nữ', '025489631254', '0932145896', 'myduyen.nguyen@example.com', N'42 Trần Quang Diệu, Hà Nội', 110, NULL),
('KH0025', N'Phạm Văn Khánh', '1993-09-14', N'Nam', '028945632541', '0916325478', 'vankhanh.pham@example.com', N'19 Hùng Vương, Đà Nẵng', 111, NULL),
('KH0026', N'Hoàng Lan Chi', '1986-06-18', N'Nữ', '037894562315', '0978456321', 'lanchi.hoang@example.com', N'67 Nguyễn Chí Thanh, Hà Nội', 112, NULL),
('KH0027', N'Nguyễn Quang Huy', '1990-02-27', N'Nam', '022145896321', '0931458796', 'quanghuy.nguyen@example.com', N'8 Đường 30/4, Cần Thơ', 113, NULL),
('KH0028', N'Lý Thị Bảo Ngọc', '1992-05-22', N'Nữ', '029875463215', '0907856321', 'baongoc.ly@example.com', N'33 Võ Thị Sáu, TP.HCM', 114, NULL),
('KH0029', N'Phan Hoàng Long', '1981-03-03', N'Nam', '027894562317', '0917458963', 'hoanglong.phan@example.com', N'12 Phan Bội Châu, Đà Nẵng', 115, NULL),
('KH0030', N'Vũ Thu Trang', '1995-08-28', N'Nữ', '024785693214', '0932147856', 'thutrang.vu@example.com', N'55 Nguyễn Du, Hà Nội', 116, NULL),

('KH0031', N'Nguyễn Hữu Toàn', '1979-01-10', N'Nam', '023654987521', '0987456321', 'huutoan.nguyen@example.com', N'9 Phạm Văn Đồng, TP.HCM', 117, NULL),
('KH0032', N'Trịnh Mai Phương', '1987-10-17', N'Nữ', '035214789652', '0978562143', 'maiphuong.trinh@example.com', N'21 Nguyễn Trãi, Hà Nội', 118, NULL),
('KH0033', N'Tạ Văn Cường', '1984-04-21', N'Nam', '038965214785', '0912348756', 'vancuong.ta@example.com', N'18 Lê Lợi, Thanh Hóa', 119, NULL),
('KH0034', N'Nguyễn Kim Oanh', '1991-09-19', N'Nữ', '022154789632', '0907854213', 'kimoanh.nguyen@example.com', N'70 Cách Mạng Tháng 8, TP.HCM', 120, NULL),
('KH0035', N'Đỗ Quang Minh', '1983-06-25', N'Nam', '021478965321', '0914789562', 'quangminh.do@example.com', N'32 Hoàng Hoa Thám, Hà Nội', 121, NULL),
('KH0036', N'Lưu Thanh Hà', '1988-07-07', N'Nữ', '026321547896', '0932654789', 'thanhha.luu@example.com', N'11 Ngô Quyền, Hải Phòng', 122, NULL),
('KH0037', N'Ngô Văn An', '1990-05-05', N'Nam', '024789632154', '0907896541', 'vann.an@example.com', N'23 Nguyễn Văn Linh, Đà Nẵng', 123, NULL),
('KH0038', N'Trần Thị Thu Hằng', '1992-11-15', N'Nữ', '027896321547', '0978456213', 'thuhang.tran@example.com', N'101 Hai Bà Trưng, Hà Nội', 124, NULL),
('KH0039', N'Nguyễn Đức Mạnh', '1985-12-30', N'Nam', '025478963215', '0912354789', 'ducmanh.nguyen@example.com', N'14 Điện Biên Phủ, TP.HCM', 125, NULL),
('KH0040', N'Phạm Thị Hòa', '1989-03-08', N'Nữ', '021547896325', '0932145879', 'thihoa.pham@example.com', N'7 Nguyễn Huệ, Huế', 126, NULL),

('KH0041', N'Nguyễn Văn Thắng', '1986-09-12', N'Nam', '023654789521', '0914785963', 'vanthang.nguyen@example.com', N'5 Hoàng Văn Thụ, Hà Nội', 127, NULL),
('KH0042', N'Trần Ngọc Ánh', '1993-01-29', N'Nữ', '029875641325', '0901452369', 'ngocanh.tran@example.com', N'77 Bạch Đằng, Đà Nẵng', 128, NULL),
('KH0043', N'Lê Minh Quân', '1980-02-02', N'Nam', '028974563215', '0987451236', 'minhquan.le@example.com', N'28 Trần Hưng Đạo, TP.HCM', 129, NULL),
('KH0044', N'Nguyễn Thanh Mai', '1987-08-18', N'Nữ', '025478963214', '0932147852', 'thanhmai.nguyen@example.com', N'44 Nguyễn Khuyến, Hà Nội', 130, NULL),
('KH0045', N'Phan Văn Đức', '1982-05-09', N'Nam', '026325478965', '0912564789', 'vanduc.phan@example.com', N'35 Nguyễn Thị Minh Khai, Huế', 131, NULL),
('KH0046', N'Hồ Thị Yến Nhi', '1994-04-14', N'Nữ', '037854621354', '0903248756', 'yennhi.ho@example.com', N'10 Bùi Thị Xuân, Đà Nẵng', 132, NULL),
('KH0047', N'Nguyễn Văn Hải', '1983-03-30', N'Nam', '021478563219', '0978563214', 'vanhai.nguyen@example.com', N'60 Lý Thường Kiệt, Hà Nội', 133, NULL),
('KH0048', N'Đinh Thị Thảo', '1988-10-22', N'Nữ', '024789653214', '0914785632', 'thithao.dinh@example.com', N'17 Trần Cao Vân, TP.HCM', 134, NULL),
('KH0049', N'Võ Quang Khải', '1981-06-06', N'Nam', '023698745123', '0902147856', 'quangkhai.vo@example.com', N'19 Nguyễn Công Trứ, Đà Nẵng', 135, NULL),
('KH0050', N'Lê Mỹ Linh', '1990-12-19', N'Nữ', '022541236985', '0987456325', 'mylinh.le@example.com', N'82 Nguyễn Trường Tộ, Hà Nội', 136, NULL),

-- 20 TRẺ EM
('KH0051', N'Nguyễn Anh Tuấn', '2015-04-10', N'Nam', NULL, NULL, NULL, N'Quận 1, TP.HCM', NULL, 'GH001'),
('KH0052', N'Trần Ngọc Bích', '2017-08-22', N'Nữ', NULL, NULL, NULL, N'Hà Đông, Hà Nội', NULL, 'GH002'),
('KH0053', N'Lê Đức Huy', '2014-12-30', N'Nam', NULL, NULL, NULL, N'Hải Châu, Đà Nẵng', NULL, 'GH003'),
('KH0054', N'Phạm Thảo Nhi', '2016-03-05', N'Nữ', NULL, NULL, NULL, N'Ngô Quyền, Hải Phòng', NULL, 'GH004'),
('KH0055', N'Hoàng Gia Bảo', '2013-11-15', N'Nam', NULL, NULL, NULL, N'Bình Thủy, Cần Thơ', NULL, 'GH005'),
('KH0056', N'Võ Minh Quân', '2018-01-25', N'Nam', NULL, NULL, NULL, N'TP. Vinh, Nghệ An', NULL, 'GH006'),
('KH0057', N'Đặng Khánh Linh', '2019-09-07', N'Nữ', NULL, NULL, NULL, N'Thủ Dầu Một, Bình Dương', NULL, 'GH007'),
('KH0058', N'Ngô Hoài Nam', '2014-02-18', N'Nam', NULL, NULL, NULL, N'TP. Nha Trang, Khánh Hòa', NULL, 'GH008'),
('KH0059', N'Bùi Thanh Thảo', '2016-10-21', N'Nữ', NULL, NULL, NULL, N'TP. Huế, Thừa Thiên Huế', NULL, 'GH009'),
('KH0060', N'Đỗ Minh Anh', '2012-07-14', N'Nam', NULL, NULL, NULL, N'TP. Biên Hòa, Đồng Nai', NULL, 'GH010'),

('KH0061', N'Nguyễn Phương Thảo', '2015-06-02', N'Nữ', NULL, NULL, NULL, N'Quận 5, TP.HCM', NULL, 'GH011'),
('KH0062', N'Trần Hoàng Nam', '2013-11-09', N'Nam', NULL, NULL, NULL, N'Nam Từ Liêm, Hà Nội', NULL, 'GH011'),
('KH0063', N'Lê Khánh Vy', '2017-02-25', N'Nữ', NULL, NULL, NULL, N'Hải Châu, Đà Nẵng', NULL, 'GH012'),
('KH0064', N'Phạm Anh Dũng', '2014-08-19', N'Nam', NULL, NULL, NULL, N'Ngô Quyền, Hải Phòng', NULL, 'GH012'),
('KH0065', N'Hoàng Bảo Ngọc', '2016-12-28', N'Nữ', NULL, NULL, NULL, N'Bình Thủy, Cần Thơ', NULL, 'GH013'),
('KH0066', N'Võ Hữu Tài', '2015-10-10', N'Nam', NULL, NULL, NULL, N'TP. Vinh, Nghệ An', NULL, 'GH013'),
('KH0067', N'Đặng Ngọc Hân', '2018-04-23', N'Nữ', NULL, NULL, NULL, N'Thủ Dầu Một, Bình Dương', NULL, 'GH014'),
('KH0068', N'Ngô Minh Đức', '2013-01-07', N'Nam', NULL, NULL, NULL, N'TP. Nha Trang, Khánh Hòa', NULL, 'GH014'),
('KH0069', N'Bùi Hồng Anh', '2017-09-17', N'Nữ', NULL, NULL, NULL, N'TP. Huế, Thừa Thiên Huế', NULL, 'GH015'),
('KH0070', N'Đỗ Quốc Khánh', '2014-05-12', N'Nam', NULL, NULL, NULL, N'TP. Biên Hòa, Đồng Nai', NULL, 'GH015'),

('KH0071', N'Lê Quân Bảo', '2004-03-04', N'Nam', NULL, '0383156689', 'baocenzo@gmail.com', N'TP. Huế, Thừa Thiên Huế', 137, NULL),
('KH0072', N'Đinh Đỗ Quỳnh Như', '2004-09-01', N'Nữ', NULL, '0976865715', 'dinhdoquynhnhuss@gmail.com', N'TP. Biên Hòa, Đồng Nai', 138, NULL),
('KH0073', N'Lại Phước Thịnh', '2004-09-01', N'Nam', NULL, '0978610519', 'laiphuocthinh.bp@gmail.com', N'TP. Biên Hòa, Đồng Nai', 139, NULL);



INSERT INTO DANHMUC_TIENSU_YTE VALUES 
	('TSYT001',N'Đã tiêm vaccine COVID-19 trước đó'),
	('TSYT002',N'Đã bị COVID-19 trong 6 tháng'),
	('TSYT003',N'Đang mắc bệnh cấp tính'),
	('TSYT004',N'Có phẫu thuật không'),
	('TSYT005',N'Tuổi phẫu thuật (<13 hoặc ≥13)'),
	('TSYT006',N'Phân vệ độ 3 trên nền bệnh lý'),
	('TSYT007',N'Suy giảm miễn dịch'),
	('TSYT008',N'Tổn thương gan/thận giai đoạn điều trị'),
	('TSYT009',N'Dùng thuốc ức chế miễn dịch'),
	('TSYT010',N'Rối loạn đông máu/cầm máu'),
	('TSYT011',N'Rối loạn tri giác/rối loạn hành vi'),
	('TSYT012', N'Tiền sử tăng huyết áp'),
	('TSYT013', N'Tiền sử bệnh tim bẩm sinh'),
	('TSYT014', N'Tiền sử bệnh mạch vành'),
	('TSYT015', N'Suy tim mạn tính'),
	('TSYT016', N'Rối loạn nhịp tim'),
	('TSYT017', N'Tiền sử đột quỵ não'),
	('TSYT018', N'Tiền sử thiếu máu não thoáng qua'),
	('TSYT019', N'Đang điều trị bệnh phổi tắc nghẽn mạn tính (COPD)'),
	('TSYT020', N'Hen phế quản'),
	('TSYT021', N'Lao phổi đã điều trị'),
	('TSYT022', N'Lao phổi đang điều trị'),
	('TSYT023', N'Viêm phổi tái diễn'),
	('TSYT024', N'Tiền sử lao hạch'),
	('TSYT025', N'Xơ gan'),
	('TSYT026', N'Viêm gan B mạn tính'),
	('TSYT027', N'Viêm gan C mạn tính'),
	('TSYT028', N'Sỏi mật'),
	('TSYT029', N'Sỏi thận'),
	('TSYT030', N'Suy thận mạn'),
	('TSYT031', N'Hội chứng thận hư'),
	('TSYT032', N'Tiểu đường type 1'),
	('TSYT033', N'Tiểu đường type 2'),
	('TSYT034', N'Rối loạn mỡ máu'),
	('TSYT035', N'Béo phì độ 2 trở lên'),
	('TSYT036', N'Suy dinh dưỡng'),
	('TSYT037', N'Tiền sử viêm loét dạ dày - tá tràng'),
	('TSYT038', N'Viêm đại tràng mạn tính'),
	('TSYT039', N'Hội chứng ruột kích thích'),
	('TSYT040', N'Bệnh Crohn'),
	('TSYT041', N'Tiền sử viêm tụy cấp'),
	('TSYT042', N'Viêm tụy mạn'),
	('TSYT043', N'Tiền sử động kinh'),
	('TSYT044', N'Parkinson'),
	('TSYT045', N'Alzheimer'),
	('TSYT046', N'Tiền sử bệnh thần kinh ngoại biên'),
	('TSYT047', N'Rối loạn lo âu'),
	('TSYT048', N'Trầm cảm'),
	('TSYT049', N'Rối loạn lưỡng cực'),
	('TSYT050', N'Tiền sử dị ứng thuốc'),
	('TSYT051', N'Tiền sử dị ứng thức ăn'),
	('TSYT052', N'Tiền sử dị ứng nọc côn trùng'),
	('TSYT053', N'Phản ứng phản vệ trước đó'),
	('TSYT054', N'Tiền sử ung thư'),
	('TSYT055', N'Tiền sử hóa trị ung thư'),
	('TSYT056', N'Tiền sử xạ trị'),
	('TSYT057', N'Tiền sử cấy ghép tạng'),
	('TSYT058', N'Ghép tủy xương'),
	('TSYT059', N'Phụ nữ đang mang thai'),
	('TSYT060', N'Phụ nữ đang cho con bú'),
	('TSYT061', N'Tiền sử sảy thai nhiều lần'),
	('TSYT062', N'Cận thị nặng'),
	('TSYT063', N'Glôcôm (tăng nhãn áp)'),
	('TSYT064', N'Thóai hóa điểm vàng'),
	('TSYT065', N'Đục thủy tinh thể'),
	('TSYT066', N'Điếc bẩm sinh'),
	('TSYT067', N'Suy giảm thính lực do tuổi già'),
	('TSYT068', N'Viêm xoang mạn tính'),
	('TSYT069', N'Viêm mũi dị ứng'),
	('TSYT070', N'Viêm amidan tái phát'),
	('TSYT071', N'Polyp mũi'),
	('TSYT072', N'Viêm da cơ địa'),
	('TSYT073', N'Vảy nến'),
	('TSYT074', N'Lupus ban đỏ hệ thống'),
	('TSYT075', N'Viêm khớp dạng thấp'),
	('TSYT076', N'Thoái hóa khớp gối'),
	('TSYT077', N'Thoát vị đĩa đệm'),
	('TSYT078', N'Loãng xương'),
	('TSYT079', N'Gout'),
	('TSYT080', N'Chấn thương sọ não đã phẫu thuật'),
	('TSYT081', N'Chấn thương cột sống'),
	('TSYT082', N'Chấn thương chi'),
	('TSYT083', N'Mất chi (cụt chi)'),
	('TSYT084', N'Tiền sử phẫu thuật tim'),
	('TSYT085', N'Tiền sử phẫu thuật não'),
	('TSYT086', N'Tiền sử phẫu thuật tiêu hóa'),
	('TSYT087', N'Tiền sử phẫu thuật tiết niệu'),
	('TSYT088', N'Tiền sử phẫu thuật sản phụ khoa'),
	('TSYT089', N'Tiền sử ghép giác mạc'),
	('TSYT090', N'Tiền sử ghép da'),
	('TSYT091', N'Tiền sử truyền máu'),
	('TSYT092', N'Tiền sử phản ứng sau truyền máu'),
	('TSYT093', N'Thiếu máu bẩm sinh Thalassemia'),
	('TSYT094', N'Bệnh máu khó đông Hemophilia'),
	('TSYT095', N'Bệnh bạch cầu'),
	('TSYT096', N'Bệnh đa u tủy xương'),
	('TSYT097', N'Tiền sử bệnh lý tuyến giáp'),
	('TSYT098', N'Suy giáp'),
	('TSYT099', N'Cường giáp'),
	('TSYT100', N'U tuyến yên'),
	('TSYT101', N'U não lành tính'),
	('TSYT102', N'U ác tính di căn'),
	('TSYT103', N'Tiền sử viêm khớp nhiễm khuẩn'),
	('TSYT104', N'Tiền sử viêm màng não'),
	('TSYT105', N'Tiền sử viêm cơ tim'),
	('TSYT106', N'Hội chứng Down'),
	('TSYT107', N'Hội chứng Turner'),
	('TSYT108', N'Hội chứng Klinefelter'),
	('TSYT109', N'Bệnh lý tự miễn khác'),
	('TSYT110', N'Lao màng não đã điều trị'),
	('TSYT111', N'Bệnh nghề nghiệp liên quan hóa chất');


INSERT INTO TIENSU_YTE_BENHNHAN (MaTSYT, MaKH)
VALUES
-- KH0001 - Nguyễn Văn Hùng: có 3 tiền sử
('TSYT012', 'KH0001'), -- Tăng huyết áp
('TSYT033', 'KH0001'), -- Tiểu đường type 2
('TSYT034', 'KH0001'), -- Rối loạn mỡ máu

-- KH0002 - Trần Thị Lan: có 2 tiền sử
('TSYT025', 'KH0002'), -- Xơ gan
('TSYT026', 'KH0002'), -- Viêm gan B mạn tính

-- KH0003 - Lê Văn Minh: có 4 tiền sử
('TSYT017', 'KH0003'), -- Đột quỵ não
('TSYT012', 'KH0003'), -- Tăng huyết áp
('TSYT016', 'KH0003'), -- Rối loạn nhịp tim
('TSYT020', 'KH0003'), -- Hen phế quản

-- KH0004 - Phạm Thị Hoa: không có tiền sử

-- KH0005 - Hoàng Văn Tuấn: có 2 tiền sử
('TSYT039', 'KH0005'), -- Hội chứng ruột kích thích
('TSYT037', 'KH0005'), -- Viêm loét dạ dày

-- KH0006 - Võ Thị Hạnh: có 5 tiền sử
('TSYT032', 'KH0006'), -- Tiểu đường type 1
('TSYT043', 'KH0006'), -- Động kinh
('TSYT047', 'KH0006'), -- Rối loạn lo âu
('TSYT048', 'KH0006'), -- Trầm cảm
('TSYT050', 'KH0006'), -- Dị ứng thuốc

-- KH0007 - Đặng Văn Long: có 1 tiền sử
('TSYT079', 'KH0007'), -- Gout

-- KH0008 - Ngô Thị Mai: có 3 tiền sử
('TSYT059', 'KH0008'), -- Mang thai
('TSYT072', 'KH0008'), -- Viêm da cơ địa
('TSYT051', 'KH0008'), -- Dị ứng thức ăn

-- KH0009 - Bùi Văn Khánh: có 4 tiền sử
('TSYT019', 'KH0009'), -- COPD
('TSYT021', 'KH0009'), -- Lao phổi đã điều trị
('TSYT031', 'KH0009'), -- Hội chứng thận hư
('TSYT034', 'KH0009'), -- Rối loạn mỡ máu

-- KH0010 - Đỗ Thị Yến: có 2 tiền sử
('TSYT060', 'KH0010'), -- Đang cho con bú
('TSYT076', 'KH0010'), -- Thoái hóa khớp gối

-- KH0011 - Nguyễn Thị Hương: 3 tiền sử
('TSYT012', 'KH0011'), -- Tăng huyết áp
('TSYT033', 'KH0011'), -- Tiểu đường type 2
('TSYT072', 'KH0011'), -- Viêm da cơ địa

-- KH0012 - Trần Văn Nam: 4 tiền sử
('TSYT017', 'KH0012'), -- Đột quỵ não
('TSYT016', 'KH0012'), -- Rối loạn nhịp tim
('TSYT034', 'KH0012'), -- Rối loạn mỡ máu
('TSYT079', 'KH0012'), -- Gout

-- KH0013 - Lê Thị Thu: không có tiền sử

-- KH0014 - Phạm Văn Hoàng: 2 tiền sử
('TSYT037', 'KH0014'), -- Viêm loét dạ dày
('TSYT039', 'KH0014'), -- Hội chứng ruột kích thích

-- KH0015 - Hoàng Thị Mai: 1 tiền sử
('TSYT025', 'KH0015'), -- Xơ gan

-- KH0016 - Vũ Văn Dũng: 5 tiền sử
('TSYT043', 'KH0016'), -- Động kinh
('TSYT048', 'KH0016'), -- Trầm cảm
('TSYT047', 'KH0016'), -- Rối loạn lo âu
('TSYT012', 'KH0016'), -- Tăng huyết áp
('TSYT033', 'KH0016'), -- Tiểu đường type 2

-- KH0017 - Đinh Thị Hòa: 2 tiền sử
('TSYT059', 'KH0017'), -- Mang thai
('TSYT050', 'KH0017'), -- Dị ứng thuốc

-- KH0018 - Nguyễn Văn Lâm: 3 tiền sử
('TSYT019', 'KH0018'), -- COPD
('TSYT021', 'KH0018'), -- Lao phổi đã điều trị
('TSYT020', 'KH0018'), -- Hen phế quản

-- KH0019 - Trần Thị Ngọc: 1 tiền sử
('TSYT051', 'KH0019'), -- Dị ứng thức ăn

-- KH0020 - Lê Văn Thành: 4 tiền sử
('TSYT031', 'KH0020'), -- Hội chứng thận hư
('TSYT034', 'KH0020'), -- Rối loạn mỡ máu
('TSYT076', 'KH0020'), -- Thoái hóa khớp gối
('TSYT079', 'KH0020'), -- Gout

-- KH021 - Đoàn Minh Phúc: có 1 tiền sử
('TSYT012', 'KH0021'), -- Tăng huyết áp

-- KH022 - Lê Hải Yến: không có tiền sử
-- (bỏ trống)

-- KH023 - Trần Nhật Nam: có 2 tiền sử
('TSYT033', 'KH0023'), -- Tiểu đường type 2
('TSYT034', 'KH0023'), -- Rối loạn mỡ máu

-- KH024 - Nguyễn Thị Mỹ Duyên: có 1 tiền sử
('TSYT007', 'KH0024'), -- Suy giảm miễn dịch

-- KH025 - Phạm Văn Khánh: không có tiền sử
-- (bỏ trống)

-- KH026 - Hoàng Lan Chi: có 1 tiền sử
('TSYT027', 'KH0026'), -- Bệnh tim bẩm sinh

-- KH027 - Nguyễn Quang Huy: có 2 tiền sử
('TSYT001', 'KH0027'), -- Đã tiêm vaccine COVID-19 trước đó
('TSYT002', 'KH0027'), -- Đã bị COVID-19 trong 6 tháng

-- KH028 - Lý Thị Bảo Ngọc: không có tiền sử
-- (bỏ trống)

-- KH029 - Phan Hoàng Long: có 1 tiền sử
('TSYT041', 'KH0029'), -- Hen phế quản

-- KH030 - Vũ Thu Trang: có 2 tiền sử
('TSYT010', 'KH0030'), -- Rối loạn đông máu/cầm máu
('TSYT045', 'KH0030'), -- Viêm da cơ địa

-- KH031 - Nguyễn Hữu Toàn: có 2 tiền sử
('TSYT012', 'KH0031'), -- Tăng huyết áp
('TSYT033', 'KH0031'), -- Tiểu đường type 2

-- KH032 - Trịnh Mai Phương: có 1 tiền sử
('TSYT046', 'KH0032'), -- Viêm dạ dày mạn

-- KH033 - Tạ Văn Cường: có 3 tiền sử
('TSYT041', 'KH0033'), -- Hen phế quản
('TSYT034', 'KH0033'), -- Rối loạn mỡ máu
('TSYT055', 'KH0033'), -- Đau thắt ngực ổn định

-- KH034 - Nguyễn Kim Oanh: không có tiền sử
-- (bỏ trống)

-- KH035 - Đỗ Quang Minh: có 2 tiền sử
('TSYT025', 'KH0035'), -- Xơ gan
('TSYT026', 'KH0035'), -- Viêm gan B mạn tính

-- KH036 - Lưu Thanh Hà: có 1 tiền sử
('TSYT007', 'KH0036'), -- Suy giảm miễn dịch

-- KH037 - Ngô Văn An: có 3 tiền sử
('TSYT001', 'KH0037'), -- Đã tiêm vaccine COVID-19 trước đó
('TSYT002', 'KH0037'), -- Đã bị COVID-19 trong 6 tháng
('TSYT010', 'KH0037'), -- Rối loạn đông máu/cầm máu

-- KH038 - Trần Thị Thu Hằng: có 1 tiền sử
('TSYT049', 'KH0038'), -- Thiếu máu do thiếu sắt

-- KH039 - Nguyễn Đức Mạnh: có 4 tiền sử
('TSYT012', 'KH0039'), -- Tăng huyết áp
('TSYT033', 'KH0039'), -- Tiểu đường type 2
('TSYT034', 'KH0039'), -- Rối loạn mỡ máu
('TSYT047', 'KH0039'), -- Viêm loét dạ dày tá tràng

-- KH040 - Phạm Thị Hòa: không có tiền sử
-- (bỏ trống)

-- KH041 - Nguyễn Văn Thắng: có 2 tiền sử
('TSYT012', 'KH0041'), -- Tăng huyết áp
('TSYT034', 'KH0041'), -- Rối loạn mỡ máu

-- KH042 - Trần Ngọc Ánh: có 1 tiền sử
('TSYT049', 'KH0042'), -- Thiếu máu do thiếu sắt

-- KH043 - Lê Minh Quân: có 3 tiền sử
('TSYT033', 'KH0043'), -- Tiểu đường type 2
('TSYT041', 'KH0043'), -- Hen phế quản
('TSYT055', 'KH0043'), -- Đau thắt ngực ổn định

-- KH044 - Nguyễn Thanh Mai: không có tiền sử
-- (bỏ trống)

-- KH045 - Phan Văn Đức: có 4 tiền sử
('TSYT012', 'KH0045'), -- Tăng huyết áp
('TSYT033', 'KH0045'), -- Tiểu đường type 2
('TSYT025', 'KH0045'), -- Xơ gan
('TSYT026', 'KH0045'), -- Viêm gan B mạn tính

-- KH046 - Hồ Thị Yến Nhi: có 1 tiền sử
('TSYT038', 'KH0046'), -- Dị ứng thuốc

-- KH047 - Nguyễn Văn Hải: có 2 tiền sử
('TSYT010', 'KH0047'), -- Rối loạn đông máu/cầm máu
('TSYT046', 'KH0047'), -- Viêm dạ dày mạn

-- KH048 - Đinh Thị Thảo: có 3 tiền sử
('TSYT002', 'KH0048'), -- Đã bị COVID-19 trong 6 tháng
('TSYT047', 'KH0048'), -- Viêm loét dạ dày tá tràng
('TSYT056', 'KH0048'), -- Béo phì

-- KH049 - Võ Quang Khải: có 2 tiền sử
('TSYT012', 'KH0049'), -- Tăng huyết áp
('TSYT033', 'KH0049'), -- Tiểu đường type 2

-- KH050 - Lê Mỹ Linh: không có tiền sử
-- (bỏ trống)

-- KH0051 - Nguyễn Anh Tuấn: 2 tiền sử (viêm da cơ địa, dị ứng thức ăn)
('TSYT072', 'KH0051'),
('TSYT051', 'KH0051'),

-- KH0052 - Trần Ngọc Bích: không có tiền sử
-- (bỏ trống)

-- KH0053 - Lê Đức Huy: 1 tiền sử (hen phế quản)
('TSYT020', 'KH0053'),

-- KH0054 - Phạm Thảo Nhi: 1 tiền sử (viêm amidan tái phát)
('TSYT070', 'KH0054'),

-- KH0055 - Hoàng Gia Bảo: 1 tiền sử (Thalassemia - bệnh máu bẩm sinh)
('TSYT093', 'KH0055'),

-- KH0056 - Võ Minh Quân: không có tiền sử
-- (bỏ trống)

-- KH0057 - Đặng Khánh Linh: 1 tiền sử (dị ứng thức ăn)
('TSYT051', 'KH0057'),

-- KH0058 - Ngô Hoài Nam: 1 tiền sử (động kinh)
('TSYT043', 'KH0058'),

-- KH0059 - Bùi Thanh Thảo: 1 tiền sử (viêm da cơ địa)
('TSYT072', 'KH0059'),

-- KH0060 - Đỗ Minh Anh: 1 tiền sử (đã tiêm vaccine COVID-19 trước đó)
('TSYT001', 'KH0060'),

-- KH0061 - Nguyễn Phương Thảo: 2 tiền sử (viêm da cơ địa, dị ứng thức ăn)
('TSYT072', 'KH0061'),
('TSYT051', 'KH0061'),

-- KH0062 - Trần Hoàng Nam: không có tiền sử
-- (bỏ trống)

-- KH0063 - Lê Khánh Vy: 1 tiền sử (hen phế quản)
('TSYT020', 'KH0063'),

-- KH0064 - Phạm Anh Dũng: 1 tiền sử (viêm amidan tái phát)
('TSYT070', 'KH0064'),

-- KH0065 - Hoàng Bảo Ngọc: 1 tiền sử (Thiếu máu bẩm sinh - Thalassemia)
('TSYT093', 'KH0065'),

-- KH0066 - Võ Hữu Tài: không có tiền sử
-- (bỏ trống)

-- KH0067 - Đặng Ngọc Hân: 1 tiền sử (dị ứng thức ăn)
('TSYT051', 'KH0067'),

-- KH0068 - Ngô Minh Đức: 2 tiền sử (động kinh, đã tiêm vaccine COVID-19 trước đó)
('TSYT043', 'KH0068'),
('TSYT001', 'KH0068'),

-- KH0069 - Bùi Hồng Anh: 1 tiền sử (viêm da cơ địa)
('TSYT072', 'KH0069'),

-- KH0070 - Đỗ Quốc Khánh: 1 tiền sử (phản vệ trước đó)
('TSYT053', 'KH0070');




-- ===========================================================================================================================
--------------------------------------------------- NHÂN VIÊN & TÀI KHOẢN ----------------------------------------------------
-- ===========================================================================================================================

INSERT INTO CHUCVU (TenChucVu) 
VALUES
	(N'Giám đốc trung tâm'),
	(N'Phó giám đốc'),
	(N'Quản lý cơ sở'),
	(N'Bác sĩ khám sàng lọc'),
	(N'Bác sĩ tiêm chủng'),
	(N'Điều dưỡng'),
	(N'Dược sĩ'),
	(N'Nhân viên kho'),
	(N'Thu ngân'),
	(N'Nhân viên lễ tân'),
	(N'Nhân viên chăm sóc khách hàng'),
	(N'Nhân viên tư vấn vaccine'),
	(N'Kỹ thuật viên xét nghiệm'),
	(N'Nhân viên vệ sinh'),
	(N'Bảo vệ'),
	(N'Nhân viên IT'),
	(N'Nhân viên hành chính – nhân sự'),
	(N'Nhân viên marketing'),
	(N'Nhân viên kế toán'),
	(N'Nhân viên quản trị hệ thống');



INSERT INTO COSOTIEM (TenCoSo, DiaChi, SDT, Email, TrangThai, ViDo, KinhDo, TinhThanhPho) 
VALUES
-- TP.HCM
	(N'VNVC Hồ Chí Minh – Quận 1', N'198 Hoàng Văn Thụ, Phường 9, Quận Phú Nhuận, TP. Hồ Chí Minh', N'02871026699', N'vnvc.hcm.q1@vnvc.vn', 1, 10.80050000, 106.67850000, N'TP. Hồ Chí Minh'),
-- Hà Nội
	(N'VNVC Hà Nội – Times City', N'Tòa nhà T6, Times City, 458 Minh Khai, Quận Hai Bà Trưng, Hà Nội', N'02471026699', N'vnvc.hn.timescity@vnvc.vn', 1, 21.00280000, 105.86790000, N'Hà Nội'),
-- Đà Nẵng
	(N'VNVC Đà Nẵng', N'170 Nguyễn Hữu Thọ, Quận Hải Châu, TP. Đà Nẵng', N'023671026699', N'vnvc.danang@vnvc.vn', 1, 16.03660000, 108.21400000, N'TP. Đà Nẵng'),
-- Cần Thơ
	(N'VNVC Cần Thơ', N'576 Cách Mạng Tháng Tám, Quận Bình Thuỷ, TP. Cần Thơ', N'029271026699', N'vnvc.cantho@vnvc.vn', 1, 10.03340000, 105.78760000, N'TP. Cần Thơ'),
-- Hải Phòng
	(N'VNVC Hải Phòng', N'42 Lạch Tray, Quận Ngô Quyền, TP. Hải Phòng', N'022571026699', N'vnvc.haiphong@vnvc.vn', 1, 20.85240000, 106.68530000, N'TP. Hải Phòng'),
-- Nghệ An
	(N'VNVC Nghệ An', N'45 Nguyễn Văn Cừ, TP. Vinh, Nghệ An', N'023871026699', N'vnvc.nghean@vnvc.vn', 1, 18.67030000, 105.69850000, N'Nghệ An'),
-- Bình Dương
	(N'VNVC Bình Dương', N'28 Yersin, Phường Hiệp Thành, TP. Thủ Dầu Một, Bình Dương', N'027471026699', N'vnvc.binhduong@vnvc.vn', 1, 10.97540000, 106.67890000, N'Bình Dương'),
-- Nha Trang (Khánh Hòa)
	(N'VNVC Nha Trang', N'15 Hoàng Hoa Thám, TP. Nha Trang, Khánh Hòa', N'025871026699', N'vnvc.nhatrang@vnvc.vn', 1, 12.24710000, 109.19670000, N'Khánh Hòa'),
-- Huế (Thừa Thiên Huế)
	(N'VNVC Huế', N'78 Bến Nghé, TP. Huế, Thừa Thiên Huế', N'023471026699', N'vnvc.hue@vnvc.vn', 1, 16.46040000, 107.58780000, N'Thừa Thiên Huế'),
-- Đồng Nai
	(N'VNVC Đồng Nai', N'123 Phạm Văn Thuận, TP. Biên Hòa, Đồng Nai', N'025171026699', N'vnvc.dongnai@vnvc.vn', 1, 10.96310000, 106.84070000, N'Đồng Nai'),
-- Hà Nội
	(N'VNVC Hà Nội – Hà Đông', N'102 Trần Phú, Quận Hà Đông, Hà Nội', N'024371026699', N'vnvc.hn.hadong@vnvc.vn', 1, 20.97010000, 105.78450000, N'Hà Nội');
GO

DECLARE @RoomTemplates TABLE (
    TenPhong NVARCHAR(100),
    LoaiPhong NVARCHAR(50)
);
INSERT INTO @RoomTemplates (TenPhong, LoaiPhong) VALUES
(N'Phòng Khám Sàng Lọc 01', N'Khám sàng lọc'),
(N'Phòng Khám Sàng Lọc 02', N'Khám sàng lọc'),
(N'Phòng Tiêm Chủng 01', N'Tiêm chủng'),
(N'Phòng Tiêm Chủng 02', N'Tiêm chủng');

/* Thêm 4 phòng (từ bảng tạm) cho MỖI cơ sở tiêm (từ bảng COSOTIEM)
*/
INSERT INTO PHONG (TenPhong, MaCoSo, LoaiPhong, TrangThai)
SELECT
    RT.TenPhong,
    CS.MaCoSo,
    RT.LoaiPhong,
    1 -- TrangThai (Hoạt động)
FROM 
    COSOTIEM CS
CROSS JOIN 
    @RoomTemplates RT
ORDER BY 
    CS.MaCoSo, RT.LoaiPhong;

INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES
('NV001', N'Nguyễn Văn An', '1985-03-12', N'Nam', '0901123451', 'an.nguyen@vnvc.vn', N'Quận 1, TP.HCM', 3, 1, 1, 1),
('NV002', N'Trần Thị Bích', '1990-07-22', N'Nữ', '0902123452', 'bich.tran@vnvc.vn', N'Quận Hai Bà Trưng, Hà Nội', 4, 2, 1, 2),
('NV003', N'Lê Văn Cường', '1987-11-10', N'Nam', '0903123453', 'cuong.le@vnvc.vn', N'Hải Châu, Đà Nẵng', 5, 3, 1, 3),
('NV004', N'Phạm Thị Dung', '1992-05-09', N'Nữ', '0904123454', 'dung.pham@vnvc.vn', N'Bình Thuỷ, Cần Thơ', 6, 4, 1, 4),
('NV005', N'Hoàng Văn Đông', '1989-09-15', N'Nam', '0905123455', 'dong.hoang@vnvc.vn', N'Ngô Quyền, Hải Phòng', 8, null, 1, 5),
('NV006', N'Võ Thị Hạnh', '1993-12-01', N'Nữ', '0906123456', 'hanh.vo@vnvc.vn', N'TP. Vinh, Nghệ An', 9, 6, 1, 6),
('NV007', N'Đặng Văn Hòa', '1984-04-18', N'Nam', '0907123457', 'hoa.dang@vnvc.vn', N'Thủ Dầu Một, Bình Dương', 10, 7, 1, 7),
('NV008', N'Ngô Thị Hương', '1991-06-25', N'Nữ', '0908123458', 'huong.ngo@vnvc.vn', N'TP. Nha Trang, Khánh Hòa', 11, 8, 1, 8),
('NV009', N'Bùi Văn Khánh', '1986-08-30', N'Nam', '0909123459', 'khanh.bui@vnvc.vn', N'TP. Huế, Thừa Thiên Huế', 12, 9, 1, 9),
('NV010', N'Đỗ Thị Lan', '1995-01-19', N'Nữ', '0910123460', 'lan.do@vnvc.vn', N'TP. Biên Hòa, Đồng Nai', 13, 10, 1, 10),

('NV011', N'Nguyễn Văn Long', '1982-02-14', N'Nam', '0911123461', 'long.nguyen@vnvc.vn', N'Hà Đông, Hà Nội', 14, 11, 1, 11),
('NV012', N'Trần Thị Mai', '1990-05-27', N'Nữ', '0912123462', 'mai.tran@vnvc.vn', N'Quận 1, TP.HCM', 15, 1, 1, 12),
('NV013', N'Phan Văn Mạnh', '1988-03-08', N'Nam', '0913123463', 'manh.phan@vnvc.vn', N'Hai Bà Trưng, Hà Nội', 16, 2, 1, 13),
('NV014', N'Lê Thị Minh', '1994-06-13', N'Nữ', '0914123464', 'minh.le@vnvc.vn', N'Hải Châu, Đà Nẵng', 17, 3, 1, 14),
('NV015', N'Hoàng Văn Nam', '1986-09-22', N'Nam', '0915123465', 'nam.hoang@vnvc.vn', N'Cần Thơ', 18, 4, 1, 15),
('NV016', N'Vũ Thị Ngọc', '1991-12-04', N'Nữ', '0916123466', 'ngoc.vu@vnvc.vn', N'Hải Phòng', 19, 5, 1, 16),
('NV017', N'Đinh Văn Phát', '1985-10-16', N'Nam', '0917123467', 'phat.dinh@vnvc.vn', N'Nghệ An', 20, 6, 1, 17),
('NV018', N'Nguyễn Thị Phương', '1992-04-07', N'Nữ', '0918123468', 'phuong.nguyen@vnvc.vn', N'Bình Dương', 2, 7, 1, 18),
('NV019', N'Phạm Văn Quân', '1989-07-28', N'Nam', '0919123469', 'quan.pham@vnvc.vn', N'Nha Trang', 4, 8, 1, 19),
('NV020', N'Trương Thị Quỳnh', '1996-11-11', N'Nữ', '0920123470', 'quynh.truong@vnvc.vn', N'Huế', 5, 9, 1, 20),

('NV021', N'Đỗ Bảo Trâm', '1990-07-21', N'Nữ', '0903200111', 'tram.db@vnvc.vn', N'39 Nguyễn Huệ, Quận 1, TP.HCM', 6, 1, 1, 21),
('NV022', N'Võ Văn Quân', '1993-01-12', N'Nam', '0903222333', 'quan.vv@vnvc.vn', N'15 Lê Lợi, Quận 1, TP.HCM', 7, 1, 1, 22),
('NV023', N'Lý Thị Lan', '1996-08-19', N'Nữ', '0903555666', 'lan.lt@vnvc.vn', N'60 Pasteur, Quận 3, TP.HCM', 8, null, 1, 23),
('NV024', N'Trần Thanh Tú', '1992-11-30', N'Nam', '0903888999', 'tu.tt@vnvc.vn', N'72 Hai Bà Trưng, Quận 1, TP.HCM', 9, 1, 1, 24),
('NV025', N'Hoàng Mỹ Dung', '1994-03-03', N'Nữ', '0903111000', 'dung.hm@vnvc.vn', N'25 Cách Mạng Tháng 8, Quận 10, TP.HCM', 10, 1, 1, 25),
('NV026', N'Đinh Quốc Thịnh', '1987-12-17', N'Nam', '0903444555', 'thinh.dq@vnvc.vn', N'27 Lê Quang Định, Bình Thạnh, TP.HCM', 11, 1, 1, 26),
('NV027', N'Nguyễn Ngọc Hiếu', '1989-06-22', N'Nam', '0903777888', 'hieu.nn@vnvc.vn', N'140 Điện Biên Phủ, Quận Bình Thạnh, TP.HCM', 12, 1, 1, 27),
('NV028', N'Trương Hồng Phúc', '1991-04-05', N'Nam', '0903999111', 'phuc.th@vnvc.vn', N'20 Nguyễn Trãi, Quận 5, TP.HCM', 2, 2, 1, 28),
('NV029', N'Nguyễn Thuỳ Linh', '1993-09-25', N'Nữ', '0903666999', 'linh.nt@vnvc.vn', N'55 Hai Bà Trưng, Hoàn Kiếm, Hà Nội', 3, 2, 1, 29),
('NV030', N'Phạm Hoàng Vũ', '1988-02-18', N'Nam', '0903444666', 'vu.ph@vnvc.vn', N'12 Trần Quang Khải, Hoàn Kiếm, Hà Nội', 4, 1, 1, 30),

('NV031', N'Ngô Thị Quỳnh', '1995-05-14', N'Nữ', '0903999222', 'quynh.ntq@vnvc.vn', N'18 Cầu Giấy, Cầu Giấy, Hà Nội', 5, 2, 1, 31),
('NV032', N'Lương Minh Tâm', '1990-08-08', N'Nam', '0903777999', 'tam.lm@vnvc.vn', N'75 Nguyễn Chí Thanh, Đống Đa, Hà Nội', 6, 2, 1, 32),
('NV033', N'Tạ Thị Bích Ngọc', '1994-12-10', N'Nữ', '0903555777', 'ngoc.tb@vnvc.vn', N'200 Xuân Thuỷ, Cầu Giấy, Hà Nội', 7, 2, 1, 33),
('NV034', N'Phan Văn Khôi', '1986-09-09', N'Nam', '0903222111', 'khoi.pv@vnvc.vn', N'180 Tây Sơn, Đống Đa, Hà Nội', 8, null, 1, 34),
('NV035', N'Trần Hồng Mai', '1997-07-07', N'Nữ', '0903888777', 'mai.th@vnvc.vn', N'22 Nguyễn Khuyến, Đống Đa, Hà Nội', 9, 2, 1, 35),
('NV036', N'Bùi Văn Thành', '1991-10-20', N'Nam', '0903000333', 'thanh.bv@vnvc.vn', N'10 Hùng Vương, Ba Đình, Hà Nội', 10, 2, 1, 36),
('NV037', N'Lê Ngọc Bảo', '1989-01-15', N'Nam', '0903111222', 'bao.ln@vnvc.vn', N'30 Kim Mã, Ba Đình, Hà Nội', 11, 2, 1, 37),
('NV038', N'Huỳnh Thị Hương', '1992-02-22', N'Nữ', '0903444777', 'huong.ht@vnvc.vn', N'42 Giải Phóng, Hoàng Mai, Hà Nội', 12, 2, 1, 38),
('NV039', N'Đỗ Văn Phú', '1985-03-13', N'Nam', '0903555999', 'phu.dv@vnvc.vn', N'95 Nguyễn Thái Học, Hà Nội', 2, 3, 1, 39),
('NV040', N'Nguyễn Khánh An', '1994-04-04', N'Nữ', '0903666000', 'an.nk@vnvc.vn', N'12 Điện Biên Phủ, Hải Châu, Đà Nẵng', 3, 3, 1, 40),

('NV041', N'Vũ Thị Thanh', '1996-05-28', N'Nữ', '0903777000', 'thanh.vt@vnvc.vn', N'80 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', 4, 3, 1, 41),
('NV042', N'Nguyễn Minh Đức', '1987-06-16', N'Nam', '0903888000', 'duc.nm@vnvc.vn', N'40 Bạch Đằng, Hải Châu, Đà Nẵng', 5, 4, 1, 42),
('NV043', N'Hồ Văn Tài', '1992-07-07', N'Nam', '0903999000', 'tai.hv@vnvc.vn', N'90 Trần Phú, Hải Châu, Đà Nẵng', 6, 3, 1, 43),
('NV044', N'Phạm Thị Thuỷ', '1990-08-19', N'Nữ', '0903111333', 'thuy.pt@vnvc.vn', N'15 Lê Duẩn, Hải Châu, Đà Nẵng', 7, 3, 1, 44),
('NV045', N'Trần Quốc Việt', '1993-09-30', N'Nam', '0903222555', 'viet.tq@vnvc.vn', N'110 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', 8, null, 0, 45), 
('NV046', N'Lê Hồng Sơn', '1989-10-10', N'Nam', '0903333666', 'son.lh@vnvc.vn', N'55 Nguyễn Tri Phương, Hải Châu, Đà Nẵng', 9, 3, 1, 46),
('NV047', N'Nguyễn Thị Cúc', '1991-11-11', N'Nữ', '0903444000', 'cuc.nt@vnvc.vn', N'25 Trưng Nữ Vương, Hải Châu, Đà Nẵng', 10, 3, 1, 47),
('NV048', N'Võ Văn Thắng', '1985-12-12', N'Nam', '0903555111', 'thang.vv@vnvc.vn', N'100 Hùng Vương, Hải Châu, Đà Nẵng', 11, 3, 1, 48),
('NV049', N'Nguyễn Thị Hồng', '1997-01-05', N'Nữ', '0903666444', 'hong.nt@vnvc.vn', N'75 Ông Ích Khiêm, Hải Châu, Đà Nẵng', 12, 3, 1, 49),
('NV050', N'Phan Văn Lâm', '1990-02-15', N'Nam', '0903777555', 'lam.pv@vnvc.vn', N'88 Nguyễn Hữu Thọ, Hải Châu, Đà Nẵng', 2, 3, 1, 50),

('NV051', N'Hà Trác Ngôn', '1996-05-28', N'Nữ', '0903753613', 'ngonht@vnvc.vn', N'80 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', 4, 4, 1, 51),
('NV052', N'Lâm Vinh Hải', '1996-04-30', N'Nam', '0912345678', 'hailv@vnvc.vn', N'80 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', 4, 5, 1, 52),
('NV053', N'Phạm Ngọc Vân Anh', '1996-05-28', N'Nữ', '0987654321', 'anhpnv@vnvc.vn', N'80 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', 4, 6, 1, 53),
('NV054', N'Lê Quân Bảo', '1996-05-28', N'Nam', '0923456789', 'baolq@vnvc.vn', N'80 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', 4, 7, 1, 54),
('NV055', N'Đinh Đỗ Quỳnh Như', '1996-05-28', N'Nữ', '0998765432', 'nhuddq@vnvc.vn', N'80 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', 4, 9, 1, 55),
('NV056', N'Phạm Xuân Mạnh', '1996-05-28', N'Nam', '0934567890', 'manhpx@vnvc.vn', N'80 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', 4, 10, 1, 56),
('NV057', N'Phạm Ngọc Quỳnh', '1996-05-28', N'Nữ', '0909876543', 'quynhnp@vnvc.vn', N'80 Nguyễn Văn Linh, Hải Châu, Đà Nẵng', 4, 11, 1, 57),
('NV058', N'Nguyễn Minh tâm', '1987-06-16', N'Nam', '0999911143', 'tamnm@vnvc.vn', N'40 Bạch Đằng, Hải Châu, Đà Nẵng', 5, 5, 1, 58),
('NV059', N'Nguyễn Ngọc Hân', '1987-06-16', N'nữ', '0945263684', 'hannn@vnvc.vn', N'40 Bạch Đằng, Hải Châu, Đà Nẵng', 5, 6, 1, 59),
('NV060', N'Nguyễn Minh Quốc', '1987-06-16', N'Nam', '0912332154', 'quocnm@vnvc.vn', N'40 Bạch Đằng, Hải Châu, Đà Nẵng', 5, 7, 1, 60),

('NV061', N'Nguyễn Phi Nhung', '1987-06-16', N'nữ', '0945623567', 'nhungnp@vnvc.vn', N'40 Bạch Đằng, Hải Châu, Đà Nẵng', 5, 8, 1, 61),
('NV062', N'Nguyễn Minh Hà', '1987-06-16', N'Nam', '0983474268', 'hanm@vnvc.vn', N'40 Bạch Đằng, Hải Châu, Đà Nẵng', 5, 10, 1, 62),
('NV063', N'Nguyễn Ngọc Châu', '1987-06-16', N'nữ', '0953698757', 'chaunn@vnvc.vn', N'40 Bạch Đằng, Hải Châu, Đà Nẵng', 5, 11, 1, 63),
('NV064', N'Nguyễn Minh Hoàng', '1989-06-16', N'Nam', '0009998881', 'hoangnm@vnvc.vn', N'40 Bạch Đằng, Hải Châu, Đà Nẵng', 5, 1, 1, 64);

INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES
/* Bổ sung cho Cơ sở 1 (Thêm 1 KSL, 1 Tiêm) */
('NV065', N'Lê Thị Ánh Nguyệt', '1990-01-01', N'Nữ', '0901000001', 'nguyet.lta@vnvc.vn', N'Quận 1, TP.HCM', 4, 1, 1, 65),
('NV066', N'Trần Minh Quân', '1990-01-02', N'Nam', '0901000002', 'quan.tm@vnvc.vn', N'Quận 1, TP.HCM', 5, 1, 1, 66),

/* Bổ sung cho Cơ sở 2 (Thêm 1 KSL, 1 Tiêm) */
('NV067', N'Hoàng Thu Thảo', '1990-01-03', N'Nữ', '0902000001', 'thao.ht@vnvc.vn', N'Hà Nội', 4, 2, 1, 67),
('NV068', N'Đặng Quốc Trung', '1990-01-04', N'Nam', '0902000002', 'trung.dq@vnvc.vn', N'Hà Nội', 5, 2, 1, 68),

/* Bổ sung cho Cơ sở 3 (Thêm 1 KSL, 1 Tiêm) */
('NV069', N'Bùi Phương Anh', '1990-01-05', N'Nữ', '0903000001', 'anh.bp@vnvc.vn', N'Đà Nẵng', 4, 3, 1, 69),
('NV070', N'Vũ Đức Thắng', '1990-01-06', N'Nam', '0903000002', 'thang.vd@vnvc.vn', N'Đà Nẵng', 5, 3, 1, 70),

/* Bổ sung cho Cơ sở 4 (Thêm 1 KSL, 1 Tiêm) */
('NV071', N'Mai Thị Lan Hương', '1990-01-07', N'Nữ', '0904000001', 'huong.mtl@vnvc.vn', N'Cần Thơ', 4, 4, 1, 71),
('NV072', N'Phan Anh Tuấn', '1990-01-08', N'Nam', '0904000002', 'tuan.pa@vnvc.vn', N'Cần Thơ', 5, 4, 1, 72),

/* Bổ sung cho Cơ sở 5 (Thêm 1 KSL, 1 Tiêm) */
('NV073', N'Trần Ngọc Diệp', '1990-01-09', N'Nữ', '0905000001', 'diep.tn@vnvc.vn', N'Hải Phòng', 4, 5, 1, 73),
('NV074', N'Tạ Minh Hiếu', '1990-01-10', N'Nam', '0905000002', 'hieu.tm@vnvc.vn', N'Hải Phòng', 5, 5, 1, 74),

/* Bổ sung cho Cơ sở 6 (Thêm 1 KSL, 1 Tiêm) */
('NV075', N'Nguyễn Kiều Trang', '1990-01-11', N'Nữ', '0906000001', 'trang.nk@vnvc.vn', N'Nghệ An', 4, 6, 1, 75),
('NV076', N'Hà Tuấn Kiệt', '1990-01-12', N'Nam', '0906000002', 'kiet.ht@vnvc.vn', N'Nghệ An', 5, 6, 1, 76),

/* Bổ sung cho Cơ sở 7 (Thêm 1 KSL, 1 Tiêm) */
('NV077', N'Vũ Hà My', '1990-01-13', N'Nữ', '0907000001', 'my.vh@vnvc.vn', N'Bình Dương', 4, 7, 1, 77),
('NV078', N'Lương Thế Vinh', '1990-01-14', N'Nam', '0907000002', 'vinh.lt@vnvc.vn', N'Bình Dương', 5, 7, 1, 78),

/* Bổ sung cho Cơ sở 8 (Thêm 1 KSL, 1 Tiêm) */
('NV079', N'Đỗ Mỹ Linh', '1990-01-15', N'Nữ', '0908000001', 'linh.dm@vnvc.vn', N'Nha Trang', 4, 8, 1, 79),
('NV080', N'Ngô Gia Bảo', '1990-01-16', N'Nam', '0908000002', 'bao.ng@vnvc.vn', N'Nha Trang', 5, 8, 1, 80),

/* Bổ sung cho Cơ sở 9 (Thêm 1 KSL, 1 Tiêm) */
('NV081', N'Lâm Thúy Hằng', '1990-01-17', N'Nữ', '0909000001', 'hang.lt@vnvc.vn', N'Huế', 4, 9, 1, 81),
('NV082', N'Trịnh Đình Quang', '1990-01-18', N'Nam', '0909000002', 'quang.td@vnvc.vn', N'Huế', 5, 9, 1, 82),

/* Bổ sung cho Cơ sở 10 (Thêm 1 KSL, 1 Tiêm) */
('NV083', N'Chu Diệu Anh', '1990-01-19', N'Nữ', '0910000001', 'anh.cd@vnvc.vn', N'Đồng Nai', 4, 10, 1, 83),
('NV084', N'Tống Hoàng Long', '1990-01-20', N'Nam', '0910000002', 'long.th@vnvc.vn', N'Đồng Nai', 5, 10, 1, 84),

/* Bổ sung cho Cơ sở 11 (Thêm 1 KSL, 1 Tiêm) */
('NV085', N'Huỳnh Bảo Ngọc', '1990-01-21', N'Nữ', '0911000001', 'ngoc.hb@vnvc.vn', N'Hà Đông', 4, 11, 1, 85),
('NV086', N'Dương Minh Khôi', '1990-01-22', N'Nam', '0911000002', 'khoi.dm@vnvc.vn', N'Hà Đông', 5, 11, 1, 86);
GO

-- ===========================================================================================================================
--------------------------------------------------------- CƠ SỞ TIÊM ---------------------------------------------------------
-- ===========================================================================================================================

INSERT INTO NHASANXUAT (TenNSX, DiaChi, SDT, Email, QuocGia)
VALUES
(N'Pfizer Inc.', N'235 East 42nd Street, New York, NY 10017, Hoa Kỳ', '+1-212-733-2323', 'info@pfizer.com', N'Hoa Kỳ'),
(N'Moderna, Inc.', N'200 Technology Square, Cambridge, MA 02139, Hoa Kỳ', '+1-617-714-6500', 'contact@modernatx.com', N'Hoa Kỳ'),
(N'AstraZeneca PLC', N'1 Francis Crick Avenue, Cambridge Biomedical Campus, Cambridge, Vương quốc Anh', '+44-20-3749-5000', 'info@astrazeneca.com', N'Anh'),
(N'Johnson & Johnson (Janssen)', N'One Johnson & Johnson Plaza, New Brunswick, NJ 08933, Hoa Kỳ', '+1-732-524-0400', 'contact@jnj.com', N'Hoa Kỳ'),
(N'Sinovac Biotech Ltd.', N'39 Shangdi West Road, Haidian District, Beijing, Trung Quốc', '+86-10-8289-0088', 'info@sinovac.com', N'Trung Quốc'),
(N'China National Pharmaceutical Group (Sinopharm)', N'No. 8 Beichen East Road, Chaoyang District, Beijing, Trung Quốc', '+86-10-8911-9999', 'info@sinopharm.com', N'Trung Quốc'),
(N'Bharat Biotech International Limited', N'Genome Valley, Hyderabad, Telangana, 500078, Ấn Độ', '+91-40-2347-0444', 'info@bharatbiotech.com', N'Ấn Độ'),
(N'Gamaleya Research Institute of Epidemiology and Microbiology', N'18 Gamaleya Street, Moscow, Nga', '+7-499-193-3040', 'contact@gamaleya.org', N'Nga'),
(N'Novavax, Inc.', N'21 Firstfield Road, Gaithersburg, MD 20878, Hoa Kỳ', '+1-240-268-2000', 'info@novavax.com', N'Hoa Kỳ'),
(N'Institut Pasteur', N'25-28 Rue du Docteur Roux, 75015 Paris, Pháp', '+33-1-4568-8000', 'contact@pasteur.fr', N'Pháp'),
(N'Serum Institute of India Pvt. Ltd.', N'Sereno Building, 212/2, Hadapsar, Pune 411028, Maharashtra, Ấn Độ', '+91-20-2699-3000', 'info@seruminstitute.com', N'Ấn Độ'),
(N'CSL Limited (Seqirus)', N'45 Poplar Road, Parkville, Victoria 3052, Úc', '+61-3-9389-1911', 'info@csl.com.au', N'Úc'),
(N'Sanofi Pasteur', N'14 Espace Henry Vallée, 69007 Lyon, Pháp', '+33-4-3770-1000', 'contact@sanofipasteur.com', N'Pháp'),
(N'GlaxoSmithKline (GSK)', N'980 Great West Road, Brentford, Middlesex, TW8 9GS, Vương quốc Anh', '+44-20-8047-5000', 'info@gsk.com', N'Anh'),
(N'BioNTech SE', N'An der Goldgrube 12, 55131 Mainz, Đức', '+49-6131-9084-0', 'contact@biontech.de', N'Đức'),
(N'CureVac AG', N'Friedrich-Miescher-Straße 15, 72076 Tübingen, Đức', '+49-7071-9883-0', 'info@curevac.com', N'Đức'),
(N'VABIOTECH', N'237 Minh Khai, Hai Bà Trưng, Hà Nội, Việt Nam', '+84-24-3627-2079', 'contact@vabiotechvn.com.vn', N'Việt Nam'),
(N'IVAC', N'116 Hùng Vương, TP. Nha Trang, Khánh Hòa, Việt Nam', '+84-258-3821149', 'info@ivac.com.vn', N'Việt Nam'),
(N'POLYVAC', N'182 Minh Khai, Hai Bà Trưng, Hà Nội, Việt Nam', '+84-24-3627-2170', 'polyvac@polyvac.com.vn', N'Việt Nam'),
(N'Nanogen Biopharmaceutical', N'G6, Khu Công nghệ cao, Quận 9, TP.HCM, Việt Nam', '+84-28-3736-0808', 'info@nanogenpharma.com', N'Việt Nam');


INSERT INTO LOAI_VACCINE (TenLoaiVaccine)
VALUES
(N'Vaccine viêm gan B'),
(N'Vaccine viêm gan A'),
(N'Vaccine HPV (ngừa ung thư cổ tử cung)'),
(N'Vaccine phòng cúm mùa'),
(N'Vaccine cúm H1N1'),
(N'Vaccine lao (BCG)'),
(N'Vaccine sởi'),
(N'Vaccine quai bị'),
(N'Vaccine rubella'),
(N'Vaccine sởi - quai bị - rubella (MMR)'),

(N'Vaccine bạch hầu'),
(N'Vaccine ho gà'),
(N'Vaccine uốn ván'),
(N'Vaccine bạch hầu - ho gà - uốn ván (DPT)'),
(N'Vaccine bại liệt (OPV)'),
(N'Vaccine bại liệt bất hoạt (IPV)'),
(N'Vaccine Hib (Haemophilus influenzae type b)'),
(N'Vaccine viêm não Nhật Bản'),
(N'Vaccine thủy đậu'),
(N'Vaccine COVID-19 Pfizer-BioNTech'),

(N'Vaccine COVID-19 Moderna'),
(N'Vaccine COVID-19 AstraZeneca'),
(N'Vaccine COVID-19 Sputnik V'),
(N'Vaccine COVID-19 Sinopharm'),
(N'Vaccine COVID-19 Sinovac'),
(N'Vaccine COVID-19 Janssen'),
(N'Vaccine Rotavirus'),
(N'Vaccine phế cầu (PCV10)'),
(N'Vaccine phế cầu (PCV13)'),
(N'Vaccine phế cầu polysaccharide (PPSV23)'),

(N'Vaccine viêm màng não mô cầu nhóm A'),
(N'Vaccine viêm màng não mô cầu nhóm B'),
(N'Vaccine viêm màng não mô cầu nhóm ACWY'),
(N'Vaccine sốt vàng'),
(N'Vaccine thương hàn polysaccharide'),
(N'Vaccine thương hàn sống giảm độc lực'),
(N'Vaccine dại (Rabies vaccine)'),
(N'Vaccine tả (Cholera vaccine)'),
(N'Vaccine bệnh than (Anthrax vaccine)'),
(N'Vaccine sốt xuất huyết Dengue'),

(N'Vaccine Zoster (ngừa zona thần kinh)'),
(N'Vaccine Ebola'),
(N'Vaccine Marburg'),
(N'Vaccine MERS-CoV'),
(N'Vaccine RSV (Respiratory Syncytial Virus)'),
(N'Vaccine cúm H5N1'),
(N'Vaccine cúm H7N9'),
(N'Vaccine cúm toàn phần bất hoạt'),
(N'Vaccine cúm sống giảm độc lực'),
(N'Vaccine cúm tái tổ hợp');

INSERT INTO VACCINE (MaVaccine, TenVacXin, MaNSX, SoMuiKhuyenNghi, MoTa, MaLoaiVaccine, Gia)
VALUES
('VAC001', N'Vaccine viêm gan B', 1, 3, N'Ngừa viêm gan B cho trẻ sơ sinh và người lớn', 1, 10000.00),      -- 150000 * 1.1
('VAC002', N'Vaccine viêm gan A', 2, 2, N'Phòng ngừa viêm gan A do virus HAV', 2, 176000.00),              -- 160000 * 1.1
('VAC003', N'Vaccine HPV (ngừa ung thư cổ tử cung)', 3, 3, N'Ngừa nhiễm HPV tuýp 16, 18, phòng ung thư cổ tử cung', 3, 187000.00), -- 170000 * 1.1
('VAC004', N'Vaccine phòng cúm mùa', 4, 1, N'Ngừa cúm mùa A, B, C theo mùa', 4, 0.00),                      -- không có trong LO_VACCINE → để 0
('VAC005', N'Vaccine cúm H1N1', 5, 1, N'Ngừa cúm đại dịch H1N1', 5, 198000.00),                           -- 180000 * 1.1
('VAC006', N'Vaccine lao (BCG)', 6, 1, N'Tiêm phòng bệnh lao cho trẻ sơ sinh', 6, 209000.00),             -- 190000 * 1.1
('VAC007', N'Vaccine sởi', 7, 2, N'Phòng bệnh sởi cho trẻ em', 7, 220000.00),                             -- 200000 * 1.1
('VAC008', N'Vaccine quai bị', 8, 2, N'Ngừa bệnh quai bị', 8, 231000.00),                                 -- 210000 * 1.1
('VAC009', N'Vaccine rubella', 9, 2, N'Ngừa bệnh rubella', 9, 242000.00),                                 -- 220000 * 1.1
('VAC010', N'Vaccine sởi - quai bị - rubella (MMR)', 10, 2, N'Phòng kết hợp 3 bệnh: sởi, quai bị, rubella', 10, 253000.00), -- 230000 * 1.1
('VAC011', N'Vaccine bạch hầu', 11, 3, N'Ngừa bệnh bạch hầu', 11, 264000.00),                             -- 240000 * 1.1
('VAC012', N'Vaccine ho gà', 12, 3, N'Ngừa bệnh ho gà', 12, 275000.00),                                   -- 250000 * 1.1
('VAC013', N'Vaccine uốn ván', 13, 5, N'Ngừa bệnh uốn ván cho trẻ em và thai phụ', 13, 286000.00),         -- 260000 * 1.1
('VAC014', N'Vaccine bạch hầu - ho gà - uốn ván (DPT)', 14, 5, N'Kết hợp 3 bệnh: bạch hầu, ho gà, uốn ván', 14, 297000.00), -- 270000 * 1.1
('VAC015', N'Vaccine bại liệt (OPV)', 15, 4, N'Ngừa bệnh bại liệt bằng vaccine uống', 15, 308000.00),     -- 280000 * 1.1
('VAC016', N'Vaccine bại liệt bất hoạt (IPV)', 16, 4, N'Ngừa bệnh bại liệt bằng vaccine tiêm', 16, 319000.00), -- 290000 * 1.1
('VAC017', N'Vaccine Hib (Haemophilus influenzae type b)', 17, 4, N'Ngừa viêm phổi, viêm màng não do Hib', 17, 330000.00), -- 300000 * 1.1
('VAC018', N'Vaccine viêm não Nhật Bản', 18, 3, N'Ngừa viêm não Nhật Bản B', 18, 341000.00),              -- 310000 * 1.1
('VAC019', N'Vaccine thủy đậu', 19, 2, N'Ngừa bệnh thủy đậu', 19, 352000.00),                             -- 320000 * 1.1
('VAC020', N'Vaccine COVID-19 Pfizer-BioNTech', 20, 2, N'Ngừa COVID-19 do SARS-CoV-2', 20, 363000.00),    -- 330000 * 1.1
('VAC021', N'Vaccine COVID-19 Moderna', 1, 2, N'Ngừa COVID-19 do Moderna phát triển', 21, 374000.00),     -- 340000 * 1.1
('VAC022', N'Vaccine COVID-19 AstraZeneca', 2, 2, N'Ngừa COVID-19 Oxford/AstraZeneca', 22, 385000.00),    -- 350000 * 1.1
('VAC023', N'Vaccine COVID-19 Sputnik V', 3, 2, N'Ngừa COVID-19 do Nga sản xuất', 23, 396000.00),         -- 360000 * 1.1
('VAC024', N'Vaccine COVID-19 Sinopharm', 4, 2, N'Ngừa COVID-19 do Sinopharm Trung Quốc sản xuất', 24, 407000.00), -- 370000 * 1.1
('VAC025', N'Vaccine COVID-19 Sinovac', 5, 2, N'Ngừa COVID-19 do Sinovac Trung Quốc sản xuất', 25, 418000.00), -- 380000 * 1.1
('VAC026', N'Vaccine COVID-19 Janssen', 6, 1, N'Ngừa COVID-19 (1 liều) của Johnson & Johnson', 26, 429000.00), -- 390000 * 1.1
('VAC027', N'Vaccine Rotavirus', 7, 3, N'Ngừa tiêu chảy nặng do Rotavirus', 27, 440000.00),               -- 400000 * 1.1
('VAC028', N'Vaccine phế cầu (PCV10)', 8, 4, N'Ngừa bệnh do phế cầu khuẩn 10 chủng', 28, 451000.00),       -- 410000 * 1.1
('VAC029', N'Vaccine phế cầu (PCV13)', 9, 4, N'Ngừa bệnh do phế cầu khuẩn 13 chủng', 29, 462000.00),       -- 420000 * 1.1
('VAC030', N'Vaccine phế cầu polysaccharide (PPSV23)', 10, 1, N'Ngừa bệnh do phế cầu khuẩn 23 chủng', 30, 473000.00), -- 430000 * 1.1
('VAC031', N'Vaccine viêm màng não mô cầu nhóm A', 11, 1, N'Ngừa viêm màng não do não mô cầu nhóm A', 31, 484000.00), -- 440000 * 1.1
('VAC032', N'Vaccine viêm màng não mô cầu nhóm B', 12, 2, N'Ngừa viêm màng não do não mô cầu nhóm B', 32, 495000.00), -- 450000 * 1.1
('VAC033', N'Vaccine viêm màng não mô cầu nhóm ACWY', 13, 1, N'Ngừa não mô cầu nhóm A, C, W, Y', 33, 506000.00), -- 460000 * 1.1
('VAC034', N'Vaccine sốt vàng', 14, 1, N'Ngừa bệnh sốt vàng do muỗi truyền', 34, 517000.00),               -- 470000 * 1.1
('VAC035', N'Vaccine thương hàn polysaccharide', 15, 1, N'Ngừa bệnh thương hàn dạng polysaccharide', 35, 528000.00), -- 480000 * 1.1
('VAC036', N'Vaccine thương hàn sống giảm độc lực', 16, 1, N'Ngừa bệnh thương hàn dạng sống giảm độc lực', 36, 539000.00), -- 490000 * 1.1
('VAC037', N'Vaccine dại (Rabies vaccine)', 17, 5, N'Ngừa bệnh dại sau phơi nhiễm', 37, 550000.00),        -- 500000 * 1.1
('VAC038', N'Vaccine tả (Cholera vaccine)', 18, 2, N'Ngừa bệnh tả do Vibrio cholerae', 38, 561000.00),     -- 510000 * 1.1
('VAC039', N'Vaccine bệnh than (Anthrax vaccine)', 19, 3, N'Ngừa bệnh than do Bacillus anthracis', 39, 572000.00), -- 520000 * 1.1
('VAC040', N'Vaccine sốt xuất huyết Dengue', 20, 3, N'Ngừa bệnh sốt xuất huyết Dengue', 40, 583000.00),   -- 530000 * 1.1
('VAC041', N'Vaccine Zoster (ngừa zona thần kinh)', 1, 2, N'Ngừa bệnh zona (herpes zoster)', 41, 594000.00), -- 540000 * 1.1
('VAC042', N'Vaccine Ebola', 2, 2, N'Ngừa bệnh do virus Ebola', 42, 605000.00),                           -- 550000 * 1.1
('VAC043', N'Vaccine Marburg', 3, 2, N'Ngừa bệnh do virus Marburg', 43, 616000.00),                       -- 560000 * 1.1
('VAC044', N'Vaccine MERS-CoV', 4, 2, N'Ngừa bệnh do virus MERS-CoV', 44, 627000.00),                     -- 570000 * 1.1
('VAC045', N'Vaccine RSV (Respiratory Syncytial Virus)', 5, 1, N'Ngừa bệnh hô hấp RSV', 45, 638000.00),   -- 580000 * 1.1
('VAC046', N'Vaccine cúm H5N1', 6, 1, N'Ngừa cúm gia cầm H5N1', 46, 649000.00),                           -- 590000 * 1.1
('VAC047', N'Vaccine cúm H7N9', 7, 1, N'Ngừa cúm gia cầm H7N9', 47, 660000.00),                           -- 600000 * 1.1
('VAC048', N'Vaccine cúm toàn phần bất hoạt', 8, 1, N'Ngừa cúm bằng vaccine bất hoạt', 48, 671000.00),    -- 610000 * 1.1
('VAC049', N'Vaccine cúm sống giảm độc lực', 9, 1, N'Ngừa cúm bằng vaccine sống giảm độc lực', 49, 682000.00), -- 620000 * 1.1
('VAC050', N'Vaccine cúm tái tổ hợp', 10, 1, N'Ngừa cúm bằng công nghệ tái tổ hợp', 50, 693000.00),        -- 630000 * 1.1
('VAC051', N'Infanrix Hexa', 11, 3, N'Vaccine 6 trong 1 phòng bạch hầu, ho gà, uốn ván, viêm gan B, bại liệt, Hib', 18, 704000.00), -- 640000 * 1.1
('VAC052', N'M-M-R II', 12, 2, N'Vaccine phòng sởi, quai bị, rubella', 2, 715000.00),                     -- 650000 * 1.1
('VAC053', N'Havrix 1440', 13, 2, N'Vaccine viêm gan A bất hoạt', 3, 726000.00),                         -- 660000 * 1.1
('VAC054', N'Cervarix', 14, 3, N'Vaccine HPV phòng ung thư cổ tử cung', 1, 737000.00),                    -- 670000 * 1.1
('VAC055', N'Bexsero', 15, 2, N'Vaccine phòng não mô cầu nhóm B', 7, 748000.00),                         -- 680000 * 1.1
('VAC056', N'Menveo', 16, 1, N'Vaccine não mô cầu ACYW-135', 8, 759000.00),                               -- 690000 * 1.1
('VAC057', N'RabAvert', 17, 5, N'Vaccine phòng bệnh dại', 9, 770000.00),                                 -- 700000 * 1.1
('VAC058', N'Varivax', 18, 2, N'Vaccine thủy đậu sống giảm độc lực', 10, 781000.00),                     -- 710000 * 1.1
('VAC059', N'Rotarix', 19, 2, N'Vaccine phòng Rotavirus đường uống', 11, 792000.00),                     -- 720000 * 1.1
('VAC060', N'RotaTeq', 20, 3, N'Vaccine phòng tiêu chảy do Rotavirus', 11, 803000.00),                    -- 730000 * 1.1
('VAC061', N'Synflorix', 1, 3, N'Vaccine phế cầu khuẩn 10 típ', 12, 814000.00),                          -- 740000 * 1.1
('VAC062', N'Gardasil 9', 2, 3, N'Vaccine HPV 9 típ phòng ung thư cổ tử cung', 1, 825000.00),             -- 750000 * 1.1
('VAC063', N'Engerix-B', 3, 3, N'Vaccine viêm gan B tái tổ hợp', 4, 836000.00),                          -- 760000 * 1.1
('VAC064', N'Typhim Vi', 4, 1, N'Vaccine phòng thương hàn polysaccharide', 13, 847000.00),                -- 770000 * 1.1
('VAC065', N'Ty21a', 5, 3, N'Vaccine thương hàn uống sống giảm độc lực', 13, 858000.00),                 -- 780000 * 1.1
('VAC066', N'Imovax Polio', 6, 3, N'Vaccine bại liệt bất hoạt', 5, 869000.00),                          -- 790000 * 1.1
('VAC067', N'Pentaxim', 7, 4, N'Vaccine 5 trong Darm 1 phòng DTP, Hib, Polio', 18, 880000.00),           -- 800000 * 1.1
('VAC068', N'Hexaxim', 8, 4, N'Vaccine 6 trong 1 phòng DTP, Hib, HepB, Polio', 18, 891000.00),            -- 810000 * 1.1
('VAC069', N'Boostrix', 9, 1, N'Vaccine nhắc DTPa cho trẻ lớn và người lớn', 18, 902000.00),              -- 820000 * 1.1
('VAC070', N'Priorix', 10, 2, N'Vaccine sởi, quai bị, rubella (MMR)', 2, 913000.00),                      -- 830000 * 1.1
('VAC071', N'Menactra', 11, 1, N'Vaccine não mô cầu ACYW-135', 8, 924000.00),                            -- 840000 * 1.1
('VAC072', N'Ixiaro', 12, 2, N'Vaccine viêm não Nhật Bản bất hoạt', 6, 935000.00),                       -- 850000 * 1.1
('VAC073', N'Stemirna COVID-19', 13, 2, N'Vaccine COVID-19 mRNA (Trung Quốc)', 14, 946000.00),            -- 860000 * 1.1
('VAC074', N'Zostavax', 14, 1, N'Vaccine zona sống giảm độc lực', 15, 957000.00),                        -- 870000 * 1.1
('VAC075', N'Shingrix', 15, 2, N'Vaccine zona tái tổ hợp', 15, 968000.00),                               -- 880000 * 1.1
('VAC076', N'Tdap-IPV', 16, 4, N'Vaccine phối hợp uốn ván, bạch hầu, ho gà, bại liệt', 18, 979000.00),    -- 890000 * 1.1
('VAC077', N'Twinrix', 17, 3, N'Vaccine phối hợp viêm gan A và B', 19, 990000.00),                       -- 900000 * 1.1
('VAC078', N'Fluarix Tetra', 18, 1, N'Vaccine cúm tứ giá bất hoạt', 16, 1001000.00),                     -- 910000 * 1.1
('VAC079', N'Vaxigrip Tetra', 19, 1, N'Vaccine cúm mùa 4 típ', 16, 1012000.00),                         -- 920000 * 1.1
('VAC080', N'Influvac Tetra', 20, 1, N'Vaccine phòng cúm mùa 4 típ', 16, 1023000.00),                    -- 930000 * 1.1
('VAC081', N'Yellow Fever Vaccine', 1, 1, N'Vaccine sốt vàng da sống giảm độc lực', 20, 1034000.00),      -- 940000 * 1.1
('VAC082', N'IXIARO Pediatric', 2, 2, N'Vaccine viêm não Nhật Bản cho trẻ em', 6, 1045000.00),           -- 950000 * 1.1
('VAC083', N'Heplisav-B', 3, 2, N'Vaccine viêm gan B tái tổ hợp liều cao', 4, 1056000.00),                -- 960000 * 1.1
('VAC084', N'Vivotif', 4, 3, N'Vaccine thương hàn uống', 13, 1067000.00),                                -- 970000 * 1.1
('VAC085', N'Bio-MMR', 5, 2, N'Vaccine MMR (Ấn Độ)', 2, 1078000.00),                                     -- 980000 * 1.1
('VAC086', N'Pentabio', 6, 5, N'Vaccine 5 trong 1 sản xuất tại Indonesia', 18, 1089000.00),              -- 990000 * 1.1
('VAC087', N'Trivalent OPV', 7, 3, N'Vaccine bại liệt uống 3 típ', 5, 1100000.00),                       -- 1000000 * 1.1
('VAC088', N'Bivalent OPV', 8, 2, N'Vaccine bại liệt uống 2 típ', 5, 1111000.00),                        -- 1010000 * 1.1
('VAC089', N'Inovio INO-4800', 9, 2, N'Vaccine COVID-19 DNA (Hoa Kỳ)', 14, 1122000.00),                  -- 1020000 * 1.1
('VAC090', N'Covaxin', 10, 2, N'Vaccine COVID-19 bất hoạt (Ấn Độ)', 14, 1133000.00),                     -- 1030000 * 1.1
('VAC091', N'CoronaVac', 11, 2, N'Vaccine COVID-19 bất hoạt (Trung Quốc)', 14, 1144000.00),              -- 1040000 * 1.1
('VAC092', N'Convidicea', 12, 1, N'Vaccine COVID-19 vector virus (Trung Quốc)', 14, 1155000.00),          -- 1050000 * 1.1
('VAC093', N'Sputnik V', 13, 2, N'Vaccine COVID-19 vector virus (Nga)', 14, 1166000.00),                  -- 1060000 * 1.1
('VAC094', N'Sputnik Light', 14, 1, N'Vaccine COVID-19 vector virus (Nga)', 14, 1177000.00),              -- 1070000 * 1.1
('VAC095', N'Abdala', 15, 3, N'Vaccine COVID-19 protein tái tổ hợp (Cuba)', 14, 1188000.00),              -- 1080000 * 1.1
('VAC096', N'Soberana 02', 16, 2, N'Vaccine COVID-19 protein kết hợp (Cuba)', 14, 1199000.00),            -- 1090000 * 1.1
('VAC097', N'MVC COVID-19', 17, 2, N'Vaccine COVID-19 protein tái tổ hợp (Đài Loan)', 14, 1210000.00),    -- 1100000 * 1.1
('VAC098', N'Nuvaxovid', 18, 2, N'Vaccine COVID-19 protein tái tổ hợp (Novavax)', 14, 1221000.00),        -- 1110000 * 1.1
('VAC099', N'Covovax', 19, 2, N'Vaccine COVID-19 protein tái tổ hợp (Ấn Độ)', 14, 1232000.00),            -- 1120000 * 1.1
('VAC100', N'BBV154 (iNCOVACC)', 20, 2, N'Vaccine COVID-19 dạng xịt mũi (Ấn Độ)', 14, 1243000.00),       -- 1130000 * 1.1
('VAC101', N'Pentavalent Vaccine (WHO)', 1, 3, N'Vaccine 5 trong 1: DTP, Hib, HepB', 18, 1254000.00),     -- 1140000 * 1.1
('VAC102', N'ComBE Five', 2, 3, N'Vaccine 5 trong 1 của Ấn Độ: DTP, Hib, HepB', 18, 154000.00),          -- 140000 * 1.1
('VAC103', N'Dukoral', 3, 2, N'Vaccine phòng tả uống', 21, 220000.00),                                   -- 200000 * 1.1
('VAC104', N'Shanchol', 4, 2, N'Vaccine tả uống bất hoạt (Ấn Độ)', 21, 231000.00),                       -- 210000 * 1.1
('VAC105', N'Euvax-B', 5, 3, N'Vaccine viêm gan B tái tổ hợp (Hàn Quốc)', 4, 198000.00),                 -- 180000 * 1.1
('VAC106', N'GeneVac-B', 6, 3, N'Vaccine viêm gan B tái tổ hợp (Ấn Độ)', 4, 192500.00),                  -- 175000 * 1.1
('VAC107', N'Hepa-B Inactivated', 7, 3, N'Vaccine viêm gan B bất hoạt thế hệ cũ', 4, 176000.00),          -- 160000 * 1.1
('VAC108', N'Hiberix', 8, 1, N'Vaccine phòng Hib', 22, 209000.00),                                       -- 190000 * 1.1
('VAC109', N'ActHIB', 9, 1, N'Vaccine Hib bất hoạt', 22, 187000.00),                                      -- 170000 * 1.1
('VAC110', N'PedvaxHIB', 10, 1, N'Vaccine Hib tái tổ hợp', 22, 203500.00),                               -- 185000 * 1.1
('VAC111', N'Infranrix IPV/Hib', 11, 4, N'Vaccine phối hợp DTPa, Polio, Hib', 18, 275000.00),             -- 250000 * 1.1
('VAC112', N'Vaxelis', 12, 3, N'Vaccine phối hợp DTPa, IPV, Hib, HepB', 18, 286000.00),                  -- 260000 * 1.1
('VAC113', N'Moroctocog Alfa', 13, 1, N'Vaccine thử nghiệm phòng Hemophilia A', 23, 330000.00),           -- 300000 * 1.1
('VAC114', N'MenAfriVac', 14, 1, N'Vaccine não mô cầu nhóm A (dùng ở châu Phi)', 8, 308000.00),           -- 280000 * 1.1
('VAC115', N'Quinvaxem', 15, 3, N'Vaccine 5 trong 1: DTP, Hib, HepB', 18, 165000.00),                    -- 150000 * 1.1
('VAC116', N'Trigene', 16, 2, N'Vaccine viêm gan A bất hoạt', 3, 176000.00),                             -- 160000 * 1.1
('VAC117', N'Avaxim', 17, 2, N'Vaccine viêm gan A bất hoạt', 3, 170500.00),                              -- 155000 * 1.1
('VAC118', N'VAQTA', 18, 2, N'Vaccine viêm gan A bất hoạt (Hoa Kỳ)', 3, 181500.00),                       -- 165000 * 1.1
('VAC119', N'Typhoid Conjugate Vaccine (TCV)', 19, 1, N'Vaccine thương hàn liên hợp', 13, 154000.00),    -- 140000 * 1.1
('VAC120', N'MenQuadfi', 20, 1, N'Vaccine não mô cầu ACYW liên hợp', 8, 187000.00),                      -- 170000 * 1.1
('VAC121', N'Tetavax', 1, 1, N'Vaccine phòng uốn ván', 24, 165000.00),                                    -- 150000 * 1.1
('VAC122', N'Adacel', 2, 1, N'Vaccine phối hợp bạch hầu, ho gà, uốn ván cho người lớn', 18, 10000.00),   -- 160000 * 1.1
('VAC123', N'Quadracel', 3, 4, N'Vaccine phối hợp DTPa-IPV', 18, 198000.00),                             -- 180000 * 1.1
('VAC124', N'Poliorix', 4, 3, N'Vaccine bại liệt bất hoạt', 5, 209000.00),                               -- 190000 * 1.1
('VAC125', N'Oral Polio Vaccine (OPV)', 5, 3, N'Vaccine bại liệt uống Sabin', 5, 187000.00),             -- 170000 * 1.1
('VAC126', N'Trigene Plus', 6, 2, N'Vaccine phối hợp viêm gan A+B', 19, 176000.00),                       -- 160000 * 1.1
('VAC127', N'Hav-Brix', 7, 3, N'Vaccine phối hợp viêm gan A+B', 19, 198000.00),                          -- 180000 * 1.1
('VAC128', N'Fendrix', 8, 4, N'Vaccine viêm gan B dành cho bệnh nhân suy thận', 4, 220000.00),            -- 200000 * 1.1
('VAC129', N'PreHevbrio', 9, 3, N'Vaccine viêm gan B tái tổ hợp ba kháng nguyên', 4, 231000.00),          -- 210000 * 1.1
('VAC130', N'Pandemrix', 10, 1, N'Vaccine cúm đại dịch H1N1', 16, 231000.00),                            -- 210000 * 1.1
('VAC131', N'Celtura', 11, 1, N'Vaccine cúm nuôi cấy trên tế bào MDCK', 16, 220000.00),                  -- 200000 * 1.1
('VAC132', N'Optaflu', 12, 1, N'Vaccine cúm bất hoạt nuôi trên tế bào', 16, 231000.00),                  -- 210000 * 1.1
('VAC133', N'Flucelvax', 13, 1, N'Vaccine cúm bất hoạt nuôi trên tế bào', 16, 209000.00),                -- 190000 * 1.1
('VAC134', N'Fluad', 14, 1, N'Vaccine cúm có bổ trợ MF59', 16, 220000.00),                               -- 200000 * 1.1
('VAC135', N'Afluria', 15, 1, N'Vaccine cúm bất hoạt (Mỹ)', 16, 198000.00),                               -- 180000 * 1.1
('VAC136', N'Celvapan', 16, 2, N'Vaccine cúm đại dịch H1N1 bất hoạt', 16, 209000.00),                    -- 190000 * 1.1
('VAC137', N'Inflexal V', 17, 1, N'Vaccine cúm bất hoạt liposome', 16, 220000.00),                       -- 200000 * 1.1
('VAC138', N'FluLaval', 18, 1, N'Vaccine cúm bất hoạt tứ giá', 16, 231000.00),                           -- 210000 * 1.1
('VAC139', N'Fluvirin', 19, 1, N'Vaccine cúm bất hoạt tam giá', 16, 198000.00),                          -- 180000 * 1.1
('VAC140', N'Nasovac', 20, 1, N'Vaccine cúm sống giảm độc lực dạng xịt mũi', 16, 209000.00),             -- 190000 * 1.1
('VAC141', N'Bioflu', 1, 1, N'Vaccine cúm bất hoạt (Philippines)', 16, 198000.00),                       -- 180000 * 1.1
('VAC142', N'Mutaflor', 2, 1, N'Vaccine sinh học phòng viêm ruột (E. coli Nissle)', 25, 220000.00),       -- 200000 * 1.1
('VAC143', N'Mycobacterium indicus pranii (MIP)', 3, 3, N'Vaccine hỗ trợ điều trị lao', 26, 231000.00),   -- 210000 * 1.1
('VAC144', N'BCG Vaccine', 4, 1, N'Vaccine phòng lao', 26, 198000.00),                                    -- 180000 * 1.1
('VAC145', N'M72/AS01E', 5, 2, N'Vaccine thử nghiệm phòng lao', 26, 242000.00),                          -- 220000 * 1.1
('VAC146', N'SII BCG', 6, 1, N'Vaccine BCG sản xuất bởi Serum Institute', 26, 253000.00),                 -- 230000 * 1.1
('VAC147', N'Biovac BCG', 7, 1, N'Vaccine BCG sản xuất bởi Biovac', 26, 264000.00),                      -- 240000 * 1.1
('VAC148', N'Tubervac', 8, 1, N'Vaccine BCG của Nga', 26, 275000.00),                                   -- 250000 * 1.1
('VAC149', N'PolioSabin IPOL', 9, 3, N'Vaccine bại liệt bất hoạt IPOL', 5, 198000.00),                   -- 180000 * 1.1
('VAC150', N'Monkeypox Vaccine (MVA-BN)', 10, 2, N'Vaccine đậu mùa khỉ', 27, 220000.00),                  -- 200000 * 1.1
('VAC151', N'ACAM2000', 11, 1, N'Vaccine đậu mùa thế hệ mới', 27, 10000.00),                            -- 210000 * 1.1
('VAC152', N'Dryvax', 12, 1, N'Vaccine đậu mùa thế hệ cũ', 27, 220000.00),                               -- 200000 * 1.1
('VAC153', N'Jynneos', 13, 2, N'Vaccine phòng đậu mùa và đậu mùa khỉ', 27, 253000.00),                   -- 230000 * 1.1
('VAC154', N'LC16m8', 14, 1, N'Vaccine đậu mùa sống giảm độc lực (Nhật Bản)', 27, 275000.00),            -- 250000 * 1.1
('VAC155', N'Sabin OPV Monovalent', 15, 2, N'Vaccine bại liệt đơn típ', 5, 198000.00),                   -- 180000 * 1.1
('VAC156', N'Rotavac', 16, 3, N'Vaccine Rotavirus (Ấn Độ)', 11, 275000.00),                              -- 250000 * 1.1
('VAC157', N'Rotavin-M1', 17, 2, N'Vaccine Rotavirus (Việt Nam)', 11, 264000.00),                        -- 240000 * 1.1
('VAC158', N'RotaShield', 18, 3, N'Vaccine Rotavirus thế hệ cũ (rút khỏi thị trường)', 11, 253000.00),   -- 230000 * 1.1
('VAC159', N'Orvax', 19, 2, N'Vaccine Rotavirus thế hệ mới đang thử nghiệm', 11, 275000.00),             -- 250000 * 1.1
('VAC160', N'Bacille de Calmette et Guérin Danish', 20, 1, N'Vaccine BCG chủng Đan Mạch', 26, 242000.00), -- 220000 * 1.1
('VAC161', N'MR Vaccine (Ấn Độ)', 1, 2, N'Vaccine sởi – rubella (Ấn Độ)', 2, 220000.00),                  -- 200000 * 1.1
('VAC162', N'SII MMR', 2, 2, N'Vaccine sởi, quai bị, rubella', 2, 220000.00),                           -- 200000 * 1.1
('VAC163', N'MMVAC', 3, 2, N'Vaccine MMR sản xuất ở Nga', 2, 242000.00),                                 -- 220000 * 1.1
('VAC164', N'Trinovax', 4, 2, N'Vaccine sởi, quai bị, rubella (Việt Nam)', 2, 253000.00),                -- 230000 * 1.1
('VAC165', N'MeasBio', 5, 1, N'Vaccine sởi đơn', 2, 198000.00),                                          -- 180000 * 1.1
('VAC166', N'Measles Vaccine Lirugen', 6, 1, N'Vaccine sởi đơn (Trung Quốc)', 2, 209000.00),             -- 190000 * 1.1
('VAC167', N'Mumpsvax', 7, 1, N'Vaccine quai bị đơn', 2, 220000.00),                                     -- 200000 * 1.1
('VAC168', N'Rudivax', 8, 1, N'Vaccine rubella đơn', 2, 231000.00),                                      -- 210000 * 1.1
('VAC169', N'Ruvax', 9, 1, N'Vaccine rubella đơn (Ấn Độ)', 2, 242000.00),                                -- 220000 * 1.1
('VAC170', N'Ervebo', 10, 1, N'Vaccine Ebola sống giảm độc lực', 28, 253000.00),                         -- 230000 * 1.1
('VAC171', N'Zabdeno', 11, 2, N'Vaccine Ebola Ad26.ZEBOV', 28, 264000.00),                               -- 240000 * 1.1
('VAC172', N'Mvabea', 12, 2, N'Vaccine Ebola MVA-BN-Filo', 28, 275000.00),                               -- 250000 * 1.1
('VAC173', N'VSV-EBOV', 13, 1, N'Vaccine Ebola thử nghiệm (Canada)', 28, 286000.00),                     -- 260000 * 1.1
('VAC174', N'NVX-CoV2373', 14, 2, N'Vaccine COVID-19 protein tái tổ hợp (Novavax)', 14, 297000.00),       -- 270000 * 1.1
('VAC175', N'Convidecia Air', 15, 1, N'Vaccine COVID-19 dạng hít (Trung Quốc)', 14, 308000.00),          -- 280000 * 1.1
('VAC176', N'Sputnik M', 16, 2, N'Vaccine COVID-19 dành cho trẻ em', 14, 319000.00),                     -- 290000 * 1.1
('VAC177', N'BBIBP-CorV', 17, 2, N'Vaccine COVID-19 bất hoạt (Sinopharm)', 14, 330000.00),               -- 300000 * 1.1
('VAC178', N'ZyCoV-D', 18, 3, N'Vaccine COVID-19 DNA (Ấn Độ)', 14, 341000.00),                          -- 310000 * 1.1
('VAC179', N'Patria', 19, 2, N'Vaccine COVID-19 vector virus (Mexico)', 14, 352000.00),                  -- 320000 * 1.1
('VAC180', N'Soberana Plus', 20, 1, N'Vaccine COVID-19 liều nhắc (Cuba)', 14, 363000.00),                -- 330000 * 1.1
('VAC181', N'BBV152 Pediatric', 1, 2, N'Vaccine COVID-19 Covaxin cho trẻ em', 14, 231000.00),            -- 210000 * 1.1
('VAC182', N'SCADI-2019', 2, 2, N'Vaccine COVID-19 thử nghiệm (Trung Quốc)', 14, 242000.00),             -- 220000 * 1.1
('VAC183', N'BNT162b2 Pediatric', 3, 2, N'Vaccine Pfizer COVID-19 cho trẻ 5-11 tuổi', 14, 253000.00),     -- 230000 * 1.1
('VAC184', N'Pfizer BA.4-5 Bivalent', 4, 1, N'Vaccine COVID-19 mRNA nhị giá', 14, 264000.00),            -- 240000 * 1.1
('VAC185', N'Moderna BA.1 Bivalent', 5, 1, N'Vaccine COVID-19 mRNA nhị giá', 14, 275000.00),             -- 250000 * 1.1
('VAC186', N'Comirnaty XBB.1.5', 6, 1, N'Vaccine COVID-19 cập nhật biến thể XBB.1.5', 14, 286000.00),    -- 260000 * 1.1
('VAC187', N'Moderna XBB.1.5', 7, 1, N'Vaccine COVID-19 cập nhật biến thể XBB.1.5', 14, 297000.00),       -- 270000 * 1.1
('VAC188', N'Valneva VLA2001', 8, 2, N'Vaccine COVID-19 bất hoạt (châu Âu)', 14, 308000.00),             -- 280000 * 1.1
('VAC189', N'Corbevax', 9, 2, N'Vaccine COVID-19 protein tái tổ hợp (Ấn Độ)', 14, 319000.00),            -- 290000 * 1.1
('VAC190', N'MVC-COV1901', 10, 2, N'Vaccine COVID-19 protein tái tổ hợp (Đài Loan)', 14, 330000.00),     -- 300000 * 1.1
('VAC191', N'NVSI-06-07', 11, 2, N'Vaccine COVID-19 đa giá (UAE - Trung Quốc)', 14, 341000.00),          -- 310000 * 1.1
('VAC192', N'RecEbo', 12, 2, N'Vaccine Ebola tái tổ hợp', 28, 352000.00),                                -- 320000 * 1.1
('VAC193', N'Hendra Virus Vaccine (Equivac)', 13, 1, N'Vaccine Hendra dành cho ngựa', 29, 363000.00),    -- 330000 * 1.1
('VAC194', N'Nipah Virus Vaccine (rVSV)', 14, 2, N'Vaccine thử nghiệm phòng Nipah', 30, 374000.00),      -- 340000 * 1.1
('VAC195', N'Dengvaxia', 15, 3, N'Vaccine sốt xuất huyết Dengue tái tổ hợp', 31, 385000.00),              
('VAC196', N'Qdenga', 16, 2, N'Vaccine sốt xuất huyết Dengue tứ giá', 31, 396000.00),                   
('VAC197', N'TV003/TV005', 17, 2, N'Vaccine thử nghiệm Dengue sống giảm độc lực', 31, 407000.00),        
('VAC198', N'TAK-003', 18, 2, N'Vaccine Dengue tái tổ hợp (Takeda)', 31, 418000.00),                    
('VAC199', N'CYD-TDV', 19, 3, N'Vaccine Dengue tái tổ hợp (Sanofi)', 31, 429000.00),                    
('VAC200', N'Japanese Encephalitis SA 14-14-2', 20, 2, N'Vaccine viêm não Nhật Bản sống giảm độc lực (Trung Quốc)', 6, 440000.00);


-- Chú thích: MuiThu = thứ tự mũi tiêm, KhoangCachNgay = số ngày sau mũi trước
INSERT INTO PHACDO_TIEM (MaVaccine, MuiThu, KhoangCachNgay, GhiChu)
VALUES
-- VAC001: Viêm gan B (3 mũi: 0 - 1 - 6 tháng)
('VAC001', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC001', 3, 150, N'Mũi 3 sau mũi 2 khoảng 5 tháng'),

-- VAC002: Viêm gan A (2 mũi: 0 - 6 tháng)
('VAC002', 2, 180, N'Mũi 2 sau mũi 1 khoảng 6 tháng'),

-- VAC003: HPV (3 mũi: 0 - 2 - 6 tháng)
('VAC003', 2, 60, N'Mũi 2 sau mũi 1 khoảng 2 tháng'),
('VAC003', 3, 120, N'Mũi 3 sau mũi 2 khoảng 4 tháng'),

-- VAC004: Cúm mùa (1 mũi/năm) → không cần thêm vào

-- VAC005: Cúm H1N1 (1 mũi) → không cần thêm vào

-- VAC006: Lao BCG (1 mũi duy nhất) → không cần thêm vào

-- VAC007: Sởi (2 mũi: 9 tháng, 18 tháng)
('VAC007', 2, 270, N'Mũi 2 sau mũi 1 khoảng 9 tháng'),

-- VAC008: Quai bị (2 mũi: cách nhau ít nhất 1 tháng)
('VAC008', 2, 30, N'Mũi 2 sau mũi 1 ít nhất 1 tháng'),

-- VAC009: Rubella (2 mũi: cách nhau ít nhất 1 tháng)
('VAC009', 2, 30, N'Mũi 2 sau mũi 1 ít nhất 1 tháng'),

-- VAC010: MMR (2 mũi: 12 tháng và 18 tháng)
('VAC010', 2, 180, N'Mũi 2 sau mũi 1 khoảng 6 tháng'),

-- VAC011: Vaccine bạch hầu (3 mũi)
('VAC011', 2, 30, N'Mũi 2 cách mũi 1 sau 1 tháng'),
('VAC011', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),

-- VAC012: Vaccine ho gà (3 mũi)
('VAC012', 2, 30, N'Mũi 2 cách mũi 1 sau 1 tháng'),
('VAC012', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),

-- VAC013: Vaccine uốn ván (5 mũi)
('VAC013', 2, 30, N'Mũi 2 sau mũi 1 một tháng'),
('VAC013', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),
('VAC013', 4, 365, N'Mũi 4 cách mũi 3 sau 1 năm'),
('VAC013', 5, 3650, N'Nhắc lại mỗi 10 năm'),

-- VAC014: Vaccine DPT (bạch hầu - ho gà - uốn ván, 5 mũi)
('VAC014', 2, 30, N'Mũi 2 cách 1 tháng'),
('VAC014', 3, 60, N'Mũi 3 cách mũi 2 sau 2 tháng'),
('VAC014', 4, 180, N'Mũi 4 cách mũi 3 sau 6 tháng'),
('VAC014', 5, 3650, N'Nhắc lại sau 10 năm'),

-- VAC015: Vaccine bại liệt (OPV, 4 mũi)
('VAC015', 2, 30, N'Mũi 2 cách 1 tháng'),
('VAC015', 3, 30, N'Mũi 3 cách mũi 2 sau 1 tháng'),
('VAC015', 4, 365, N'Nhắc lại sau 1 năm'),

-- VAC016: Vaccine bại liệt bất hoạt (IPV, 4 mũi)
('VAC016', 2, 30, N'Mũi 2 cách 1 tháng'),
('VAC016', 3, 60, N'Mũi 3 cách mũi 2 sau 2 tháng'),
('VAC016', 4, 365, N'Nhắc lại sau 1 năm'),

-- VAC017: Vaccine Hib (4 mũi)
('VAC017', 2, 30, N'Mũi 2 cách 1 tháng'),
('VAC017', 3, 60, N'Mũi 3 cách mũi 2 sau 2 tháng'),
('VAC017', 4, 365, N'Nhắc lại sau 1 năm'),

-- VAC018: Vaccine viêm não Nhật Bản (3 mũi)
('VAC018', 2, 7, N'Mũi 2 cách mũi 1 sau 1 tuần'),
('VAC018', 3, 365, N'Mũi 3 cách mũi 2 sau 1 năm'),

-- VAC019: Vaccine thủy đậu (2 mũi)
('VAC019', 2, 90, N'Mũi 2 cách mũi 1 sau 3 tháng'),

-- VAC020: Vaccine COVID-19 Pfizer (2 mũi)
('VAC020', 2, 21, N'Mũi 2 cách mũi 1 sau 21 ngày'),

-- VAC021: Vaccine COVID-19 Moderna (2 mũi)
('VAC021', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC022: Vaccine COVID-19 AstraZeneca (2 mũi)
('VAC022', 2, 84, N'Mũi 2 cách mũi 1 sau 12 tuần'),

-- VAC023: Vaccine COVID-19 Sputnik V (2 mũi)
('VAC023', 2, 21, N'Mũi 2 cách mũi 1 sau 21 ngày'),

-- VAC024: Vaccine COVID-19 Sinopharm (2 mũi)
('VAC024', 2, 21, N'Mũi 2 cách mũi 1 sau 21 ngày'),

-- VAC025: Vaccine COVID-19 Sinovac (2 mũi)
('VAC025', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC026: Vaccine COVID-19 Janssen (1 mũi) → không thêm vì chỉ cần 1 mũi

-- VAC027: Vaccine Rotavirus (3 mũi)
('VAC027', 2, 30, N'Mũi 2 cách 1 tháng'),
('VAC027', 3, 30, N'Mũi 3 cách mũi 2 sau 1 tháng'),

-- VAC028: Vaccine phế cầu (PCV10, 4 mũi)
('VAC028', 2, 60, N'Mũi 2 cách 2 tháng'),
('VAC028', 3, 60, N'Mũi 3 cách mũi 2 sau 2 tháng'),
('VAC028', 4, 365, N'Nhắc lại sau 1 năm'),

-- VAC029: Vaccine phế cầu (PCV13, 4 mũi)
('VAC029', 2, 60, N'Mũi 2 cách 2 tháng'),
('VAC029', 3, 60, N'Mũi 3 cách mũi 2 sau 2 tháng'),
('VAC029', 4, 365, N'Nhắc lại sau 1 năm'),

-- VAC030: Vaccine phế cầu polysaccharide (PPSV23, 1 mũi) → không thêm vì chỉ có 1 mũi

-- VAC031: Viêm màng não mô cầu nhóm A (1 mũi) → không thêm

-- VAC032: Viêm màng não mô cầu nhóm B (2 mũi)
('VAC032', 2, 30, N'Mũi 2 cách mũi 1 sau 1 tháng'),

-- VAC033: Viêm màng não mô cầu nhóm ACWY (1 mũi) → không thêm

-- VAC034: Sốt vàng (1 mũi) → không thêm

-- VAC035: Thương hàn polysaccharide (1 mũi) → không thêm

-- VAC036: Thương hàn sống giảm độc lực (1 mũi) → không thêm

-- VAC037: Dại (Rabies, 5 mũi)
('VAC037', 2, 3, N'Mũi 2 cách mũi 1 sau 3 ngày'),
('VAC037', 3, 7, N'Mũi 3 cách mũi 2 sau 1 tuần'),
('VAC037', 4, 14, N'Mũi 4 cách mũi 3 sau 2 tuần'),
('VAC037', 5, 90, N'Mũi 5 cách mũi 4 sau 3 tháng'),

-- VAC038: Tả (Cholera, 2 mũi)
('VAC038', 2, 14, N'Mũi 2 cách mũi 1 sau 2 tuần'),

-- VAC039: Bệnh than (Anthrax, 3 mũi)
('VAC039', 2, 14, N'Mũi 2 cách mũi 1 sau 2 tuần'),
('VAC039', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),

-- VAC040: Sốt xuất huyết Dengue (3 mũi)
('VAC040', 2, 180, N'Mũi 2 cách mũi 1 sau 6 tháng'),
('VAC040', 3, 365, N'Mũi 3 cách mũi 2 sau 1 năm'),

-- VAC041: Zoster (2 mũi)
('VAC041', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),

-- VAC042: Ebola (2 mũi)
('VAC042', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC043: Marburg (2 mũi)
('VAC043', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC044: MERS-CoV (2 mũi)
('VAC044', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC045: RSV (1 mũi) → không thêm

-- VAC046: Cúm H5N1 (1 mũi) → không thêm

-- VAC047: Cúm H7N9 (1 mũi) → không thêm

-- VAC048: Cúm bất hoạt (1 mũi) → không thêm

-- VAC049: Cúm sống giảm độc lực (1 mũi) → không thêm

-- VAC050: Cúm tái tổ hợp (1 mũi) → không thêm

-- VAC051: Infanrix Hexa (3 mũi)
('VAC051', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),
('VAC051', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),

-- VAC052: M-M-R II (2 mũi)
('VAC052', 2, 180, N'Mũi 2 cách mũi 1 sau 6 tháng'),

-- VAC053: Havrix 1440 (2 mũi)
('VAC053', 2, 180, N'Mũi 2 cách mũi 1 sau 6 tháng'),

-- VAC054: Cervarix (3 mũi)
('VAC054', 2, 30, N'Mũi 2 cách mũi 1 sau 1 tháng'),
('VAC054', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),

-- VAC055: Bexsero (2 mũi)
('VAC055', 2, 30, N'Mũi 2 cách mũi 1 sau 1 tháng'),

-- VAC056: Menveo (1 mũi) → không thêm

-- VAC057: RabAvert (5 mũi)
('VAC057', 2, 3, N'Mũi 2 cách mũi 1 sau 3 ngày'),
('VAC057', 3, 7, N'Mũi 3 cách mũi 2 sau 1 tuần'),
('VAC057', 4, 14, N'Mũi 4 cách mũi 3 sau 2 tuần'),
('VAC057', 5, 90, N'Mũi 5 cách mũi 4 sau 3 tháng'),

-- VAC058: Varivax (2 mũi)
('VAC058', 2, 90, N'Mũi 2 cách mũi 1 sau 3 tháng'),

-- VAC059: Rotarix (2 mũi)
('VAC059', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),

-- VAC060: RotaTeq (3 mũi)
('VAC060', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),
('VAC060', 3, 60, N'Mũi 3 cách mũi 2 sau 2 tháng'),

-- VAC061: Synflorix (3 mũi)
('VAC061', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),
('VAC061', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),

-- VAC062: Gardasil 9 (3 mũi)
('VAC062', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),
('VAC062', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),

-- VAC063: Engerix-B (3 mũi)
('VAC063', 2, 30, N'Mũi 2 cách mũi 1 sau 1 tháng'),
('VAC063', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),

-- VAC064: Typhim Vi (1 mũi) → không thêm

-- VAC065: Ty21a (3 mũi)
('VAC065', 2, 2, N'Mũi 2 cách mũi 1 sau 2 ngày'),
('VAC065', 3, 2, N'Mũi 3 cách mũi 2 sau 2 ngày'),

-- VAC066: Imovax Polio (3 mũi)
('VAC066', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),
('VAC066', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),

-- VAC067: Pentaxim (4 mũi)
('VAC067', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),
('VAC067', 3, 60, N'Mũi 3 cách mũi 2 sau 2 tháng'),
('VAC067', 4, 180, N'Mũi 4 cách mũi 3 sau 6 tháng'),

-- VAC068: Hexaxim (4 mũi)
('VAC068', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),
('VAC068', 3, 60, N'Mũi 3 cách mũi 2 sau 2 tháng'),
('VAC068', 4, 180, N'Mũi 4 cách mũi 3 sau 6 tháng'),

-- VAC069: Boostrix (1 mũi) → không thêm

-- VAC070: Priorix (2 mũi)
('VAC070', 2, 180, N'Mũi 2 cách mũi 1 sau 6 tháng'),

-- VAC071: Menactra (1 mũi) → không thêm

-- VAC072: Ixiaro (2 mũi)
('VAC072', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC073: Stemirna COVID-19 (2 mũi)
('VAC073', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC074: Zostavax (1 mũi) → không thêm

-- VAC075: Shingrix (2 mũi)
('VAC075', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),

-- VAC076: Tdap-IPV (4 mũi)
('VAC076', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),
('VAC076', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),
('VAC076', 4, 365, N'Mũi 4 cách mũi 3 sau 1 năm'),

-- VAC077: Twinrix (3 mũi)
('VAC077', 2, 30, N'Mũi 2 cách mũi 1 sau 1 tháng'),
('VAC077', 3, 180, N'Mũi 3 cách mũi 2 sau 6 tháng'),

-- VAC078: Fluarix Tetra (1 mũi) → không thêm

-- VAC079: Vaxigrip Tetra (1 mũi) → không thêm

-- VAC080: Influvac Tetra (1 mũi) → không thêm

-- VAC081: Yellow Fever Vaccine (1 mũi) → không thêm

-- VAC082: IXIARO Pediatric (2 mũi)
('VAC082', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC083: Heplisav-B (2 mũi)
('VAC083', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC084: Vivotif (3 mũi)
('VAC084', 2, 2, N'Mũi 2 cách mũi 1 sau 2 ngày'),
('VAC084', 3, 2, N'Mũi 3 cách mũi 2 sau 2 ngày'),

-- VAC085: Bio-MMR (2 mũi)
('VAC085', 2, 180, N'Mũi 2 cách mũi 1 sau 6 tháng'),

-- VAC086: Pentabio (5 mũi)
('VAC086', 2, 60, N'Mũi 2 cách mũi 1 sau 2 tháng'),
('VAC086', 3, 60, N'Mũi 3 cách mũi 2 sau 2 tháng'),
('VAC086', 4, 180, N'Mũi 4 cách mũi 3 sau 6 tháng'),
('VAC086', 5, 365, N'Mũi 5 cách mũi 4 sau 1 năm'),

-- VAC087: Trivalent OPV (3 mũi)
('VAC087', 2, 30, N'Mũi 2 cách mũi 1 sau 1 tháng'),
('VAC087', 3, 30, N'Mũi 3 cách mũi 2 sau 1 tháng'),

-- VAC088: Bivalent OPV (2 mũi)
('VAC088', 2, 30, N'Mũi 2 cách mũi 1 sau 1 tháng'),

-- VAC089: Inovio INO-4800 (2 mũi)
('VAC089', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC090: Covaxin (2 mũi)
('VAC090', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC091: CoronaVac (2 mũi)
('VAC091', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC092: Convidicea (1 mũi) → không thêm

-- VAC093: Sputnik V (2 mũi)
('VAC093', 2, 21, N'Mũi 2 cách mũi 1 sau 21 ngày'),

-- VAC094: Sputnik Light (1 mũi) → không thêm

-- VAC095: Abdala (3 mũi)
('VAC095', 2, 14, N'Mũi 2 cách mũi 1 sau 2 tuần'),
('VAC095', 3, 14, N'Mũi 3 cách mũi 2 sau 2 tuần'),

-- VAC096: Soberana 02 (2 mũi)
('VAC096', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC097: MVC COVID-19 (2 mũi)
('VAC097', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC098: Nuvaxovid (2 mũi)
('VAC098', 2, 21, N'Mũi 2 cách mũi 1 sau 21 ngày'),

-- VAC099: Covovax (2 mũi)
('VAC099', 2, 21, N'Mũi 2 cách mũi 1 sau 21 ngày'),

-- VAC100: BBV154 (2 mũi)
('VAC100', 2, 28, N'Mũi 2 cách mũi 1 sau 28 ngày'),

-- VAC101: Pentavalent Vaccine (WHO) (3 mũi: 0 - 1 - 6 tháng)
('VAC101', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC101', 3, 180, N'Mũi 3 sau mũi 2 khoảng 6 tháng'),

-- VAC102: ComBE Five (3 mũi: 0 - 1 - 6 tháng)
('VAC102', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC102', 3, 180, N'Mũi 3 sau mũi 2 khoảng 6 tháng'),

-- VAC103: Dukoral (2 mũi: 0 - 2 tuần)
('VAC103', 2, 14, N'Mũi 2 sau mũi 1 khoảng 2 tuần'),

-- VAC104: Shanchol (2 mũi: 0 - 2 tuần)
('VAC104', 2, 14, N'Mũi 2 sau mũi 1 khoảng 2 tuần'),

-- VAC105: Euvax-B (3 mũi: 0 - 1 - 6 tháng)
('VAC105', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC105', 3, 180, N'Mũi 3 sau mũi 2 khoảng 6 tháng'),

-- VAC106: GeneVac-B (3 mũi: 0 - 1 - 6 tháng)
('VAC106', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC106', 3, 180, N'Mũi 3 sau mũi 2 khoảng 6 tháng'),

-- VAC107: Hepa-B Inactivated (3 mũi: 0 - 1 - 6 tháng)
('VAC107', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC107', 3, 180, N'Mũi 3 sau mũi 2 khoảng 6 tháng'),

-- VAC108: Hiberix (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC109: ActHIB (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC110: PedvaxHIB (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC111: Infranrix IPV/Hib (4 mũi: 0 - 1 - 2 - 6 tháng)
('VAC111', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC111', 3, 60, N'Mũi 3 sau mũi 2 khoảng 2 tháng'),
('VAC111', 4, 180, N'Mũi 4 sau mũi 3 khoảng 6 tháng'),

-- VAC112: Vaxelis (3 mũi: 0 - 1 - 6 tháng)
('VAC112', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC112', 3, 180, N'Mũi 3 sau mũi 2 khoảng 6 tháng'),

-- VAC113: Moroctocog Alfa (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC114: MenAfriVac (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC115: Quinvaxem (3 mũi: 0 - 1 - 6 tháng)
('VAC115', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC115', 3, 180, N'Mũi 3 sau mũi 2 khoảng 6 tháng'),

-- VAC116: Trigene (2 mũi: 0 - 6 tháng)
('VAC116', 2, 180, N'Mũi 2 sau mũi 1 khoảng 6 tháng'),

-- VAC117: Avaxim (2 mũi: 0 - 6 tháng)
('VAC117', 2, 180, N'Mũi 2 sau mũi 1 khoảng 6 tháng'),

-- VAC118: VAQTA (2 mũi: 0 - 6 tháng)
('VAC118', 2, 180, N'Mũi 2 sau mũi 1 khoảng 6 tháng'),

-- VAC119: Typhoid Conjugate Vaccine (TCV) (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC120: MenQuadfi (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC121: Tetavax (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC122: Adacel (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC123: Quadracel (4 mũi: 0 - 1 - 2 - 6 tháng)
('VAC123', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC123', 3, 60, N'Mũi 3 sau mũi 2 khoảng 2 tháng'),
('VAC123', 4, 180, N'Mũi 4 sau mũi 3 khoảng 6 tháng'),

-- VAC124: Poliorix (3 mũi: 0 - 2 - 12 tháng)
('VAC124', 2, 60, N'Mũi 2 sau mũi 1 khoảng 2 tháng'),
('VAC124', 3, 365, N'Mũi 3 sau mũi 2 khoảng 12 tháng'),

-- VAC125: Oral Polio Vaccine (OPV) (3 mũi: 0 - 2 - 12 tháng)
('VAC125', 2, 60, N'Mũi 2 sau mũi 1 khoảng 2 tháng'),
('VAC125', 3, 365, N'Mũi 3 sau mũi 2 khoảng 12 tháng'),

-- VAC126: Trigene Plus (2 mũi: 0 - 6 tháng)
('VAC126', 2, 180, N'Mũi 2 sau mũi 1 khoảng 6 tháng'),

-- VAC127: Hav-Brix (3 mũi: 0 - 1 - 6 tháng)
('VAC127', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC127', 3, 180, N'Mũi 3 sau mũi 2 khoảng 6 tháng'),

-- VAC128: Fendrix (4 mũi: 0 - 1 - 2 - 6 tháng)
('VAC128', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC128', 3, 60, N'Mũi 3 sau mũi 2 khoảng 2 tháng'),
('VAC128', 4, 180, N'Mũi 4 sau mũi 3 khoảng 6 tháng'),

-- VAC129: PreHevbrio (3 mũi: 0 - 1 - 6 tháng)
('VAC129', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC129', 3, 180, N'Mũi 3 sau mũi 2 khoảng 6 tháng'),

-- VAC130: Pandemrix (1 mũi/năm)
-- Không cần ghi phác đồ mũi 2

-- VAC131: Celtura (1 mũi/năm)
-- Không cần ghi phác đồ mũi 2

-- VAC132: Optaflu (1 mũi/năm)
-- Không cần ghi phác đồ mũi 2

-- VAC133: Flucelvax (1 mũi/năm)
-- Không cần ghi phác đồ mũi 2

-- VAC134: Fluad (1 mũi/năm)
-- Không cần ghi phác đồ mũi 2

-- VAC135: Afluria (1 mũi/năm)
-- Không cần ghi phác đồ mũi 2

-- VAC136: Celvapan (2 mũi: 0 - 1 tháng)
('VAC136', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),

-- VAC137: Inflexal V (1 mũi/năm)
-- Không cần ghi phác đồ mũi 2

-- VAC138: FluLaval (1 mũi/năm)
-- Không cần ghi phác đồ mũi 2

-- VAC139: Fluvirin (1 mũi/năm)
-- Không cần ghi phác đồ mũi 2

-- VAC140: Nasovac (1 mũi/năm)
-- Không cần ghi phác đồ mũi 2

-- VAC141: Bioflu (1 mũi/năm)
-- Không cần ghi phác đồ mũi 2

-- VAC142: Mutaflor (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC143: Mycobacterium indicus pranii (MIP) (3 mũi: 0 - 1 - 6 tháng)
('VAC143', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),
('VAC143', 3, 180, N'Mũi 3 sau mũi 2 khoảng 6 tháng'),

-- VAC144: BCG Vaccine (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC145: M72/AS01E (2 mũi: 0 - 2 tháng)
('VAC145', 2, 60, N'Mũi 2 sau mũi 1 khoảng 2 tháng'),

-- VAC146: SII BCG (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC147: Biovac BCG (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC148: Tubervac (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC149: PolioSabin IPOL (3 mũi: 0 - 2 - 12 tháng)
('VAC149', 2, 60, N'Mũi 2 sau mũi 1 khoảng 2 tháng'),
('VAC149', 3, 365, N'Mũi 3 sau mũi 2 khoảng 12 tháng'),

-- VAC150: Monkeypox Vaccine (MVA-BN) (2 mũi: 0 - 4 tuần)
('VAC150', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC151: ACAM2000 (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC152: Dryvax (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC153: Jynneos (2 mũi: 0 - 4 tuần)
('VAC153', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC154: LC16m8 (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC155: Sabin OPV Monovalent (2 mũi: 0 - 4 tuần)
('VAC155', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC156: Rotavac (3 mũi: 0 - 4 - 8 tuần)
('VAC156', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),
('VAC156', 3, 56, N'Mũi 3 sau mũi 2 khoảng 8 tuần'),

-- VAC157: Rotavin-M1 (2 mũi: 0 - 4 tuần)
('VAC157', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC158: RotaShield (3 mũi: 0 - 4 - 8 tuần) – thế hệ cũ
('VAC158', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),
('VAC158', 3, 56, N'Mũi 3 sau mũi 2 khoảng 8 tuần'),

-- VAC159: Orvax (2 mũi: 0 - 4 tuần)
('VAC159', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC160: BCG Danish (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC161: MR Vaccine (Ấn Độ) (2 mũi: 0 - 1 tháng)
('VAC161', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),

-- VAC162: SII MMR (2 mũi: 0 - 1 tháng)
('VAC162', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),

-- VAC163: MMVAC (2 mũi: 0 - 1 tháng)
('VAC163', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),

-- VAC164: Trinovax (2 mũi: 0 - 1 tháng)
('VAC164', 2, 30, N'Mũi 2 sau mũi 1 khoảng 1 tháng'),

-- VAC165: MeasBio (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC166: Measles Vaccine Lirugen (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC167: Mumpsvax (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC168: Rudivax (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC169: Ruvax (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC170: Ervebo (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC171: Zabdeno (2 mũi: 0 - 8 tuần)
('VAC171', 2, 56, N'Mũi 2 sau mũi 1 khoảng 8 tuần'),

-- VAC172: Mvabea (2 mũi: 0 - 8 tuần)
('VAC172', 2, 56, N'Mũi 2 sau mũi 1 khoảng 8 tuần'),

-- VAC173: VSV-EBOV (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC174: NVX-CoV2373 (2 mũi: 0 - 3 tuần)
('VAC174', 2, 21, N'Mũi 2 sau mũi 1 khoảng 3 tuần'),

-- VAC175: Convidecia Air (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC176: Sputnik M (2 mũi: 0 - 3 tuần)
('VAC176', 2, 21, N'Mũi 2 sau mũi 1 khoảng 3 tuần'),

-- VAC177: BBIBP-CorV (2 mũi: 0 - 4 tuần)
('VAC177', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC178: ZyCoV-D (3 mũi: 0 - 4 - 8 tuần)
('VAC178', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),
('VAC178', 3, 56, N'Mũi 3 sau mũi 2 khoảng 8 tuần'),

-- VAC179: Patria (2 mũi: 0 - 4 tuần)
('VAC179', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC180: Soberana Plus (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC181: BBV152 Pediatric (2 mũi: 0 - 4 tuần)
('VAC181', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC182: SCADI-2019 (2 mũi: 0 - 4 tuần)
('VAC182', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC183: BNT162b2 Pediatric (2 mũi: 0 - 3 tuần)
('VAC183', 2, 21, N'Mũi 2 sau mũi 1 khoảng 3 tuần'),

-- VAC184: Pfizer BA.4-5 Bivalent (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC185: Moderna BA.1 Bivalent (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC186: Comirnaty XBB.1.5 (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC187: Moderna XBB.1.5 (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC188: Valneva VLA2001 (2 mũi: 0 - 4 tuần)
('VAC188', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC189: Corbevax (2 mũi: 0 - 4 tuần)
('VAC189', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC190: MVC-COV1901 (2 mũi: 0 - 4 tuần)
('VAC190', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC191: NVSI-06-07 (2 mũi: 0 - 4 tuần)
('VAC191', 2, 28, N'Mũi 2 sau mũi 1 khoảng 4 tuần'),

-- VAC192: RecEbo (2 mũi: 0 - 8 tuần)
('VAC192', 2, 56, N'Mũi 2 sau mũi 1 khoảng 8 tuần'),

-- VAC193: Hendra Virus Vaccine (Equivac) (1 mũi duy nhất)
-- Không cần ghi phác đồ mũi 2

-- VAC194: Nipah Virus Vaccine (rVSV) (2 mũi: 0 - 8 tuần)
('VAC194', 2, 56, N'Mũi 2 sau mũi 1 khoảng 8 tuần'),

-- VAC195: Dengvaxia (3 mũi: 0 - 6 - 12 tháng)
('VAC195', 2, 180, N'Mũi 2 sau mũi 1 khoảng 6 tháng'),
('VAC195', 3, 365, N'Mũi 3 sau mũi 2 khoảng 12 tháng'),

-- VAC196: Qdenga (2 mũi: 0 - 6 tháng)
('VAC196', 2, 180, N'Mũi 2 sau mũi 1 khoảng 6 tháng'),

-- VAC197: TV003/TV005 (2 mũi: 0 - 6 tháng)
('VAC197', 2, 180, N'Mũi 2 sau mũi 1 khoảng 6 tháng'),

-- VAC198: TAK-003 (2 mũi: 0 - 6 tháng)
('VAC198', 2, 180, N'Mũi 2 sau mũi 1 khoảng 6 tháng'),

-- VAC199: CYD-TDV (3 mũi: 0 - 6 - 12 tháng)
('VAC199', 2, 180, N'Mũi 2 sau mũi 1 khoảng 6 tháng'),
('VAC199', 3, 365, N'Mũi 3 sau mũi 2 khoảng 12 tháng'),

-- VAC200: Japanese Encephalitis SA 14-14-2 (2 mũi: 0 - 12 tháng)
('VAC200', 2, 365, N'Mũi 2 sau mũi 1 khoảng 12 tháng');



INSERT INTO LO_VACCINE (MaLo, MaVaccine, TinhTrang, HanSuDung, SoLuongNhap, DaSuDung, DonGia)
VALUES
('LO001', 'VAC101', N'Thành công', '2025-12-31', 100, 20, 150000),
('LO002', 'VAC102', N'Thành công', '2025-11-30', 120, 50, 140000),
('LO003', 'VAC103', N'Hết hạn sử dụng', '2024-01-15', 80, 80, 200000),
('LO004', 'VAC104', N'Thành công', '2025-08-20', 90, 10, 210000),
('LO005', 'VAC105', N'Thành công', '2026-03-10', 150, 50, 180000),
('LO006', 'VAC106', N'Lỗi', '2025-10-15', 50, 0, 175000),
('LO007', 'VAC107', N'Thành công', '2025-09-30', 200, 100, 160000),
('LO008', 'VAC108', N'Thành công', '2026-02-28', 180, 20, 190000),
('LO009', 'VAC109', N'Đã hết vaccine', '2025-07-15', 100, 100, 170000),
('LO010', 'VAC110', N'Thành công', '2026-05-10', 120, 30, 185000),

('LO011', 'VAC111', N'Thành công', '2025-12-10', 80, 10, 250000),
('LO012', 'VAC112', N'Thành công', '2025-11-20', 100, 20, 260000),
('LO013', 'VAC113', N'Thành công', '2026-01-15', 50, 5, 300000),
('LO014', 'VAC114', N'Thành công', '2026-03-25', 70, 10, 280000),
('LO015', 'VAC115', N'Hết hạn sử dụng', '2024-06-01', 100, 100, 150000),
('LO016', 'VAC116', N'Thành công', '2025-10-30', 120, 50, 160000),
('LO017', 'VAC117', N'Thành công', '2025-09-25', 90, 20, 155000),
('LO018', 'VAC118', N'Thành công', '2026-04-15', 110, 30, 165000),
('LO019', 'VAC119', N'Thành công', '2025-08-05', 80, 10, 140000),
('LO020', 'VAC120', N'Thành công', '2026-01-20', 150, 40, 170000),

('LO021', 'VAC121', N'Thành công', '2027-12-31', 200, 50, 150000),
('LO022', 'VAC122', N'Thành công', '2026-02-28', 180, 20, 160000),
('LO023', 'VAC123', N'Thành công', '2026-03-30', 90, 10, 180000),
('LO024', 'VAC124', N'Thành công', '2026-09-20', 100, 20, 190000),
('LO025', 'VAC125', N'Thành công', '2026-05-10', 150, 40, 170000),
('LO026', 'VAC126', N'Thành công', '2025-11-25', 120, 30, 160000),
('LO027', 'VAC127', N'Lỗi', '2025-08-15', 50, 0, 180000),
('LO028', 'VAC128', N'Thành công', '2026-06-01', 80, 10, 200000),
('LO029', 'VAC129', N'Thành công', '2025-09-30', 100, 20, 190000),
('LO030', 'VAC130', N'Thành công', '2026-01-15', 120, 40, 210000),

('LO031', 'VAC131', N'Thành công', '2025-10-10', 130, 30, 200000),
('LO032', 'VAC132', N'Thành công', '2026-02-28', 140, 50, 210000),
('LO033', 'VAC133', N'Thành công', '2025-12-15', 120, 20, 190000),
('LO034', 'VAC134', N'Thành công', '2026-03-20', 100, 10, 200000),
('LO035', 'VAC135', N'Thành công', '2025-08-30', 90, 20, 180000),
('LO036', 'VAC136', N'Thành công', '2026-04-10', 110, 30, 190000),
('LO037', 'VAC137', N'Thành công', '2025-12-05', 100, 15, 200000),
('LO038', 'VAC138', N'Thành công', '2026-01-30', 120, 25, 210000),
('LO039', 'VAC139', N'Đã hết vaccine', '2025-09-01', 80, 80, 170000),
('LO040', 'VAC140', N'Thành công', '2026-03-15', 100, 20, 180000),

('LO041', 'VAC141', N'Thành công', '2025-12-20', 150, 30, 190000),
('LO042', 'VAC142', N'Thành công', '2026-05-10', 100, 20, 180000),
('LO043', 'VAC143', N'Thành công', '2025-10-30', 80, 10, 200000),
('LO044', 'VAC144', N'Thành công', '2026-01-25', 90, 15, 210000),
('LO045', 'VAC145', N'Hết hạn sử dụng', '2024-05-20', 70, 70, 220000),
('LO046', 'VAC146', N'Thành công', '2026-06-15', 100, 20, 200000),
('LO047', 'VAC147', N'Thành công', '2025-11-10', 80, 10, 190000),
('LO048', 'VAC148', N'Thành công', '2026-02-28', 100, 25, 210000),
('LO049', 'VAC149', N'Thành công', '2025-09-30', 90, 20, 180000),
('LO050', 'VAC150', N'Thành công', '2026-03-20', 120, 30, 200000),

('LO051', 'VAC151', N'Thành công', '2026-02-28', 80, 20, 220000),
('LO052', 'VAC152', N'Thành công', '2025-12-15', 70, 10, 210000),
('LO053', 'VAC153', N'Thành công', '2026-05-10', 90, 15, 230000),
('LO054', 'VAC154', N'Thành công', '2025-11-30', 100, 30, 200000),
('LO055', 'VAC155', N'Thành công', '2025-09-15', 120, 50, 180000),
('LO056', 'VAC156', N'Thành công', '2026-03-20', 110, 40, 250000),
('LO057', 'VAC157', N'Thành công', '2025-12-05', 80, 20, 240000),
('LO058', 'VAC158', N'Hết hạn sử dụng', '2024-06-01', 70, 70, 230000),
('LO059', 'VAC159', N'Thành công', '2026-01-25', 90, 30, 250000),
('LO060', 'VAC160', N'Thành công', '2025-10-30', 100, 40, 220000),

('LO061', 'VAC161', N'Thành công', '2026-04-15', 120, 50, 210000),
('LO062', 'VAC162', N'Thành công', '2025-09-20', 100, 20, 200000),
('LO063', 'VAC163', N'Thành công', '2026-06-01', 110, 40, 220000),
('LO064', 'VAC164', N'Thành công', '2025-11-10', 90, 15, 230000),
('LO065', 'VAC165', N'Thành công', '2025-12-31', 80, 20, 180000),
('LO066', 'VAC166', N'Thành công', '2026-02-28', 100, 30, 190000),
('LO067', 'VAC167', N'Thành công', '2026-03-25', 120, 50, 200000),
('LO068', 'VAC168', N'Thành công', '2025-10-15', 90, 10, 210000),
('LO069', 'VAC169', N'Thành công', '2026-01-20', 110, 40, 220000),
('LO070', 'VAC170', N'Thành công', '2025-09-30', 100, 30, 230000),

('LO071', 'VAC171', N'Thành công', '2026-05-10', 120, 50, 240000),
('LO072', 'VAC172', N'Thành công', '2025-12-20', 100, 20, 250000),
('LO073', 'VAC173', N'Thành công', '2026-03-15', 80, 15, 260000),
('LO074', 'VAC174', N'Thành công', '2025-11-30', 90, 20, 270000),
('LO075', 'VAC175', N'Thành công', '2026-06-01', 100, 30, 280000),
('LO076', 'VAC176', N'Thành công', '2025-10-10', 110, 40, 290000),
('LO077', 'VAC177', N'Thành công', '2026-01-15', 120, 50, 300000),
('LO078', 'VAC178', N'Thành công', '2025-09-25', 90, 30, 310000),
('LO079', 'VAC179', N'Thành công', '2026-02-28', 100, 40, 320000),
('LO080', 'VAC180', N'Thành công', '2025-12-31', 110, 50, 330000),

('LO081', 'VAC181', N'Thành công', '2026-03-20', 90, 30, 210000),
('LO082', 'VAC182', N'Thành công', '2025-11-10', 100, 40, 220000),
('LO083', 'VAC183', N'Thành công', '2026-04-15', 120, 50, 230000),
('LO084', 'VAC184', N'Thành công', '2025-10-30', 110, 20, 240000),
('LO085', 'VAC185', N'Thành công', '2026-06-01', 100, 40, 250000),
('LO086', 'VAC186', N'Thành công', '2025-09-20', 90, 30, 260000),
('LO087', 'VAC187', N'Thành công', '2026-01-25', 120, 50, 270000),
('LO088', 'VAC188', N'Thành công', '2025-12-10', 100, 20, 280000),
('LO089', 'VAC189', N'Thành công', '2026-02-28', 110, 30, 290000),
('LO090', 'VAC190', N'Thành công', '2025-10-15', 90, 10, 300000),

('LO091', 'VAC191', N'Thành công', '2026-03-15', 100, 40, 310000),
('LO092', 'VAC192', N'Thành công', '2025-09-30', 110, 50, 320000),
('LO093', 'VAC193', N'Thành công', '2026-01-20', 80, 20, 330000),
('LO094', 'VAC194', N'Thành công', '2025-11-05', 90, 30, 340000),
('LO095', 'VAC195', N'Thành công', '2026-05-10', 100, 40, 350000),
('LO096', 'VAC196', N'Thành công', '2025-12-15', 120, 50, 360000),
('LO097', 'VAC197', N'Thành công', '2026-03-25', 110, 30, 370000),
('LO098', 'VAC198', N'Thành công', '2025-09-20', 90, 20, 380000),
('LO099', 'VAC199', N'Thành công', '2026-01-30', 100, 40, 390000),
('LO100', 'VAC200', N'Thành công', '2025-10-10', 120, 50, 400000),

('LO101', 'VAC001', N'Thành công', '2026-03-20', 100, 30, 150000),
('LO102', 'VAC002', N'Thành công', '2025-12-15', 120, 40, 160000),
('LO103', 'VAC003', N'Thành công', '2026-01-10', 90, 20, 170000),
('LO104', 'VAC005', N'Thành công', '2025-10-30', 110, 50, 180000),
('LO105', 'VAC006', N'Thành công', '2026-05-01', 80, 15, 190000),
('LO106', 'VAC007', N'Thành công', '2025-09-20', 120, 60, 200000),
('LO107', 'VAC008', N'Thành công', '2026-02-28', 100, 40, 210000),
('LO108', 'VAC009', N'Hết hạn sử dụng', '2024-06-01', 90, 90, 220000),
('LO109', 'VAC010', N'Thành công', '2026-04-15', 110, 30, 230000),
('LO110', 'VAC011', N'Thành công', '2025-12-10', 100, 20, 240000),

('LO111', 'VAC012', N'Thành công', '2026-06-01', 120, 50, 250000),
('LO112', 'VAC013', N'Thành công', '2025-11-15', 90, 25, 260000),
('LO113', 'VAC014', N'Thành công', '2026-01-20', 100, 40, 270000),
('LO114', 'VAC015', N'Thành công', '2025-09-30', 110, 30, 280000),
('LO115', 'VAC016', N'Thành công', '2026-03-25', 80, 20, 290000),
('LO116', 'VAC017', N'Thành công', '2025-10-10', 100, 30, 300000),
('LO117', 'VAC018', N'Thành công', '2026-02-28', 120, 50, 310000),
('LO118', 'VAC019', N'Thành công', '2025-12-31', 90, 20, 320000),
('LO119', 'VAC020', N'Thành công', '2026-05-10', 100, 40, 330000),
('LO120', 'VAC021', N'Thành công', '2025-09-15', 110, 30, 340000),

('LO121', 'VAC022', N'Thành công', '2026-03-20', 120, 50, 350000),
('LO122', 'VAC023', N'Thành công', '2025-11-05', 90, 20, 360000),
('LO123', 'VAC024', N'Thành công', '2026-01-30', 100, 40, 370000),
('LO124', 'VAC025', N'Thành công', '2025-10-20', 110, 50, 380000),
('LO125', 'VAC026', N'Thành công', '2026-04-15', 120, 30, 390000),
('LO126', 'VAC027', N'Thành công', '2025-12-05', 100, 20, 400000),
('LO127', 'VAC028', N'Thành công', '2026-06-01', 90, 15, 410000),
('LO128', 'VAC029', N'Thành công', '2025-09-25', 100, 30, 420000),
('LO129', 'VAC030', N'Thành công', '2026-01-15', 110, 40, 430000),
('LO130', 'VAC031', N'Thành công', '2025-12-20', 120, 50, 440000),

('LO131', 'VAC032', N'Thành công', '2026-03-10', 90, 20, 450000),
('LO132', 'VAC033', N'Thành công', '2025-10-30', 100, 40, 460000),
('LO133', 'VAC034', N'Thành công', '2026-02-25', 110, 50, 470000),
('LO134', 'VAC035', N'Thành công', '2025-09-10', 120, 60, 480000),
('LO135', 'VAC036', N'Thành công', '2026-05-20', 100, 40, 490000),
('LO136', 'VAC037', N'Thành công', '2025-11-15', 90, 20, 500000),
('LO137', 'VAC038', N'Thành công', '2026-01-10', 120, 50, 510000),
('LO138', 'VAC039', N'Thành công', '2025-10-05', 100, 30, 520000),
('LO139', 'VAC040', N'Thành công', '2026-03-25', 110, 40, 530000),
('LO140', 'VAC041', N'Thành công', '2025-12-10', 90, 20, 540000),

('LO141', 'VAC042', N'Thành công', '2026-02-28', 100, 40, 550000),
('LO142', 'VAC043', N'Thành công', '2025-09-15', 120, 50, 560000),
('LO143', 'VAC044', N'Thành công', '2026-05-10', 90, 30, 570000),
('LO144', 'VAC045', N'Thành công', '2025-11-30', 100, 40, 580000),
('LO145', 'VAC046', N'Thành công', '2026-01-20', 110, 50, 590000),
('LO146', 'VAC047', N'Thành công', '2025-10-25', 120, 60, 600000),
('LO147', 'VAC048', N'Thành công', '2026-03-15', 100, 30, 610000),
('LO148', 'VAC049', N'Thành công', '2025-12-05', 90, 20, 620000),
('LO149', 'VAC050', N'Thành công', '2026-04-10', 110, 40, 630000),
('LO150', 'VAC051', N'Thành công', '2025-09-30', 120, 50, 640000),

('LO151', 'VAC052', N'Thành công', '2026-01-15', 100, 30, 650000),
('LO152', 'VAC053', N'Thành công', '2025-12-20', 90, 20, 660000),
('LO153', 'VAC054', N'Thành công', '2026-03-25', 110, 40, 670000),
('LO154', 'VAC055', N'Thành công', '2025-09-25', 120, 50, 680000),
('LO155', 'VAC056', N'Thành công', '2026-02-28', 100, 30, 690000),
('LO156', 'VAC057', N'Thành công', '2025-11-15', 90, 20, 700000),
('LO157', 'VAC058', N'Hết hạn sử dụng', '2024-07-01', 80, 80, 710000),
('LO158', 'VAC059', N'Thành công', '2026-05-05', 110, 40, 720000),
('LO159', 'VAC060', N'Thành công', '2025-10-10', 120, 50, 730000),
('LO160', 'VAC061', N'Thành công', '2026-03-10', 100, 30, 740000),

('LO161', 'VAC062', N'Thành công', '2025-12-25', 90, 20, 750000),
('LO162', 'VAC063', N'Thành công', '2026-01-30', 110, 40, 760000),
('LO163', 'VAC064', N'Thành công', '2025-09-15', 120, 50, 770000),
('LO164', 'VAC065', N'Thành công', '2026-04-20', 100, 30, 780000),
('LO165', 'VAC066', N'Thành công', '2025-11-05', 90, 20, 790000),
('LO166', 'VAC067', N'Thành công', '2026-06-01', 110, 40, 800000),
('LO167', 'VAC068', N'Thành công', '2025-10-30', 120, 50, 810000),
('LO168', 'VAC069', N'Thành công', '2026-02-25', 100, 30, 820000),
('LO169', 'VAC070', N'Thành công', '2025-09-20', 90, 20, 830000),
('LO170', 'VAC071', N'Thành công', '2026-03-10', 110, 40, 840000),

('LO171', 'VAC072', N'Thành công', '2025-12-15', 120, 50, 850000),
('LO172', 'VAC073', N'Thành công', '2026-01-25', 100, 30, 860000),
('LO173', 'VAC074', N'Thành công', '2025-10-05', 90, 20, 870000),
('LO174', 'VAC075', N'Thành công', '2026-04-15', 110, 40, 880000),
('LO175', 'VAC076', N'Thành công', '2025-11-30', 120, 50, 890000),
('LO176', 'VAC077', N'Thành công', '2026-02-28', 100, 30, 900000),
('LO177', 'VAC078', N'Thành công', '2025-12-10', 90, 20, 910000),
('LO178', 'VAC079', N'Thành công', '2026-03-20', 110, 40, 920000),
('LO179', 'VAC080', N'Thành công', '2025-09-25', 120, 50, 930000),
('LO180', 'VAC081', N'Thành công', '2026-05-10', 100, 30, 940000),

('LO181', 'VAC082', N'Thành công', '2025-11-15', 90, 20, 950000),
('LO182', 'VAC083', N'Thành công', '2026-01-10', 110, 40, 960000),
('LO183', 'VAC084', N'Thành công', '2025-10-20', 120, 50, 970000),
('LO184', 'VAC085', N'Thành công', '2026-03-05', 100, 30, 980000),
('LO185', 'VAC086', N'Thành công', '2025-12-25', 90, 20, 990000),
('LO186', 'VAC087', N'Thành công', '2026-04-15', 110, 40, 1000000),
('LO187', 'VAC088', N'Thành công', '2025-09-10', 120, 50, 1010000),
('LO188', 'VAC089', N'Thành công', '2026-02-28', 100, 30, 1020000),
('LO189', 'VAC090', N'Thành công', '2025-11-05', 90, 20, 1030000),
('LO190', 'VAC091', N'Thành công', '2026-05-01', 110, 40, 1040000),

('LO191', 'VAC092', N'Thành công', '2025-12-15', 120, 50, 1050000),
('LO192', 'VAC093', N'Thành công', '2026-01-20', 100, 30, 1060000),
('LO193', 'VAC094', N'Thành công', '2025-10-30', 90, 20, 1070000),
('LO194', 'VAC095', N'Thành công', '2026-03-25', 110, 40, 1080000),
('LO195', 'VAC096', N'Thành công', '2025-09-20', 120, 50, 1090000),
('LO196', 'VAC097', N'Thành công', '2026-02-15', 100, 30, 1100000),
('LO197', 'VAC098', N'Thành công', '2025-12-05', 90, 20, 1110000),
('LO198', 'VAC099', N'Thành công', '2026-04-10', 110, 40, 1120000),
('LO199', 'VAC100', N'Thành công', '2025-11-25', 120, 50, 1130000),
('LO200', 'VAC101', N'Thành công', '2026-01-30', 100, 30, 1140000);


-- Tồn kho cơ sở 
INSERT INTO TONKHO_COSO (MaCoSo, MaLo, SoLuongHienTai)
VALUES

-- Lô 1-20
(2, 'LO002', 49),
(3, 'LO003', 78),
(4, 'LO004', 10),
(5, 'LO005', 48),
(2, 'LO007', 100),
(3, 'LO008', 18),
(4, 'LO009', 100),
(5, 'LO010', 30),
(2, 'LO012', 19),
(3, 'LO013', 4),
(4, 'LO014', 10),
(5, 'LO015', 99),
(2, 'LO017', 19),
(3, 'LO018', 30),
(4, 'LO019', 9),
(5, 'LO020', 39),

-- Lô 21-40
(2, 'LO022', 18),
(3, 'LO023', 10),
(4, 'LO024', 20),
(5, 'LO025', 39),
(3, 'LO028', 9),
(4, 'LO029', 20),
(5, 'LO030', 40),
(2, 'LO032', 49),
(3, 'LO033', 19),
(4, 'LO034', 9),
(5, 'LO035', 20),
(2, 'LO037', 14),
(3, 'LO038', 25),
(4, 'LO039', 79),
(5, 'LO040', 20),

-- Lô 41-60
(2, 'LO042', 19),
(3, 'LO043', 9),
(4, 'LO044', 15),
(5, 'LO045', 69),
(2, 'LO047', 10),
(3, 'LO048', 25),
(4, 'LO049', 19),
(5, 'LO050', 30),
(2, 'LO052', 10),
(3, 'LO053', 14),
(4, 'LO054', 29),
(5, 'LO055', 49),
(2, 'LO057', 19),
(3, 'LO058', 70),
(4, 'LO059', 28),
(5, 'LO060', 39),

-- Lô 61-80
(2, 'LO062', 19),
(3, 'LO063', 39),
(4, 'LO064', 14),
(5, 'LO065', 19),
(2, 'LO067', 49),
(3, 'LO068', 10),
(4, 'LO069', 40),
(5, 'LO070', 30),
(2, 'LO072', 18),
(3, 'LO073', 14),
(4, 'LO074', 19),
(5, 'LO075', 30),
(2, 'LO077', 49),
(3, 'LO078', 29),
(4, 'LO079', 40),
(5, 'LO080', 50),

-- Lô 81-100
(2, 'LO082', 39),
(3, 'LO083', 50),
(4, 'LO084', 19),
(5, 'LO085', 40),
(2, 'LO087', 49),
(3, 'LO088', 20),
(4, 'LO089', 28),
(5, 'LO090', 10),
(2, 'LO092', 50),
(3, 'LO093', 19),
(4, 'LO094', 29),
(5, 'LO095', 39),
(2, 'LO097', 30),
(3, 'LO098', 20),
(4, 'LO099', 39),
(5, 'LO100', 50),

-- Lô 101-120
(2, 'LO102', 40),
(3, 'LO103', 20),
(4, 'LO104', 50),
(5, 'LO105', 13),
(2, 'LO107', 39),
(3, 'LO108', 90),
(4, 'LO109', 29),
(5, 'LO110', 20),
(2, 'LO112', 25),
(3, 'LO113', 40),
(4, 'LO114', 30),
(5, 'LO115', 20),
(2, 'LO117', 50),
(3, 'LO118', 19),
(4, 'LO119', 40),
(5, 'LO120', 28),

-- Lô 121-140
(2, 'LO122', 19),
(3, 'LO123', 39),
(4, 'LO124', 50),
(5, 'LO125', 29),
(2, 'LO127', 15),
(3, 'LO128', 30),
(4, 'LO129', 39),
(5, 'LO130', 49),
(2, 'LO132', 39),
(3, 'LO133', 50),
(4, 'LO134', 59),
(5, 'LO135', 40),
(2, 'LO137', 48),
(3, 'LO138', 30),
(4, 'LO139', 40),
(5, 'LO140', 19),

-- Lô 141-160
(2, 'LO142', 49),
(3, 'LO143', 30),
(4, 'LO144', 38),
(5, 'LO145', 50),
(2, 'LO147', 29),
(3, 'LO148', 20),
(4, 'LO149', 40),
(5, 'LO150', 48),
(2, 'LO152', 19),
(3, 'LO153', 40),
(4, 'LO154', 50),
(5, 'LO155', 30),
(2, 'LO157', 80),
(3, 'LO158', 38),
(4, 'LO159', 50),
(5, 'LO160', 30),

-- Lô 161-180
(2, 'LO162', 40),
(3, 'LO163', 49),
(4, 'LO164', 30),
(5, 'LO165', 19),
(2, 'LO167', 48),
(3, 'LO168', 30),
(4, 'LO169', 20),
(5, 'LO170', 39),
(2, 'LO172', 30),
(3, 'LO173', 19),
(4, 'LO174', 40),
(5, 'LO175', 50),
(2, 'LO177', 19),
(3, 'LO178', 39),
(4, 'LO179', 49),
(5, 'LO180', 30),

-- Lô 181-200
(2, 'LO182', 40),
(3, 'LO183', 49),
(4, 'LO184', 30),
(5, 'LO185', 19),
(2, 'LO187', 50),
(3, 'LO188', 30),
(4, 'LO189', 19),
(5, 'LO190', 39),
(2, 'LO192', 29),
(3, 'LO193', 20),
(4, 'LO194', 40),
(5, 'LO195', 50),
(2, 'LO197', 20),
(3, 'LO198', 40),
(4, 'LO199', 49),
(5, 'LO200', 30);


INSERT INTO TONKHO_COSO (MaCoSo, MaLo, SoLuongHienTai)
VALUES
-- Lô 1-20
(1, 'LO001', 80), (1, 'LO002', 70), (1, 'LO003', 0), (1, 'LO004', 80), (1, 'LO005', 100),
(1, 'LO006', 50), (1, 'LO007', 100), (1, 'LO008', 160), (1, 'LO009', 0), (1, 'LO010', 90),
(1, 'LO011', 70), (1, 'LO012', 80), (1, 'LO013', 45), (1, 'LO014', 60), (1, 'LO015', 0),
(1, 'LO016', 70), (1, 'LO017', 70), (1, 'LO018', 80), (1, 'LO019', 70), (1, 'LO020', 110),

-- Lô 21-40
(1, 'LO021', 150), (1, 'LO022', 160), (1, 'LO023', 80), (1, 'LO024', 80), (1, 'LO025', 110),
(1, 'LO026', 90), (1, 'LO027', 50), (1, 'LO028', 70), (1, 'LO029', 80), (1, 'LO030', 80),
(1, 'LO031', 100), (1, 'LO032', 90), (1, 'LO033', 100), (1, 'LO034', 90), (1, 'LO035', 70),
(1, 'LO036', 80), (1, 'LO037', 85), (1, 'LO038', 95), (1, 'LO039', 0), (1, 'LO040', 80),

-- Lô 41-60
(1, 'LO041', 120), (1, 'LO042', 80), (1, 'LO043', 70), (1, 'LO044', 75), (1, 'LO045', 0),
(1, 'LO046', 80), (1, 'LO047', 70), (1, 'LO048', 75), (1, 'LO049', 70), (1, 'LO050', 90),
(1, 'LO051', 60), (1, 'LO052', 60), (1, 'LO053', 75), (1, 'LO054', 70), (1, 'LO055', 70),
(1, 'LO056', 70), (1, 'LO057', 60), (1, 'LO058', 0), (1, 'LO059', 60), (1, 'LO060', 60),

-- Lô 61-80
(1, 'LO061', 70), (1, 'LO062', 80), (1, 'LO063', 70), (1, 'LO064', 75), (1, 'LO065', 60),
(1, 'LO066', 70), (1, 'LO067', 70), (1, 'LO068', 80), (1, 'LO069', 70), (1, 'LO070', 70),
(1, 'LO071', 70), (1, 'LO072', 80), (1, 'LO073', 65), (1, 'LO074', 70), (1, 'LO075', 70),
(1, 'LO076', 70), (1, 'LO077', 70), (1, 'LO078', 60), (1, 'LO079', 60), (1, 'LO080', 60),

-- Lô 81-100
(1, 'LO081', 60), (1, 'LO082', 60), (1, 'LO083', 70), (1, 'LO084', 90), (1, 'LO085', 60),
(1, 'LO086', 60), (1, 'LO087', 70), (1, 'LO088', 80), (1, 'LO089', 80), (1, 'LO090', 80),
(1, 'LO091', 60), (1, 'LO092', 60), (1, 'LO093', 60), (1, 'LO094', 60), (1, 'LO095', 60),
(1, 'LO096', 70), (1, 'LO097', 80), (1, 'LO098', 70), (1, 'LO099', 60), (1, 'LO100', 70),

-- Lô 101-120
(1, 'LO101', 70), (1, 'LO102', 80), (1, 'LO103', 70), (1, 'LO104', 60), (1, 'LO105', 65),
(1, 'LO106', 60), (1, 'LO107', 60), (1, 'LO108', 0), (1, 'LO109', 80), (1, 'LO110', 80),
(1, 'LO111', 70), (1, 'LO112', 65), (1, 'LO113', 60), (1, 'LO114', 80), (1, 'LO115', 60),
(1, 'LO116', 70), (1, 'LO117', 70), (1, 'LO118', 70), (1, 'LO119', 60), (1, 'LO120', 80),

-- Lô 121-140
(1, 'LO121', 70), (1, 'LO122', 70), (1, 'LO123', 60), (1, 'LO124', 60), (1, 'LO125', 90),
(1, 'LO126', 80), (1, 'LO127', 75), (1, 'LO128', 70), (1, 'LO129', 70), (1, 'LO130', 70),
(1, 'LO131', 70), (1, 'LO132', 60), (1, 'LO133', 70), (1, 'LO134', 40), (1, 'LO135', 70),
(1, 'LO136', 70), (1, 'LO137', 70), (1, 'LO138', 70), (1, 'LO139', 70), (1, 'LO140', 70),

-- Lô 141-160
(1, 'LO141', 60), (1, 'LO142', 70), (1, 'LO143', 60), (1, 'LO144', 60), (1, 'LO145', 60),
(1, 'LO146', 40), (1, 'LO147', 70), (1, 'LO148', 80), (1, 'LO149', 70), (1, 'LO150', 70),
(1, 'LO151', 70), (1, 'LO152', 70), (1, 'LO153', 70), (1, 'LO154', 70), (1, 'LO155', 70),
(1, 'LO156', 90), (1, 'LO157', 0), (1, 'LO158', 70), (1, 'LO159', 70), (1, 'LO160', 70),

-- Lô 161-180
(1, 'LO161', 70), (1, 'LO162', 70), (1, 'LO163', 70), (1, 'LO164', 70), (1, 'LO165', 70),
(1, 'LO166', 70), (1, 'LO167', 70), (1, 'LO168', 70), (1, 'LO169', 70), (1, 'LO170', 70),
(1, 'LO171', 70), (1, 'LO172', 70), (1, 'LO173', 70), (1, 'LO174', 70), (1, 'LO175', 70),
(1, 'LO176', 70), (1, 'LO177', 70), (1, 'LO178', 60), (1, 'LO179', 60), (1, 'LO180', 60),

-- Lô 181-200
(1, 'LO181', 60), (1, 'LO182', 60), (1, 'LO183', 70), (1, 'LO184', 70), (1, 'LO185', 70),
(1, 'LO186', 70), (1, 'LO187', 70), (1, 'LO188', 80), (1, 'LO189', 80), (1, 'LO190', 80),
(1, 'LO191', 60), (1, 'LO192', 70), (1, 'LO193', 60), (1, 'LO194', 60), (1, 'LO195', 60),
(1, 'LO196', 70), (1, 'LO197', 70), (1, 'LO198', 70), (1, 'LO199', 70), (1, 'LO200', 70);

-- ===========================================================================================================================
-------------------------------------------- VACCINE & NHÀ SẢN XUẤT & GÓI VACCINE --------------------------------------------
-- ===========================================================================================================================


-- ===============================
-- Dữ liệu mẫu cho GOI_VACCINE
-- ===============================
INSERT INTO GOI_VACCINE (TenGoi, MoTa, Gia)
VALUES
	(N'Gói Trẻ Em 0-1 tuổi', N'Combo các vaccine quan trọng cho trẻ sơ sinh và trẻ nhỏ', 1200000),
	(N'Gói Trẻ Em 1-5 tuổi', N'Combo vaccine phòng bệnh thông thường cho trẻ mẫu giáo', 1500000),
	(N'Gói Tiêm Chủng Uốn Ván', N'Vaccine phòng uốn ván cho trẻ em và người lớn', 400000),
	(N'Gói Cúm Mùa', N'Vaccine cúm mùa hàng năm', 300000),
	(N'Gói COVID-19', N'Combo các loại vaccine COVID-19', 2000000),
	(N'Gói Viêm Gan B', N'Vaccine viêm gan B cho trẻ và người lớn', 800000),
	(N'Gói Lao', N'Combo các loại vaccine phòng lao', 700000),
	(N'Gói Sốt Xuất Huyết', N'Vaccine Dengue cho trẻ em và người lớn', 1000000),
	(N'Gói Não Mô Cầu', N'Vaccine phòng các chủng não mô cầu', 900000),
	(N'Gói Toàn Diện Trẻ Em', N'Combo vaccine phòng uốn ván, Hib, DTP, Polio, sởi, rubella, thủy đậu', 2500000),
	(N'Gói Trẻ Em 6-12 tháng', N'Combo các vaccine quan trọng cho trẻ từ 6-12 tháng', 1400000),
	(N'Gói Trẻ Em 1-2 tuổi', N'Combo vaccine phòng bệnh cho trẻ từ 1-2 tuổi', 1300000),
	(N'Gói Thủy Đậu', N'Vaccine thủy đậu', 350000),
	(N'Gói HPV', N'Vaccine HPV phòng ung thư cổ tử cung', 600000),
	(N'Gói Viêm Não Nhật Bản', N'Vaccine viêm não Nhật Bản', 500000),
	(N'Gói Rotavirus', N'Vaccine phòng tiêu chảy do Rotavirus', 450000),
	(N'Gói Typhoid', N'Vaccine thương hàn', 300000),
	(N'Gói Zika/Ebola', N'Vaccine Ebola và thử nghiệm', 1800000),
	(N'Gói Rabies', N'Vaccine dại', 700000),
	(N'Gói Monkeypox', N'Vaccine đậu mùa khỉ', 900000),
	(N'Gói COVID-19 Trẻ Em', N'Vaccine COVID-19 cho trẻ em 5-11 tuổi', 1200000),
	(N'Gói COVID-19 Liều Nhắc', N'Vaccine COVID-19 nhắc liều', 1000000),
	(N'Gói COVID-19 Người Lớn', N'Vaccine COVID-19 cho người lớn', 1300000),
	(N'Gói Cúm Tứ Giá', N'Vaccine cúm tứ giá hàng năm', 400000),
	(N'Gói Cúm Tam Giá', N'Vaccine cúm tam giá hàng năm', 350000),
	(N'Gói Hib', N'Vaccine phòng Hib', 300000),
	(N'Gói DTPa', N'Vaccine phối hợp bạch hầu, ho gà, uốn ván', 500000),
	(N'Gói Polio', N'Vaccine bại liệt uống và bất hoạt', 400000),
	(N'Gói Lao Trẻ Em', N'Vaccine BCG và MIP', 450000),
	(N'Gói Combo Người Lớn', N'Combo vaccine phòng uốn ván, cúm và COVID-19 cho người lớn', 2500000);


-- Gói 1: Trẻ Em 0-1 tuổi
INSERT INTO CHITIET_GOIVACCINE (MaGoi, MaVaccine)
VALUES
(1, 'VAC121'), -- Tetavax
(1, 'VAC105'), -- Euvax-B
(1, 'VAC108'), -- Hiberix
(1, 'VAC124'), -- Poliorixh

-- Gói 2: Trẻ Em 1-5 tuổi
(2, 'VAC115'), -- Quinvaxem
(2, 'VAC126'), -- Trigene Plus
(2, 'VAC161'), -- MR Vaccine
(2, 'VAC162'), -- SII MMR

-- Gói 3: Tiêm Chủng Uốn Ván (1 vaccine)
(3, 'VAC121'), -- Tetavax

-- Gói 4: Cúm Mùa (1 vaccine)
(4, 'VAC130'), -- Pandemrix

-- Gói 5: COVID-19 (nhiều vaccine)
(5, 'VAC174'), -- NVX-CoV2373
(5, 'VAC177'), -- BBIBP-CorV
(5, 'VAC183'), -- BNT162b2 Pediatric

-- Gói 6: Viêm Gan B (nhiều vaccine)
(6, 'VAC105'), -- Euvax-B
(6, 'VAC106'), -- GeneVac-B
(6, 'VAC107'), -- Hepa-B Inactivated

-- Gói 7: Lao
(7, 'VAC144'), -- BCG Vaccine
(7, 'VAC143'), -- MIP

-- Gói 8: Sốt Xuất Huyết
(8, 'VAC195'), -- Dengvaxia
(8, 'VAC198'), -- TAK-003

-- Gói 9: Não Mô Cầu
(9, 'VAC114'), -- MenAfriVac
(9, 'VAC120'), -- MenQuadfi

-- Gói 10: Toàn Diện Trẻ Em (combo nhiều vaccine)
(10, 'VAC121'), -- Tetavax
(10, 'VAC108'), -- Hiberix
(10, 'VAC115'), -- Quinvaxem
(10, 'VAC124'), -- Poliorix
(10, 'VAC161'), -- MR Vaccine
(10, 'VAC165'), -- MeasBio

-- Gói 11: Trẻ Em 6-12 tháng
(11, 'VAC115'), -- Quinvaxem
(11, 'VAC124'), -- Poliorix

-- Gói 12: Trẻ Em 1-2 tuổi
(12, 'VAC161'), -- MR Vaccine
(12, 'VAC162'), -- SII MMR

-- Gói 13: Thủy Đậu
(13, 'VAC150'), -- Monkeypox Vaccine (lấy làm ví dụ thủy đậu/Varicella)

-- Gói 14: HPV
(14, 'VAC062'), -- Gardasil 9

-- Gói 15: Viêm Não Nhật Bản
(15, 'VAC072'), -- Ixiaro

-- Gói 16: Rotavirus
(16, 'VAC156'), -- Rotavac
(16, 'VAC157'), -- Rotavin-M1

-- Gói 17: Typhoid
(17, 'VAC064'), -- Typhim Vi
(17, 'VAC065'), -- Ty21a

-- Gói 18: Zika/Ebola
(18, 'VAC170'), -- Ervebo
(18, 'VAC171'), -- Zabdeno

-- Gói 19: Rabies
(19, 'VAC193'), -- Hendra Virus Vaccine (ví dụ vaccine rabies/đại diện virus khác)

-- Gói 20: Monkeypox
(20, 'VAC150'), -- Monkeypox Vaccine (MVA-BN)

-- Gói 21: COVID-19 Trẻ Em
(21, 'VAC183'), -- BNT162b2 Pediatric
(21, 'VAC181'), -- BBV152 Pediatric

-- Gói 22: COVID-19 Liều Nhắc
(22, 'VAC180'), -- Soberana Plus
(22, 'VAC184'), -- Pfizer BA.4-5 Bivalent

-- Gói 23: COVID-19 Người Lớn
(23, 'VAC174'), -- NVX-CoV2373
(23, 'VAC177'), -- BBIBP-CorV
(23, 'VAC188'), -- Valneva VLA2001

-- Gói 24: Cúm Tứ Giá
(24, 'VAC138'), -- FluLaval

-- Gói 25: Cúm Tam Giá
(25, 'VAC139'), -- Fluvirin

-- Gói 26: Hib
(26, 'VAC108'), -- Hiberix
(26, 'VAC109'), -- ActHIB

-- Gói 27: DTPa
(27, 'VAC111'), -- Infranrix IPV/Hib

-- Gói 28: Polio
(28, 'VAC124'), -- Poliorix
(28, 'VAC125'), -- Oral Polio Vaccine

-- Gói 29: Lao Trẻ Em
(29, 'VAC144'), -- BCG Vaccine
(29, 'VAC143'), -- MIP

-- Gói 30: Combo Người Lớn
(30, 'VAC121'), -- Tetavax
(30, 'VAC130'), -- Pandemrix
(30, 'VAC174'); -- NVX-CoV2373



INSERT INTO PHACDO_GOI (MaGoi, MaVaccine, ThuTuMui, KhoangCachNgay, GhiChu)
VALUES
-- ============================================================
-- GÓI 1: Trẻ Em 0-1 tuổi (Lịch tiêm dày: Sơ sinh, 2, 3, 4 tháng)
-- ============================================================
(1, 'VAC105', 1, 0, N'Viêm gan B sơ sinh (Tiêm ngay)'),
(1, 'VAC121', 1, 60, N'Bạch hầu-Ho gà-Uốn ván (Mũi 1 - 2 tháng tuổi)'),
(1, 'VAC108', 1, 60, N'Hib (Mũi 1 - 2 tháng tuổi)'),
(1, 'VAC124', 1, 60, N'Bại liệt (Mũi 1 - 2 tháng tuổi)'),
(1, 'VAC121', 2, 90, N'Bạch hầu-Ho gà-Uốn ván (Mũi 2 - 3 tháng tuổi)'),
(1, 'VAC108', 2, 90, N'Hib (Mũi 2 - 3 tháng tuổi)'),
(1, 'VAC124', 2, 90, N'Bại liệt (Mũi 2 - 3 tháng tuổi)'),
(1, 'VAC121', 3, 120, N'Bạch hầu-Ho gà-Uốn ván (Mũi 3 - 4 tháng tuổi)'),
(1, 'VAC108', 3, 120, N'Hib (Mũi 3 - 4 tháng tuổi)'),
(1, 'VAC124', 3, 120, N'Bại liệt (Mũi 3 - 4 tháng tuổi)'),

-- ============================================================
-- GÓI 2: Trẻ Em 1-5 tuổi (Lịch tiêm nhắc và các mũi lớn hơn)
-- ============================================================
(2, 'VAC115', 1, 0, N'Quinvaxem (Tiêm bù/nhắc lại)'),
(2, 'VAC161', 1, 0, N'Sởi - Rubella (Mũi 1)'),
(2, 'VAC162', 1, 30, N'Sởi - Quai bị - Rubella (Mũi 2 - Cách 1 tháng)'),
(2, 'VAC126', 1, 60, N'Viêm não (Cách mũi trước 1 tháng)'),

-- ============================================================
-- GÓI 3: Tiêm Chủng Uốn Ván (Phác đồ 0-1-6 cho người chưa tiêm)
-- ============================================================
(3, 'VAC121', 1, 0, N'Mũi 1'),
(3, 'VAC121', 2, 30, N'Mũi 2 (Sau 1 tháng)'),
(3, 'VAC121', 3, 180, N'Mũi 3 (Sau 6 tháng)'),

-- ============================================================
-- GÓI 4: Cúm Mùa (Tiêm 1 mũi hằng năm)
-- ============================================================
(4, 'VAC130', 1, 0, N'Tiêm phòng cúm hàng năm'),

-- ============================================================
-- GÓI 5: COVID-19 (Phác đồ cơ bản 2 mũi + nhắc lại)
-- ============================================================
(5, 'VAC174', 1, 0, N'Mũi 1 (Cơ bản)'),
(5, 'VAC177', 2, 21, N'Mũi 2 (Sau 3 tuần)'),
(5, 'VAC183', 3, 180, N'Mũi 3 (Nhắc lại sau 6 tháng)'),

-- ============================================================
-- GÓI 6: Viêm Gan B (Phác đồ 0-1-6)
-- ============================================================
(6, 'VAC105', 1, 0, N'Mũi 1'),
(6, 'VAC105', 2, 30, N'Mũi 2 (Sau 1 tháng)'),
(6, 'VAC105', 3, 180, N'Mũi 3 (Sau 6 tháng)'),

-- ============================================================
-- GÓI 7: Lao (Thường chỉ 1 mũi duy nhất)
-- ============================================================
(7, 'VAC144', 1, 0, N'Tiêm Lao (Càng sớm càng tốt)'),

-- ============================================================
-- GÓI 8: Sốt Xuất Huyết (Phác đồ 0-3)
-- ============================================================
(8, 'VAC195', 1, 0, N'Mũi 1'),
(8, 'VAC195', 2, 90, N'Mũi 2 (Sau 3 tháng)'),

-- ============================================================
-- GÓI 9: Não Mô Cầu (Phác đồ 0-3)
-- ============================================================
(9, 'VAC114', 1, 0, N'Mũi 1'),
(9, 'VAC114', 2, 90, N'Mũi 2 (Sau 3 tháng)'),

-- ============================================================
-- GÓI 10: Toàn Diện Trẻ Em (Gói VIP - Nhiều loại)
-- ============================================================
-- Sơ sinh
(10, 'VAC105', 1, 0, N'Viêm gan B sơ sinh'), 
-- 2 tháng
(10, 'VAC121', 1, 60, N'6 trong 1 (Mũi 1)'), 
-- 3 tháng
(10, 'VAC121', 2, 90, N'6 trong 1 (Mũi 2)'),
-- 4 tháng
(10, 'VAC121', 3, 120, N'6 trong 1 (Mũi 3)'),
-- 9 tháng
(10, 'VAC165', 1, 270, N'Sởi đơn (9 tháng tuổi)'),
-- 12 tháng
(10, 'VAC161', 1, 365, N'Sởi-Rubella (12 tháng tuổi)'),

-- ============================================================
-- GÓI 11: Trẻ Em 6-12 tháng
-- ============================================================
(11, 'VAC115', 1, 0, N'Mũi 1 (Bắt đầu gói)'),
(11, 'VAC124', 1, 0, N'Bại liệt'),
(11, 'VAC115', 2, 30, N'Mũi 2 (Sau 1 tháng)'),

-- ============================================================
-- GÓI 12: Trẻ Em 1-2 tuổi (Các mũi nhắc)
-- ============================================================
(12, 'VAC161', 1, 0, N'Sởi-Rubella'),
(12, 'VAC162', 1, 180, N'MMR (Nhắc lại sau 6 tháng)'),

-- ============================================================
-- GÓI 13: Thủy Đậu (Phác đồ 0-3)
-- ============================================================
(13, 'VAC150', 1, 0, N'Mũi 1'),
(13, 'VAC150', 2, 90, N'Mũi 2 (Sau 3 tháng)'),

-- ============================================================
-- GÓI 14: HPV (Ung thư cổ tử cung - Phác đồ 0-2-6)
-- ============================================================
(14, 'VAC062', 1, 0, N'Mũi 1'),
(14, 'VAC062', 2, 60, N'Mũi 2 (Sau 2 tháng)'),
(14, 'VAC062', 3, 180, N'Mũi 3 (Sau 6 tháng)'),

-- ============================================================
-- GÓI 15: Viêm Não Nhật Bản (Phác đồ 0-7 ngày - 1 năm)
-- ============================================================
(15, 'VAC072', 1, 0, N'Mũi 1'),
(15, 'VAC072', 2, 7, N'Mũi 2 (Sau 7-14 ngày)'),
(15, 'VAC072', 3, 365, N'Mũi 3 (Nhắc lại sau 1 năm)'),

-- ============================================================
-- GÓI 16: Rotavirus (Uống - Phác đồ 2 liều cách nhau 1 tháng)
-- ============================================================
(16, 'VAC156', 1, 0, N'Liều 1'),
(16, 'VAC156', 2, 30, N'Liều 2 (Sau 1 tháng)'),

-- ============================================================
-- GÓI 17: Thương hàn (1 mũi duy nhất, nhắc lại sau 3 năm)
-- ============================================================
(17, 'VAC064', 1, 0, N'Tiêm 1 liều duy nhất'),

-- ============================================================
-- GÓI 18: Zika/Ebola (Gói đặc biệt)
-- ============================================================
(18, 'VAC170', 1, 0, N'Liều cơ bản'),
(18, 'VAC171', 1, 30, N'Liều bổ sung'),

-- ============================================================
-- GÓI 19: Dại (Phác đồ sau phơi nhiễm 0-3-7-14-28)
-- ============================================================
(19, 'VAC193', 1, 0, N'Ngày 0'),
(19, 'VAC193', 2, 3, N'Ngày 3'),
(19, 'VAC193', 3, 7, N'Ngày 7'),
(19, 'VAC193', 4, 14, N'Ngày 14'),
(19, 'VAC193', 5, 28, N'Ngày 28'),

-- ============================================================
-- GÓI 20: Đậu mùa khỉ (2 liều cách nhau 28 ngày)
-- ============================================================
(20, 'VAC150', 1, 0, N'Mũi 1'),
(20, 'VAC150', 2, 28, N'Mũi 2 (Sau 4 tuần)'),

-- ============================================================
-- GÓI 21: COVID-19 Trẻ Em (2 mũi cách 21 ngày)
-- ============================================================
(21, 'VAC183', 1, 0, N'Mũi 1'),
(21, 'VAC183', 2, 21, N'Mũi 2'),

-- ============================================================
-- GÓI 22: COVID-19 Liều Nhắc
-- ============================================================
(22, 'VAC184', 1, 0, N'Mũi nhắc lại (Booster)'),

-- ============================================================
-- GÓI 23: COVID-19 Người Lớn (Cơ bản 2 mũi)
-- ============================================================
(23, 'VAC174', 1, 0, N'Mũi 1'),
(23, 'VAC174', 2, 28, N'Mũi 2'),

-- ============================================================
-- GÓI 24: Cúm Tứ Giá (Hàng năm)
-- ============================================================
(24, 'VAC138', 1, 0, N'Tiêm phòng cúm hàng năm'),

-- ============================================================
-- GÓI 25: Cúm Tam Giá (Hàng năm)
-- ============================================================
(25, 'VAC139', 1, 0, N'Tiêm phòng cúm hàng năm'),

-- ============================================================
-- GÓI 26: Hib (Phác đồ 3 liều cơ bản)
-- ============================================================
(26, 'VAC108', 1, 0, N'Mũi 1'),
(26, 'VAC108', 2, 30, N'Mũi 2'),
(26, 'VAC108', 3, 60, N'Mũi 3'),

-- ============================================================
-- GÓI 27: DTPa (Bạch hầu Ho gà Uốn ván - 3 liều)
-- ============================================================
(27, 'VAC111', 1, 0, N'Mũi 1'),
(27, 'VAC111', 2, 30, N'Mũi 2'),
(27, 'VAC111', 3, 60, N'Mũi 3'),

-- ============================================================
-- GÓI 28: Bại liệt (Polio)
-- ============================================================
(28, 'VAC124', 1, 0, N'Tiêm IPV'),
(28, 'VAC125', 1, 30, N'Uống OPV (Sau 1 tháng)'),

-- ============================================================
-- GÓI 29: Lao Trẻ Em
-- ============================================================
(29, 'VAC144', 1, 0, N'Tiêm Lao sơ sinh'),

-- ============================================================
-- GÓI 30: Combo Người Lớn (Uốn ván + Cúm + Covid)
-- ============================================================
(30, 'VAC121', 1, 0, N'Uốn ván (Mũi 1)'),
(30, 'VAC130', 1, 0, N'Cúm mùa (Tiêm cùng ngày)'),
(30, 'VAC174', 1, 14, N'Covid-19 (Cách 2 tuần cho an toàn)'),
(30, 'VAC121', 2, 30, N'Uốn ván (Mũi 2 - Sau 1 tháng)');


INSERT INTO PHIEUDK_GOI (MaGoi, MaKH, SoMuiDaTiem, TINHTRANG, DonGia, ThanhTien, NgayThanhToan, TrangThaiThanhToan, HinhThucThanhToan)
VALUES
-- Khách hàng 1 chọn gói Trẻ Em 0-1 tuổi (MaGoi = 1, cần nhiều mũi)
(1, 'KH0001', 2, N'Chưa hoàn thành', 1200000, 1200000, '2023-01-15', N'Đã thanh toán', N'Chuyển khoản'),

-- Khách hàng 2 chọn gói Cúm Mùa (MaGoi = 4, chỉ 1 mũi/năm)
(4, 'KH0002', 1, N'Hoàn thành', 300000, 300000, '2023-02-20', N'Đã thanh toán', N'Chuyển khoản'),

-- Khách hàng 3 chọn gói COVID-19 (MaGoi = 5, combo 2-3 mũi)
(5, 'KH0003', 2, N'Chưa hoàn thành', 2000000, 2000000, '2023-03-10', N'Đã thanh toán', N'Chuyển khoản'),

-- Khách hàng 4 chọn gói Viêm Gan B (MaGoi = 6, cần 3 mũi)
(6, 'KH0004', 3, N'Hoàn thành', 800000, 800000, '2023-04-25', N'Đã thanh toán', N'Chuyển khoản'),

-- Khách hàng 5 chọn gói Sốt Xuất Huyết (MaGoi = 8, cần 2 mũi)
(8, 'KH0005', 1, N'Chưa hoàn thành', 1000000, 1000000, '2023-05-30', N'Đã thanh toán', N'Chuyển khoản'),

-- Khách hàng 6 chọn gói Toàn Diện Trẻ Em (MaGoi = 10, combo nhiều loại ~3-4 mũi)
(10, 'KH0006', 4, N'Hoàn thành', 2500000, 2500000, '2023-06-12', N'Đã thanh toán', N'Chuyển khoản'),

-- Khách hàng 7 chọn gói HPV (MaGoi = 14, cần 3 mũi)
(14, 'KH0007', 2, N'Chưa hoàn thành', 600000, 600000, '2023-07-18', N'Đã thanh toán', N'Chuyển khoản'),

-- Khách hàng 8 chọn gói Viêm Não Nhật Bản (MaGoi = 15, cần 2 mũi)
(15, 'KH0008', 2, N'Hoàn thành', 500000, 500000, '2023-08-22', N'Đã thanh toán', N'Chuyển khoản'),

-- Khách hàng 9 chọn gói Rotavirus (MaGoi = 16, thường 2 mũi)
(16, 'KH0009', 1, N'Chưa hoàn thành', 450000, 450000, '2023-09-05', N'Đã thanh toán', N'Chuyển khoản'),

-- Khách hàng 10 chọn gói Combo Người Lớn (MaGoi = 30, combo đầy đủ, coi như 3 mũi)
(30, 'KH0010', 3, N'Hoàn thành', 2500000, 2500000, '2023-10-28', N'Đã thanh toán', N'Chuyển khoản');




-- =============================================================================================================================
--------------------------------------------------- QUY TRÌNH NGHIỆP VỤ TIÊM ---------------------------------------------------
-- =============================================================================================================================
INSERT INTO PHIEUDANGKY (MaKHDK, NgayDangKy, HinhThucDangKy, TrangThai)
VALUES
('KH0001', '2023-01-15', N'Online', N'Đã xác nhận'),
('KH0002', '2023-02-10', N'Offline', N'Đã xác nhận'),
('KH0003', '2023-03-05', N'Online', N'Đã xác nhận'),
('KH0004', '2023-03-20', N'Offline', N'Đã xác nhận'),
('KH0005', '2023-04-12', N'Online', N'Đã xác nhận'),
('KH0006', '2023-04-25', N'Offline', N'Đã xác nhận'),
('KH0007', '2023-05-08', N'Online', N'Đã xác nhận'),
('KH0008', '2023-05-18', N'Offline', N'Đã xác nhận'),
('KH0009', '2023-06-01', N'Online', N'Đã xác nhận'),
('KH0010', '2023-06-15', N'Offline', N'Đã xác nhận'),

('KH0011', '2023-07-03', N'Online', N'Đã xác nhận'),
('KH0012', '2023-07-20', N'Offline', N'Đã xác nhận'),
('KH0013', '2023-08-05', N'Online', N'Đã xác nhận'),
('KH0014', '2023-08-18', N'Offline', N'Đã xác nhận'),
('KH0015', '2023-09-10', N'Online', N'Đã xác nhận'),
('KH0016', '2023-09-25', N'Offline', N'Đã xác nhận'),
('KH0017', '2023-10-12', N'Online', N'Đã xác nhận'),
('KH0018', '2023-10-28', N'Offline', N'Đã xác nhận'),
('KH0019', '2023-11-05', N'Online', N'Đã xác nhận'),
('KH0020', '2023-11-22', N'Offline', N'Đã xác nhận'),

('KH0021', '2023-12-02', N'Online', N'Đã xác nhận'),
('KH0022', '2023-12-15', N'Offline', N'Đã xác nhận'),
('KH0023', '2024-01-10', N'Online', N'Đã xác nhận'),
('KH0024', '2024-01-25', N'Offline', N'Đã xác nhận'),
('KH0025', '2024-02-05', N'Online', N'Đã xác nhận'),
('KH0026', '2024-02-18', N'Offline', N'Đã xác nhận'),
('KH0027', '2024-03-01', N'Online', N'Đã xác nhận'),
('KH0028', '2024-03-15', N'Offline', N'Đã xác nhận'),
('KH0029', '2024-03-28', N'Online', N'Đã xác nhận'),
('KH0030', '2024-04-10', N'Offline', N'Đã xác nhận');


INSERT INTO NGUOI_TIEM_DK (MaPhieuDK, MaKH, QuanHe) VALUES
-- Phiếu ĐK 1: 2 người
(1, 'KH0001', N'Bản thân'), --1
(1, 'KH0051', N'Con'),      --2

-- Phiếu ĐK 2: 1 người
(2, 'KH0002', N'Bản thân'), --3

-- Phiếu ĐK 3: 3 người
(3, 'KH0003', N'Bản thân'), --4
(3, 'KH0052', N'Con'),      --5
(3, 'KH0053', N'Con'),      --6

-- Phiếu ĐK 4: 1 người
(4, 'KH0004', N'Bản thân'), --7

-- Phiếu ĐK 5: 4 người
(5, 'KH0005', N'Bản thân'), --8
(5, 'KH0054', N'Con'),      --9
(5, 'KH0055', N'Con'),      --10
(5, 'KH0056', N'Con'),      --11

-- Phiếu ĐK 6: 2 người
(6, 'KH0006', N'Bản thân'), --12
(6, 'KH0057', N'Con'),      --13

-- Phiếu ĐK 7: 5 người
(7, 'KH0007', N'Bản thân'), --14
(7, 'KH0058', N'Con'),      --15
(7, 'KH0059', N'Con'),      --16
(7, 'KH0060', N'Con'),      --17
(7, 'KH0061', N'Con'),      --18

-- Phiếu ĐK 8: 3 người
(8, 'KH0008', N'Bản thân'), --19
(8, 'KH0062', N'Con'),      --20
(8, 'KH0063', N'Con'),      --21

-- Phiếu ĐK 9: 1 người
(9, 'KH0009', N'Bản thân'), --22

-- Phiếu ĐK 10: 2 người
(10, 'KH0010', N'Bản thân'), --23
(10, 'KH0064', N'Con'),      --24

-- Phiếu ĐK 11: 3 người
(11, 'KH0011', N'Bản thân'), --25
(11, 'KH0012', N'Con'),      --26
(11, 'KH0013', N'Vợ'),       --27

-- Phiếu ĐK 12: 2 người
(12, 'KH0014', N'Bản thân'), --28
(12, 'KH0015', N'Cha'),      --29

-- Phiếu ĐK 13: 1 người
(13, 'KH0016', N'Bản thân'), --30

-- Phiếu ĐK 14: 5 người
(14, 'KH0017', N'Bản thân'), --31
(14, 'KH0018', N'Mẹ'),       --32
(14, 'KH0019', N'Con'),      --33
(14, 'KH0020', N'Con'),      --34
(14, 'KH0021', N'Vợ'),       --35

-- Phiếu ĐK 15: 4 người
(15, 'KH0022', N'Bản thân'), --36
(15, 'KH0023', N'Chồng'),    --37
(15, 'KH0024', N'Con'),      --38
(15, 'KH0025', N'Con'),      --39

-- Phiếu ĐK 16: 2 người
(16, 'KH0026', N'Bản thân'), --40
(16, 'KH0027', N'Mẹ'),       --41

-- Phiếu ĐK 17: 1 người
(17, 'KH0028', N'Bản thân'), --42

-- Phiếu ĐK 18: 5 người
(18, 'KH0029', N'Bản thân'), --43
(18, 'KH0030', N'Vợ'),       --44
(18, 'KH0031', N'Con'),      --45
(18, 'KH0032', N'Con'),      --46
(18, 'KH0033', N'Mẹ'),       --47

-- Phiếu ĐK 19: 3 người
(19, 'KH0034', N'Bản thân'), --48
(19, 'KH0035', N'Con'),      --49
(19, 'KH0036', N'Cha'),      --50

-- Phiếu ĐK 20: 4 người
(20, 'KH0037', N'Bản thân'), --51
(20, 'KH0038', N'Con'),      --52
(20, 'KH0039', N'Con'),      --53
(20, 'KH0040', N'Vợ'),       --54

-- Phiếu ĐK 21: 2 người
(21, 'KH0041', N'Bản thân'), --55
(21, 'KH0042', N'Mẹ'),       --56

-- Phiếu ĐK 22: 1 người
(22, 'KH0043', N'Bản thân'), --57

-- Phiếu ĐK 23: 3 người
(23, 'KH0044', N'Bản thân'), --58
(23, 'KH0045', N'Con'),      --59
(23, 'KH0046', N'Vợ'),       --60

-- Phiếu ĐK 24: 5 người
(24, 'KH0047', N'Bản thân'), --61
(24, 'KH0048', N'Cha'),      --62
(24, 'KH0049', N'Mẹ'),       --63
(24, 'KH0050', N'Con'),      --64
(24, 'KH0051', N'Con'),      --65

-- Phiếu ĐK 25: 4 người
(25, 'KH0052', N'Bản thân'), --66
(25, 'KH0053', N'Chồng'),    --67
(25, 'KH0054', N'Con'),      --68
(25, 'KH0055', N'Con'),      --69

-- Phiếu ĐK 26: 3 người
(26, 'KH0056', N'Bản thân'), --70
(26, 'KH0057', N'Con'),      --71
(26, 'KH0058', N'Mẹ'),       --72

-- Phiếu ĐK 27: 2 người
(27, 'KH0059', N'Bản thân'), --73
(27, 'KH0060', N'Vợ'),       --74

-- Phiếu ĐK 28: 1 người
(28, 'KH0061', N'Bản thân'), --75

-- Phiếu ĐK 29: 5 người
(29, 'KH0062', N'Bản thân'), --76
(29, 'KH0063', N'Mẹ'),       --77
(29, 'KH0064', N'Cha'),      --78
(29, 'KH0065', N'Con'),      --79
(29, 'KH0066', N'Con'),      --80

-- Phiếu ĐK 30: 4 người
(30, 'KH0067', N'Bản thân'), --81
(30, 'KH0068', N'Chồng'),    --82
(30, 'KH0069', N'Con'),      --83
(30, 'KH0070', N'Con');      --84


-- Lưu ý: Đã bỏ cột NgayHen
INSERT INTO PHIEUTIEM (MaNguoiDK, TongSoMui, TrangThai, MaCoSo, Loai, MaPhieuDKGoi)
VALUES
-- Người thuộc Phiếu ĐK 1
(1, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --1
(1, 1, N'Hoàn thành', 3, N'Lẻ', NULL), --2
(2, 1, N'Hoàn thành', 1, N'Lẻ', NULL), --3
-- Người thuộc Phiếu ĐK 2
(3, 2, N'Hoàn thành', 4, N'Lẻ', NULL), --4
(3, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --5
(3, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --6
-- Người thuộc Phiếu ĐK 3
(4, 1, N'Hoàn thành', 3, N'Lẻ', NULL), --7
(5, 2, N'Hoàn thành', 4, N'Lẻ', NULL), --8
(5, 1, N'Hoàn thành', 4, N'Lẻ', NULL), --9
(6, 1, N'Hoàn thành', 4, N'Lẻ', NULL), --10
-- Người thuộc Phiếu ĐK 4
(7, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --11
(7, 2, N'Hoàn thành', 1, N'Lẻ', NULL), --12
-- Người thuộc Phiếu ĐK 5
(8, 1, N'Hoàn thành', 4, N'Lẻ', NULL), --13
(8, 2, N'Hoàn thành', 3, N'Lẻ', NULL), --14
(8, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --15
(9, 1, N'Hoàn thành', 4, N'Lẻ', NULL), --16
(10, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --17
(10, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --18
(11, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --19
-- Người thuộc Phiếu ĐK 6
(12, 2, N'Hoàn thành', 2, N'Lẻ', NULL), --20
(12, 1, N'Hoàn thành', 3, N'Lẻ', NULL), --21
(13, 1, N'Hoàn thành', 4, N'Lẻ', NULL), --22
-- Người thuộc Phiếu ĐK 7
(14, 1, N'Hoàn thành', 4, N'Lẻ', NULL), --23
(14, 2, N'Hoàn thành', 1, N'Lẻ', NULL), --24
(14, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --25
(14, 2, N'Hoàn thành', 4, N'Lẻ', NULL), --26
(15, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --27
(15, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --28
(16, 1, N'Hoàn thành', 1, N'Lẻ', NULL), --29
(17, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --30
(17, 1, N'Hoàn thành', 1, N'Lẻ', NULL), --31
(17, 2, N'Hoàn thành', 4, N'Lẻ', NULL), --32
(18, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --33
(18, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --34
-- Người thuộc Phiếu ĐK 8
(19, 1, N'Hoàn thành', 1, N'Lẻ', NULL), --35
(20, 2, N'Hoàn thành', 1, N'Lẻ', NULL), --36
(20, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --37
(21, 1, N'Hoàn thành', 4, N'Lẻ', NULL), --38
-- Người thuộc Phiếu ĐK 9
(22, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --39
(22, 1, N'Hoàn thành', 3, N'Lẻ', NULL), --40
(23, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --41
-- Người thuộc Phiếu ĐK 10
(24, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --42
(24, 2, N'Hoàn thành', 2, N'Lẻ', NULL), --43
-- Người thuộc Phiếu ĐK 11
(25, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --44
(25, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --45
(26, 2, N'Hoàn thành', 3, N'Lẻ', NULL), --46
(27, 1, N'Hoàn thành', 4, N'Lẻ', NULL), --47
(27, 2, N'Hoàn thành', 1, N'Lẻ', NULL), --48
(27, 1, N'Hoàn thành', 3, N'Lẻ', NULL), --49
-- Người thuộc Phiếu ĐK 12
(28, 2, N'Hoàn thành', 2, N'Lẻ', NULL), --50
(28, 1, N'Hoàn thành', 1, N'Lẻ', NULL), --51
(29, 1, N'Hoàn thành', 4, N'Lẻ', NULL), --52
-- Người thuộc Phiếu ĐK 13
(30, 2, N'Hoàn thành', 3, N'Lẻ', NULL), --53
-- Người thuộc Phiếu ĐK 14
(31, 1, N'Hoàn thành', 1, N'Lẻ', NULL), --54
(31, 2, N'Hoàn thành', 4, N'Lẻ', NULL), --55
(31, 1, N'Hoàn thành', 4, N'Lẻ', NULL), --56
(32, 1, N'Hoàn thành', 4, N'Lẻ', NULL), --57
(33, 2, N'Hoàn thành', 2, N'Lẻ', NULL), --58
(33, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --59
(34, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --60
(35, 2, N'Hoàn thành', 3, N'Lẻ', NULL), --61
(35, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --62
-- Người thuộc Phiếu ĐK 15
(36, 2, N'Hoàn thành', 3, N'Lẻ', NULL), --63
(37, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --64
(37, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --65
(38, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --66
(38, 1, N'Hoàn thành', 1, N'Lẻ', NULL), --67
(38, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --68
(39, 1, N'Hoàn thành', 2, N'Lẻ', NULL), --69
-- Người thuộc Phiếu ĐK 16
(40, 2, N'Hoàn thành', 4, N'Lẻ', NULL), --70
(40, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --71
(41, 1, N'Hoàn thành', 1, N'Lẻ', NULL), --72
-- Người thuộc Phiếu ĐK 17
(42, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --73
(42, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --74
-- Người thuộc Phiếu ĐK 18
(43, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --75
(43, 2, N'Hoàn thành', 3, N'Lẻ', NULL), --76
(43, 1, N'Hoàn thành', 3, N'Lẻ', NULL), --77
(44, 2, N'Hoàn thành', 4, N'Lẻ', NULL), --78
(45, 1, N'Hoàn thành', 3, N'Lẻ', NULL), --79
(45, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --80
(46, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --81
(47, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --82
(47, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --83
-- Người thuộc Phiếu ĐK 19
(48, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --84
(49, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --85
(49, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --86
(50, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --87
-- Người thuộc Phiếu ĐK 20
(51, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --88
(51, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --89
(51, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --90
(52, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --91
(53, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --92
(53, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --93
(54, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --94
-- Người thuộc Phiếu ĐK 21
(55, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --95
(55, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --96
(56, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --97
-- Người thuộc Phiếu ĐK 22
(57, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --98
(57, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --99
-- Người thuộc Phiếu ĐK 23
(58, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --100
(58, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --101
(58, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --102
(59, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --103
(60, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --104
(60, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --105
-- Người thuộc Phiếu ĐK 24
(61, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --106
(61, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --107
(61, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --108
(61, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --109
(62, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --110
(63, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --111
(63, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --112
(64, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --113
(65, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --114
(65, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --115
(65, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --116
-- Người thuộc Phiếu ĐK 25
(66, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --117
(66, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --118
(67, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --119
(68, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --120
(68, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --121
(69, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --122
-- Người thuộc Phiếu ĐK 26
(70, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --123
(70, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --124
(70, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --125
(71, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --126
(72, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --127
(72, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --128
-- Người thuộc Phiếu ĐK 27
(73, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --129
(73, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --130
(74, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --131
-- Người thuộc Phiếu ĐK 28
(75, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --132
(75, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --133
-- Người thuộc Phiếu ĐK 29
(76, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --134
(76, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --135
(76, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --136
(77, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --137
(78, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --138
(78, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --139
(79, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --140
(80, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --141
(80, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --142
-- Người thuộc Phiếu ĐK 30
(81, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --143
(81, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --144
(82, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --145
(83, 1, N'Hoàn thành', 5, N'Lẻ', NULL), --146
(83, 2, N'Hoàn thành', 5, N'Lẻ', NULL), --147
(84, 1, N'Hoàn thành', 5, N'Lẻ', NULL); --148



INSERT INTO CHI_TIET_PHIEU_TIEM
(MaPhieu, MaLo, HinhThucTiem, MuiThuMay, BacSiTiem, TinhTrangSauTiem, GhiChu, NgayHen, NgayTiem) VALUES
-- Người thuộc Phiếu ĐK 1
(1, 'LO121', N'Gói', 1, 'NV058', N'Ổn định', NULL, '2023-01-15', '2023-01-15'),
(1, 'LO105', N'Gói', 2, 'NV058', N'Mệt nhẹ', N'Uống nhiều nước', '2023-01-15', '2023-01-15'),
(2, 'LO003', N'Lẻ', 1, 'NV003', N'Ổn định', NULL, '2023-02-15', '2023-02-15'),
(3, 'LO001', N'Lẻ', 1, 'NV034', N'Ổn định', NULL, '2023-01-15', '2023-01-15'),
-- Người thuộc Phiếu ĐK 2
(4, 'LO134', N'Lẻ', 1, 'NV042', N'Ổn định', NULL, '2023-02-10', '2023-02-10'),
(4, 'LO134', N'Lẻ', 1, 'NV042', N'Mệt nhẹ', NULL, '2023-02-10', '2023-02-10'),
(5, 'LO022', N'Lẻ', 1, 'NV031', N'Ổn định', NULL, '2023-03-05', '2023-03-05'),
(6, 'LO190', N'Lẻ', 2, 'NV058', N'Ổn định', NULL, '2023-04-01', '2023-04-01'),
(6, 'LO190', N'Lẻ', 3, 'NV058', N'Mệt nhẹ', NULL, '2023-04-01', '2023-04-01'),
-- Người thuộc Phiếu ĐK 3
(7, 'LO167', N'Lẻ', 4, 'NV031', N'Ổn định', NULL, '2023-03-05', '2023-03-05'),
(7, 'LO167', N'Lẻ', 5, 'NV031', N'Ổn định', NULL, '2023-03-05', '2023-03-05'),
(8, 'LO059', N'Lẻ', 1, 'NV042', N'Ổn định', NULL, '2023-03-05', '2023-03-05'),
(9, 'LO144', N'Lẻ', 2, 'NV042', N'Ổn định', NULL, '2023-04-10', '2023-04-10'),
(9, 'LO144', N'Lẻ', 3, 'NV042', N'Mệt nhẹ', NULL, '2023-04-10', '2023-04-10'),
(10, 'LO089', N'Lẻ', 4, 'NV042', N'Ổn định', NULL, '2023-03-05', '2023-03-05'),
-- Người thuộc Phiếu ĐK 4
(11, 'LO042', N'Lẻ', 1, 'NV031', N'Ổn định', NULL, '2023-03-20', '2023-03-20'),
(12, 'LO161', N'Lẻ', 1, 'NV034', N'Ổn định', NULL, '2023-04-15', '2023-04-15'),
-- Người thuộc Phiếu ĐK 5
(13, 'LO173', N'Lẻ', 2, 'NV003', N'Ổn định', NULL, '2023-04-12', '2023-04-12'),
(13, 'LO173', N'Lẻ', 3, 'NV003', N'Mệt nhẹ', NULL, '2023-04-12', '2023-04-12'),
(14, 'LO028', N'Lẻ', 1, 'NV003', N'Ổn định', NULL, '2023-05-01', '2023-05-01'),
(15, 'LO120', N'Lẻ', 2, 'NV058', N'Ổn định', NULL, '2023-06-01', '2023-06-01'),
(15, 'LO120', N'Lẻ', 3, 'NV058', N'Mệt nhẹ', NULL, '2023-06-01', '2023-06-01'),
(16, 'LO039', N'Lẻ', 4, 'NV042', N'Ổn định', NULL, '2023-04-12', '2023-04-12'),
(17, 'LO152', N'Lẻ', 1, 'NV031', N'Ổn định', NULL, '2023-04-12', '2023-04-12'),
(18, 'LO094', N'Lẻ', 2, 'NV042', N'Ổn định', NULL, '2023-05-15', '2023-05-15'),
(18, 'LO094', N'Lẻ', 3, 'NV042', N'Mệt nhẹ', NULL, '2023-05-15', '2023-05-15'),
(19, 'LO017', N'Lẻ', 4, 'NV031', N'Ổn định', NULL, '2023-04-12', '2023-04-12'),
-- Người thuộc Phiếu ĐK 6
(20, 'LO067', N'Lẻ', 1, 'NV031', N'Ổn định', NULL, '2023-04-25', '2023-04-25'),
(20, 'LO132', N'Lẻ', 2, 'NV031', N'Mệt nhẹ', NULL, '2023-04-25', '2023-04-25'),
(21, 'LO008', N'Lẻ', 3, 'NV003', N'Ổn định', NULL, '2023-05-20', '2023-05-20'),
(22, 'LO072', N'Lẻ', 1, 'NV031', N'Ổn định', NULL, '2023-04-25', '2023-04-25'),
(22, 'LO072', N'Lẻ', 2, 'NV031', N'Mệt nhẹ', NULL, '2023-04-25', '2023-04-25'),
-- Người thuộc Phiếu ĐK 7
(23, 'LO019', N'Lẻ', 3, 'NV042', N'Ổn định', NULL, '2023-05-08', '2023-05-08'),
(24, 'LO071', N'Lẻ', 1, 'NV034', N'Ổn định', NULL, '2023-06-01', '2023-06-01'),
(25, 'LO060', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2023-07-01', '2023-07-01'),
(26, 'LO176', N'Lẻ', 2, 'NV064', N'Ổn định', NULL, '2023-08-01', '2023-08-01'),
(26, 'LO176', N'Lẻ', 3, 'NV064', N'Mệt nhẹ', NULL, '2023-08-01', '2023-08-01'),
(27, 'LO025', N'Lẻ', 4, 'NV058', N'Ổn định', NULL, '2023-05-08', '2023-05-08'),
(28, 'LO082', N'Lẻ', 5, 'NV031', N'Ổn định', NULL, '2023-06-15', '2023-06-15'),
(28, 'LO082', N'Lẻ', 6, 'NV031', N'Mệt nhẹ', NULL, '2023-06-15', '2023-06-15'),
(29, 'LO011', N'Lẻ', 1, 'NV034', N'Ổn định', NULL, '2023-05-08', '2023-05-08'),
(30, 'LO057', N'Lẻ', 2, 'NV031', N'Ổn định', NULL, '2023-05-08', '2023-05-08'),
(30, 'LO057', N'Lẻ', 3, 'NV031', N'Mệt nhẹ', NULL, '2023-05-08', '2023-05-08'),
(31, 'LO041', N'Lẻ', 1, 'NV034', N'Ổn định', NULL, '2023-06-20', '2023-06-20'),
(32, 'LO064', N'Lẻ', 2, 'NV042', N'Ổn định', NULL, '2023-07-20', '2023-07-20'),
(32, 'LO064', N'Lẻ', 3, 'NV042', N'Mệt nhẹ', NULL, '2023-07-20', '2023-07-20'),
(33, 'LO012', N'Lẻ', 4, 'NV031', N'Ổn định', NULL, '2023-05-08', '2023-05-08'),
(34, 'LO101', N'Lẻ', 5, 'NV034', N'Ổn định', NULL, '2023-06-25', '2023-06-25'),
(34, 'LO101', N'Lẻ', 6, 'NV034', N'Mệt nhẹ', NULL, '2023-06-25', '2023-06-25'),
-- Người thuộc Phiếu ĐK 8
(35, 'LO031', N'Lẻ', 1, 'NV034', N'Ổn định', NULL, '2023-05-18', '2023-05-18'),
(36, 'LO096', N'Lẻ', 2, 'NV034', N'Ổn định', NULL, '2023-05-18', '2023-05-18'),
(37, 'LO015', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2023-06-20', '2023-06-20'),
(38, 'LO158', N'Lẻ', 2, 'NV003', N'Ổn định', NULL, '2023-05-18', '2023-05-18'),
(38, 'LO158', N'Lẻ', 3, 'NV003', N'Mệt nhẹ', NULL, '2023-05-18', '2023-05-18'),
-- Người thuộc Phiếu ĐK 9
(39, 'LO020', N'Lẻ', 4, 'NV058', N'Ổn định', NULL, '2023-06-01', '2023-06-01'),
(40, 'LO137', N'Lẻ', 1, 'NV031', N'Ổn định', NULL, '2023-06-30', '2023-06-30'),
(40, 'LO137', N'Lẻ', 2, 'NV031', N'Mệt nhẹ', NULL, '2023-06-30', '2023-06-30'),
(41, 'LO045', N'Lẻ', 1, 'NV058', N'Ổn định', N'Không có phản ứng', '2023-06-15', '2023-06-15'),
-- Người thuộc Phiếu ĐK 10
(42, 'LO122', N'Lẻ', 1, 'NV031', N'Ổn định', N'Không có phản ứng', '2023-06-15', '2023-06-15'),
(42, 'LO087', N'Lẻ', 2, 'NV031', N'Mệt nhẹ', N'Uống nhiều nước', '2023-06-15', '2023-06-15'),
(43, 'LO011', N'Lẻ', 1, 'NV034', N'Ổn định', N'Không có phản ứng', '2023-07-10', '2023-07-10'),
(43, 'LO011', N'Lẻ', 2, 'NV034', N'Ổn định', N'Không có phản ứng', '2023-07-10', '2023-07-10'),
-- Người thuộc Phiếu ĐK 11
(44, 'LO032', N'Lẻ', 1, 'NV031', N'Sốt nhẹ', N'Theo dõi 24h', '2023-07-03', '2023-07-03'),
(45, 'LO150', N'Lẻ', 1, 'NV058', N'Ổn định', N'Không có phản ứng', '2023-08-03', '2023-08-03'),
(45, 'LO150', N'Lẻ', 2, 'NV058', N'Đau chỗ tiêm', N'Dặn dò theo dõi', '2023-08-03', '2023-08-03'),
(46, 'LO008', N'Lẻ', 1, 'NV003', N'Ổn định', N'Không có phản ứng', '2023-07-03', '2023-07-03'),
(47, 'LO101', N'Lẻ', 1, 'NV034', N'Ổn định', N'Không có phản ứng', '2023-07-03', '2023-07-03'),
(47, 'LO101', N'Lẻ', 2, 'NV034', N'Ổn định', N'Không có phản ứng', '2023-07-03', '2023-07-03'),
(47, 'LO101', N'Lẻ', 3, 'NV034', N'Mệt nhẹ', N'Khuyên nghỉ ngơi', '2023-07-03', '2023-07-03'),
(48, 'LO066', N'Lẻ', 1, 'NV034', N'Ổn định', N'Không có phản ứng', '2023-08-10', '2023-08-10'),
(49, 'LO123', N'Lẻ', 1, 'NV003', N'Ổn định', N'Không có phản ứng', '2023-09-05', '2023-09-05'),
-- Người thuộc Phiếu ĐK 12
(50, 'LO037', N'Lẻ', 1, 'NV031', N'Ổn định', N'Không có phản ứng', '2023-07-20', '2023-07-20'),
(50, 'LO192', N'Lẻ', 2, 'NV031', N'Mệt nhẹ', N'Nghỉ ngơi', '2023-07-20', '2023-07-20'),
(51, 'LO091', N'Lẻ', 1, 'NV034', N'Ổn định', N'Không có phản ứng', '2023-08-20', '2023-08-20'),
(52, 'LO054', N'Lẻ', 1, 'NV042', N'Ổn định', N'Không có phản ứng', '2023-07-20', '2023-07-20'),
(52, 'LO054', N'Lẻ', 2, 'NV042', N'Đau tay nhẹ', N'Dặn theo dõi', '2023-07-20', '2023-07-20'),
-- Người thuộc Phiếu ĐK 13
(53, 'LO118', N'Lẻ', 1, 'NV003', N'Ổn định', N'Không có phản ứng', '2023-08-05', '2023-08-05'),
-- Người thuộc Phiếu ĐK 14
(54, 'LO026', N'Lẻ', 1, 'NV034', N'Ổn định', N'Không có phản ứng', '2023-08-18', '2023-08-18'),
(55, 'LO144', N'Lẻ', 1, 'NV042', N'Ổn định', N'Không có phản ứng', '2023-09-15', '2023-09-15'),
(55, 'LO179', N'Lẻ', 2, 'NV042', N'Ổn định', N'Không có phản ứng', '2023-09-15', '2023-09-15'),
(56, 'LO059', N'Lẻ', 1, 'NV042', N'Mệt nhẹ', N'Nghỉ ngơi', '2023-10-10', '2023-10-10'),
(57, 'LO034', N'Lẻ', 1, 'NV042', N'Ổn định', N'Không có phản ứng', '2023-08-18', '2023-08-18'),
(58, 'LO167', N'Lẻ', 1, 'NV031', N'Ổn định', N'Không có phản ứng', '2023-08-18', '2023-08-18'),
(58, 'LO167', N'Lẻ', 2, 'NV031', N'Ổn định', N'Không có phản ứng', '2023-08-18', '2023-08-18'),
(59, 'LO072', N'Lẻ', 1, 'NV031', N'Ổn định', N'Không có phản ứng', '2023-09-20', '2023-09-20'),
(60, 'LO002', N'Lẻ', 1, 'NV031', N'Ổn định', N'Không có phản ứng', '2023-08-18', '2023-08-18'),
(60, 'LO137', N'Lẻ', 2, 'NV031', N'Mệt nhẹ', N'Dặn uống nước', '2023-08-18', '2023-08-18'),
(61, 'LO053', N'Lẻ', 1, 'NV003', N'Ổn định', N'Không có phản ứng', '2023-08-18', '2023-08-18'),
(62, 'LO125', N'Lẻ', 1, 'NV058', N'Ổn định', N'Không có phản ứng', '2023-09-25', '2023-09-25'),
(62, 'LO125', N'Lẻ', 2, 'NV058', N'Ổn định', N'Không có phản ứng', '2023-09-25', '2023-09-25'),
-- Người thuộc Phiếu ĐK 15
(63, 'LO043', N'Lẻ', 1, 'NV003', N'Ổn định', N'Không có phản ứng', '2023-09-10', '2023-09-10'),
(64, 'LO105', N'Lẻ', 1, 'NV058', N'Ổn định', N'Không có phản ứng', '2023-09-10', '2023-09-10'),
(65, 'LO013', N'Lẻ', 1, 'NV003', N'Ổn định', N'Không có phản ứng', '2023-10-05', '2023-10-05'),
(65, 'LO013', N'Lẻ', 2, 'NV003', N'Mệt nhẹ', N'Nghỉ ngơi', '2023-10-05', '2023-10-05'),
(66, 'LO062', N'Lẻ', 1, 'NV031', N'Ổn định', N'Không có phản ứng', '2023-09-10', '2023-09-10'),
(67, 'LO176', N'Lẻ', 1, 'NV034', N'Ổn định', N'Không có phản ứng', '2023-09-30', '2023-09-30'),
(68, 'LO120', N'Lẻ', 1, 'NV058', N'Ổn định', N'Không có phản ứng', '2023-10-20', '2023-10-20'),
(69, 'LO022', N'Lẻ', 1, 'NV031', N'Ổn định', N'Không có phản ứng', '2023-09-10', '2023-09-10'),
-- Người thuộc Phiếu ĐK 16
(70, 'LO199', N'Lẻ', 1, 'NV042', N'Ổn định', N'Không có phản ứng', '2023-09-25', '2023-09-25'),
(71, 'LO147', N'Lẻ', 1, 'NV031', N'Mệt nhẹ', N'Nghỉ ngơi', '2023-10-25', '2023-10-25'),
(71, 'LO147', N'Lẻ', 2, 'NV031', N'Ổn định', N'Không có phản ứng', '2023-10-25', '2023-10-25'),
(72, 'LO036', N'Lẻ', 1, 'NV034', N'Ổn định', N'Không có phản ứng', '2023-09-25', '2023-09-25'),
-- Người thuộc Phiếu ĐK 17
(73, 'LO089', N'Lẻ', 1, 'NV042', N'Ổn định', N'Không có phản ứng', '2023-10-12', '2023-10-12'),
(73, 'LO089', N'Lẻ', 2, 'NV042', N'Ổn định', N'Không có phản ứng', '2023-10-12', '2023-10-12'),
(74, 'LO055', N'Lẻ', 1, 'NV058', N'Ổn định', N'Không có phản ứng', '2023-11-01', '2023-11-01'),
-- Người thuộc Phiếu ĐK 18
(75, 'LO170', N'Lẻ', 1, 'NV058', N'Ổn định', N'Không có phản ứng', '2023-10-28', '2023-10-28'),
(75, 'LO170', N'Lẻ', 2, 'NV058', N'Sốt nhẹ', N'Theo dõi', '2023-10-28', '2023-10-28'),
(76, 'LO033', N'Lẻ', 1, 'NV003', N'Ổn định', N'Không có phản ứng', '2023-11-20', '2023-11-20'),
(77, 'LO158', N'Lẻ', 1, 'NV003', N'Ổn định', N'Không có phản ứng', '2023-12-10', '2023-12-10'),
(78, 'LO049', N'Lẻ', 1, 'NV042', N'Ổn định', N'Không có phản ứng', '2023-10-28', '2023-10-28'),
(79, 'LO183', N'Lẻ', 1, 'NV003', N'Ổn định', N'Không có phản ứng', '2023-10-28', '2023-10-28'),
(80, 'LO071', N'Lẻ', 1, 'NV034', N'Ổn định', N'Không có phản ứng', '2023-11-25', '2023-11-25'),
(80, 'LO071', N'Lẻ', 2, 'NV034', N'Ổn định', N'Không có phản ứng', '2023-11-25', '2023-11-25'),
-- Người thuộc Phiếu ĐK 19
(84, 'LO173', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2023-11-05', '2023-11-05'),
(85, 'LO120', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2023-11-05', '2023-11-05'),
(86, 'LO120', N'Lẻ', 2, 'NV058', N'Ổn định', NULL, '2023-11-25', '2023-11-25'),
(87, 'LO039', N'Lẻ', 2, 'NV058', N'Ổn định', NULL, '2023-11-05', '2023-11-05'),
-- Người thuộc Phiếu ĐK 20
(88, 'LO152', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2023-11-22', '2023-11-22'),
(89, 'LO094', N'Lẻ', 2, 'NV058', N'Ổn định', NULL, '2023-12-15', '2023-12-15'),
(90, 'LO017', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-01-05', '2024-01-05'),
(91, 'LO067', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2023-11-22', '2023-11-22'),
(92, 'LO132', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2023-11-22', '2023-11-22'),
(93, 'LO008', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2023-12-20', '2023-12-20'),
(94, 'LO072', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2023-11-22', '2023-11-22'),
-- Người thuộc Phiếu ĐK 21
(95, 'LO019', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2023-12-02', '2023-12-02'),
(96, 'LO071', N'Lẻ', 2, 'NV058', N'Ổn định', NULL, '2024-01-15', '2024-01-15'),
(97, 'LO060', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2023-12-02', '2023-12-02'),
-- Người thuộc Phiếu ĐK 22
(98, 'LO176', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2023-12-15', '2023-12-15'),
(99, 'LO025', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-01-20', '2024-01-20'),
-- Người thuộc Phiếu ĐK 23
(100, 'LO082', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-01-10', '2024-01-10'),
(101, 'LO011', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-02-05', '2024-02-05'),
(102, 'LO057', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-03-01', '2024-03-01'),
(103, 'LO041', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-01-10', '2024-01-10'),
(104, 'LO064', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-01-10', '2024-01-10'),
(105, 'LO012', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-02-12', '2024-02-12'),
-- Người thuộc Phiếu ĐK 24
(106, 'LO101', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-01-25', '2024-01-25'),
(107, 'LO031', N'Lẻ', 2, 'NV058', N'Ổn định', NULL, '2024-02-20', '2024-02-20'),
(108, 'LO096', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-03-15', '2024-03-15'),
(109, 'LO015', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-04-10', '2024-04-10'),
(110, 'LO158', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-01-25', '2024-01-25'),
(111, 'LO020', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-01-25', '2024-01-25'),
(112, 'LO137', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-02-22', '2024-02-22'),
(113, 'LO045', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-01-25', '2024-01-25'),
(114, 'LO122', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-01-25', '2024-01-25'),
(115, 'LO087', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-02-25', '2024-02-25'),
(116, 'LO011', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-04-01', '2024-04-01'),
-- Người thuộc Phiếu ĐK 25
(117, 'LO032', N'Lẻ', 1, 'NV058', N'Sốt nhẹ', NULL, '2024-02-05', '2024-02-05'),
(118, 'LO150', N'Lẻ', 2, 'NV058', N'Ổn định', NULL, '2024-03-10', '2024-03-10'),
(119, 'LO008', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-02-05', '2024-02-05'),
(120, 'LO101', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-02-05', '2024-02-05'),
(121, 'LO066', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-03-01', '2024-03-01'),
(122, 'LO123', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-02-05', '2024-02-05'),
-- Người thuộc Phiếu ĐK 26
(123, 'LO037', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-02-18', '2024-02-18'),
(124, 'LO192', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-03-15', '2024-03-15'),
(125, 'LO091', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-04-01', '2024-04-01'),
(126, 'LO054', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-02-18', '2024-02-18'),
(127, 'LO118', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-02-18', '2024-02-18'),
(128, 'LO026', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-03-20', '2024-03-20'),
-- Người thuộc Phiếu ĐK 27
(129, 'LO144', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-03-01', '2024-03-01'),
(130, 'LO179', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-04-01', '2024-04-01'),
(131, 'LO059', N'Lẻ', 1, 'NV058', N'Mệt nhẹ', NULL, '2024-03-01', '2024-03-01'),
-- Người thuộc Phiếu ĐK 28
(132, 'LO034', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-03-15', '2024-03-15'),
(133, 'LO167', N'Lẻ', 2, 'NV058', N'Ổn định', NULL, '2024-04-10', '2024-04-10'),
-- Người thuộc Phiếu ĐK 29
(134, 'LO072', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-03-28', '2024-03-28'),
(135, 'LO002', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-04-25', '2024-04-25'),
(136, 'LO137', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-05-15', '2024-05-15'),
(137, 'LO053', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-03-28', '2024-03-28'),
(138, 'LO125', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-03-28', '2024-03-28'),
(139, 'LO043', N'Lẻ', 1, 'NV058', N'Mệt nhẹ', NULL, '2024-04-20', '2024-04-20'),
(140, 'LO105', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-03-28', '2024-03-28'),
(141, 'LO013', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-03-28', '2024-03-28'),
(142, 'LO062', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-05-02', '2024-05-02'),
-- Người thuộc Phiếu ĐK 30
(143, 'LO176', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-04-10', '2024-04-10'),
(144, 'LO120', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-05-05', '2024-05-05'),
(145, 'LO022', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-04-10', '2024-04-10'),
(146, 'LO199', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-04-10', '2024-04-10'),
(147, 'LO147', N'Lẻ', 2, 'NV058', N'Mệt nhẹ', NULL, '2024-05-15', '2024-05-15'),
(148, 'LO036', N'Lẻ', 1, 'NV058', N'Ổn định', NULL, '2024-04-10', '2024-04-10');



INSERT INTO PHIEUKHAMSANGLOC
(MaPhieu, NgayKham, ChieuCao, CanNang, Mach, HuyetAp, NhipTho, KetLuan, GhiChu, MaBacSiKham) VALUES

-- Người thuộc Phiếu 1
(1, '2023-01-15', 170.2, 65.5, 78, '120/80', 18, N'Đủ điều kiện', N'Không có vấn đề sức khỏe', 'NV052'),
(2, '2023-02-15', 170.2, 66.0, 80, '118/79', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV041'),
(3, '2023-01-15', 168.4, 60.3, 76, '115/75', 17, N'Đủ điều kiện', N'Hơi thiếu cân nhưng vẫn tiêm được', 'NV030'),

-- Người thuộc Phiếu 2
(4, '2023-02-10', 172.0, 70.1, 82, '121/81', 20, N'Đủ điều kiện', N'Không có vấn đề', 'NV051'),
(5, '2023-03-05', 172.0, 70.0, 77, '119/78', 18, N'Đủ điều kiện', N'Ổn định', 'NV002'),
(6, '2023-04-01', 172.0, 71.2, 79, '122/82', 19, N'Đủ điều kiện', N'Sức khỏe tốt', 'NV052'),

-- Người thuộc Phiếu 3
(7, '2023-03-05', 165.0, 58.2, 75, '116/76', 18, N'Đủ điều kiện', N'Không có vấn đề', 'NV041'),
(8, '2023-03-05', 160.5, 55.0, 80, '118/77', 20, N'Đủ điều kiện', N'Ổn định', 'NV051'),
(9, '2023-04-10', 160.5, 55.8, 81, '117/78', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV051'),
(10, '2023-03-05', 175.3, 72.1, 82, '121/80', 18, N'Đủ điều kiện', N'Không có bệnh nền', 'NV051'),

-- Người thuộc Phiếu 4
(11, '2023-03-20', 168.0, 62.4, 77, '120/80', 19, N'Đủ điều kiện', N'Ổn định', 'NV002'),
(12, '2023-04-15', 168.0, 63.0, 79, '119/79', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV030'),

-- Người thuộc Phiếu 5
(13, '2023-04-12', 172.1, 68.0, 80, '117/77', 18, N'Đủ điều kiện', N'Không có vấn đề', 'NV051'),
(14, '2023-05-01', 172.1, 68.5, 81, '118/79', 19, N'Đủ điều kiện', N'Ổn định', 'NV041'),
(15, '2023-06-01', 172.1, 69.0, 79, '120/80', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(16, '2023-04-12', 163.0, 55.5, 76, '116/75', 17, N'Đủ điều kiện', N'Hơi gầy nhưng vẫn tiêm được', 'NV051'),
(17, '2023-04-12', 170.0, 65.5, 78, '119/78', 18, N'Đủ điều kiện', N'Không có vấn đề', 'NV002'),
(18, '2023-05-15', 170.0, 66.0, 80, '120/80', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(19, '2023-04-12', 168.5, 62.0, 77, '118/79', 18, N'Đủ điều kiện', N'Ổn định', 'NV002'),

-- Người thuộc Phiếu 6
(20, '2023-04-25', 175.0, 75.0, 82, '121/82', 20, N'Đủ điều kiện', N'Không có bệnh nền', 'NV002'),
(21, '2023-05-20', 175.0, 76.0, 83, '122/81', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV041'),
(22, '2023-04-25', 166.0, 59.2, 78, '118/78', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV051'),

-- Người thuộc Phiếu ĐK 7
(23, '2023-05-08', 170.5, 65.2, 78, '120/80', 18, N'Đủ điều kiện', N'Không có vấn đề', 'NV051'),
(24, '2023-06-01', 170.5, 65.8, 79, '118/79', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV030'),
(25, '2023-07-01', 170.5, 66.1, 77, '119/78', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(26, '2023-08-01', 170.5, 66.7, 81, '121/81', 19, N'Đủ điều kiện', N'Thể trạng tốt', 'NV051'),
(27, '2023-05-08', 162.0, 56.4, 75, '115/75', 18, N'Đủ điều kiện', N'Hơi gầy nhưng vẫn tiêm được', 'NV052'),
(28, '2023-06-15', 162.0, 56.9, 76, '116/76', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(29, '2023-05-08', 168.0, 63.0, 79, '119/79', 19, N'Đủ điều kiện', N'Không vấn đề', 'NV030'),
(30, '2023-05-08', 173.2, 70.5, 80, '120/80', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(31, '2023-06-20', 173.2, 71.0, 82, '121/81', 19, N'Đủ điều kiện', N'Không có bệnh nền', 'NV030'),
(32, '2023-07-20', 173.2, 71.5, 83, '122/82', 20, N'Đủ điều kiện', N'Khỏe mạnh', 'NV051'),
(33, '2023-05-08', 165.0, 60.0, 77, '117/77', 18, N'Đủ điều kiện', N'Không có vấn đề', 'NV002'),
(34, '2023-06-25', 165.0, 60.3, 78, '118/78', 19, N'Đủ điều kiện', N'Ổn định', 'NV002'),

-- Người thuộc Phiếu ĐK 8
(35, '2023-05-18', 171.0, 68.5, 79, '120/79', 18, N'Đủ điều kiện', N'Không có vấn đề', 'NV030'),
(36, '2023-05-18', 160.5, 54.5, 77, '116/76', 18, N'Đủ điều kiện', N'Ổn định', 'NV030'),
(37, '2023-06-20', 160.5, 55.0, 78, '117/77', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(38, '2023-05-18', 167.2, 62.0, 80, '119/78', 18, N'Đủ điều kiện', N'Không có vấn đề', 'NV051'),

-- Người thuộc Phiếu ĐK 9
(39, '2023-06-01', 169.0, 64.0, 78, '118/78', 18, N'Đủ điều kiện', N'Không có vấn đề', 'NV052'),
(40, '2023-06-30', 169.0, 64.2, 80, '119/79', 19, N'Đủ điều kiện', N'Ổn định', 'NV041'),
(41, '2023-06-15', 175.0, 74.0, 82, '121/81', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),

-- Người thuộc Phiếu ĐK 10
(42, '2023-06-15', 170.0, 65.0, 77, '120/80', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV002'),
(43, '2023-07-10', 170.0, 65.5, 79, '121/81', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV002'),

-- Người thuộc Phiếu ĐK 11
(44, '2023-07-03', 168.0, 63.5, 78, '118/78', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV002'),
(45, '2023-08-03', 168.0, 63.8, 80, '119/79', 19, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(46, '2023-07-03', 170.0, 65.0, 79, '120/80', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV041'),
(47, '2023-07-03', 169.0, 64.5, 77, '117/77', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV051'),
(48, '2023-08-10', 169.0, 65.0, 80, '119/79', 19, N'Đủ điều kiện', N'Ổn định', 'NV030'),
(49, '2023-09-05', 169.0, 65.2, 78, '118/78', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV041'),

-- Người thuộc Phiếu ĐK 12
(50, '2023-07-20', 165.0, 60.0, 76, '116/76', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV002'),
(51, '2023-08-20', 165.0, 60.5, 78, '118/78', 19, N'Đủ điều kiện', N'Ổn định', 'NV030'),
(52, '2023-07-20', 167.0, 61.0, 77, '117/77', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV051'),

-- Người thuộc Phiếu ĐK 13
(53, '2023-08-05', 172.0, 68.0, 79, '120/80', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV041'),

-- Người thuộc Phiếu ĐK 14
(54, '2023-08-18', 171.0, 67.5, 78, '119/79', 18, N'Đủ điều kiện', N'Ổn định', 'NV030'),
(55, '2023-09-15', 171.0, 67.8, 79, '120/80', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV051'),
(56, '2023-10-10', 171.0, 68.0, 80, '121/81', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV051'),
(57, '2023-08-18', 170.0, 66.0, 77, '118/78', 18, N'Đủ điều kiện', N'Ổn định', 'NV051'),
(58, '2023-08-18', 174.0, 70.0, 82, '122/82', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV002'),
(59, '2023-09-20', 174.0, 70.5, 81, '121/81', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV002'),
(60, '2023-08-18', 168.0, 63.0, 76, '117/77', 18, N'Đủ điều kiện', N'Ổn định', 'NV002'),
(61, '2023-08-18', 169.0, 64.0, 78, '119/79', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV041'),
(62, '2023-09-25', 169.0, 64.3, 79, '120/80', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),

-- Người thuộc Phiếu ĐK 15
(63, '2023-09-10', 173.0, 69.0, 80, '121/81', 18, N'Đủ điều kiện', N'Ổn định', 'NV041'),
(64, '2023-09-10', 170.0, 66.5, 78, '118/78', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(65, '2023-10-05', 170.0, 66.8, 79, '119/79', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(66, '2023-09-10', 175.0, 72.0, 81, '122/82', 19, N'Đủ điều kiện', N'Ổn định', 'NV002'),
(67, '2023-09-30', 175.0, 72.3, 82, '123/83', 19, N'Đủ điều kiện', N'Không vấn đề', 'NV030'),
(68, '2023-10-20', 175.0, 72.5, 83, '124/84', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(69, '2023-09-10', 168.0, 63.0, 77, '117/77', 18, N'Đủ điều kiện', N'Ổn định', 'NV002'),

-- Người thuộc Phiếu ĐK 16
(70, '2023-09-25', 172.0, 69.5, 80, '121/81', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV051'),
(71, '2023-10-25', 172.0, 70.0, 81, '122/82', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(72, '2023-09-25', 170.0, 66.0, 78, '118/78', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV030'),

-- Người thuộc Phiếu ĐK 17
(73, '2023-10-12', 171.0, 67.0, 79, '119/79', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(74, '2023-11-01', 171.0, 67.2, 80, '120/80', 19, N'Đủ điều kiện', N'Ổn định', 'NV052'),

-- Người thuộc Phiếu ĐK 18
(75, '2023-10-28', 169.0, 64.0, 78, '118/78', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(76, '2023-11-20', 169.0, 64.5, 79, '119/79', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV041'),
(77, '2023-12-10', 169.0, 64.8, 80, '120/80', 18, N'Đủ điều kiện', N'Ổn định', 'NV041'),
(78, '2023-10-28', 170.0, 65.0, 79, '119/79', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV051'),
(79, '2023-10-28', 172.0, 68.0, 81, '121/81', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV041'),
(80, '2023-11-25', 172.0, 68.2, 82, '122/82', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(81, '2023-10-28', 168.0, 63.0, 77, '117/77', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(82, '2023-10-28', 174.0, 70.0, 82, '122/82', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(83, '2023-11-30', 174.0, 70.3, 83, '123/83', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),

-- Người thuộc Phiếu ĐK 19
(84, '2023-11-05', 173.0, 69.0, 80, '121/81', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(85, '2023-11-05', 171.0, 67.0, 79, '119/79', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(86, '2023-11-25', 171.0, 67.3, 80, '120/80', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(87, '2023-11-05', 170.0, 66.0, 78, '118/78', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),

-- Người thuộc Phiếu ĐK 20
(88, '2023-11-22', 172.0, 68.0, 80, '121/81', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(89, '2023-12-15', 172.0, 68.3, 81, '122/82', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(90, '2024-01-05', 172.0, 68.5, 82, '123/83', 19, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(91, '2023-11-22', 170.0, 66.0, 79, '119/79', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(92, '2023-11-22', 174.0, 70.0, 82, '122/82', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(93, '2023-12-20', 174.0, 70.4, 83, '123/83', 19, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(94, '2023-11-22', 169.0, 64.0, 78, '118/78', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),

-- Người thuộc Phiếu ĐK 21
(95, '2023-12-02', 171.0, 67.0, 79, '119/79', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(96, '2024-01-15', 171.0, 67.3, 80, '120/80', 19, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(97, '2023-12-02', 169.0, 64.5, 78, '118/78', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),

-- Người thuộc Phiếu ĐK 22
(98, '2023-12-15', 172.0, 68.0, 80, '121/81', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(99, '2024-01-20', 172.0, 68.4, 81, '122/82', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),

-- Người thuộc Phiếu ĐK 23
(100, '2024-01-10', 170.0, 66.0, 79, '119/79', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(101, '2024-02-05', 170.0, 66.3, 80, '120/80', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(102, '2024-03-01', 170.0, 66.5, 81, '121/81', 19, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(103, '2024-01-10', 169.0, 64.5, 78, '118/78', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(104, '2024-01-10', 168.0, 63.5, 77, '117/77', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(105, '2024-02-12', 168.0, 63.8, 78, '118/78', 19, N'Đủ điều kiện', N'Ổn định', 'NV052'),

-- Người thuộc Phiếu ĐK 24
(106, '2024-01-25', 172.0, 68.0, 80, '121/81', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(107, '2024-02-20', 172.0, 68.3, 81, '122/82', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(108, '2024-03-15', 172.0, 68.6, 82, '123/83', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(109, '2024-04-10', 172.0, 69.0, 83, '124/84', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(110, '2024-01-25', 170.0, 66.0, 79, '119/79', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(111, '2024-01-25', 169.0, 64.5, 78, '118/78', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(112, '2024-02-22', 169.0, 64.8, 79, '119/79', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(113, '2024-01-25', 174.0, 70.0, 82, '122/82', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(114, '2024-01-25', 168.0, 63.0, 77, '117/77', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(115, '2024-02-25', 168.0, 63.3, 78, '118/78', 19, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(116, '2024-04-01', 168.0, 63.6, 79, '119/79', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),

-- Người thuộc Phiếu ĐK 25
(117, '2024-02-05', 170.0, 66.0, 79, '119/79', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(118, '2024-03-10', 170.0, 66.3, 80, '120/80', 19, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(119, '2024-02-05', 169.0, 64.5, 78, '118/78', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(120, '2024-02-05', 171.0, 67.0, 79, '119/79', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(121, '2024-03-01', 171.0, 67.2, 80, '120/80', 19, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(122, '2024-02-05', 172.0, 68.0, 81, '121/81', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),

-- Người thuộc Phiếu ĐK 26
(123, '2024-02-18', 173.0, 69.0, 82, '122/82', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(124, '2024-03-15', 173.0, 69.3, 83, '123/83', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(125, '2024-04-01', 173.0, 69.6, 84, '124/84', 19, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(126, '2024-02-18', 170.0, 66.0, 78, '118/78', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(127, '2024-02-18', 169.0, 64.5, 77, '117/77', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(128, '2024-03-20', 169.0, 64.8, 78, '118/78', 19, N'Đủ điều kiện', N'Ổn định', 'NV052'),

-- Người thuộc Phiếu ĐK 27
(129, '2024-03-01', 171.0, 67.0, 79, '119/79', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(130, '2024-04-01', 171.0, 67.3, 80, '120/80', 19, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(131, '2024-03-01', 172.0, 68.0, 81, '121/81', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),

-- Người thuộc Phiếu ĐK 28
(132, '2024-03-15', 170.0, 66.0, 78, '118/78', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(133, '2024-04-10', 170.0, 66.3, 79, '119/79', 19, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),

-- Người thuộc Phiếu ĐK 29
(134, '2024-03-28', 173.0, 69.0, 80, '121/81', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(135, '2024-04-25', 173.0, 69.3, 81, '122/82', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(136, '2024-05-15', 173.0, 69.6, 82, '123/83', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(137, '2024-03-28', 172.0, 68.0, 79, '119/79', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(138, '2024-03-28', 171.0, 67.0, 78, '118/78', 18, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(139, '2024-04-20', 171.0, 67.3, 79, '119/79', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(140, '2024-03-28', 174.0, 70.0, 82, '122/82', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(141, '2024-03-28', 168.0, 63.0, 77, '117/77', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(142, '2024-05-02', 168.0, 63.3, 78, '118/78', 19, N'Đủ điều kiện', N'Ổn định', 'NV052'),

-- Người thuộc Phiếu ĐK 30
(143, '2024-04-10', 171.0, 67.0, 79, '119/79', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(144, '2024-05-05', 171.0, 67.3, 80, '120/80', 18, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(145, '2024-04-10', 172.0, 68.0, 81, '121/81', 19, N'Đủ điều kiện', N'Ổn định', 'NV052'),
(146, '2024-04-10', 173.0, 69.0, 82, '122/82', 18, N'Đủ điều kiện', N'Không vấn đề', 'NV052'),
(147, '2024-05-15', 173.0, 69.3, 83, '123/83', 19, N'Đủ điều kiện', N'Khỏe mạnh', 'NV052'),
(148, '2024-04-10', 170.0, 66.0, 78, '118/78', 18, N'Đủ điều kiện', N'Ổn định', 'NV052');

-- =============================================================================================================================
--------------------------------------------------- QUY TRÌNH NGHIỆP VỤ THANH TOÁN ---------------------------------------------
-- ============================================================================================================================



INSERT INTO HOADON (MaKH, MaPhieuTiem, NgayThanhToan, TongTien, TrangThaiThanhToan, HinhThucThanhToan)
VALUES
('KH0001', 2, '2023-03-15', 200000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0051', 3, '2023-06-22', 150000, N'Đã thanh toán', N'Thẻ'),
('KH0002', 4, '2023-09-10', 960000, N'Đã thanh toán', N'Tiền mặt'),
('KH0002', 5, '2023-11-05', 160000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0002', 6, '2024-01-18', 2080000, N'Đã thanh toán', N'Thẻ'),
('KH0003', 7, '2024-03-30', 810000, N'Đã thanh toán', N'Tiền mặt'),
('KH0052', 8, '2024-05-12', 500000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0052', 9, '2024-07-25', 580000, N'Đã thanh toán', N'Thẻ'),
('KH0053', 10, '2024-09-08', 290000, N'Đã thanh toán', N'Tiền mặt'),
('KH0004', 11, '2024-10-15', 180000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0004', 12, '2024-11-20', 1500000, N'Đã thanh toán', N'Thẻ'),
('KH0005', 13, '2024-12-05', 870000, N'Đã thanh toán', N'Tiền mặt'),
('KH0005', 14, '2025-01-10', 400000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0005', 15, '2025-02-14', 340000, N'Đã thanh toán', N'Thẻ'),
('KH0054', 16, '2025-03-22', 170000, N'Đã thanh toán', N'Tiền mặt'),
('KH0055', 17, '2025-04-18', 660000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0055', 18, '2025-05-30', 680000, N'Đã thanh toán', N'Thẻ'),
('KH0056', 19, '2025-06-12', 155000, N'Đã thanh toán', N'Tiền mặt'),
('KH0006', 20, '2025-07-05', 920000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0006', 21, '2025-08-10', 190000, N'Đã thanh toán', N'Thẻ'),
('KH0057', 22, '2025-09-15', 250000, N'Đã thanh toán', N'Tiền mặt'),
('KH0007', 23, '2023-02-28', 140000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0007', 24, '2023-04-10', 480000, N'Đã thanh toán', N'Thẻ'),
('KH0007', 25, '2023-05-20', 220000, N'Đã thanh toán', N'Tiền mặt'),
('KH0007', 26, '2023-07-15', 1800000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0058', 27, '2023-08-25', 170000, N'Đã thanh toán', N'Thẻ'),
('KH0058', 28, '2023-10-05', 440000, N'Đã thanh toán', N'Tiền mặt'),
('KH0059', 29, '2023-11-15', 250000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0060', 30, '2023-12-20', 480000, N'Đã thanh toán', N'Thẻ'),
('KH0060', 31, '2024-02-10', 190000, N'Đã thanh toán', N'Tiền mặt'),
('KH0060', 32, '2024-03-25', 460000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0061', 33, '2024-04-30', 260000, N'Đã thanh toán', N'Thẻ'),
('KH0061', 34, '2024-06-15', 150000, N'Đã thanh toán', N'Tiền mặt'),
('KH0008', 35, '2024-07-20', 200000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0062', 36, '2024-08-25', 720000, N'Đã thanh toán', N'Thẻ'),
('KH0062', 37, '2024-09-30', 150000, N'Đã thanh toán', N'Tiền mặt'),
('KH0063', 38, '2024-10-10', 720000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0009', 39, '2024-11-15', 170000, N'Đã thanh toán', N'Thẻ'),
('KH0009', 40, '2024-12-20', 510000, N'Đã thanh toán', N'Tiền mặt'),
('KH0010', 41, '2025-01-25', 440000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0064', 42, '2025-02-28', 360000, N'Đã thanh toán', N'Thẻ'),
('KH0064', 43, '2025-03-15', 500000, N'Đã thanh toán', N'Tiền mặt'),
('KH0011', 44, '2025-04-20', 210000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0011', 45, '2025-05-25', 1280000, N'Đã thanh toán', N'Thẻ'),
('KH0012', 46, '2025-06-30', 380000, N'Đã thanh toán', N'Tiền mặt'),
('KH0013', 47, '2025-07-10', 150000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0013', 48, '2025-08-15', 380000, N'Đã thanh toán', N'Thẻ'),
('KH0013', 49, '2025-09-20', 370000, N'Đã thanh toán', N'Tiền mặt'),
('KH0014', 50, '2023-01-10', 2120000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0014', 51, '2023-02-15', 310000, N'Đã thanh toán', N'Thẻ'),
('KH0015', 52, '2023-03-20', 200000, N'Đã thanh toán', N'Tiền mặt'),
('KH0016', 53, '2023-04-25', 640000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0017', 54, '2023-05-30', 160000, N'Đã thanh toán', N'Thẻ'),
('KH0017', 55, '2023-06-15', 1860000, N'Đã thanh toán', N'Tiền mặt'),
('KH0017', 56, '2023-07-20', 250000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0018', 57, '2023-08-25', 200000, N'Đã thanh toán', N'Thẻ'),
('KH0019', 58, '2023-09-30', 1620000, N'Đã thanh toán', N'Tiền mặt'),
('KH0019', 59, '2023-10-15', 250000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0020', 60, '2023-11-20', 510000, N'Đã thanh toán', N'Thẻ'),
('KH0021', 61, '2023-12-25', 460000, N'Đã thanh toán', N'Tiền mặt'),
('KH0021', 62, '2024-01-30', 390000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0022', 63, '2024-02-15', 400000, N'Đã thanh toán', N'Thẻ'),
('KH0023', 64, '2024-03-20', 190000, N'Đã thanh toán', N'Tiền mặt'),
('KH0023', 65, '2024-04-25', 600000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0024', 66, '2024-05-30', 200000, N'Đã thanh toán', N'Thẻ'),
('KH0024', 67, '2024-06-15', 900000, N'Đã thanh toán', N'Tiền mặt'),
('KH0024', 68, '2024-07-20', 680000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0025', 69, '2024-08-25', 160000, N'Đã thanh toán', N'Thẻ'),
('KH0026', 70, '2024-09-30', 2260000, N'Đã thanh toán', N'Tiền mặt'),
('KH0026', 71, '2024-10-15', 610000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0027', 72, '2024-11-20', 190000, N'Đã thanh toán', N'Thẻ'),
('KH0028', 73, '2024-12-25', 290000, N'Đã thanh toán', N'Tiền mặt'),
('KH0028', 74, '2025-01-30', 360000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0029', 75, '2025-02-15', 840000, N'Đã thanh toán', N'Thẻ'),
('KH0029', 76, '2025-03-20', 380000, N'Đã thanh toán', N'Tiền mặt'),
('KH0029', 77, '2025-04-25', 720000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0030', 78, '2025-05-30', 360000, N'Đã thanh toán', N'Thẻ'),
('KH0031', 79, '2025-06-15', 970000, N'Đã thanh toán', N'Tiền mặt'),
('KH0031', 80, '2025-07-20', 240000, N'Đã thanh toán', N'Chuyển khoản'),
('KH0032', 81, '2025-08-25', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0033', 82, '2025-09-30', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0033', 83, '2023-01-15', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0034', 84, '2023-02-20', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0035', 85, '2023-03-25', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0035', 86, '2023-04-30', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0036', 87, '2023-05-15', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0037', 88, '2023-06-20', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0037', 89, '2023-07-25', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0037', 90, '2023-08-30', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0038', 91, '2023-09-15', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0039', 92, '2023-10-20', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0039', 93, '2023-11-25', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0040', 94, '2023-12-30', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0041', 95, '2024-01-15', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0041', 96, '2024-02-20', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0042', 97, '2024-03-25', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0043', 98, '2024-04-30', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0043', 99, '2024-05-15', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0044', 100, '2024-06-20', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0044', 101, '2024-07-25', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0044', 102, '2024-08-30', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0045', 103, '2024-09-15', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0046', 104, '2024-10-20', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0046', 105, '2024-11-25', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0047', 106, '2024-12-30', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0047', 107, '2025-01-15', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0047', 108, '2025-02-20', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0047', 109, '2025-03-25', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0048', 110, '2025-04-30', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0049', 111, '2025-05-15', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0049', 112, '2025-06-20', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0050', 113, '2025-07-25', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0051', 114, '2025-08-30', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0051', 115, '2025-09-15', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0051', 116, '2023-01-20', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0052', 117, '2023-02-25', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0052', 118, '2023-03-30', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0053', 119, '2023-04-15', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0054', 120, '2023-05-20', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0054', 121, '2023-06-25', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0055', 122, '2023-07-30', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0056', 123, '2023-08-15', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0056', 124, '2023-09-20', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0056', 125, '2023-10-25', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0057', 126, '2023-11-30', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0058', 127, '2023-12-15', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0058', 128, '2024-01-20', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0059', 129, '2024-02-25', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0059', 130, '2024-03-30', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0060', 131, '2024-04-15', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0061', 132, '2024-05-20', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0061', 133, '2024-06-25', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0062', 134, '2024-07-30', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0062', 135, '2024-08-15', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0062', 136, '2024-09-20', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0063', 137, '2024-10-25', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0064', 138, '2024-11-30', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0064', 139, '2024-12-15', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0065', 140, '2025-01-20', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0066', 141, '2025-02-25', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0066', 142, '2025-03-30', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0067', 143, '2025-04-15', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0067', 144, '2025-05-20', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0068', 145, '2025-06-25', NULL, N'Đã thanh toán', N'Tiền mặt'),
('KH0069', 146, '2025-07-30', NULL, N'Đã thanh toán', N'Chuyển khoản'),
('KH0069', 147, '2025-08-15', NULL, N'Đã thanh toán', N'Thẻ'),
('KH0070', 148, '2025-09-20', NULL, N'Đã thanh toán', N'Tiền mặt');


/*
INSERT INTO HOADON (MaKH, MaPhieuTiem, NgayThanhToan, TongTien, TrangThaiThanhToan, HinhThucThanhToan)
VALUES 
('KH0001', 1, '2025-10-04', 1200000.00, N'Đã thanh toán', N'Tiền mặt'),
('KH0002', 2, '2025-10-04', 300000.00, N'Đã thanh toán', N'Chuyển khoản'),
('KH0003', 3, '2025-10-04', 2000000.00, N'Đã thanh toán', N'Thẻ'),
('KH0004', 4, '2025-10-04', 800000.00, N'Đã thanh toán', N'Tiền mặt'),
('KH0005', 5, '2025-10-04', 1000000.00, N'Đã thanh toán', N'Chuyển khoản'),
('KH0006', 6, '2025-10-04', 2500000.00, N'Đã thanh toán', N'Thẻ'),
('KH0007', 7, '2025-10-04', 600000.00, N'Đã thanh toán', N'Tiền mặt'),
('KH0008', 8, '2025-10-04', 500000.00, N'Đã thanh toán', N'Chuyển khoản'),
('KH0009', 9, '2025-10-04', 450000.00, N'Đã thanh toán', N'Thẻ'),
('KH0010', 10, '2025-10-04', 2500000.00, N'Đã thanh toán', N'Tiền mặt');
*/

INSERT INTO CT_HOADON (MaHD, MaChiTietPhieuTiem, DonGia, ThanhTien)
VALUES
-- (1, 1, 180000, 180000),
-- (1, 2, 180000, 180000),
(2, 3, 200000, 200000),
(3, 4, 150000, 150000),
(4, 5, 480000, 480000),
(4, 6, 480000, 480000),
(5, 7, 160000, 160000),
(6, 8, 1040000, 1040000),
(6, 9, 1040000, 1040000),
(7, 10, 810000, 810000),
(7, 11, 810000, 810000),
(8, 12, 250000, 250000),
(9, 13, 580000, 580000),
(9, 14, 580000, 580000),
(10, 15, 290000, 290000),
(11, 16, 180000, 180000),
(12, 17, 750000, 750000),
(13, 18, 870000, 870000),
(13, 19, 870000, 870000),
(14, 20, 200000, 200000),
(15, 21, 340000, 340000),
(15, 22, 340000, 340000),
(16, 23, 170000, 170000),
(17, 24, 660000, 660000),
(18, 25, 340000, 340000),
(18, 26, 340000, 340000),
(19, 27, 155000, 155000),
(20, 28, 200000, 200000),
(20, 29, 460000, 460000),
(21, 30, 190000, 190000),
(22, 31, 250000, 250000),
(22, 32, 250000, 250000),
(23, 33, 140000, 140000),
(24, 34, 240000, 240000),
(25, 35, 220000, 220000),
(26, 36, 900000, 900000),
(26, 37, 900000, 900000),
(27, 38, 170000, 170000),
(28, 39, 220000, 220000),
(28, 40, 220000, 220000),
(29, 41, 250000, 250000),
(30, 42, 240000, 240000),
(30, 43, 240000, 240000),
(31, 44, 190000, 190000),
(32, 45, 230000, 230000),
(32, 46, 230000, 230000),
(33, 47, 260000, 260000),
(34, 48, 150000, 150000),
(34, 49, 150000, 150000),
(35, 50, 200000, 200000),
(36, 51, 360000, 360000),
(37, 52, 150000, 150000),
(38, 53, 720000, 720000),
(38, 54, 720000, 720000),
(39, 55, 170000, 170000),
(40, 56, 510000, 510000),
(40, 57, 510000, 510000),
(41, 58, 220000, 220000),
(42, 59, 360000, 360000),
(42, 60, 270000, 270000),
(43, 61, 250000, 250000),
(43, 62, 250000, 250000),
(44, 63, 210000, 210000),
(45, 64, 640000, 640000),
(45, 65, 640000, 640000),
(46, 66, 190000, 190000),
(47, 67, 150000, 150000),
(47, 68, 150000, 150000),
(47, 69, 150000, 150000),
(48, 70, 190000, 190000),
(49, 71, 370000, 370000),
(50, 72, 200000, 200000),
(50, 73, 1060000, 1060000),
(51, 74, 310000, 310000),
(52, 75, 200000, 200000),
(52, 76, 200000, 200000),
(53, 77, 320000, 320000),
(54, 78, 160000, 160000),
(55, 79, 580000, 580000),
(55, 80, 930000, 930000),
(56, 81, 250000, 250000),
(57, 82, 200000, 200000),
(58, 83, 810000, 810000),
(58, 84, 810000, 810000),
(59, 85, 250000, 250000),
(60, 86, 140000, 140000),
(60, 87, 510000, 510000),
(61, 88, 230000, 230000),
(62, 89, 390000, 390000),
(62, 90, 390000, 390000),
(63, 91, 200000, 200000),
(64, 92, 190000, 190000),
(65, 93, 300000, 300000),
(65, 94, 300000, 300000),
(66, 95, 200000, 200000),
(67, 96, 900000, 900000),
(68, 97, 340000, 340000),
(69, 98, 160000, 160000),
(70, 99, 1130000, 1130000),
(71, 100, 610000, 610000),
(71, 101, 610000, 610000),
(72, 102, 190000, 190000),
(73, 103, 290000, 290000),
(73, 104, 290000, 290000),
(74, 105, 180000, 180000),
(75, 106, 840000, 840000),
(75, 107, 840000, 840000),
(76, 108, 190000, 190000),
(77, 109, 720000, 720000),
(78, 110, 180000, 180000),
(79, 111, 970000, 970000),
(80, 112, 240000, 240000),
(80, 113, 240000, 240000);




-- =============================================================================================================================
--------------------------------------------------------- QUẢN LÝ KHO ----------------------------------------------------------
-- =============================================================================================================================


-- PHIẾU NHẬP 
INSERT INTO PHIEU_NHAP (NgayNhap, TongTien, MaNV, TrangThai)
VALUES
-- PHIẾU 1-10
('2023-01-01', 3200000, 'NV023', N'Đã duyệt'),
('2023-01-01', 2700000, 'NV045', N'Đã duyệt'),
('2023-01-01', 4500000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3600000, 'NV034', N'Đã duyệt'),
('2023-01-01', 2800000, 'NV005', N'Đã duyệt'),
('2023-01-01', 4100000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3900000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3500000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3000000, 'NV005', N'Đã duyệt'),
('2023-01-01', 4200000, 'NV023', N'Đã duyệt'),
-- PHIẾU 11-20
('2023-01-01', 3100000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3600000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3300000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3700000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3400000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3900000, 'NV034', N'Đã duyệt'),
('2023-01-01', 4100000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3200000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3000000, 'NV045', N'Đã duyệt'),
('2023-01-01', 4300000, 'NV034', N'Đã duyệt'),
-- PHIẾU 21-30
('2023-01-01', 3100000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3600000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3400000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3700000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3900000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3200000, 'NV023', N'Đã duyệt'),
('2023-01-01', 4100000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3500000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3000000, 'NV005', N'Đã duyệt'),
('2023-01-01', 4200000, 'NV023', N'Đã duyệt'),
-- PHIẾU 31-40
('2023-01-01', 3600000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3400000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3700000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3900000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3200000, 'NV045', N'Đã duyệt'),
('2023-01-01', 4100000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3500000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3000000, 'NV023', N'Đã duyệt'),
('2023-01-01', 4300000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3100000, 'NV034', N'Đã duyệt'),
-- PHIẾU 41-50
('2023-01-01', 3600000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3400000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3700000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3900000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3200000, 'NV005', N'Đã duyệt'),
('2023-01-01', 4100000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3500000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3000000, 'NV034', N'Đã duyệt'),
('2023-01-01', 4300000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3100000, 'NV023', N'Đã duyệt'),
-- PHIẾU 51-60
('2023-01-01', 3600000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3400000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3700000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3900000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3200000, 'NV045', N'Đã duyệt'),
('2023-01-01', 4100000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3500000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3000000, 'NV023', N'Đã duyệt'),
('2023-01-01', 4300000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3100000, 'NV034', N'Đã duyệt'),
-- PHIẾU 61-70
('2023-01-01', 3600000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3400000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3700000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3900000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3200000, 'NV005', N'Đã duyệt'),
('2023-01-01', 4100000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3500000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3000000, 'NV034', N'Đã duyệt'),
('2023-01-01', 4300000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3100000, 'NV023', N'Đã duyệt'),
-- PHIẾU 71-80
('2023-01-01', 3600000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3400000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3700000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3900000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3200000, 'NV045', N'Đã duyệt'),
('2023-01-01', 4100000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3500000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3000000, 'NV023', N'Đã duyệt'),
('2023-01-01', 4300000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3100000, 'NV034', N'Đã duyệt'),
-- PHIẾU 81-90
('2023-01-01', 3600000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3400000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3700000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3900000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3200000, 'NV005', N'Đã duyệt'),
('2023-01-01', 4100000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3500000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3000000, 'NV034', N'Đã duyệt'),
('2023-01-01', 4300000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3100000, 'NV023', N'Đã duyệt'),
-- PHIẾU 91-100
('2023-01-01', 3600000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3400000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3700000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3900000, 'NV023', N'Đã duyệt'),
('2023-01-01', 3200000, 'NV045', N'Đã duyệt'),
('2023-01-01', 4100000, 'NV034', N'Đã duyệt'),
('2023-01-01', 3500000, 'NV005', N'Đã duyệt'),
('2023-01-01', 3000000, 'NV023', N'Đã duyệt'),
('2023-01-01', 4300000, 'NV045', N'Đã duyệt'),
('2023-01-01', 3100000, 'NV034', N'Đã duyệt');


-- CHI TIẾT PHIẾU NHẬP
INSERT INTO CT_PHIEU_NHAP (MaPN, MaLo, DonGia)
VALUES
-- PHIẾU 1
(1, 'LO001', 150000),
(1, 'LO002', 140000),
-- PHIẾU 2
(2, 'LO003', 200000),
(2, 'LO004', 210000),
-- PHIẾU 3
(3, 'LO005', 180000),
(3, 'LO006', 175000),
-- PHIẾU 4
(4, 'LO007', 160000),
(4, 'LO008', 190000),
-- PHIẾU 5
(5, 'LO009', 170000),
(5, 'LO010', 185000),
-- PHIẾU 6
(6, 'LO011', 250000),
(6, 'LO012', 260000),
-- PHIẾU 7
(7, 'LO013', 300000),
(7, 'LO014', 280000),
-- PHIẾU 8
(8, 'LO015', 150000),
(8, 'LO016', 160000),
-- PHIẾU 9
(9, 'LO017', 155000),
(9, 'LO018', 165000),
-- PHIẾU 10
(10, 'LO019', 140000),
(10, 'LO020', 170000),
-- PHIẾU 11
(11, 'LO021', 150000),
(11, 'LO022', 160000),
-- PHIẾU 12
(12, 'LO023', 180000),
(12, 'LO024', 190000),
-- PHIẾU 13
(13, 'LO025', 170000),
(13, 'LO026', 160000),
-- PHIẾU 14
(14, 'LO027', 180000),
(14, 'LO028', 200000),
-- PHIẾU 15
(15, 'LO029', 190000),
(15, 'LO030', 210000),
-- PHIẾU 16
(16, 'LO031', 200000),
(16, 'LO032', 210000),
-- PHIẾU 17
(17, 'LO033', 190000),
(17, 'LO034', 200000),
-- PHIẾU 18
(18, 'LO035', 180000),
(18, 'LO036', 190000),
-- PHIẾU 19
(19, 'LO037', 200000),
(19, 'LO038', 210000),
-- PHIẾU 20
(20, 'LO039', 170000),
(20, 'LO040', 180000),
-- PHIẾU 21
(21, 'LO041', 190000),
(21, 'LO042', 180000),
-- PHIẾU 22
(22, 'LO043', 200000),
(22, 'LO044', 210000),
-- PHIẾU 23
(23, 'LO045', 220000),
(23, 'LO046', 200000),
-- PHIẾU 24
(24, 'LO047', 190000),
(24, 'LO048', 210000),
-- PHIẾU 25
(25, 'LO049', 180000),
(25, 'LO050', 200000),
-- PHIẾU 26
(26, 'LO051', 220000),
(26, 'LO052', 210000),
-- PHIẾU 27
(27, 'LO053', 230000),
(27, 'LO054', 200000),
-- PHIẾU 28
(28, 'LO055', 180000),
(28, 'LO056', 250000),
-- PHIẾU 29
(29, 'LO057', 240000),
(29, 'LO058', 230000),
-- PHIẾU 30
(30, 'LO059', 250000),
(30, 'LO060', 220000),
-- PHIẾU 31
(31, 'LO061', 210000),
(31, 'LO062', 200000),
-- PHIẾU 32
(32, 'LO063', 220000),
(32, 'LO064', 230000),
-- PHIẾU 33
(33, 'LO065', 180000),
(33, 'LO066', 190000),
-- PHIẾU 34
(34, 'LO067', 200000),
(34, 'LO068', 210000),
-- PHIẾU 35
(35, 'LO069', 220000),
(35, 'LO070', 230000),
-- PHIẾU 36
(36, 'LO071', 240000),
(36, 'LO072', 250000),
-- PHIẾU 37
(37, 'LO073', 260000),
(37, 'LO074', 270000),
-- PHIẾU 38
(38, 'LO075', 280000),
(38, 'LO076', 290000),
-- PHIẾU 39
(39, 'LO077', 300000),
(39, 'LO078', 310000),
-- PHIẾU 40
(40, 'LO079', 320000),
(40, 'LO080', 330000),
-- PHIẾU 41
(41, 'LO081', 210000),
(41, 'LO082', 220000),
-- PHIẾU 42
(42, 'LO083', 230000),
(42, 'LO084', 240000),
-- PHIẾU 43
(43, 'LO085', 250000),
(43, 'LO086', 260000),
-- PHIẾU 44
(44, 'LO087', 270000),
(44, 'LO088', 280000),
-- PHIẾU 45
(45, 'LO089', 290000),
(45, 'LO090', 300000),
-- PHIẾU 46
(46, 'LO091', 310000),
(46, 'LO092', 320000),
-- PHIẾU 47
(47, 'LO093', 330000),
(47, 'LO094', 340000),
-- PHIẾU 48
(48, 'LO095', 350000),
(48, 'LO096', 360000),
-- PHIẾU 49
(49, 'LO097', 370000),
(49, 'LO098', 380000),
-- PHIẾU 50
(50, 'LO099', 390000),
(50, 'LO100', 400000),
-- PHIẾU 51
(51, 'LO101', 150000),
(51, 'LO102', 160000),
-- PHIẾU 52
(52, 'LO103', 170000),
(52, 'LO104', 180000),
-- PHIẾU 53
(53, 'LO105', 190000),
(53, 'LO106', 200000),
-- PHIẾU 54
(54, 'LO107', 210000),
(54, 'LO108', 220000),
-- PHIẾU 55
(55, 'LO109', 230000),
(55, 'LO110', 240000),
-- PHIẾU 56
(56, 'LO111', 250000),
(56, 'LO112', 260000),
-- PHIẾU 57
(57, 'LO113', 270000),
(57, 'LO114', 280000),
-- PHIẾU 58
(58, 'LO115', 290000),
(58, 'LO116', 300000),
-- PHIẾU 59
(59, 'LO117', 310000),
(59, 'LO118', 320000),
-- PHIẾU 60
(60, 'LO119', 330000),
(60, 'LO120', 340000),
-- PHIẾU 61
(61, 'LO121', 350000),
(61, 'LO122', 360000),
-- PHIẾU 62
(62, 'LO123', 370000),
(62, 'LO124', 380000),
-- PHIẾU 63
(63, 'LO125', 390000),
(63, 'LO126', 400000),
-- PHIẾU 64
(64, 'LO127', 410000),
(64, 'LO128', 420000),
-- PHIẾU 65
(65, 'LO129', 430000),
(65, 'LO130', 440000),
-- PHIẾU 66
(66, 'LO131', 450000),
(66, 'LO132', 460000),
-- PHIẾU 67
(67, 'LO133', 470000),
(67, 'LO134', 480000),
-- PHIẾU 68
(68, 'LO135', 490000),
(68, 'LO136', 500000),
-- PHIẾU 69
(69, 'LO137', 510000),
(69, 'LO138', 520000),
-- PHIẾU 70
(70, 'LO139', 530000),
(70, 'LO140', 540000),
-- PHIẾU 71
(71, 'LO141', 550000),
(71, 'LO142', 560000),
-- PHIẾU 72
(72, 'LO143', 570000),
(72, 'LO144', 580000),
-- PHIẾU 73
(73, 'LO145', 590000),
(73, 'LO146', 600000),
-- PHIẾU 74
(74, 'LO147', 610000),
(74, 'LO148', 620000),
-- PHIẾU 75
(75, 'LO149', 630000),
(75, 'LO150', 640000),
-- PHIẾU 76
(76, 'LO151', 650000),
(76, 'LO152', 660000),
-- PHIẾU 77
(77, 'LO153', 670000),
(77, 'LO154', 680000),
-- PHIẾU 78
(78, 'LO155', 690000),
(78, 'LO156', 700000),
-- PHIẾU 79
(79, 'LO157', 710000),
(79, 'LO158', 720000),
-- PHIẾU 80
(80, 'LO159', 730000),
(80, 'LO160', 740000),
-- PHIẾU 81
(81, 'LO161', 750000),
(81, 'LO162', 760000),
-- PHIẾU 82
(82, 'LO163', 770000),
(82, 'LO164', 780000),
-- PHIẾU 83
(83, 'LO165', 790000),
(83, 'LO166', 800000),
-- PHIẾU 84
(84, 'LO167', 810000),
(84, 'LO168', 820000),
-- PHIẾU 85
(85, 'LO169', 830000),
(85, 'LO170', 840000),
-- PHIẾU 86
(86, 'LO171', 850000),
(86, 'LO172', 860000),
-- PHIẾU 87
(87, 'LO173', 870000),
(87, 'LO174', 880000),
-- PHIẾU 88
(88, 'LO175', 890000),
(88, 'LO176', 900000),
-- PHIẾU 89
(89, 'LO177', 910000),
(89, 'LO178', 920000),
-- PHIẾU 90
(90, 'LO179', 930000),
(90, 'LO180', 940000),
-- PHIẾU 91
(91, 'LO181', 950000),
(91, 'LO182', 960000),
-- PHIẾU 92
(92, 'LO183', 970000),
(92, 'LO184', 980000),
-- PHIẾU 93
(93, 'LO185', 990000),
(93, 'LO186', 1000000),
-- PHIẾU 94
(94, 'LO187', 1010000),
(94, 'LO188', 1020000),
-- PHIẾU 95
(95, 'LO189', 1030000),
(95, 'LO190', 1040000),
-- PHIẾU 96
(96, 'LO191', 1050000),
(96, 'LO192', 1060000),
-- PHIẾU 97
(97, 'LO193', 1070000),
(97, 'LO194', 1080000),
-- PHIẾU 98
(98, 'LO195', 1090000),
(98, 'LO196', 1100000),
-- PHIẾU 99
(99, 'LO197', 1110000),
(99, 'LO198', 1120000),
-- PHIẾU 100
(100, 'LO199', 1130000),
(100, 'LO200', 1140000);


---------- PHIẾU XUẤT --------------
INSERT INTO PHIEU_XUAT (MaNV, NgayXuat, CoSoNhan, TrangThai)
VALUES 
('NV005', '2023-01-10', 1, N'Đã duyệt'),
('NV023', '2023-01-10', 2, N'Đã duyệt'),
('NV034', '2023-01-10', 3, N'Đã duyệt'),
('NV045', '2023-01-10', 4, N'Đã duyệt'),
('NV005', '2023-01-10', 5, N'Đã duyệt');


----------CHI TIẾT PHIẾU XUẤT --------------
INSERT INTO CT_PHIEU_XUAT (MaPX, MaLo, SoLuongXuat) VALUES
-- Phiếu xuất 1
(1, 'LO001', 19),
(1, 'LO011', 8),
(1, 'LO016', 50),
(1, 'LO021', 50),
(1, 'LO026', 29),
(1, 'LO031', 29),
(1, 'LO036', 29),
(1, 'LO041', 29),
(1, 'LO046', 20),
(1, 'LO051', 20),
(1, 'LO056', 40),
(1, 'LO061', 50),
(1, 'LO066', 29),
(1, 'LO071', 48),
(1, 'LO076', 40),
(1, 'LO081', 30),
(1, 'LO086', 30),
(1, 'LO091', 39),
(1, 'LO096', 49),
(1, 'LO101', 28),
(1, 'LO106', 60),
(1, 'LO111', 48),
(1, 'LO116', 30),
(1, 'LO121', 50),
(1, 'LO126', 20),
(1, 'LO131', 20),
(1, 'LO136', 20),
(1, 'LO141', 40),
(1, 'LO146', 60),
(1, 'LO151', 30),
(1, 'LO156', 20),
(1, 'LO161', 19),
(1, 'LO166', 40),
(1, 'LO171', 50),
(1, 'LO176', 28),
(1, 'LO181', 20),
(1, 'LO186', 40),
(1, 'LO191', 50),
(1, 'LO196', 30),

-- Phiếu xuất 2
(2, 'LO002', 49),
(2, 'LO007', 100),
(2, 'LO012', 19),
(2, 'LO017', 19),
(2, 'LO022', 18),
(2, 'LO032', 49),
(2, 'LO037', 14),
(2, 'LO042', 19),
(2, 'LO047', 10),
(2, 'LO052', 10),
(2, 'LO057', 19),
(2, 'LO062', 19),
(2, 'LO067', 49),
(2, 'LO072', 18),
(2, 'LO077', 49),
(2, 'LO082', 39),
(2, 'LO087', 49),
(2, 'LO092', 50),
(2, 'LO097', 30),
(2, 'LO102', 40),
(2, 'LO107', 39),
(2, 'LO112', 25),
(2, 'LO117', 50),
(2, 'LO122', 19),
(2, 'LO127', 15),
(2, 'LO132', 39),
(2, 'LO137', 48),
(2, 'LO142', 49),
(2, 'LO147', 29),
(2, 'LO152', 19),
(2, 'LO157', 80),
(2, 'LO162', 40),
(2, 'LO167', 48),
(2, 'LO172', 30),
(2, 'LO177', 19),
(2, 'LO182', 40),
(2, 'LO187', 50),
(2, 'LO192', 29),
(2, 'LO197', 20),

-- Phiếu xuất 3
(3, 'LO003', 78),
(3, 'LO008', 18),
(3, 'LO013', 4),
(3, 'LO018', 30),
(3, 'LO023', 10),
(3, 'LO028', 9),
(3, 'LO033', 19),
(3, 'LO038', 25),
(3, 'LO043', 9),
(3, 'LO048', 25),
(3, 'LO053', 14),
(3, 'LO058', 70),
(3, 'LO063', 39),
(3, 'LO068', 10),
(3, 'LO073', 14),
(3, 'LO078', 29),
(3, 'LO083', 50),
(3, 'LO088', 20),
(3, 'LO093', 19),
(3, 'LO098', 20),
(3, 'LO103', 20),
(3, 'LO108', 90),
(3, 'LO113', 40),
(3, 'LO118', 19),
(3, 'LO123', 39),
(3, 'LO128', 30),
(3, 'LO133', 50),
(3, 'LO138', 30),
(3, 'LO143', 30),
(3, 'LO148', 20),
(3, 'LO153', 40),
(3, 'LO158', 38),
(3, 'LO163', 49),
(3, 'LO168', 30),
(3, 'LO173', 19),
(3, 'LO178', 39),
(3, 'LO183', 49),
(3, 'LO188', 30),
(3, 'LO193', 20),
(3, 'LO198', 40),

-- Phiếu xuất 4
(4, 'LO004', 10),
(4, 'LO009', 100),
(4, 'LO014', 10),
(4, 'LO019', 9),
(4, 'LO024', 20),
(4, 'LO029', 20),
(4, 'LO034', 9),
(4, 'LO039', 79),
(4, 'LO044', 15),
(4, 'LO049', 19),
(4, 'LO054', 29),
(4, 'LO059', 28),
(4, 'LO064', 14),
(4, 'LO069', 40),
(4, 'LO074', 19),
(4, 'LO079', 40),
(4, 'LO084', 19),
(4, 'LO089', 28),
(4, 'LO094', 29),
(4, 'LO099', 39),
(4, 'LO104', 50),
(4, 'LO109', 29),
(4, 'LO114', 30),
(4, 'LO119', 40),
(4, 'LO124', 50),
(4, 'LO129', 39),
(4, 'LO134', 59),
(4, 'LO139', 40),
(4, 'LO144', 38),
(4, 'LO149', 40),
(4, 'LO154', 50),
(4, 'LO159', 50),
(4, 'LO164', 30),
(4, 'LO169', 20),
(4, 'LO174', 40),
(4, 'LO179', 49),
(4, 'LO184', 30),
(4, 'LO189', 19),
(4, 'LO194', 40),
(4, 'LO199', 49),

-- Phiếu xuất 5
(5, 'LO005', 48),
(5, 'LO010', 30),
(5, 'LO015', 99),
(5, 'LO020', 39),
(5, 'LO025', 39),
(5, 'LO030', 40),
(5, 'LO035', 20),
(5, 'LO040', 20),
(5, 'LO045', 69),
(5, 'LO050', 30),
(5, 'LO055', 49),
(5, 'LO060', 39),
(5, 'LO065', 19),
(5, 'LO070', 30),
(5, 'LO075', 30),
(5, 'LO080', 50),
(5, 'LO085', 40),
(5, 'LO090', 10),
(5, 'LO095', 39),
(5, 'LO100', 50),
(5, 'LO105', 14),
(5, 'LO110', 20),
(5, 'LO115', 20),
(5, 'LO120', 28),
(5, 'LO125', 29),
(5, 'LO130', 49),
(5, 'LO135', 40),
(5, 'LO140', 19),
(5, 'LO145', 50),
(5, 'LO150', 48),
(5, 'LO155', 30),
(5, 'LO160', 30),
(5, 'LO165', 19),
(5, 'LO170', 39),
(5, 'LO175', 50),
(5, 'LO180', 30),
(5, 'LO185', 19),
(5, 'LO190', 39),
(5, 'LO195', 50),
(5, 'LO200', 30);


INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) 
VALUES ('baolq', '1', 1);

INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES (
    'NV_BAO', N'Lê Quân Bảo', '1999-01-01', N'Nam', '0999888777', 'baolq30@vnvc.vn', N'TP. Hồ Chí Minh', 
    1, -- Chức vụ Quản lý
    1, -- Cơ sở 1
    1, 
    (SELECT MaTK FROM TAIKHOAN WHERE Username = 'baolq') -- Lấy ID tài khoản
);

-- =================================================================================
-- 2. TẠO 11 NHÂN VIÊN THU NGÂN (Username: staff1 -> staff11 / Pass: 1 / Chức vụ: 3)
-- =================================================================================

-- --- Cơ sở 1 ---
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) VALUES ('staff1', '1', 1);
INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES ('NV_CS01', N'Thu Ngân Cơ Sở 1', '2000-01-01', N'Nữ', '0981000001', 'staff1@vnvc.vn', N'Hà Nội', 3, 1, 1, (SELECT MaTK FROM TAIKHOAN WHERE Username = 'staff1'));

-- --- Cơ sở 2 ---
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) VALUES ('staff2', '1', 1);
INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES ('NV_CS02', N'Thu Ngân Cơ Sở 2', '2000-02-02', N'Nam', '0981000002', 'staff2@vnvc.vn', N'Hồ Chí Minh', 3, 2, 1, (SELECT MaTK FROM TAIKHOAN WHERE Username = 'staff2'));

-- --- Cơ sở 3 ---
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) VALUES ('staff3', '1', 1);
INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES ('NV_CS03', N'Thu Ngân Cơ Sở 3', '2000-03-03', N'Nữ', '0981000003', 'staff3@vnvc.vn', N'Đà Nẵng', 3, 3, 1, (SELECT MaTK FROM TAIKHOAN WHERE Username = 'staff3'));

-- --- Cơ sở 4 ---
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) VALUES ('staff4', '1', 1);
INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES ('NV_CS04', N'Thu Ngân Cơ Sở 4', '2000-04-04', N'Nam', '0981000004', 'staff4@vnvc.vn', N'Cần Thơ', 3, 4, 1, (SELECT MaTK FROM TAIKHOAN WHERE Username = 'staff4'));

-- --- Cơ sở 5 ---
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) VALUES ('staff5', '1', 1);
INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES ('NV_CS05', N'Thu Ngân Cơ Sở 5', '2000-05-05', N'Nữ', '0981000005', 'staff5@vnvc.vn', N'Hải Phòng', 3, 5, 1, (SELECT MaTK FROM TAIKHOAN WHERE Username = 'staff5'));

-- --- Cơ sở 6 ---
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) VALUES ('staff6', '1', 1);
INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES ('NV_CS06', N'Thu Ngân Cơ Sở 6', '2000-06-06', N'Nam', '0981000006', 'staff6@vnvc.vn', N'Đồng Nai', 3, 6, 1, (SELECT MaTK FROM TAIKHOAN WHERE Username = 'staff6'));

-- --- Cơ sở 7 ---
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) VALUES ('staff7', '1', 1);
INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES ('NV_CS07', N'Thu Ngân Cơ Sở 7', '2000-07-07', N'Nữ', '0981000007', 'staff7@vnvc.vn', N'Bình Dương', 3, 7, 1, (SELECT MaTK FROM TAIKHOAN WHERE Username = 'staff7'));

-- --- Cơ sở 8 ---
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) VALUES ('staff8', '1', 1);
INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES ('NV_CS08', N'Thu Ngân Cơ Sở 8', '2000-08-08', N'Nam', '0981000008', 'staff8@vnvc.vn', N'Nghệ An', 3, 8, 1, (SELECT MaTK FROM TAIKHOAN WHERE Username = 'staff8'));

-- --- Cơ sở 9 ---
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) VALUES ('staff9', '1', 1);
INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES ('NV_CS09', N'Thu Ngân Cơ Sở 9', '2000-09-09', N'Nữ', '0981000009', 'staff9@vnvc.vn', N'Thanh Hóa', 3, 9, 1, (SELECT MaTK FROM TAIKHOAN WHERE Username = 'staff9'));

-- --- Cơ sở 10 ---
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) VALUES ('staff10', '1', 1);
INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES ('NV_CS10', N'Thu Ngân Cơ Sở 10', '2000-10-10', N'Nam', '0981000010', 'staff10@vnvc.vn', N'Quảng Ninh', 3, 10, 1, (SELECT MaTK FROM TAIKHOAN WHERE Username = 'staff10'));

-- --- Cơ sở 11 ---
INSERT INTO TAIKHOAN (Username, PasswordHash, IsActive) VALUES ('staff11', '1', 1);
INSERT INTO NHANVIEN (MaNV, HoTen, NgaySinh, GioiTinh, SDT, Email, DiaChi, MaChucVu, MaCoSo, TrangThai, MaTK)
VALUES ('NV_CS11', N'Thu Ngân Cơ Sở 11', '2000-11-11', N'Nữ', '0981000011', 'staff11@vnvc.vn', N'Vũng Tàu', 3, 11, 1, (SELECT MaTK FROM TAIKHOAN WHERE Username = 'staff11'));















-- =================================================================================
-- 1. TẠO PHIẾU ĐĂNG KÝ (Dựa trên PHIEUDK_GOI đã có)
-- =================================================================================
-- Logic: Mỗi dòng trong PHIEUDK_GOI sẽ tương ứng với 1 Phiếu Đăng Ký cha.
INSERT INTO PHIEUDANGKY (MaKHDK, NgayDangKy, HinhThucDangKy, TrangThai)
SELECT 
    MaKH, -- Người mua gói cũng là người đăng ký
    DATEADD(day, -7, NgayThanhToan), -- Ngày đăng ký trước ngày thanh toán 1 tuần
    N'Online', 
    N'Đã xác nhận'
FROM PHIEUDK_GOI;

-- =================================================================================
-- 2. TẠO NGƯỜI TIÊM (NGUOI_TIEM_DK)
-- =================================================================================
INSERT INTO NGUOI_TIEM_DK (MaPhieuDK, MaKH, QuanHe)
SELECT 
    PDK.MaPhieuDK,
    PDG.MaKH,
    N'Bản thân' -- Giả sử mua cho chính mình
FROM PHIEUDK_GOI PDG
JOIN PHIEUDANGKY PDK ON PDG.MaKH = PDK.MaKHDK 
    AND PDK.NgayDangKy = DATEADD(day, -7, PDG.NgayThanhToan); -- Join lại để lấy ID

-- =================================================================================
-- 3. TẠO PHIẾU TIÊM & CHI TIẾT (DỰA VÀO PHÁC ĐỒ GÓI) - QUAN TRỌNG
-- =================================================================================
-- Chúng ta sẽ dùng CON TRỎ (CURSOR) để duyệt qua từng PHIEUDK_GOI 
-- và sinh ra các mũi tiêm tương ứng theo PHACDO_GOI.

DECLARE @MaPhieuDKGoi INT, @MaGoi INT, @MaKH CHAR(10), @NgayThanhToan DATE;
DECLARE @MaNguoiDK INT;

DECLARE cursor_goi CURSOR FOR
SELECT PDG.MaPhieuDKGoi, PDG.MaGoi, PDG.MaKH, PDG.NgayThanhToan, NTDK.MaNguoiDK
FROM PHIEUDK_GOI PDG
JOIN PHIEUDANGKY PDK ON PDG.MaKH = PDK.MaKHDK
JOIN NGUOI_TIEM_DK NTDK ON PDK.MaPhieuDK = NTDK.MaPhieuDK AND NTDK.MaKH = PDG.MaKH;

OPEN cursor_goi;
FETCH NEXT FROM cursor_goi INTO @MaPhieuDKGoi, @MaGoi, @MaKH, @NgayThanhToan, @MaNguoiDK;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- 3.1 Lấy phác đồ của gói này
    -- Nhóm các mũi tiêm có cùng KhoangCachNgay vào chung 1 đợt (1 Phiếu tiêm)
    
    DECLARE @KhoangCach INT;
    DECLARE cursor_phacdo CURSOR FOR
    SELECT DISTINCT KhoangCachNgay FROM PHACDO_GOI WHERE MaGoi = @MaGoi ORDER BY KhoangCachNgay;
    
    OPEN cursor_phacdo;
    FETCH NEXT FROM cursor_phacdo INTO @KhoangCach;
    
    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Tính ngày hẹn: Ngày thanh toán + Khoảng cách
        DECLARE @NgayHen DATE = DATEADD(day, @KhoangCach, @NgayThanhToan);
        DECLARE @MaPhieuTiem INT;

        -- Tạo PHIEUTIEM cho đợt này
        INSERT INTO PHIEUTIEM (MaNguoiDK, MaPhieuDKGoi, Loai, NgayLap, MaCoSo, TrangThai)
        VALUES (@MaNguoiDK, @MaPhieuDKGoi, N'Gói', @NgayThanhToan, 1, N'Hoàn thành'); -- Giả sử xong rồi
        
        SET @MaPhieuTiem = SCOPE_IDENTITY();

        -- Tạo CHI TIẾT cho các vắc xin trong đợt này
        INSERT INTO CHI_TIET_PHIEU_TIEM (MaPhieu, MaLo, HinhThucTiem, MuiThuMay, BacSiTiem, TinhTrangSauTiem, NgayHen, NgayTiem)
        SELECT 
            @MaPhieuTiem,
            -- Lấy đại 1 mã lô của vắc xin đó (Giả sử lô LO001 -> LO200 đã tạo trước đó)
            (SELECT TOP 1 MaLo FROM LO_VACCINE WHERE MaVaccine = P.MaVaccine), 
            N'Gói',
            P.ThuTuMui,
            'NV034', -- Bác sĩ giả định
            N'Ổn định',
            @NgayHen,
            @NgayHen -- Giả sử tiêm đúng hẹn
        FROM PHACDO_GOI P
        WHERE P.MaGoi = @MaGoi AND P.KhoangCachNgay = @KhoangCach;

        FETCH NEXT FROM cursor_phacdo INTO @KhoangCach;
    END
    
    CLOSE cursor_phacdo;
    DEALLOCATE cursor_phacdo;

    FETCH NEXT FROM cursor_goi INTO @MaPhieuDKGoi, @MaGoi, @MaKH, @NgayThanhToan, @MaNguoiDK;
END

CLOSE cursor_goi;
DEALLOCATE cursor_goi;
GO











GO
WITH BacSiKham AS (
    SELECT 
        MaNV, 
        MaCoSo,
        ROW_NUMBER() OVER(PARTITION BY MaCoSo ORDER BY MaNV) AS RN -- Đánh số 1, 2 cho BS tại mỗi cơ sở
    FROM NHANVIEN
    WHERE MaChucVu = 4 AND MaCoSo IS NOT NULL AND TrangThai = 1
),
PhongKham AS (
    SELECT 
        MaPhong, 
        MaCoSo,
        ROW_NUMBER() OVER(PARTITION BY MaCoSo ORDER BY MaPhong) AS RN -- Đánh số 1, 2 cho Phòng tại mỗi cơ sở
    FROM PHONG
    WHERE LoaiPhong = N'Khám sàng lọc' AND TrangThai = 1
)
UPDATE NV
SET NV.MaPhong = PK.MaPhong
FROM NHANVIEN NV
JOIN BacSiKham BSK ON NV.MaNV = BSK.MaNV
JOIN PhongKham PK ON BSK.MaCoSo = PK.MaCoSo AND BSK.RN = PK.RN; -- Gán BS 1 vào Phòng 1, BS 2 vào Phòng 2
GO

/* Tự động gán phòng cho Bác sĩ Tiêm Chủng (MaChucVu = 5) */
WITH BacSiTiem AS (
    SELECT 
        MaNV, 
        MaCoSo,
        ROW_NUMBER() OVER(PARTITION BY MaCoSo ORDER BY MaNV) AS RN
    FROM NHANVIEN
    WHERE MaChucVu = 5 AND MaCoSo IS NOT NULL AND TrangThai = 1
),
PhongTiem AS (
    SELECT 
        MaPhong, 
        MaCoSo,
        ROW_NUMBER() OVER(PARTITION BY MaCoSo ORDER BY MaPhong) AS RN
    FROM PHONG
    WHERE LoaiPhong = N'Tiêm chủng' AND TrangThai = 1
)
UPDATE NV
SET NV.MaPhong = PT.MaPhong
FROM NHANVIEN NV
JOIN BacSiTiem BST ON NV.MaNV = BST.MaNV
JOIN PhongTiem PT ON BST.MaCoSo = PT.MaCoSo AND BST.RN = PT.RN;
GO

-- ================================================================================

SELECT 
    NV.MaNV,
    NV.HoTen AS N'Tên Nhân Viên',
    CV.TenChucVu AS N'Chức Vụ',
    CS.TenCoSo AS N'Tên Cơ Sở',
    ISNULL(P.TenPhong, N'-- (Không có phòng) --') AS N'Tên Phòng',
    TK.Username AS N'Tài Khoản',
    TK.PasswordHash AS N'Mật Khẩu' -- Đây là mật khẩu đã hash (nếu bạn đã hash)
FROM 
    NHANVIEN NV
JOIN 
    TAIKHOAN TK ON NV.MaTK = TK.MaTK
JOIN 
    CHUCVU CV ON NV.MaChucVu = CV.MaChucVu
LEFT JOIN 
    COSOTIEM CS ON NV.MaCoSo = CS.MaCoSo
LEFT JOIN 
    PHONG P ON NV.MaPhong = P.MaPhong
WHERE 
    NV.MaChucVu IN (4, 5, 10, 9) -- 4: KSL, 5: Tiêm chủng, 10: Lễ tân
ORDER BY 
    CS.MaCoSo, 
    NV.MaChucVu, 
    P.MaPhong,
    NV.HoTen;

-- ================================================================================
SELECT MaKH, HoTen, SDT, Email, NgaySinh, TAIKHOAN.MaTK, TAIKHOAN.Username, TAIKHOAN.PasswordHash FROM KHACHHANG JOIN TAIKHOAN ON KHACHHANG.MaTK = TAIKHOAN.MaTK


SELECT 
    MaCoSo,
    TenCoSo,
    -- (1) Dữ liệu Tỉnh/Thành phố gốc (bao gồm ký tự ẩn)
    TinhThanhPho AS DataGoc, 
    -- (2) So sánh trực tiếp sau khi TRIM
    CASE 
        WHEN TRIM(TinhThanhPho) = N'Hà Nội' THEN 'MATCH' 
        ELSE 'FAIL' 
    END AS KetQuaSoSanh,
    -- (3) Xem độ dài thực tế của cột TinhThanhPho
    DATALENGTH(TinhThanhPho) AS DoDaiByte
FROM 
    COSOTIEM
WHERE 
    TinhThanhPho IS NOT NULL AND (TinhThanhPho LIKE N'%Hà Nội%' OR TinhThanhPho LIKE N'%TP. Hồ Chí Minh%');
GO





