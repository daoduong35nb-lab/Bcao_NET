/* =====================================================================
   DELIVERY MANAGEMENT SYSTEM - SQL SERVER SCRIPT (Giai đoạn 1)
   Gồm: Tạo CSDL, bảng, ràng buộc, index, stored procedure sinh mã vận đơn,
        view hỗ trợ báo cáo và dữ liệu mẫu (Seed Data).
   Mật khẩu mẫu:
        admin      / Admin@123
        dieuphoi1  / Dieuphoi@123
        tx01..tx03 / Taixe@123
   Quy ước băm: PasswordHash = SHA256( PasswordSalt + Password ) -> HEX in hoa
   ===================================================================== */

IF DB_ID(N'DeliveryManagementDB') IS NULL
    CREATE DATABASE DeliveryManagementDB;
GO
USE DeliveryManagementDB;
GO

/* ---------------------------------------------------------------------
   1. XÓA BẢNG CŨ (cho phép chạy lại script nhiều lần)
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.vw_OrderDetail', N'V') IS NOT NULL DROP VIEW dbo.vw_OrderDetail;
IF OBJECT_ID(N'dbo.sp_GenerateTrackingCode', N'P') IS NOT NULL DROP PROCEDURE dbo.sp_GenerateTrackingCode;
IF OBJECT_ID(N'dbo.CodCollections', N'U') IS NOT NULL DROP TABLE dbo.CodCollections;
IF OBJECT_ID(N'dbo.OrderTrackingHistory', N'U') IS NOT NULL DROP TABLE dbo.OrderTrackingHistory;
IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID(N'dbo.DailyOrderCounters', N'U') IS NOT NULL DROP TABLE dbo.DailyOrderCounters;
IF OBJECT_ID(N'dbo.Drivers', N'U') IS NOT NULL DROP TABLE dbo.Drivers;
IF OBJECT_ID(N'dbo.Customers', N'U') IS NOT NULL DROP TABLE dbo.Customers;
IF OBJECT_ID(N'dbo.ShippingFeeRules', N'U') IS NOT NULL DROP TABLE dbo.ShippingFeeRules;
IF OBJECT_ID(N'dbo.GoodsTypes', N'U') IS NOT NULL DROP TABLE dbo.GoodsTypes;
IF OBJECT_ID(N'dbo.Zones', N'U') IS NOT NULL DROP TABLE dbo.Zones;
IF OBJECT_ID(N'dbo.OrderStatuses', N'U') IS NOT NULL DROP TABLE dbo.OrderStatuses;
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
IF OBJECT_ID(N'dbo.Roles', N'U') IS NOT NULL DROP TABLE dbo.Roles;
GO

/* ---------------------------------------------------------------------
   2. TẠO BẢNG
   --------------------------------------------------------------------- */

-- 2.1 Vai trò
CREATE TABLE dbo.Roles (
    RoleId      INT           NOT NULL PRIMARY KEY,
    RoleName    NVARCHAR(50)  NOT NULL UNIQUE,      -- Admin | Dispatcher | Driver
    DisplayName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255) NULL
);

-- 2.2 Tài khoản
CREATE TABLE dbo.Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL,
    PasswordHash NVARCHAR(64)  NOT NULL,            -- SHA-256 HEX
    PasswordSalt NVARCHAR(32)  NOT NULL,
    FullName     NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(100) NULL,
    Phone        NVARCHAR(20)  NULL,
    RoleId       INT           NOT NULL,
    IsActive     BIT           NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
    CreatedAt    DATETIME2(0)  NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSDATETIME(),
    LastLoginAt  DATETIME2(0)  NULL,
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId)
);

-- 2.3 Khu vực giao hàng
CREATE TABLE dbo.Zones (
    ZoneId    INT IDENTITY(1,1) PRIMARY KEY,
    ZoneCode  NVARCHAR(20)  NOT NULL UNIQUE,
    ZoneName  NVARCHAR(100) NOT NULL,
    IsActive  BIT           NOT NULL CONSTRAINT DF_Zones_IsActive DEFAULT 1
);

-- 2.4 Biểu phí vận chuyển theo khu vực
--     Phí = BaseFee + CEILING(MAX(0, Weight - BaseWeightKg) / 0.5) * ExtraFeePer500g
CREATE TABLE dbo.ShippingFeeRules (
    RuleId           INT IDENTITY(1,1) PRIMARY KEY,
    ZoneId           INT           NOT NULL UNIQUE,
    BaseWeightKg     DECIMAL(8,2)  NOT NULL CONSTRAINT DF_Fee_BaseWeight DEFAULT 1,
    BaseFee          DECIMAL(18,0) NOT NULL,
    ExtraFeePer500g  DECIMAL(18,0) NOT NULL,
    CONSTRAINT FK_Fee_Zones FOREIGN KEY (ZoneId) REFERENCES dbo.Zones(ZoneId),
    CONSTRAINT CK_Fee_Positive CHECK (BaseWeightKg > 0 AND BaseFee >= 0 AND ExtraFeePer500g >= 0)
);

-- 2.5 Loại hàng hóa
CREATE TABLE dbo.GoodsTypes (
    GoodsTypeId INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL UNIQUE,
    Surcharge   DECIMAL(18,0) NOT NULL CONSTRAINT DF_Goods_Surcharge DEFAULT 0,  -- phụ phí cố định
    Description NVARCHAR(255) NULL
);

-- 2.6 Trạng thái đơn hàng (bảng tra cứu, khớp với enum trong code)
CREATE TABLE dbo.OrderStatuses (
    StatusId    TINYINT       NOT NULL PRIMARY KEY,
    StatusCode  NVARCHAR(30)  NOT NULL UNIQUE,
    DisplayName NVARCHAR(50)  NOT NULL
);

-- 2.7 Khách hàng
CREATE TABLE dbo.Customers (
    CustomerId   INT IDENTITY(1,1) PRIMARY KEY,
    CustomerCode NVARCHAR(20)  NOT NULL UNIQUE,
    FullName     NVARCHAR(100) NOT NULL,
    Phone        NVARCHAR(20)  NOT NULL,
    Email        NVARCHAR(100) NULL,
    Address      NVARCHAR(255) NOT NULL,
    Note         NVARCHAR(255) NULL,
    IsActive     BIT           NOT NULL CONSTRAINT DF_Cust_IsActive DEFAULT 1,
    CreatedAt    DATETIME2(0)  NOT NULL CONSTRAINT DF_Cust_CreatedAt DEFAULT SYSDATETIME()
);
CREATE INDEX IX_Customers_Phone ON dbo.Customers(Phone);
CREATE INDEX IX_Customers_FullName ON dbo.Customers(FullName);

-- 2.8 Tài xế (Status: 0 = Sẵn sàng, 1 = Đang giao, 2 = Nghỉ)
CREATE TABLE dbo.Drivers (
    DriverId     INT IDENTITY(1,1) PRIMARY KEY,
    DriverCode   NVARCHAR(20)  NOT NULL UNIQUE,
    UserId       INT           NULL,                -- liên kết tài khoản đăng nhập
    FullName     NVARCHAR(100) NOT NULL,
    Phone        NVARCHAR(20)  NOT NULL,
    IdCardNumber NVARCHAR(20)  NULL,
    LicensePlate NVARCHAR(20)  NOT NULL,
    VehicleType  NVARCHAR(50)  NULL,
    ZoneId       INT           NULL,                -- khu vực phụ trách
    Status       TINYINT       NOT NULL CONSTRAINT DF_Drivers_Status DEFAULT 0,
    IsActive     BIT           NOT NULL CONSTRAINT DF_Drivers_IsActive DEFAULT 1,
    CreatedAt    DATETIME2(0)  NOT NULL CONSTRAINT DF_Drivers_CreatedAt DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Drivers_Status CHECK (Status IN (0,1,2)),
    CONSTRAINT FK_Drivers_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_Drivers_Zones FOREIGN KEY (ZoneId) REFERENCES dbo.Zones(ZoneId)
);
-- Mỗi tài khoản chỉ gắn với tối đa 1 tài xế (cho phép nhiều NULL)
CREATE UNIQUE INDEX UX_Drivers_UserId ON dbo.Drivers(UserId) WHERE UserId IS NOT NULL;

-- 2.9 Bộ đếm sinh mã vận đơn theo ngày
CREATE TABLE dbo.DailyOrderCounters (
    OrderDate  DATE NOT NULL PRIMARY KEY,
    LastNumber INT  NOT NULL
);

-- 2.10 Đơn hàng
CREATE TABLE dbo.Orders (
    OrderId          INT IDENTITY(1,1) PRIMARY KEY,
    TrackingCode     NVARCHAR(20)  NOT NULL,        -- DH20261201-001
    SenderId         INT           NULL,            -- khách hàng gửi (nếu có trong danh bạ)
    SenderName       NVARCHAR(100) NOT NULL,
    SenderPhone      NVARCHAR(20)  NOT NULL,
    SenderAddress    NVARCHAR(255) NOT NULL,
    ReceiverName     NVARCHAR(100) NOT NULL,
    ReceiverPhone    NVARCHAR(20)  NOT NULL,
    ReceiverAddress  NVARCHAR(255) NOT NULL,
    ZoneId           INT           NOT NULL,
    GoodsTypeId      INT           NOT NULL,
    WeightKg         DECIMAL(8,2)  NOT NULL,
    ShippingFee      DECIMAL(18,0) NOT NULL,
    CodAmount        DECIMAL(18,0) NOT NULL CONSTRAINT DF_Orders_Cod DEFAULT 0,
    Note             NVARCHAR(500) NULL,
    StatusId         TINYINT       NOT NULL CONSTRAINT DF_Orders_Status DEFAULT 0,
    DriverId         INT           NULL,
    FailReason       NVARCHAR(255) NULL,
    CreatedBy        INT           NOT NULL,
    CreatedAt        DATETIME2(0)  NOT NULL CONSTRAINT DF_Orders_CreatedAt DEFAULT SYSDATETIME(),
    UpdatedAt        DATETIME2(0)  NULL,
    DeliveredAt      DATETIME2(0)  NULL,
    CONSTRAINT UQ_Orders_TrackingCode UNIQUE (TrackingCode),
    CONSTRAINT CK_Orders_Weight CHECK (WeightKg > 0),
    CONSTRAINT CK_Orders_Money  CHECK (ShippingFee >= 0 AND CodAmount >= 0),
    CONSTRAINT FK_Orders_Sender   FOREIGN KEY (SenderId)    REFERENCES dbo.Customers(CustomerId),
    CONSTRAINT FK_Orders_Zones    FOREIGN KEY (ZoneId)      REFERENCES dbo.Zones(ZoneId),
    CONSTRAINT FK_Orders_Goods    FOREIGN KEY (GoodsTypeId) REFERENCES dbo.GoodsTypes(GoodsTypeId),
    CONSTRAINT FK_Orders_Status   FOREIGN KEY (StatusId)    REFERENCES dbo.OrderStatuses(StatusId),
    CONSTRAINT FK_Orders_Drivers  FOREIGN KEY (DriverId)    REFERENCES dbo.Drivers(DriverId),
    CONSTRAINT FK_Orders_Users    FOREIGN KEY (CreatedBy)   REFERENCES dbo.Users(UserId)
);
CREATE INDEX IX_Orders_Status_CreatedAt ON dbo.Orders(StatusId, CreatedAt DESC);
CREATE INDEX IX_Orders_Driver           ON dbo.Orders(DriverId, StatusId);
CREATE INDEX IX_Orders_ReceiverPhone    ON dbo.Orders(ReceiverPhone);
CREATE INDEX IX_Orders_SenderPhone      ON dbo.Orders(SenderPhone);
CREATE INDEX IX_Orders_CreatedAt        ON dbo.Orders(CreatedAt);

-- 2.11 Lịch sử thay đổi trạng thái
CREATE TABLE dbo.OrderTrackingHistory (
    HistoryId   BIGINT IDENTITY(1,1) PRIMARY KEY,
    OrderId     INT           NOT NULL,
    OldStatusId TINYINT       NULL,                 -- NULL khi tạo mới
    NewStatusId TINYINT       NOT NULL,
    Note        NVARCHAR(255) NULL,
    ChangedBy   INT           NOT NULL,
    ChangedAt   DATETIME2(0)  NOT NULL CONSTRAINT DF_Hist_ChangedAt DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Hist_Orders    FOREIGN KEY (OrderId)     REFERENCES dbo.Orders(OrderId),
    CONSTRAINT FK_Hist_OldStatus FOREIGN KEY (OldStatusId) REFERENCES dbo.OrderStatuses(StatusId),
    CONSTRAINT FK_Hist_NewStatus FOREIGN KEY (NewStatusId) REFERENCES dbo.OrderStatuses(StatusId),
    CONSTRAINT FK_Hist_Users     FOREIGN KEY (ChangedBy)   REFERENCES dbo.Users(UserId)
);
CREATE INDEX IX_Hist_Order ON dbo.OrderTrackingHistory(OrderId, ChangedAt);

-- 2.12 Đối soát COD (Status: 0 = Tài xế đang giữ / chưa nộp, 1 = Đã nộp công ty)
CREATE TABLE dbo.CodCollections (
    CodId        INT IDENTITY(1,1) PRIMARY KEY,
    OrderId      INT           NOT NULL,
    DriverId     INT           NOT NULL,
    Amount       DECIMAL(18,0) NOT NULL,
    CollectedAt  DATETIME2(0)  NOT NULL,
    Status       TINYINT       NOT NULL CONSTRAINT DF_Cod_Status DEFAULT 0,
    SubmittedAt  DATETIME2(0)  NULL,
    ConfirmedBy  INT           NULL,                -- người xác nhận đã nhận tiền
    Note         NVARCHAR(255) NULL,
    CONSTRAINT UQ_Cod_Order UNIQUE (OrderId),
    CONSTRAINT CK_Cod_Status CHECK (Status IN (0,1)),
    CONSTRAINT CK_Cod_Amount CHECK (Amount > 0),
    CONSTRAINT FK_Cod_Orders  FOREIGN KEY (OrderId)     REFERENCES dbo.Orders(OrderId),
    CONSTRAINT FK_Cod_Drivers FOREIGN KEY (DriverId)    REFERENCES dbo.Drivers(DriverId),
    CONSTRAINT FK_Cod_Users   FOREIGN KEY (ConfirmedBy) REFERENCES dbo.Users(UserId)
);
CREATE INDEX IX_Cod_Driver_Status ON dbo.CodCollections(DriverId, Status);
GO

/* ---------------------------------------------------------------------
   3. STORED PROCEDURE: SINH MÃ VẬN ĐƠN AN TOÀN ĐA LUỒNG
      Kết quả: DH + yyyyMMdd + '-' + số thứ tự 3 chữ số (DH20261201-001)
   --------------------------------------------------------------------- */
CREATE PROCEDURE dbo.sp_GenerateTrackingCode
    @OrderDate    DATE         = NULL,
    @TrackingCode NVARCHAR(20) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @OrderDate IS NULL SET @OrderDate = CAST(SYSDATETIME() AS DATE);

    DECLARE @Next INT;

    BEGIN TRAN;
        UPDATE dbo.DailyOrderCounters WITH (UPDLOCK, HOLDLOCK)
        SET    @Next = LastNumber = LastNumber + 1
        WHERE  OrderDate = @OrderDate;

        IF @@ROWCOUNT = 0
        BEGIN
            INSERT INTO dbo.DailyOrderCounters(OrderDate, LastNumber) VALUES (@OrderDate, 1);
            SET @Next = 1;
        END
    COMMIT TRAN;

    SET @TrackingCode = N'DH' + CONVERT(NVARCHAR(8), @OrderDate, 112) + N'-' + RIGHT(N'000' + CAST(@Next AS NVARCHAR(10)), 3);
END
GO

/* ---------------------------------------------------------------------
   4. VIEW CHI TIẾT ĐƠN HÀNG (dùng cho lưới danh sách, in phiếu, báo cáo)
   --------------------------------------------------------------------- */
CREATE VIEW dbo.vw_OrderDetail
AS
SELECT  o.OrderId, o.TrackingCode,
        o.SenderName, o.SenderPhone, o.SenderAddress,
        o.ReceiverName, o.ReceiverPhone, o.ReceiverAddress,
        z.ZoneName, g.Name AS GoodsTypeName, o.WeightKg,
        o.ShippingFee, o.CodAmount, o.Note,
        o.StatusId, s.DisplayName AS StatusName,
        o.DriverId, d.FullName AS DriverName, d.LicensePlate,
        o.FailReason, o.CreatedAt, o.UpdatedAt, o.DeliveredAt,
        u.FullName AS CreatedByName
FROM    dbo.Orders o
JOIN    dbo.Zones z         ON z.ZoneId = o.ZoneId
JOIN    dbo.GoodsTypes g    ON g.GoodsTypeId = o.GoodsTypeId
JOIN    dbo.OrderStatuses s ON s.StatusId = o.StatusId
JOIN    dbo.Users u         ON u.UserId = o.CreatedBy
LEFT JOIN dbo.Drivers d     ON d.DriverId = o.DriverId;
GO

/* ---------------------------------------------------------------------
   5. SEED DATA
   --------------------------------------------------------------------- */

-- 5.1 Vai trò
INSERT INTO dbo.Roles (RoleId, RoleName, DisplayName, Description) VALUES
(1, N'Admin',      N'Quản trị viên',  N'Toàn quyền hệ thống'),
(2, N'Dispatcher', N'Điều phối viên', N'Quản lý đơn hàng, gán tài xế'),
(3, N'Driver',     N'Tài xế',         N'Xem đơn được giao và cập nhật trạng thái');

-- 5.2 Tài khoản (hash = SHA256(salt + password), HEX in hoa)
INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Email, Phone, RoleId) VALUES
(N'admin',     N'8C8746BE97B5FDA756B26FB956AC8F714FFE6B9781563D9C65320ACC221A8E7A', N'a1b2c3d4e5f60718293a4b5c6d7e8f90', N'Nguyễn Quản Trị',  N'admin@delivery.vn',   N'0900000001', 1),
(N'dieuphoi1', N'467F94543035FBB7B0BEB108D4E5C14BC9030014CB2BE9B0BEFEBE7970B70A42', N'0f1e2d3c4b5a69788796a5b4c3d2e1f0', N'Trần Thị Điều Phối', N'dieuphoi@delivery.vn', N'0900000002', 2),
(N'tx01',       N'D709C14CA19E27A77F335B5346EA90692C968F8B4072E4929C546E2292CEEDEB', N'11223344556677889900aabbccddeeff', N'Lê Văn Hùng',       N'hung.le@delivery.vn',  N'0911111111', 3),
(N'tx02',       N'26FD5EA88D6BC397D1DCB975FD171A8555F1578BC16675E581DF8DCCCC8EC14C', N'ffeeddccbbaa00998877665544332211', N'Phạm Minh Tuấn',    N'tuan.pham@delivery.vn',N'0922222222', 3),
(N'tx03',       N'3C583674C28D6EF8301F3435BE715A2799190C74390FD0267B262DE112AE0D63', N'1a2b3c4d5e6f70819293a4b5c6d7e8f9', N'Hoàng Thị Lan',     N'lan.hoang@delivery.vn',N'0933333333', 3);

-- 5.3 Khu vực
INSERT INTO dbo.Zones (ZoneCode, ZoneName) VALUES
(N'NOITHANH',  N'Nội thành'),
(N'NGOAITHANH',N'Ngoại thành'),
(N'LIENTINH',  N'Liên tỉnh gần (< 300km)'),
(N'XA',        N'Liên tỉnh xa (> 300km)');

-- 5.4 Biểu phí (Phí = BaseFee + số bậc 0.5kg vượt * ExtraFeePer500g)
INSERT INTO dbo.ShippingFeeRules (ZoneId, BaseWeightKg, BaseFee, ExtraFeePer500g) VALUES
(1, 1.00, 15000, 2500),
(2, 1.00, 22000, 3500),
(3, 1.00, 32000, 5000),
(4, 1.00, 45000, 7000);

-- 5.5 Loại hàng
INSERT INTO dbo.GoodsTypes (Name, Surcharge, Description) VALUES
(N'Hàng thông thường', 0,     N'Quần áo, đồ dùng, phụ kiện'),
(N'Hàng dễ vỡ',        10000, N'Đồ gốm sứ, thủy tinh, đóng gói cẩn thận'),
(N'Điện tử',           15000, N'Thiết bị điện tử, linh kiện'),
(N'Thực phẩm khô',     5000,  N'Thực phẩm đóng gói, không cần bảo quản lạnh'),
(N'Tài liệu',          0,     N'Giấy tờ, hồ sơ');

-- 5.6 Trạng thái đơn
INSERT INTO dbo.OrderStatuses (StatusId, StatusCode, DisplayName) VALUES
(0, N'PENDING',    N'Chờ xác nhận'),
(1, N'ASSIGNED',   N'Đã gán tài xế'),
(2, N'PICKED_UP',  N'Đã lấy hàng'),
(3, N'DELIVERING', N'Đang giao'),
(4, N'DELIVERED',  N'Giao thành công'),
(5, N'FAILED',     N'Giao thất bại'),
(6, N'RETURNED',   N'Hoàn hàng'),
(7, N'CANCELLED',  N'Đã hủy');

-- 5.7 Khách hàng
INSERT INTO dbo.Customers (CustomerCode, FullName, Phone, Email, Address, Note) VALUES
(N'KH0001', N'Nguyễn Thị Hoa',      N'0901234567', N'hoa.nguyen@mail.com',  N'12 Lê Lợi, Quận 1, TP.HCM',          N'Shop thời trang'),
(N'KH0002', N'Trần Văn Bình',       N'0902345678', N'binh.tran@mail.com',   N'45 Nguyễn Huệ, Quận 1, TP.HCM',      NULL),
(N'KH0003', N'Công ty TNHH An Phát',N'0283456789', N'contact@anphat.vn',    N'88 Điện Biên Phủ, Bình Thạnh, TP.HCM',N'Khách doanh nghiệp'),
(N'KH0004', N'Lê Thị Mai',          N'0904567890', NULL,                    N'21 Trần Phú, Hải Châu, Đà Nẵng',     NULL),
(N'KH0005', N'Phạm Quốc Việt',      N'0905678901', N'viet.pham@mail.com',   N'9 Hai Bà Trưng, Hoàn Kiếm, Hà Nội',  N'Bán hàng online');

-- 5.8 Tài xế (liên kết tài khoản tx01..tx03)
INSERT INTO dbo.Drivers (DriverCode, UserId, FullName, Phone, IdCardNumber, LicensePlate, VehicleType, ZoneId, Status) VALUES
(N'TX001', 3, N'Lê Văn Hùng',    N'0911111111', N'079090001111', N'59A1-123.45', N'Xe máy',        1, 1),
(N'TX002', 4, N'Phạm Minh Tuấn', N'0922222222', N'079090002222', N'59C2-678.90', N'Xe tải nhỏ',    2, 1),
(N'TX003', 5, N'Hoàng Thị Lan',  N'0933333333', N'079090003333', N'59B3-246.80', N'Xe máy',        1, 0);

-- 5.9 Đơn hàng mẫu: dùng ngày hiện tại để Dashboard "hôm nay" có số liệu
DECLARE @Today DATE = CAST(SYSDATETIME() AS DATE);
DECLARE @Yest  DATE = DATEADD(DAY, -1, @Today);
DECLARE @D2    DATE = DATEADD(DAY, -2, @Today);
DECLARE @CodeToday NVARCHAR(8) = CONVERT(NVARCHAR(8), @Today, 112);
DECLARE @CodeYest  NVARCHAR(8) = CONVERT(NVARCHAR(8), @Yest, 112);
DECLARE @CodeD2    NVARCHAR(8) = CONVERT(NVARCHAR(8), @D2, 112);

INSERT INTO dbo.Orders
(TrackingCode, SenderId, SenderName, SenderPhone, SenderAddress, ReceiverName, ReceiverPhone, ReceiverAddress,
 ZoneId, GoodsTypeId, WeightKg, ShippingFee, CodAmount, Note, StatusId, DriverId, FailReason, CreatedBy, CreatedAt, UpdatedAt, DeliveredAt)
VALUES
-- Hôm kia: đã giao thành công, COD đã nộp
(N'DH' + @CodeD2 + N'-001', 1, N'Nguyễn Thị Hoa', N'0901234567', N'12 Lê Lợi, Quận 1, TP.HCM',
 N'Võ Thanh Tâm', N'0987000001', N'55 Cách Mạng Tháng 8, Quận 3, TP.HCM',
 1, 1, 1.50, 17500, 350000, N'Cho xem hàng', 4, 1, NULL, 2, DATEADD(HOUR, 9, CAST(@D2 AS DATETIME2)), DATEADD(HOUR, 15, CAST(@D2 AS DATETIME2)), DATEADD(HOUR, 15, CAST(@D2 AS DATETIME2))),
(N'DH' + @CodeD2 + N'-002', 3, N'Công ty TNHH An Phát', N'0283456789', N'88 Điện Biên Phủ, Bình Thạnh, TP.HCM',
 N'Đặng Hữu Phước', N'0987000002', N'17 Nguyễn Văn Linh, Quận 7, TP.HCM',
 1, 3, 2.00, 30000, 1200000, N'Hàng điện tử, giao giờ hành chính', 4, 3, NULL, 2, DATEADD(HOUR, 10, CAST(@D2 AS DATETIME2)), DATEADD(HOUR, 16, CAST(@D2 AS DATETIME2)), DATEADD(HOUR, 16, CAST(@D2 AS DATETIME2))),

-- Hôm qua: giao thành công (COD chưa nộp), giao thất bại, hoàn hàng
(N'DH' + @CodeYest + N'-001', 2, N'Trần Văn Bình', N'0902345678', N'45 Nguyễn Huệ, Quận 1, TP.HCM',
 N'Bùi Anh Dũng', N'0987000003', N'120 Quốc lộ 22, Hóc Môn, TP.HCM',
 2, 1, 3.00, 32000, 480000, NULL, 4, 2, NULL, 2, DATEADD(HOUR, 8, CAST(@Yest AS DATETIME2)), DATEADD(HOUR, 14, CAST(@Yest AS DATETIME2)), DATEADD(HOUR, 14, CAST(@Yest AS DATETIME2))),
(N'DH' + @CodeYest + N'-002', 1, N'Nguyễn Thị Hoa', N'0901234567', N'12 Lê Lợi, Quận 1, TP.HCM',
 N'Cao Thị Ngọc', N'0987000004', N'33 Pasteur, Quận 1, TP.HCM',
 1, 2, 1.00, 25000, 220000, N'Hàng dễ vỡ', 5, 3, N'Người nhận không nghe máy (3 lần)', 2, DATEADD(HOUR, 9, CAST(@Yest AS DATETIME2)), DATEADD(HOUR, 17, CAST(@Yest AS DATETIME2)), NULL),
(N'DH' + @CodeYest + N'-003', 5, N'Phạm Quốc Việt', N'0905678901', N'9 Hai Bà Trưng, Hoàn Kiếm, Hà Nội',
 N'Ngô Thị Thu', N'0987000005', N'210 Lê Duẩn, Hải Châu, Đà Nẵng',
 3, 1, 2.50, 39500, 600000, NULL, 6, 2, N'Khách từ chối nhận', 2, DATEADD(HOUR, 7, CAST(@Yest AS DATETIME2)), DATEADD(HOUR, 18, CAST(@Yest AS DATETIME2)), NULL),

-- Hôm nay: nhiều trạng thái khác nhau
(N'DH' + @CodeToday + N'-001', 1, N'Nguyễn Thị Hoa', N'0901234567', N'12 Lê Lợi, Quận 1, TP.HCM',
 N'Phan Văn Khải', N'0987000006', N'8 Võ Văn Tần, Quận 3, TP.HCM',
 1, 1, 1.00, 15000, 280000, NULL, 4, 1, NULL, 2, DATEADD(HOUR, 8, CAST(@Today AS DATETIME2)), DATEADD(HOUR, 11, CAST(@Today AS DATETIME2)), DATEADD(HOUR, 11, CAST(@Today AS DATETIME2))),
(N'DH' + @CodeToday + N'-002', 3, N'Công ty TNHH An Phát', N'0283456789', N'88 Điện Biên Phủ, Bình Thạnh, TP.HCM',
 N'Lý Thị Hạnh', N'0987000007', N'64 Nguyễn Thị Minh Khai, Quận 3, TP.HCM',
 1, 3, 4.00, 37500, 2500000, N'Linh kiện máy tính', 3, 1, NULL, 2, DATEADD(HOUR, 9, CAST(@Today AS DATETIME2)), DATEADD(HOUR, 10, CAST(@Today AS DATETIME2)), NULL),
(N'DH' + @CodeToday + N'-003', 4, N'Lê Thị Mai', N'0904567890', N'21 Trần Phú, Hải Châu, Đà Nẵng',
 N'Trịnh Công Sơn', N'0987000008', N'5 Bạch Đằng, Hải Châu, Đà Nẵng',
 1, 4, 2.00, 20000, 150000, NULL, 2, 3, NULL, 2, DATEADD(HOUR, 9, CAST(@Today AS DATETIME2)), DATEADD(HOUR, 10, CAST(@Today AS DATETIME2)), NULL),
(N'DH' + @CodeToday + N'-004', 2, N'Trần Văn Bình', N'0902345678', N'45 Nguyễn Huệ, Quận 1, TP.HCM',
 N'Đỗ Hoàng Nam', N'0987000009', N'300 Quốc lộ 1A, Thủ Đức, TP.HCM',
 2, 1, 5.00, 36000, 0, N'Không thu COD', 1, 2, NULL, 2, DATEADD(HOUR, 10, CAST(@Today AS DATETIME2)), DATEADD(HOUR, 10, CAST(@Today AS DATETIME2)), NULL),
(N'DH' + @CodeToday + N'-005', 5, N'Phạm Quốc Việt', N'0905678901', N'9 Hai Bà Trưng, Hoàn Kiếm, Hà Nội',
 N'Vũ Thị Yến', N'0987000010', N'72 Trần Hưng Đạo, Quận 5, TP.HCM',
 4, 5, 0.50, 45000, 0, N'Tài liệu hợp đồng', 0, NULL, NULL, 2, DATEADD(HOUR, 11, CAST(@Today AS DATETIME2)), NULL, NULL),
(N'DH' + @CodeToday + N'-006', 1, N'Nguyễn Thị Hoa', N'0901234567', N'12 Lê Lợi, Quận 1, TP.HCM',
 N'Hồ Thị Cúc', N'0987000011', N'19 Nam Kỳ Khởi Nghĩa, Quận 3, TP.HCM',
 1, 1, 1.00, 15000, 199000, N'Khách hủy trước khi lấy hàng', 7, NULL, N'Người gửi yêu cầu hủy', 2, DATEADD(HOUR, 11, CAST(@Today AS DATETIME2)), DATEADD(HOUR, 12, CAST(@Today AS DATETIME2)), NULL);

-- Đồng bộ bộ đếm mã vận đơn theo dữ liệu mẫu
INSERT INTO dbo.DailyOrderCounters (OrderDate, LastNumber) VALUES
(@D2, 2), (@Yest, 3), (@Today, 6);

-- 5.10 Lịch sử trạng thái (dựng tự động theo luồng của từng đơn)
-- Bước 1: tạo mới -> Chờ xác nhận
INSERT INTO dbo.OrderTrackingHistory (OrderId, OldStatusId, NewStatusId, Note, ChangedBy, ChangedAt)
SELECT o.OrderId, NULL, 0, N'Tạo đơn hàng', o.CreatedBy, o.CreatedAt FROM dbo.Orders o;

-- Bước 2: Đã gán tài xế (mọi đơn có tài xế)
INSERT INTO dbo.OrderTrackingHistory (OrderId, OldStatusId, NewStatusId, Note, ChangedBy, ChangedAt)
SELECT o.OrderId, 0, 1, N'Điều phối gán tài xế', 2, DATEADD(MINUTE, 15, o.CreatedAt)
FROM dbo.Orders o WHERE o.DriverId IS NOT NULL;

-- Bước 3: Đã lấy hàng (trạng thái >= 2 và nhánh có tài xế, trừ đơn hủy)
INSERT INTO dbo.OrderTrackingHistory (OrderId, OldStatusId, NewStatusId, Note, ChangedBy, ChangedAt)
SELECT o.OrderId, 1, 2, N'Tài xế đã lấy hàng', u.UserId, DATEADD(MINUTE, 60, o.CreatedAt)
FROM dbo.Orders o
JOIN dbo.Drivers d ON d.DriverId = o.DriverId
JOIN dbo.Users u   ON u.UserId = d.UserId
WHERE o.StatusId IN (2,3,4,5,6);

-- Bước 4: Đang giao
INSERT INTO dbo.OrderTrackingHistory (OrderId, OldStatusId, NewStatusId, Note, ChangedBy, ChangedAt)
SELECT o.OrderId, 2, 3, N'Bắt đầu giao hàng', u.UserId, DATEADD(MINUTE, 90, o.CreatedAt)
FROM dbo.Orders o
JOIN dbo.Drivers d ON d.DriverId = o.DriverId
JOIN dbo.Users u   ON u.UserId = d.UserId
WHERE o.StatusId IN (3,4,5,6);

-- Bước 5: Kết quả cuối (giao thành công / thất bại / hoàn hàng)
INSERT INTO dbo.OrderTrackingHistory (OrderId, OldStatusId, NewStatusId, Note, ChangedBy, ChangedAt)
SELECT o.OrderId, 3, o.StatusId, COALESCE(o.FailReason, N'Giao hàng thành công'), u.UserId, COALESCE(o.DeliveredAt, o.UpdatedAt)
FROM dbo.Orders o
JOIN dbo.Drivers d ON d.DriverId = o.DriverId
JOIN dbo.Users u   ON u.UserId = d.UserId
WHERE o.StatusId IN (4,5,6);

-- Đơn đã hủy
INSERT INTO dbo.OrderTrackingHistory (OrderId, OldStatusId, NewStatusId, Note, ChangedBy, ChangedAt)
SELECT o.OrderId, 0, 7, o.FailReason, 2, o.UpdatedAt FROM dbo.Orders o WHERE o.StatusId = 7;

-- 5.11 Đối soát COD: các đơn giao thành công có COD > 0
-- Đơn của hôm kia: tài xế đã nộp cho công ty; đơn hôm qua/hôm nay: chưa nộp
INSERT INTO dbo.CodCollections (OrderId, DriverId, Amount, CollectedAt, Status, SubmittedAt, ConfirmedBy, Note)
SELECT o.OrderId, o.DriverId, o.CodAmount, o.DeliveredAt,
       CASE WHEN CAST(o.DeliveredAt AS DATE) = @D2 THEN 1 ELSE 0 END,
       CASE WHEN CAST(o.DeliveredAt AS DATE) = @D2 THEN DATEADD(DAY, 1, o.DeliveredAt) END,
       CASE WHEN CAST(o.DeliveredAt AS DATE) = @D2 THEN 2 END,
       CASE WHEN CAST(o.DeliveredAt AS DATE) = @D2 THEN N'Đã nộp đủ tại văn phòng' END
FROM dbo.Orders o
WHERE o.StatusId = 4 AND o.CodAmount > 0;
GO

/* ---------------------------------------------------------------------
   6. KIỂM TRA NHANH
   --------------------------------------------------------------------- */
-- SELECT * FROM dbo.vw_OrderDetail ORDER BY CreatedAt DESC;
-- SELECT * FROM dbo.CodCollections;
-- DECLARE @c NVARCHAR(20); EXEC dbo.sp_GenerateTrackingCode @TrackingCode = @c OUTPUT; SELECT @c;
