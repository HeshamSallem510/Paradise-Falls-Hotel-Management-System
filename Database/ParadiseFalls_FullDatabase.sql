-- Portable setup script for the ParadiseFalls sample database.
-- Target: SQL Server 2022 or later (database compatibility level 160).
-- This script creates a fresh database and stops if ParadiseFalls already exists.

USE [master]
GO

IF DB_ID(N'ParadiseFalls') IS NOT NULL
BEGIN
    THROW 50000, 'Database [ParadiseFalls] already exists. Use a fresh database name or remove the existing database before running this setup script.', 1;
END
GO

CREATE DATABASE [ParadiseFalls];
GO
ALTER DATABASE [ParadiseFalls] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [ParadiseFalls].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [ParadiseFalls] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [ParadiseFalls] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [ParadiseFalls] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [ParadiseFalls] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [ParadiseFalls] SET ARITHABORT OFF 
GO
ALTER DATABASE [ParadiseFalls] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [ParadiseFalls] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [ParadiseFalls] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [ParadiseFalls] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [ParadiseFalls] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [ParadiseFalls] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [ParadiseFalls] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [ParadiseFalls] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [ParadiseFalls] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [ParadiseFalls] SET  DISABLE_BROKER 
GO
ALTER DATABASE [ParadiseFalls] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [ParadiseFalls] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [ParadiseFalls] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [ParadiseFalls] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [ParadiseFalls] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [ParadiseFalls] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [ParadiseFalls] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [ParadiseFalls] SET RECOVERY FULL 
GO
ALTER DATABASE [ParadiseFalls] SET  MULTI_USER 
GO
ALTER DATABASE [ParadiseFalls] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [ParadiseFalls] SET DB_CHAINING OFF 
GO
ALTER DATABASE [ParadiseFalls] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [ParadiseFalls] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [ParadiseFalls] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [ParadiseFalls] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [ParadiseFalls] SET QUERY_STORE = ON
GO
ALTER DATABASE [ParadiseFalls] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [ParadiseFalls]
GO
/****** Object:  UserDefinedTableType [dbo].[ReservationItemRateType]    Script Date: 11/30/2026 9:22:36 AM ******/
CREATE TYPE [dbo].[ReservationItemRateType] AS TABLE(
	[ItemKey] [int] NULL,
	[Night] [datetime2](7) NULL,
	[NightlyRate] [decimal](10, 2) NULL,
	[RateType] [tinyint] NULL
)
GO
/****** Object:  UserDefinedTableType [dbo].[ReservationItemType]    Script Date: 11/30/2026 9:22:36 AM ******/
CREATE TYPE [dbo].[ReservationItemType] AS TABLE(
	[ItemKey] [int] NULL,
	[RoomTypeID] [tinyint] NULL,
	[IsActive] [bit] NULL,
	[Adults] [tinyint] NULL,
	[Children] [tinyint] NULL
)
GO
/****** Object:  UserDefinedFunction [dbo].[CheckIfAdminUser]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Function [dbo].[CheckIfAdminUser](@UserID int)
Returns bit
Begin
	IF (@UserID = 3)
		Return 1;
	Return 0;
End

GO
/****** Object:  UserDefinedFunction [dbo].[CheckIfSystemUser]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Function [dbo].[CheckIfSystemUser](@UserID int)
Returns bit
Begin
	IF (@UserID = 2)
		Return 1;
	Return 0;
End
GO
/****** Object:  UserDefinedFunction [dbo].[CheckIfSystemUserByUserName]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Function [dbo].[CheckIfSystemUserByUserName](@UserName nvarchar(70))
Returns bit
Begin
	IF (Lower(@UserName) = 'system')
		Return 1;
	Return 0;
End
GO
/****** Object:  Table [dbo].[Countries]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Countries](
	[CountryID] [smallint] NOT NULL,
	[CountryName] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[CountryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CountriesCodes]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CountriesCodes](
	[CountryCodeID] [smallint] NOT NULL,
	[CountryCode] [nvarchar](10) NOT NULL,
	[CountryID] [smallint] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[CountryCodeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Guests]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Guests](
	[GuestID] [int] IDENTITY(1,1) NOT NULL,
	[PersonID] [int] NULL,
	[LoyaltyNumber] [nvarchar](10) NOT NULL,
	[EnrollmentDate] [datetime2](7) NOT NULL,
	[TotalPoints] [int] NOT NULL,
 CONSTRAINT [PK__Guests__0C423C32908C2BEB] PRIMARY KEY CLUSTERED 
(
	[GuestID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MembershipsDetails]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MembershipsDetails](
	[MembershipID] [int] IDENTITY(1,1) NOT NULL,
	[Year] [smallint] NOT NULL,
	[NumberOfNights] [smallint] NOT NULL,
	[TierID] [smallint] NOT NULL,
	[GuestID] [int] NOT NULL,
 CONSTRAINT [PK__Membersh__92A785999FF81EFB] PRIMARY KEY CLUSTERED 
(
	[MembershipID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MoneyTransactions]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MoneyTransactions](
	[PaymentID] [int] IDENTITY(1,1) NOT NULL,
	[Method] [tinyint] NOT NULL,
	[Last4Digits] [varchar](4) NOT NULL,
	[TransactionReference] [nvarchar](200) NOT NULL,
	[TransactionID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[PaymentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Persons]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Persons](
	[PersonID] [int] IDENTITY(1,1) NOT NULL,
	[FirstName] [nvarchar](100) NOT NULL,
	[LastName] [nvarchar](100) NOT NULL,
	[Email] [varchar](300) NOT NULL,
	[Address] [nvarchar](500) NULL,
	[CountryID] [smallint] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
	[UpdatedByUserID] [int] NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
 CONSTRAINT [PK__Persons__AA2FFB858F811CCA] PRIMARY KEY CLUSTERED 
(
	[PersonID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PhoneNumbers]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PhoneNumbers](
	[PhoneID] [int] IDENTITY(1,1) NOT NULL,
	[PhoneNumber] [nvarchar](50) NOT NULL,
	[PersonID] [int] NOT NULL,
	[CountryCodeID] [smallint] NOT NULL,
	[IsPreferred] [bit] NOT NULL,
 CONSTRAINT [PK__PhoneNum__F3EE4BD0366F07D3] PRIMARY KEY CLUSTERED 
(
	[PhoneID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PointsTransactions]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PointsTransactions](
	[PointsTransactionID] [int] IDENTITY(1,1) NOT NULL,
	[TotalPointsBefore] [int] NOT NULL,
	[TotalPointsAfter] [int] NOT NULL,
	[TransactionID] [int] NOT NULL,
	[AdditionalNotes] [nvarchar](150) NULL,
PRIMARY KEY CLUSTERED 
(
	[PointsTransactionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ReservationItemRates]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ReservationItemRates](
	[ReservationRateID] [int] IDENTITY(1,1) NOT NULL,
	[ReservationItemID] [int] NOT NULL,
	[Night] [datetime2](7) NOT NULL,
	[NightlyRate] [decimal](10, 2) NOT NULL,
	[RateType] [tinyint] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ReservationRateID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Reservations]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Reservations](
	[ReservationID] [int] IDENTITY(1,1) NOT NULL,
	[ReservationNumber] [nvarchar](11) NOT NULL,
	[CheckInDate] [datetime2](7) NOT NULL,
	[CheckOutDate] [datetime2](7) NOT NULL,
	[StatusID] [tinyint] NOT NULL,
	[SpecialRequests] [nvarchar](250) NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
	[CreatedByUserID] [int] NOT NULL,
	[UpdatedByUserID] [int] NULL,
	[GuestID] [int] NULL,
	[GuestIDNoMembership] [int] NOT NULL,
 CONSTRAINT [PK__Reservat__B7EE5F04ABE0DC89] PRIMARY KEY CLUSTERED 
(
	[ReservationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ReservationsGuestDetails]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ReservationsGuestDetails](
	[GuestIDNoMembership] [int] IDENTITY(1,1) NOT NULL,
	[FirstName] [nvarchar](100) NOT NULL,
	[LastName] [nvarchar](100) NOT NULL,
	[Email] [nvarchar](500) NOT NULL,
	[Address] [nvarchar](1000) NULL,
	[CountryID] [smallint] NULL,
 CONSTRAINT [PK__Reservat__0C423C322BF476D2] PRIMARY KEY CLUSTERED 
(
	[GuestIDNoMembership] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ReservationsItems]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ReservationsItems](
	[ReservationItemID] [int] IDENTITY(1,1) NOT NULL,
	[ReservationID] [int] NOT NULL,
	[RoomTypeID] [tinyint] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[Adults] [tinyint] NOT NULL,
	[Children] [tinyint] NOT NULL,
 CONSTRAINT [PK__Reservat__4803A1DC55742DDC] PRIMARY KEY CLUSTERED 
(
	[ReservationItemID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ReservationsStatus]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ReservationsStatus](
	[StatusID] [tinyint] NOT NULL,
	[StatusName] [nvarchar](40) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[StatusID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ReservationsTransactions]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ReservationsTransactions](
	[TransactionID] [int] IDENTITY(1,1) NOT NULL,
	[ReservationID] [int] NOT NULL,
	[TransactionType] [tinyint] NOT NULL,
	[TransactionDate] [datetime2](7) NULL,
	[Amount] [money] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[TransactionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RoomAssignments]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RoomAssignments](
	[AssignmentID] [int] IDENTITY(1,1) NOT NULL,
	[ReservationItemID] [int] NOT NULL,
	[RoomID] [smallint] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
	[CreatedByUserID] [int] NOT NULL,
	[UpdatedByUserID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[AssignmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Rooms]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Rooms](
	[RoomID] [smallint] IDENTITY(1,1) NOT NULL,
	[RoomNumber] [int] NOT NULL,
	[FloorNumber] [tinyint] NOT NULL,
	[RoomTypeID] [tinyint] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[RoomID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RoomsTypes]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RoomsTypes](
	[RoomTypeID] [tinyint] IDENTITY(1,1) NOT NULL,
	[RoomTypeName] [nvarchar](100) NOT NULL,
	[RoomDescription] [nvarchar](1500) NULL,
	[Occupancy] [tinyint] NOT NULL,
	[ImagePath] [nvarchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[RoomTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RoomTypeRates]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RoomTypeRates](
	[RateID] [int] IDENTITY(1,1) NOT NULL,
	[RoomTypeID] [tinyint] NOT NULL,
	[StartDate] [datetime2](7) NOT NULL,
	[EndDate] [datetime2](7) NOT NULL,
	[BestAvailableRate] [decimal](10, 2) NOT NULL,
	[MembershipRate] [decimal](10, 2) NOT NULL,
	[PointsRate] [decimal](10, 2) NOT NULL,
 CONSTRAINT [PK__RoomType__58A7CCBC0225DA7C] PRIMARY KEY CLUSTERED 
(
	[RateID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SavedCreditCards]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SavedCreditCards](
	[CreditCardID] [int] IDENTITY(1,1) NOT NULL,
	[Last4Digits] [varchar](4) NOT NULL,
	[ExpiryMonth] [tinyint] NOT NULL,
	[ExpiryYear] [smallint] NOT NULL,
	[Token] [nvarchar](200) NOT NULL,
	[GuestID] [int] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
	[CreatedByUserID] [int] NOT NULL,
	[UpdatedByUserID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[CreditCardID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Tiers]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Tiers](
	[TierID] [smallint] IDENTITY(1,1) NOT NULL,
	[TierName] [nvarchar](100) NOT NULL,
	[RequiredNights] [smallint] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[TierID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[Permission] [smallint] NOT NULL,
	[PersonID] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[UserName] [nvarchar](70) NOT NULL,
	[Password] [nvarchar](500) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (1, N'Afghanistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (2, N'Albania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (3, N'Algeria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (4, N'Andorra')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (5, N'Angola')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (6, N'Antigua and Barbuda')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (7, N'Argentina')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (8, N'Armenia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (9, N'Australia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (10, N'Austria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (11, N'Azerbaijan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (12, N'Bahamas')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (13, N'Bahrain')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (14, N'Bangladesh')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (15, N'Barbados')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (16, N'Belarus')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (17, N'Belgium')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (18, N'Belize')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (19, N'Benin')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (20, N'Bhutan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (21, N'Bolivia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (22, N'Bosnia and Herzegovina')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (23, N'Botswana')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (24, N'Brazil')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (25, N'Brunei')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (26, N'Bulgaria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (27, N'Burkina Faso')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (28, N'Burundi')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (29, N'Cabo Verde')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (30, N'Cambodia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (31, N'Cameroon')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (32, N'Canada')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (33, N'Central African Republic')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (34, N'Chad')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (35, N'Chile')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (36, N'China')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (37, N'Colombia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (38, N'Comoros')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (39, N'Congo (Congo-Brazzaville)')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (40, N'Costa Rica')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (41, N'Côte d’Ivoire')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (42, N'Croatia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (43, N'Cuba')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (44, N'Cyprus')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (45, N'Czechia (Czech Republic)')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (46, N'Democratic Republic of the Congo')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (47, N'Denmark')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (48, N'Djibouti')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (49, N'Dominica')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (50, N'Dominican Republic')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (51, N'Ecuador')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (52, N'Egypt')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (53, N'El Salvador')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (54, N'Equatorial Guinea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (55, N'Eritrea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (56, N'Estonia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (57, N'Eswatini')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (58, N'Ethiopia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (59, N'Fiji')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (60, N'Finland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (61, N'France')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (62, N'Gabon')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (63, N'Gambia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (64, N'Georgia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (65, N'Germany')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (66, N'Ghana')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (67, N'Greece')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (68, N'Grenada')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (69, N'Guatemala')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (70, N'Guinea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (71, N'Guinea-Bissau')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (72, N'Guyana')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (73, N'Haiti')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (74, N'Holy See')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (75, N'Honduras')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (76, N'Hungary')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (77, N'Iceland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (78, N'India')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (79, N'Indonesia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (80, N'Iran')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (81, N'Iraq')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (82, N'Ireland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (83, N'Israel')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (84, N'Italy')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (85, N'Jamaica')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (86, N'Japan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (87, N'Jordan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (88, N'Kazakhstan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (89, N'Kenya')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (90, N'Kiribati')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (91, N'Kuwait')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (92, N'Kyrgyzstan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (93, N'Laos')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (94, N'Latvia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (95, N'Lebanon')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (96, N'Lesotho')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (97, N'Liberia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (98, N'Libya')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (99, N'Liechtenstein')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (100, N'Lithuania')
GO
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (101, N'Luxembourg')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (102, N'Madagascar')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (103, N'Malawi')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (104, N'Malaysia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (105, N'Maldives')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (106, N'Mali')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (107, N'Malta')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (108, N'Marshall Islands')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (109, N'Mauritania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (110, N'Mauritius')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (111, N'Mexico')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (112, N'Micronesia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (113, N'Moldova')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (114, N'Monaco')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (115, N'Mongolia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (116, N'Montenegro')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (117, N'Morocco')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (118, N'Mozambique')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (119, N'Myanmar (Burma)')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (120, N'Namibia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (121, N'Nauru')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (122, N'Nepal')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (123, N'Netherlands')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (124, N'New Zealand')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (125, N'Nicaragua')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (126, N'Niger')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (127, N'Nigeria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (128, N'North Korea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (129, N'North Macedonia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (130, N'Norway')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (131, N'Oman')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (132, N'Pakistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (133, N'Palau')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (134, N'Palestine State')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (135, N'Panama')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (136, N'Papua New Guinea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (137, N'Paraguay')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (138, N'Peru')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (139, N'Philippines')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (140, N'Poland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (141, N'Portugal')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (142, N'Qatar')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (143, N'Romania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (144, N'Russia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (145, N'Rwanda')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (146, N'Saint Kitts and Nevis')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (147, N'Saint Lucia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (148, N'Saint Vincent and the Grenadines')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (149, N'Samoa')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (150, N'San Marino')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (151, N'Sao Tome and Principe')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (152, N'Saudi Arabia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (153, N'Senegal')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (154, N'Serbia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (155, N'Seychelles')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (156, N'Sierra Leone')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (157, N'Singapore')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (158, N'Slovakia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (159, N'Slovenia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (160, N'Solomon Islands')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (161, N'Somalia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (162, N'South Africa')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (163, N'South Korea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (164, N'South Sudan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (165, N'Spain')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (166, N'Sri Lanka')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (167, N'Sudan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (168, N'Suriname')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (169, N'Sweden')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (170, N'Switzerland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (171, N'Syria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (172, N'Tajikistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (173, N'Tanzania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (174, N'Thailand')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (175, N'Timor-Leste')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (176, N'Togo')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (177, N'Tonga')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (178, N'Trinidad and Tobago')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (179, N'Tunisia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (180, N'Turkey')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (181, N'Turkmenistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (182, N'Tuvalu')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (183, N'Uganda')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (184, N'Ukraine')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (185, N'United Arab Emirates')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (186, N'United Kingdom')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (187, N'United States of America')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (188, N'Uruguay')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (189, N'Uzbekistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (190, N'Vanuatu')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (191, N'Venezuela')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (192, N'Vietnam')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (193, N'Yemen')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (194, N'Zambia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (195, N'Zimbabwe')
GO
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (1, N'+93', 1)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (2, N'+355', 2)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (3, N'+213', 3)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (4, N'+376', 4)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (5, N'+244', 5)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (6, N'+1-268', 6)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (7, N'+54', 7)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (8, N'+374', 8)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (9, N'+61', 9)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (10, N'+43', 10)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (11, N'+994', 11)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (12, N'+1-242', 12)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (13, N'+973', 13)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (14, N'+880', 14)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (15, N'+1-246', 15)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (16, N'+375', 16)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (17, N'+32', 17)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (18, N'+501', 18)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (19, N'+229', 19)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (20, N'+975', 20)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (21, N'+591', 21)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (22, N'+387', 22)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (23, N'+267', 23)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (24, N'+55', 24)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (25, N'+673', 25)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (26, N'+359', 26)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (27, N'+226', 27)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (28, N'+257', 28)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (29, N'+238', 29)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (30, N'+855', 30)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (31, N'+237', 31)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (32, N'+1', 32)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (33, N'+236', 33)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (34, N'+235', 34)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (35, N'+56', 35)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (36, N'+86', 36)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (37, N'+57', 37)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (38, N'+269', 38)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (39, N'+242', 39)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (40, N'+506', 40)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (41, N'+385', 41)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (42, N'+53', 42)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (43, N'+357', 43)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (44, N'+420', 44)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (45, N'+243', 45)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (46, N'+45', 46)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (47, N'+253', 47)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (48, N'+1-767', 48)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (49, N'+1-809', 49)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (50, N'+593', 50)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (51, N'+20', 51)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (52, N'+503', 52)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (53, N'+240', 53)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (54, N'+291', 54)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (55, N'+372', 55)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (56, N'+268', 56)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (57, N'+251', 57)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (58, N'+679', 58)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (59, N'+358', 59)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (60, N'+33', 60)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (61, N'+241', 61)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (62, N'+220', 62)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (63, N'+995', 63)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (64, N'+49', 64)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (65, N'+233', 65)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (66, N'+30', 66)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (67, N'+1-473', 67)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (68, N'+502', 68)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (69, N'+224', 69)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (70, N'+245', 70)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (71, N'+592', 71)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (72, N'+509', 72)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (73, N'+504', 73)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (74, N'+36', 74)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (75, N'+354', 75)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (76, N'+91', 76)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (77, N'+62', 77)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (78, N'+98', 78)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (79, N'+964', 79)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (80, N'+353', 80)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (81, N'+972', 81)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (82, N'+39', 82)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (83, N'+225', 83)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (84, N'+1-876', 84)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (85, N'+81', 85)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (86, N'+962', 86)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (87, N'+7', 87)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (88, N'+254', 88)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (89, N'+686', 89)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (90, N'+965', 90)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (91, N'+996', 91)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (92, N'+856', 92)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (93, N'+371', 93)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (94, N'+961', 94)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (95, N'+266', 95)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (96, N'+231', 96)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (97, N'+218', 97)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (98, N'+423', 98)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (99, N'+370', 99)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (100, N'+352', 100)
GO
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (101, N'+261', 101)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (102, N'+265', 102)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (103, N'+60', 103)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (104, N'+960', 104)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (105, N'+223', 105)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (106, N'+356', 106)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (107, N'+692', 107)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (108, N'+222', 108)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (109, N'+230', 109)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (110, N'+52', 110)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (111, N'+691', 111)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (112, N'+373', 112)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (113, N'+377', 113)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (114, N'+976', 114)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (115, N'+382', 115)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (116, N'+212', 116)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (117, N'+258', 117)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (118, N'+95', 118)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (119, N'+264', 119)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (120, N'+674', 120)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (121, N'+977', 121)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (122, N'+31', 122)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (123, N'+64', 123)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (124, N'+505', 124)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (125, N'+227', 125)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (126, N'+234', 126)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (127, N'+850', 127)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (128, N'+389', 128)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (129, N'+47', 129)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (130, N'+968', 130)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (131, N'+92', 131)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (132, N'+680', 132)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (133, N'+970', 133)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (134, N'+507', 134)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (135, N'+675', 135)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (136, N'+595', 136)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (137, N'+51', 137)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (138, N'+63', 138)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (139, N'+48', 139)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (140, N'+351', 140)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (141, N'+974', 141)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (142, N'+40', 142)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (143, N'+7', 143)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (144, N'+250', 144)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (145, N'+685', 145)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (146, N'+378', 146)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (147, N'+239', 147)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (148, N'+966', 148)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (149, N'+221', 149)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (150, N'+381', 150)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (151, N'+248', 151)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (152, N'+232', 152)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (153, N'+65', 153)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (154, N'+421', 154)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (155, N'+386', 155)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (156, N'+677', 156)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (157, N'+252', 157)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (158, N'+27', 158)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (159, N'+82', 159)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (160, N'+211', 160)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (161, N'+34', 161)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (162, N'+94', 162)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (163, N'+249', 163)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (164, N'+597', 164)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (165, N'+46', 165)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (166, N'+41', 166)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (167, N'+963', 167)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (168, N'+886', 168)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (169, N'+992', 169)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (170, N'+255', 170)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (171, N'+66', 171)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (172, N'+670', 172)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (173, N'+228', 173)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (174, N'+676', 174)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (175, N'+1-868', 175)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (176, N'+216', 176)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (177, N'+90', 177)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (178, N'+993', 178)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (179, N'+688', 179)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (180, N'+256', 180)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (181, N'+380', 181)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (182, N'+971', 182)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (183, N'+44', 183)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (184, N'+1', 184)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (185, N'+598', 185)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (186, N'+998', 186)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (187, N'+678', 187)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (188, N'+379', 188)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (189, N'+58', 189)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (190, N'+84', 190)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (191, N'+967', 191)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (192, N'+260', 192)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (193, N'+263', 193)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (194, N'+290', 194)
INSERT [dbo].[CountriesCodes] ([CountryCodeID], [CountryCode], [CountryID]) VALUES (195, N'+246', 195)
GO
SET IDENTITY_INSERT [dbo].[Guests] ON 

INSERT [dbo].[Guests] ([GuestID], [PersonID], [LoyaltyNumber], [EnrollmentDate], [TotalPoints]) VALUES (6, 1018, N'2992193758', CAST(N'2026-01-07T09:32:34.1233333' AS DateTime2), 0)
INSERT [dbo].[Guests] ([GuestID], [PersonID], [LoyaltyNumber], [EnrollmentDate], [TotalPoints]) VALUES (7, 1019, N'2636908366', CAST(N'2026-01-07T12:39:18.6533333' AS DateTime2), 0)
INSERT [dbo].[Guests] ([GuestID], [PersonID], [LoyaltyNumber], [EnrollmentDate], [TotalPoints]) VALUES (1006, 2013, N'2755051445', CAST(N'2026-01-10T16:59:37.9633333' AS DateTime2), 0)
SET IDENTITY_INSERT [dbo].[Guests] OFF
GO
SET IDENTITY_INSERT [dbo].[MembershipsDetails] ON 

INSERT [dbo].[MembershipsDetails] ([MembershipID], [Year], [NumberOfNights], [TierID], [GuestID]) VALUES (1, 2026, 0, 1, 6)
INSERT [dbo].[MembershipsDetails] ([MembershipID], [Year], [NumberOfNights], [TierID], [GuestID]) VALUES (2, 2026, 0, 1, 7)
INSERT [dbo].[MembershipsDetails] ([MembershipID], [Year], [NumberOfNights], [TierID], [GuestID]) VALUES (1002, 2026, 0, 1, 1006)
SET IDENTITY_INSERT [dbo].[MembershipsDetails] OFF
GO
SET IDENTITY_INSERT [dbo].[Persons] ON 

INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (3, N'System', N'System', N'system@paradisefalls.com', NULL, 52, 2, NULL, CAST(N'2025-11-11T20:23:06.7733333' AS DateTime2), NULL)
INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (6, N'Hesham', N'Sallem', N'heshamsallem@paradisefalls.com', NULL, 52, 2, NULL, CAST(N'2025-11-12T15:15:03.8800000' AS DateTime2), NULL)
INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (9, N'Omar', N'Sallem', N'omar@paradisefalls.com', N'32 George Street', 52, 3, 3, CAST(N'2025-12-09T08:58:11.8066667' AS DateTime2), CAST(N'2025-12-16T10:12:26.1033333' AS DateTime2))
INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (12, N'ahmed', N'sallem', N'sallem77@paradisefalls.com', NULL, 52, 3, 3, CAST(N'2025-12-16T10:15:48.3466667' AS DateTime2), CAST(N'2025-12-16T10:20:16.8800000' AS DateTime2))
INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (13, N'Omar', N'Elsayed', N'omarelsayed99@paradisefalls.com', N'1 George st', 52, 3, 10, CAST(N'2025-12-21T16:34:47.3066667' AS DateTime2), CAST(N'2026-05-31T18:47:27.5766667' AS DateTime2))
INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (1018, N'ahmed', N'sallem', N'ahmedsallem3@gmail.com', NULL, 52, 10, NULL, CAST(N'2026-01-07T09:32:34.1233333' AS DateTime2), NULL)
INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (1019, N'ahmed', N'ali', N'ahmedali@gmail.com', NULL, 52, 10, NULL, CAST(N'2026-01-07T12:39:18.6533333' AS DateTime2), NULL)
INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (2013, N'ahmed', N'shabaan', N'ahmedshabaan2222155@gmail.com', NULL, 52, 10, 10, CAST(N'2026-01-10T16:59:37.9633333' AS DateTime2), CAST(N'2026-01-10T17:25:31.3533333' AS DateTime2))
INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (2014, N'AHMED', N'MOHAMED', N'ahmed@paradisefalls.com', NULL, 52, 10, NULL, CAST(N'2026-02-17T19:34:58.3900000' AS DateTime2), NULL)
INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (3015, N'Ahmed', N'Mahmoud', N'ahmedmahmoud@gmail.com', N'1 St George', 52, 10, NULL, CAST(N'2026-05-31T18:41:31.3633333' AS DateTime2), NULL)
INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (3016, N'Ahmed', N'Ali', N'ahmedali123@gmail.com', N'1 St George', 52, 10, NULL, CAST(N'2026-05-31T18:45:30.0366667' AS DateTime2), NULL)
INSERT [dbo].[Persons] ([PersonID], [FirstName], [LastName], [Email], [Address], [CountryID], [CreatedByUserID], [UpdatedByUserID], [CreatedAt], [UpdatedAt]) VALUES (3017, N'Ahmed', N'Mahmoud', N'amahmoud999@gmail.com', N'1 St George', 52, 10, NULL, CAST(N'2026-05-31T18:48:15.3466667' AS DateTime2), NULL)
SET IDENTITY_INSERT [dbo].[Persons] OFF
GO
SET IDENTITY_INSERT [dbo].[PhoneNumbers] ON 

INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (1, N'1020304050', 9, 51, 0)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (17, N'2050407090', 9, 51, 0)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (20, N'105040709080', 9, 51, 1)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (21, N'10203040999', 12, 51, 0)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (22, N'5060709080', 12, 51, 0)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (27, N'110203040509991', 13, 51, 1)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (28, N'2030405060001', 13, 51, 0)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (1027, N'1121111111', 1019, 51, 1)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (2027, N'10203040250', 2013, 51, 0)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (2028, N'333333', 2013, 51, 1)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (2029, N'111111111', 13, 51, 0)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (2031, N'122222222222', 13, 51, 0)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (2032, N'33333333333', 3015, 51, 1)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (2033, N'11111111111', 3016, 51, 1)
INSERT [dbo].[PhoneNumbers] ([PhoneID], [PhoneNumber], [PersonID], [CountryCodeID], [IsPreferred]) VALUES (2034, N'113399779988', 3017, 51, 1)
SET IDENTITY_INSERT [dbo].[PhoneNumbers] OFF
GO
SET IDENTITY_INSERT [dbo].[ReservationItemRates] ON 

INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1, 1, CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (2, 2, CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3, 3, CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (4, 4, CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (5, 5, CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (6, 6, CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (7, 7, CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1002, 1002, CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1003, 1002, CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1004, 1002, CAST(N'2026-05-01T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1005, 1003, CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1006, 1003, CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1007, 1003, CAST(N'2026-05-01T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1008, 1004, CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1009, 1004, CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1010, 1004, CAST(N'2026-05-01T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1011, 1005, CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1012, 1005, CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1013, 1005, CAST(N'2026-05-01T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1014, 1006, CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), CAST(300.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1015, 1006, CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(300.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1016, 1006, CAST(N'2026-05-01T00:00:00.0000000' AS DateTime2), CAST(300.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1017, 1007, CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), CAST(700.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1018, 1007, CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(700.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (1019, 1007, CAST(N'2026-05-01T00:00:00.0000000' AS DateTime2), CAST(700.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (2002, 1008, CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (2003, 1008, CAST(N'2026-05-01T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (2004, 1008, CAST(N'2026-05-02T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (2005, 1009, CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (2006, 1009, CAST(N'2026-05-01T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (2007, 1009, CAST(N'2026-05-02T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (2008, 1010, CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (2009, 1010, CAST(N'2026-05-01T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (2010, 1010, CAST(N'2026-05-02T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (2011, 1011, CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3002, 2008, CAST(N'2026-05-06T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3003, 2009, CAST(N'2026-05-06T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3004, 2010, CAST(N'2026-05-06T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3005, 2011, CAST(N'2026-05-06T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3006, 2012, CAST(N'2026-05-06T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3007, 2013, CAST(N'2026-05-06T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3008, 2014, CAST(N'2026-05-31T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3009, 2015, CAST(N'2026-05-31T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3010, 2016, CAST(N'2026-05-31T00:00:00.0000000' AS DateTime2), CAST(210.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3011, 2017, CAST(N'2026-05-31T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3012, 2018, CAST(N'2026-05-31T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[ReservationItemRates] ([ReservationRateID], [ReservationItemID], [Night], [NightlyRate], [RateType]) VALUES (3013, 2019, CAST(N'2026-05-31T00:00:00.0000000' AS DateTime2), CAST(210.00 AS Decimal(10, 2)), 1)
SET IDENTITY_INSERT [dbo].[ReservationItemRates] OFF
GO
SET IDENTITY_INSERT [dbo].[Reservations] ON 

INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (10, N'3474451452', CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), 4, N'ff', CAST(N'2026-04-28T11:10:24.2466667' AS DateTime2), NULL, 3, 10, NULL, 10)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (11, N'3610356774', CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), 4, N'', CAST(N'2026-04-28T11:25:53.7400000' AS DateTime2), NULL, 3, 10, NULL, 11)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (12, N'3695450030', CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), 1, N'', CAST(N'2026-04-28T11:26:36.6900000' AS DateTime2), NULL, 3, NULL, NULL, 12)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (13, N'3754583127', CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), 1, N'', CAST(N'2026-04-28T11:28:11.1066667' AS DateTime2), NULL, 3, NULL, NULL, 13)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (14, N'3652368396', CAST(N'2026-04-28T00:00:00.0000000' AS DateTime2), CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), 1, N'', CAST(N'2026-04-28T11:30:47.5166667' AS DateTime2), NULL, 3, NULL, NULL, 14)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (1010, N'3830053320', CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), CAST(N'2026-05-02T00:00:00.0000000' AS DateTime2), 4, N'', CAST(N'2026-04-29T15:08:25.7300000' AS DateTime2), NULL, 3, 10, NULL, 1002)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (1011, N'3268827903', CAST(N'2026-04-29T00:00:00.0000000' AS DateTime2), CAST(N'2026-05-02T00:00:00.0000000' AS DateTime2), 1, N'', CAST(N'2026-04-29T15:12:10.8300000' AS DateTime2), NULL, 3, NULL, 6, 1003)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (2010, N'3493185169', CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(N'2026-05-03T00:00:00.0000000' AS DateTime2), 1, N'', CAST(N'2026-04-30T17:24:13.9833333' AS DateTime2), NULL, 3, NULL, NULL, 2002)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (2011, N'3323855821', CAST(N'2026-04-30T00:00:00.0000000' AS DateTime2), CAST(N'2026-05-01T00:00:00.0000000' AS DateTime2), 1, N'', CAST(N'2026-04-30T17:26:46.7833333' AS DateTime2), NULL, 3, NULL, NULL, 2003)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (3010, N'3284189471', CAST(N'2026-05-06T00:00:00.0000000' AS DateTime2), CAST(N'2026-05-07T00:00:00.0000000' AS DateTime2), 1, N'', CAST(N'2026-05-06T09:06:34.6200000' AS DateTime2), NULL, 3, NULL, NULL, 3002)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (3011, N'3443947608', CAST(N'2026-05-06T00:00:00.0000000' AS DateTime2), CAST(N'2026-05-07T00:00:00.0000000' AS DateTime2), 1, N'', CAST(N'2026-05-06T09:25:06.3966667' AS DateTime2), NULL, 3, NULL, NULL, 3003)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (3012, N'3198931388', CAST(N'2026-05-06T00:00:00.0000000' AS DateTime2), CAST(N'2026-05-07T00:00:00.0000000' AS DateTime2), 4, N'', CAST(N'2026-05-06T10:24:59.4333333' AS DateTime2), NULL, 3, 3, NULL, 3004)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (3013, N'3945388133', CAST(N'2026-05-31T00:00:00.0000000' AS DateTime2), CAST(N'2026-06-01T00:00:00.0000000' AS DateTime2), 4, N'', CAST(N'2026-05-31T18:38:26.9633333' AS DateTime2), NULL, 10, 10, 7, 3005)
INSERT [dbo].[Reservations] ([ReservationID], [ReservationNumber], [CheckInDate], [CheckOutDate], [StatusID], [SpecialRequests], [CreatedAt], [UpdatedAt], [CreatedByUserID], [UpdatedByUserID], [GuestID], [GuestIDNoMembership]) VALUES (3014, N'3826586579', CAST(N'2026-05-31T00:00:00.0000000' AS DateTime2), CAST(N'2026-06-01T00:00:00.0000000' AS DateTime2), 4, N'Lorem 50', CAST(N'2026-05-31T18:49:43.0333333' AS DateTime2), NULL, 10, 10, 7, 3006)
SET IDENTITY_INSERT [dbo].[Reservations] OFF
GO
SET IDENTITY_INSERT [dbo].[ReservationsGuestDetails] ON 

INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (10, N'gg', N'fff', N'is@sunderland.com', N'fff', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (11, N'dqdq', N'dqdqdq', N'lig@sunderland.com', N'dqdw', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (12, N'dqdq', N'dqdqdq', N'lig2@sunderland.com', N'dqdw', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (13, N'qdq', N'dqdq', N'maaa@sutherlandl.com', N'fdq', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (14, N'dqdqd', N'dqdqdq', N'wow@sutherland.com', N'wwww', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (1002, N'dqdq', N'dqdqdq', N'sig@omar.com', N'www', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (1003, N'ahmed', N'sallem', N'ahmedsallem3@gmail.com', N'461561561561', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (2002, N'fqfq', N'fqwfqwe', N'mama@sunderland.com', N'wowow', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (2003, N'fcewfq', N'fqwfqwfq', N'7amo@omar.com', N'wwwww', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (3002, N'qdqd', N'dqdqdq', N'hesham@hesham.com', N'123413564', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (3003, N'QDQD', N'DQDQ', N'hesham@hesham.com', N'123132132', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (3004, N'dw13dqw', N'qdqdq', N'mmm@mmm.com', N'dqdqdq', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (3005, N'ahmed', N'ali', N'ahmedali@gmail.com', N'1 St George', 52)
INSERT [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership], [FirstName], [LastName], [Email], [Address], [CountryID]) VALUES (3006, N'ahmed', N'ali', N'ahmedali@gmail.com', N'1 St George', 52)
SET IDENTITY_INSERT [dbo].[ReservationsGuestDetails] OFF
GO
SET IDENTITY_INSERT [dbo].[ReservationsItems] ON 

INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (1, 10, 1, 0, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2, 11, 1, 0, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (3, 12, 1, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (4, 13, 2, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (5, 14, 2, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (6, 14, 2, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (7, 14, 2, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (1002, 1010, 1, 0, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (1003, 1010, 2, 0, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (1004, 1011, 1, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (1005, 1011, 2, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (1006, 1011, 3, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (1007, 1011, 4, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (1008, 2010, 1, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (1009, 2010, 2, 1, 3, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (1010, 2010, 1, 1, 2, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (1011, 2011, 1, 1, 1, 1)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2008, 3010, 1, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2009, 3010, 2, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2010, 3011, 1, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2011, 3011, 2, 1, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2012, 3012, 1, 0, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2013, 3012, 2, 0, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2014, 3013, 1, 0, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2015, 3013, 2, 0, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2016, 3013, 6, 0, 4, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2017, 3014, 1, 0, 1, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2018, 3014, 2, 0, 4, 0)
INSERT [dbo].[ReservationsItems] ([ReservationItemID], [ReservationID], [RoomTypeID], [IsActive], [Adults], [Children]) VALUES (2019, 3014, 6, 0, 4, 0)
SET IDENTITY_INSERT [dbo].[ReservationsItems] OFF
GO
INSERT [dbo].[ReservationsStatus] ([StatusID], [StatusName]) VALUES (4, N'Cancelled')
INSERT [dbo].[ReservationsStatus] ([StatusID], [StatusName]) VALUES (2, N'Checked-In')
INSERT [dbo].[ReservationsStatus] ([StatusID], [StatusName]) VALUES (3, N'Checked-Out')
INSERT [dbo].[ReservationsStatus] ([StatusID], [StatusName]) VALUES (1, N'Confirmed')
INSERT [dbo].[ReservationsStatus] ([StatusID], [StatusName]) VALUES (5, N'No-Show')
GO
SET IDENTITY_INSERT [dbo].[Rooms] ON 

INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (1, 101, 1, 1)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (2, 102, 1, 1)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (3, 103, 1, 2)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (4, 104, 1, 2)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (5, 105, 1, 3)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (6, 106, 1, 3)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (7, 201, 2, 1)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (8, 202, 2, 1)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (9, 203, 2, 2)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (10, 204, 2, 2)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (11, 205, 2, 3)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (12, 206, 2, 3)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (13, 301, 3, 1)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (14, 302, 3, 1)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (15, 303, 3, 4)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (16, 304, 3, 4)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (17, 305, 3, 2)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (18, 306, 3, 2)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (19, 401, 4, 4)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (20, 402, 4, 4)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (21, 403, 4, 5)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (22, 404, 4, 5)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (23, 405, 4, 2)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (24, 406, 4, 2)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (25, 501, 5, 5)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (26, 502, 5, 5)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (27, 503, 5, 6)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (28, 504, 5, 6)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (29, 505, 5, 4)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (30, 506, 5, 4)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (31, 601, 6, 6)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (32, 602, 6, 6)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (33, 603, 6, 7)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (34, 604, 6, 7)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (35, 605, 6, 5)
INSERT [dbo].[Rooms] ([RoomID], [RoomNumber], [FloorNumber], [RoomTypeID]) VALUES (36, 606, 6, 5)
SET IDENTITY_INSERT [dbo].[Rooms] OFF
GO
SET IDENTITY_INSERT [dbo].[RoomsTypes] ON 

INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (1, N'Single Room – King Bed', N'Comfortable room with one king-size bed, suitable for single travelers or couples.', 2, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (2, N'Double Room – Queen Beds', N'Spacious room with two queen-size beds, ideal for families or friends.', 4, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (3, N'Standard Twin Room', N'Room with two twin beds, perfect for business travelers or friends.', 2, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (4, N'Standard King Room', N'Room with one king-size bed, designed for couples or single travelers needing more space.', 2, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (5, N'Ocean View Room – King Bed', N'Room with one king-size bed and balcony overlooking the ocean.', 2, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (6, N'Ocean View Room – Double Queens', N'Room with two queen beds and a full ocean view.', 4, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (7, N'Garden View Room – Queen Bed', N'Cozy room with one queen bed and a peaceful garden view.', 2, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (8, N'City View Room – King Bed', N'Room with one king-size bed offering a panoramic city view.', 2, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (9, N'Junior Suite – King Bed', N'Luxury suite with one king bed, a sitting area, and upgraded amenities.', 2, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (10, N'Executive Suite – Ocean View', N'Spacious suite with one king bed, living room, and private balcony overlooking the ocean.', 3, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (11, N'Presidential Suite', N'Premium suite with multiple rooms, king-size master bedroom, dining area, and luxury furnishings.', 4, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (12, N'Family Room – Double Queens + Sofa Bed', N'Large family-friendly room with two queen beds and a sofa bed for extra guests.', 6, N'')
INSERT [dbo].[RoomsTypes] ([RoomTypeID], [RoomTypeName], [RoomDescription], [Occupancy], [ImagePath]) VALUES (13, N'Accessible Room – King Bed', N'ADA-compliant room with accessibility features and one king-size bed.', 2, N'')
SET IDENTITY_INSERT [dbo].[RoomsTypes] OFF
GO
SET IDENTITY_INSERT [dbo].[RoomTypeRates] ON 

INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (4, 2, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(120.00 AS Decimal(10, 2)), CAST(105.00 AS Decimal(10, 2)), CAST(12000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (5, 2, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), CAST(140.00 AS Decimal(10, 2)), CAST(16000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (6, 2, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(200.00 AS Decimal(10, 2)), CAST(175.00 AS Decimal(10, 2)), CAST(22000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (7, 3, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(220.00 AS Decimal(10, 2)), CAST(190.00 AS Decimal(10, 2)), CAST(22000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (8, 3, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(300.00 AS Decimal(10, 2)), CAST(260.00 AS Decimal(10, 2)), CAST(30000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (9, 3, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(380.00 AS Decimal(10, 2)), CAST(330.00 AS Decimal(10, 2)), CAST(38000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (10, 4, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(500.00 AS Decimal(10, 2)), CAST(450.00 AS Decimal(10, 2)), CAST(50000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (11, 4, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(700.00 AS Decimal(10, 2)), CAST(620.00 AS Decimal(10, 2)), CAST(70000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (12, 4, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(900.00 AS Decimal(10, 2)), CAST(800.00 AS Decimal(10, 2)), CAST(90000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1002, 5, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(150.00 AS Decimal(10, 2)), CAST(130.00 AS Decimal(10, 2)), CAST(15000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1003, 5, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), CAST(165.00 AS Decimal(10, 2)), CAST(19000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1004, 5, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(230.00 AS Decimal(10, 2)), CAST(200.00 AS Decimal(10, 2)), CAST(23000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1005, 6, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(170.00 AS Decimal(10, 2)), CAST(145.00 AS Decimal(10, 2)), CAST(17000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1006, 6, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(210.00 AS Decimal(10, 2)), CAST(185.00 AS Decimal(10, 2)), CAST(21000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1007, 6, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(250.00 AS Decimal(10, 2)), CAST(220.00 AS Decimal(10, 2)), CAST(25000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1008, 7, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(100.00 AS Decimal(10, 2)), CAST(85.00 AS Decimal(10, 2)), CAST(10000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1009, 7, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(130.00 AS Decimal(10, 2)), CAST(110.00 AS Decimal(10, 2)), CAST(13000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1010, 7, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(160.00 AS Decimal(10, 2)), CAST(140.00 AS Decimal(10, 2)), CAST(16000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1011, 8, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(120.00 AS Decimal(10, 2)), CAST(100.00 AS Decimal(10, 2)), CAST(12000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1012, 8, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(150.00 AS Decimal(10, 2)), CAST(130.00 AS Decimal(10, 2)), CAST(15000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1013, 8, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(180.00 AS Decimal(10, 2)), CAST(155.00 AS Decimal(10, 2)), CAST(18000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1014, 9, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(260.00 AS Decimal(10, 2)), CAST(230.00 AS Decimal(10, 2)), CAST(26000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1015, 9, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(320.00 AS Decimal(10, 2)), CAST(285.00 AS Decimal(10, 2)), CAST(32000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1016, 9, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(380.00 AS Decimal(10, 2)), CAST(340.00 AS Decimal(10, 2)), CAST(38000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1017, 10, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(420.00 AS Decimal(10, 2)), CAST(370.00 AS Decimal(10, 2)), CAST(42000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1018, 10, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(520.00 AS Decimal(10, 2)), CAST(460.00 AS Decimal(10, 2)), CAST(52000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1019, 10, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(620.00 AS Decimal(10, 2)), CAST(550.00 AS Decimal(10, 2)), CAST(62000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1020, 11, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(900.00 AS Decimal(10, 2)), CAST(800.00 AS Decimal(10, 2)), CAST(90000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1021, 11, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(1100.00 AS Decimal(10, 2)), CAST(980.00 AS Decimal(10, 2)), CAST(110000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1022, 11, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(1300.00 AS Decimal(10, 2)), CAST(1150.00 AS Decimal(10, 2)), CAST(130000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1023, 12, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(200.00 AS Decimal(10, 2)), CAST(175.00 AS Decimal(10, 2)), CAST(20000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1024, 12, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(250.00 AS Decimal(10, 2)), CAST(220.00 AS Decimal(10, 2)), CAST(25000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1025, 12, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(300.00 AS Decimal(10, 2)), CAST(265.00 AS Decimal(10, 2)), CAST(30000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1026, 13, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(110.00 AS Decimal(10, 2)), CAST(95.00 AS Decimal(10, 2)), CAST(11000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1027, 13, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(140.00 AS Decimal(10, 2)), CAST(120.00 AS Decimal(10, 2)), CAST(14000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1028, 13, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(170.00 AS Decimal(10, 2)), CAST(145.00 AS Decimal(10, 2)), CAST(17000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1029, 1, CAST(N'2026-01-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-03-31T00:00:00.0000000' AS DateTime2), CAST(150.00 AS Decimal(10, 2)), CAST(130.00 AS Decimal(10, 2)), CAST(15000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1030, 1, CAST(N'2026-04-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-09-30T00:00:00.0000000' AS DateTime2), CAST(190.00 AS Decimal(10, 2)), CAST(165.00 AS Decimal(10, 2)), CAST(19000.00 AS Decimal(10, 2)))
INSERT [dbo].[RoomTypeRates] ([RateID], [RoomTypeID], [StartDate], [EndDate], [BestAvailableRate], [MembershipRate], [PointsRate]) VALUES (1031, 1, CAST(N'2026-10-01T00:00:00.0000000' AS DateTime2), CAST(N'2026-12-31T00:00:00.0000000' AS DateTime2), CAST(230.00 AS Decimal(10, 2)), CAST(200.00 AS Decimal(10, 2)), CAST(23000.00 AS Decimal(10, 2)))
SET IDENTITY_INSERT [dbo].[RoomTypeRates] OFF
GO
SET IDENTITY_INSERT [dbo].[Tiers] ON 

INSERT [dbo].[Tiers] ([TierID], [TierName], [RequiredNights]) VALUES (1, N'White', 0)
INSERT [dbo].[Tiers] ([TierID], [TierName], [RequiredNights]) VALUES (2, N'Silver', 10)
INSERT [dbo].[Tiers] ([TierID], [TierName], [RequiredNights]) VALUES (3, N'Gold', 20)
INSERT [dbo].[Tiers] ([TierID], [TierName], [RequiredNights]) VALUES (4, N'Titanium', 30)
INSERT [dbo].[Tiers] ([TierID], [TierName], [RequiredNights]) VALUES (5, N'Platinum', 50)
SET IDENTITY_INSERT [dbo].[Tiers] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 

INSERT [dbo].[Users] ([UserID], [Permission], [PersonID], [IsActive], [UserName], [Password]) VALUES (2, -1, 3, 1, N'System', N'c80444fa0e57e8f3414471bb92fe800373343fde9bddc510a1f7df38baf62720')
INSERT [dbo].[Users] ([UserID], [Permission], [PersonID], [IsActive], [UserName], [Password]) VALUES (3, -1, 6, 1, N'Admin', N'e86f78a8a3caf0b60d8e74e5942aa6d86dc150cd3c03338aef25b7d2d7e3acc7')
INSERT [dbo].[Users] ([UserID], [Permission], [PersonID], [IsActive], [UserName], [Password]) VALUES (6, -1, 9, 1, N'omar123', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92')
INSERT [dbo].[Users] ([UserID], [Permission], [PersonID], [IsActive], [UserName], [Password]) VALUES (9, -1, 12, 1, N'asallem99', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92')
INSERT [dbo].[Users] ([UserID], [Permission], [PersonID], [IsActive], [UserName], [Password]) VALUES (10, -1, 13, 1, N'Omar99', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92')
INSERT [dbo].[Users] ([UserID], [Permission], [PersonID], [IsActive], [UserName], [Password]) VALUES (1010, 3, 2014, 1, N'ahmed1', N'03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4')
INSERT [dbo].[Users] ([UserID], [Permission], [PersonID], [IsActive], [UserName], [Password]) VALUES (2011, 3, 3015, 1, N'ahmedmahmoud999', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92')
INSERT [dbo].[Users] ([UserID], [Permission], [PersonID], [IsActive], [UserName], [Password]) VALUES (2012, -1, 3016, 1, N'ahmedali123', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92')
INSERT [dbo].[Users] ([UserID], [Permission], [PersonID], [IsActive], [UserName], [Password]) VALUES (2013, 3, 3017, 0, N'ahmedmahmoud789', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92')
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Countrie__E056F2018466E99C]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[Countries] ADD UNIQUE NONCLUSTERED 
(
	[CountryName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__Guests__AA2FFB84AC0E3B23]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[Guests] ADD  CONSTRAINT [UQ__Guests__AA2FFB84AC0E3B23] UNIQUE NONCLUSTERED 
(
	[PersonID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Guests__E32C2B336B0483E9]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[Guests] ADD  CONSTRAINT [UQ__Guests__E32C2B336B0483E9] UNIQUE NONCLUSTERED 
(
	[LoyaltyNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Persons__A9D105340EA23465]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[Persons] ADD  CONSTRAINT [UQ__Persons__A9D105340EA23465] UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__PhoneNum__22704F673387A3FB]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[PhoneNumbers] ADD  CONSTRAINT [UQ__PhoneNum__22704F673387A3FB] UNIQUE NONCLUSTERED 
(
	[PersonID] ASC,
	[PhoneNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_PhoneNumbers_Person_Number]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[PhoneNumbers] ADD  CONSTRAINT [UQ_PhoneNumbers_Person_Number] UNIQUE NONCLUSTERED 
(
	[PersonID] ASC,
	[PhoneNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_PhoneNumbers_OnePreferred]    Script Date: 11/30/2026 9:22:36 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_PhoneNumbers_OnePreferred] ON [dbo].[PhoneNumbers]
(
	[PersonID] ASC
)
WHERE ([IsPreferred]=(1))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_ReservationItemRates_UniqueNight]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[ReservationItemRates] ADD  CONSTRAINT [UQ_ReservationItemRates_UniqueNight] UNIQUE NONCLUSTERED 
(
	[ReservationItemID] ASC,
	[Night] ASC,
	[RateType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Reservat__FAA69AEB6DF5E980]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[Reservations] ADD  CONSTRAINT [UQ__Reservat__FAA69AEB6DF5E980] UNIQUE NONCLUSTERED 
(
	[ReservationNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Reservat__05E7698AD8B5371B]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[ReservationsStatus] ADD UNIQUE NONCLUSTERED 
(
	[StatusName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_RoomAssignments_Reservation]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[RoomAssignments] ADD  CONSTRAINT [UQ_RoomAssignments_Reservation] UNIQUE NONCLUSTERED 
(
	[ReservationItemID] ASC,
	[RoomID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__Rooms__AE10E07AB1FB3D83]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[Rooms] ADD UNIQUE NONCLUSTERED 
(
	[RoomNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__RoomType__4A6B3769F3410CC7]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[RoomsTypes] ADD UNIQUE NONCLUSTERED 
(
	[RoomTypeName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__Tiers__D4D720A3490621A3]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[Tiers] ADD UNIQUE NONCLUSTERED 
(
	[RequiredNights] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Tiers__DB82ACA1CEC260C8]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[Tiers] ADD UNIQUE NONCLUSTERED 
(
	[TierName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__Users__AA2FFB841DFD440E]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[Users] ADD UNIQUE NONCLUSTERED 
(
	[PersonID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Users__C9F284567C792DAF]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[Users] ADD UNIQUE NONCLUSTERED 
(
	[UserName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Users_UserName]    Script Date: 11/30/2026 9:22:36 AM ******/
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [UQ_Users_UserName] UNIQUE NONCLUSTERED 
(
	[UserName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [idx_UserName]    Script Date: 11/30/2026 9:22:36 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [idx_UserName] ON [dbo].[Users]
(
	[UserName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Guests] ADD  CONSTRAINT [DF__Guests__Enrollme__6754599E]  DEFAULT (sysdatetime()) FOR [EnrollmentDate]
GO
ALTER TABLE [dbo].[Guests] ADD  CONSTRAINT [DF__Guests__TotalPoi__68487DD7]  DEFAULT ((0)) FOR [TotalPoints]
GO
ALTER TABLE [dbo].[MembershipsDetails] ADD  CONSTRAINT [DF__Membership__Year__5EBF139D]  DEFAULT (datepart(year,getdate())) FOR [Year]
GO
ALTER TABLE [dbo].[MembershipsDetails] ADD  CONSTRAINT [DF__Membershi__Numbe__5FB337D6]  DEFAULT ((0)) FOR [NumberOfNights]
GO
ALTER TABLE [dbo].[MoneyTransactions] ADD  DEFAULT (newid()) FOR [TransactionReference]
GO
ALTER TABLE [dbo].[Reservations] ADD  CONSTRAINT [DF__Reservati__Statu__71D1E811]  DEFAULT ((1)) FOR [StatusID]
GO
ALTER TABLE [dbo].[Reservations] ADD  CONSTRAINT [DF__Reservati__Creat__72C60C4A]  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[ReservationsTransactions] ADD  DEFAULT (sysdatetime()) FOR [TransactionDate]
GO
ALTER TABLE [dbo].[RoomAssignments] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[RoomAssignments] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[RoomsTypes] ADD  DEFAULT ((1)) FOR [Occupancy]
GO
ALTER TABLE [dbo].[SavedCreditCards] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[CountriesCodes]  WITH CHECK ADD FOREIGN KEY([CountryID])
REFERENCES [dbo].[Countries] ([CountryID])
GO
ALTER TABLE [dbo].[Guests]  WITH CHECK ADD  CONSTRAINT [FK__Guests__PersonID__656C112C] FOREIGN KEY([PersonID])
REFERENCES [dbo].[Persons] ([PersonID])
GO
ALTER TABLE [dbo].[Guests] CHECK CONSTRAINT [FK__Guests__PersonID__656C112C]
GO
ALTER TABLE [dbo].[MembershipsDetails]  WITH CHECK ADD  CONSTRAINT [FK__Membershi__Guest__23F3538A] FOREIGN KEY([GuestID])
REFERENCES [dbo].[Guests] ([GuestID])
GO
ALTER TABLE [dbo].[MembershipsDetails] CHECK CONSTRAINT [FK__Membershi__Guest__23F3538A]
GO
ALTER TABLE [dbo].[MembershipsDetails]  WITH CHECK ADD  CONSTRAINT [FK__Membershi__TierI__60A75C0F] FOREIGN KEY([TierID])
REFERENCES [dbo].[Tiers] ([TierID])
GO
ALTER TABLE [dbo].[MembershipsDetails] CHECK CONSTRAINT [FK__Membershi__TierI__60A75C0F]
GO
ALTER TABLE [dbo].[MoneyTransactions]  WITH CHECK ADD FOREIGN KEY([TransactionID])
REFERENCES [dbo].[ReservationsTransactions] ([TransactionID])
GO
ALTER TABLE [dbo].[Persons]  WITH CHECK ADD  CONSTRAINT [FK__Persons__Country__3F466844] FOREIGN KEY([CountryID])
REFERENCES [dbo].[Countries] ([CountryID])
GO
ALTER TABLE [dbo].[Persons] CHECK CONSTRAINT [FK__Persons__Country__3F466844]
GO
ALTER TABLE [dbo].[Persons]  WITH CHECK ADD  CONSTRAINT [FK_Persons_CreatedByUser] FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Persons] CHECK CONSTRAINT [FK_Persons_CreatedByUser]
GO
ALTER TABLE [dbo].[Persons]  WITH CHECK ADD  CONSTRAINT [FK_Persons_UpdatedByUser] FOREIGN KEY([UpdatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Persons] CHECK CONSTRAINT [FK_Persons_UpdatedByUser]
GO
ALTER TABLE [dbo].[PhoneNumbers]  WITH CHECK ADD  CONSTRAINT [FK__PhoneNumb__Count__59063A47] FOREIGN KEY([CountryCodeID])
REFERENCES [dbo].[CountriesCodes] ([CountryCodeID])
GO
ALTER TABLE [dbo].[PhoneNumbers] CHECK CONSTRAINT [FK__PhoneNumb__Count__59063A47]
GO
ALTER TABLE [dbo].[PhoneNumbers]  WITH CHECK ADD  CONSTRAINT [FK_PhoneNumbers_Persons] FOREIGN KEY([PersonID])
REFERENCES [dbo].[Persons] ([PersonID])
GO
ALTER TABLE [dbo].[PhoneNumbers] CHECK CONSTRAINT [FK_PhoneNumbers_Persons]
GO
ALTER TABLE [dbo].[PointsTransactions]  WITH CHECK ADD FOREIGN KEY([TransactionID])
REFERENCES [dbo].[ReservationsTransactions] ([TransactionID])
GO
ALTER TABLE [dbo].[ReservationItemRates]  WITH CHECK ADD  CONSTRAINT [FK_ReservationItemRates_ReservationItems] FOREIGN KEY([ReservationItemID])
REFERENCES [dbo].[ReservationsItems] ([ReservationItemID])
GO
ALTER TABLE [dbo].[ReservationItemRates] CHECK CONSTRAINT [FK_ReservationItemRates_ReservationItems]
GO
ALTER TABLE [dbo].[Reservations]  WITH CHECK ADD  CONSTRAINT [FK__Reservati__Creat__73BA3083] FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Reservations] CHECK CONSTRAINT [FK__Reservati__Creat__73BA3083]
GO
ALTER TABLE [dbo].[Reservations]  WITH CHECK ADD  CONSTRAINT [FK__Reservati__Guest__75A278F5] FOREIGN KEY([GuestID])
REFERENCES [dbo].[Guests] ([GuestID])
GO
ALTER TABLE [dbo].[Reservations] CHECK CONSTRAINT [FK__Reservati__Guest__75A278F5]
GO
ALTER TABLE [dbo].[Reservations]  WITH CHECK ADD  CONSTRAINT [FK__Reservati__Statu__70DDC3D8] FOREIGN KEY([StatusID])
REFERENCES [dbo].[ReservationsStatus] ([StatusID])
GO
ALTER TABLE [dbo].[Reservations] CHECK CONSTRAINT [FK__Reservati__Statu__70DDC3D8]
GO
ALTER TABLE [dbo].[Reservations]  WITH CHECK ADD  CONSTRAINT [FK__Reservati__Updat__74AE54BC] FOREIGN KEY([UpdatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Reservations] CHECK CONSTRAINT [FK__Reservati__Updat__74AE54BC]
GO
ALTER TABLE [dbo].[Reservations]  WITH CHECK ADD  CONSTRAINT [FK_Reservations_GuestIDNoMembership] FOREIGN KEY([GuestIDNoMembership])
REFERENCES [dbo].[ReservationsGuestDetails] ([GuestIDNoMembership])
GO
ALTER TABLE [dbo].[Reservations] CHECK CONSTRAINT [FK_Reservations_GuestIDNoMembership]
GO
ALTER TABLE [dbo].[ReservationsGuestDetails]  WITH CHECK ADD  CONSTRAINT [FK__Reservati__Count__3C34F16F] FOREIGN KEY([CountryID])
REFERENCES [dbo].[Countries] ([CountryID])
GO
ALTER TABLE [dbo].[ReservationsGuestDetails] CHECK CONSTRAINT [FK__Reservati__Count__3C34F16F]
GO
ALTER TABLE [dbo].[ReservationsItems]  WITH CHECK ADD  CONSTRAINT [FK__Reservati__Reser__0E6E26BF] FOREIGN KEY([ReservationID])
REFERENCES [dbo].[Reservations] ([ReservationID])
GO
ALTER TABLE [dbo].[ReservationsItems] CHECK CONSTRAINT [FK__Reservati__Reser__0E6E26BF]
GO
ALTER TABLE [dbo].[ReservationsItems]  WITH CHECK ADD  CONSTRAINT [FK__Reservati__RoomT__0F624AF8] FOREIGN KEY([RoomTypeID])
REFERENCES [dbo].[RoomsTypes] ([RoomTypeID])
GO
ALTER TABLE [dbo].[ReservationsItems] CHECK CONSTRAINT [FK__Reservati__RoomT__0F624AF8]
GO
ALTER TABLE [dbo].[ReservationsTransactions]  WITH CHECK ADD FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[ReservationsTransactions]  WITH CHECK ADD  CONSTRAINT [FK__Reservati__Reser__02084FDA] FOREIGN KEY([ReservationID])
REFERENCES [dbo].[Reservations] ([ReservationID])
GO
ALTER TABLE [dbo].[ReservationsTransactions] CHECK CONSTRAINT [FK__Reservati__Reser__02084FDA]
GO
ALTER TABLE [dbo].[RoomAssignments]  WITH CHECK ADD FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[RoomAssignments]  WITH CHECK ADD  CONSTRAINT [FK__RoomAssig__Reser__1CBC4616] FOREIGN KEY([ReservationItemID])
REFERENCES [dbo].[ReservationsItems] ([ReservationItemID])
GO
ALTER TABLE [dbo].[RoomAssignments] CHECK CONSTRAINT [FK__RoomAssig__Reser__1CBC4616]
GO
ALTER TABLE [dbo].[RoomAssignments]  WITH CHECK ADD FOREIGN KEY([RoomID])
REFERENCES [dbo].[Rooms] ([RoomID])
GO
ALTER TABLE [dbo].[RoomAssignments]  WITH CHECK ADD FOREIGN KEY([UpdatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Rooms]  WITH CHECK ADD FOREIGN KEY([RoomTypeID])
REFERENCES [dbo].[RoomsTypes] ([RoomTypeID])
GO
ALTER TABLE [dbo].[RoomTypeRates]  WITH CHECK ADD  CONSTRAINT [FK_RoomTypeRates_RoomTypes] FOREIGN KEY([RoomTypeID])
REFERENCES [dbo].[RoomsTypes] ([RoomTypeID])
GO
ALTER TABLE [dbo].[RoomTypeRates] CHECK CONSTRAINT [FK_RoomTypeRates_RoomTypes]
GO
ALTER TABLE [dbo].[SavedCreditCards]  WITH CHECK ADD FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[SavedCreditCards]  WITH CHECK ADD  CONSTRAINT [FK__SavedCred__Guest__160F4887] FOREIGN KEY([GuestID])
REFERENCES [dbo].[Guests] ([GuestID])
GO
ALTER TABLE [dbo].[SavedCreditCards] CHECK CONSTRAINT [FK__SavedCred__Guest__160F4887]
GO
ALTER TABLE [dbo].[SavedCreditCards]  WITH CHECK ADD FOREIGN KEY([UpdatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_Persons] FOREIGN KEY([PersonID])
REFERENCES [dbo].[Persons] ([PersonID])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_Persons]
GO
ALTER TABLE [dbo].[Guests]  WITH CHECK ADD  CONSTRAINT [CK_Guests_LoyaltyNumber] CHECK  (([LoyaltyNumber] like '[2][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'))
GO
ALTER TABLE [dbo].[Guests] CHECK CONSTRAINT [CK_Guests_LoyaltyNumber]
GO
ALTER TABLE [dbo].[Persons]  WITH CHECK ADD  CONSTRAINT [ck_Email_Format] CHECK  (([Email] like '%_@_%._%'))
GO
ALTER TABLE [dbo].[Persons] CHECK CONSTRAINT [ck_Email_Format]
GO
ALTER TABLE [dbo].[PhoneNumbers]  WITH CHECK ADD  CONSTRAINT [CK_PhoneNumbers_PhoneNumber] CHECK  ((NOT [PhoneNumber] like '%[^0-9]%'))
GO
ALTER TABLE [dbo].[PhoneNumbers] CHECK CONSTRAINT [CK_PhoneNumbers_PhoneNumber]
GO
ALTER TABLE [dbo].[PointsTransactions]  WITH CHECK ADD  CONSTRAINT [CK_PointsTransactions_Change] CHECK  (([TotalPointsBefore]<>[TotalPointsAfter]))
GO
ALTER TABLE [dbo].[PointsTransactions] CHECK CONSTRAINT [CK_PointsTransactions_Change]
GO
ALTER TABLE [dbo].[ReservationItemRates]  WITH CHECK ADD  CONSTRAINT [CK_ReservationItemRates_RateType] CHECK  (([RateType]=(2) OR [RateType]=(1)))
GO
ALTER TABLE [dbo].[ReservationItemRates] CHECK CONSTRAINT [CK_ReservationItemRates_RateType]
GO
ALTER TABLE [dbo].[Reservations]  WITH CHECK ADD  CONSTRAINT [CK__Reservati__Reser__6FE99F9F] CHECK  ((len([ReservationNumber])=(10)))
GO
ALTER TABLE [dbo].[Reservations] CHECK CONSTRAINT [CK__Reservati__Reser__6FE99F9F]
GO
ALTER TABLE [dbo].[Reservations]  WITH CHECK ADD  CONSTRAINT [CK_Reservations_CheckDates] CHECK  (([CheckOutDate]>[CheckInDate]))
GO
ALTER TABLE [dbo].[Reservations] CHECK CONSTRAINT [CK_Reservations_CheckDates]
GO
ALTER TABLE [dbo].[Reservations]  WITH CHECK ADD  CONSTRAINT [CK_Reservations_ReservationNumber_Format] CHECK  (([ReservationNumber] like '3[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'))
GO
ALTER TABLE [dbo].[Reservations] CHECK CONSTRAINT [CK_Reservations_ReservationNumber_Format]
GO
ALTER TABLE [dbo].[RoomTypeRates]  WITH CHECK ADD  CONSTRAINT [CK_RoomTypeRates_DateRange] CHECK  (([EndDate]>[StartDate]))
GO
ALTER TABLE [dbo].[RoomTypeRates] CHECK CONSTRAINT [CK_RoomTypeRates_DateRange]
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewGuest]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_AddNewGuest]
	@LoyaltyNumber nvarchar(10),
	@EnrollmentDate datetime2(7),
	@TotalPoints int,
	@Year smallint,
	@NumberOfNights smallint,
	@TierID smallint,
	@FirstName nvarchar(100),
	@LastName nvarchar(100),
	@Email nvarchar(300),
	@Address nvarchar(500),
	@CountryID smallint,
	@CreatedByUserID int,
	@CreatedAt datetime2(7),
	@PersonID int output,
	@GuestID int output,
	@MembershipID int output
As
Begin
	Begin Try

		Begin Transaction
			Exec SP_AddNewPerson
			  @FirstName = @FirstName,
			  @LastName = @LastName,
			  @Email = @Email,
			  @Address = @Address,
			  @CountryID = @CountryID,
			  @CreatedByUserID = @CreatedByUserID,
			  @CreatedAt = @CreatedAt,
			  @PersonID = @PersonID OUTPUT;

		Insert Into	Guests (LoyaltyNumber, EnrollmentDate, TotalPoints, PersonID)
		Values (@LoyaltyNumber, @EnrollmentDate, @TotalPoints, @PersonID);

		Set @GuestID = SCOPE_IDENTITY();

		Insert Into MembershipsDetails (Year, NumberOfNights, TierID, GuestID)
		Values (@Year, @NumberOfNights, @TierID, @GuestID)

		Set @MembershipID = SCOPE_IDENTITY();

		Commit;
	End Try

	Begin Catch

		IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION;

	End Catch



End
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewPerson]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_AddNewPerson]
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Email NVARCHAR(300),
    @Address NVARCHAR(500),
    @CountryID SMALLINT,
    @CreatedByUserID INT,
    @CreatedAt DATETIME2(7),
    @PersonID INT OUTPUT
AS
BEGIN
    INSERT INTO Persons (FirstName, LastName, Email, Address, CountryID, CreatedByUserID, CreatedAt)
    VALUES (@FirstName, @LastName, @Email, @Address, @CountryID, @CreatedByUserID, @CreatedAt);

    SET @PersonID = SCOPE_IDENTITY();
END

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewReservation]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_AddNewReservation]
	@ReservationNumber nvarchar(11),
	@CheckInDate datetime2(7),
	@CheckOutDate datetime2(7),
	@StatusID tinyint,
	@SpecialRequests nvarchar(250),
	@CreatedAt datetime2(7),
	@CreatedByUserID int,

	@GuestID int = null, --if there's no membership, we insert null, and send null from the app.

	@FirstName nvarchar(100),
	@LastName nvarchar(100),
	@Email nvarchar(500),
	@Address nvarchar(1000),
	@CountryID smallint,

	@ReservationItemRateType ReservationItemRateType READONLY,
	@ReservationItemType ReservationItemType READONLY,

	@GuestIDNoMembership int output,
	@ReservationID int output

As
Begin
	Begin Try
		
		Begin Transaction

			Insert Into ReservationsGuestDetails (FirstName, LastName, Email, Address, CountryID)
			Values (@FirstName, @LastName, @Email, @Address, @CountryID);

			Set @GuestIDNoMembership = SCOPE_IDENTITY();

			Insert Into Reservations (ReservationNumber, CheckInDate, CheckOutDate, StatusID, SpecialRequests, CreatedAt, CreatedByUserID,
			GuestID, GuestIDNoMembership)
			Values (@ReservationNumber, @CheckInDate, @CheckOutDate, @StatusID, @SpecialRequests, @CreatedAt, @CreatedByUserID,
			 @GuestID, @GuestIDNoMembership)

			Set @ReservationID = SCOPE_IDENTITY();

			        -- Capture Identity IDs
			--------------------------------------------------
			DECLARE @InsertedItems TABLE
			(
			    ItemKey INT,
			    ReservationItemID INT
			);

			MERGE ReservationsItems AS target
			USING @ReservationItemType AS src
			ON 1 = 0
			WHEN NOT MATCHED THEN
			    INSERT
			    (
			        ReservationID,
			        RoomTypeID,
			        IsActive,
					Adults,
					Children
			    )
			    VALUES
			    (
			        @ReservationID,
			        src.RoomTypeID,
			        src.IsActive,
					src.Adults,
					src.Children
			    )
			OUTPUT
			    src.ItemKey,
			    INSERTED.ReservationItemID
			INTO @InsertedItems
			(
			    ItemKey,
			    ReservationItemID
			);

			INSERT INTO ReservationItemRates
			(
				ReservationItemID,
				Night,
				NightlyRate,
				RateType
			)
			SELECT
				map.ReservationItemID,
				r.Night,
				r.NightlyRate,
				r.RateType
			FROM @ReservationItemRateType r
			INNER JOIN @InsertedItems map
            ON r.ItemKey = map.ItemKey;


		Commit Transaction;

	End Try
	Begin Catch

			IF @@TRANCOUNT > 0
				ROLLBACK TRANSACTION;

			THROW;
	End Catch
End
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewUser]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_AddNewUser]
	@UserName nvarchar(70),
	@Password nvarchar(500),
	@IsActive bit,
	@Permission smallint,
	@FirstName nvarchar(100),
	@LastName nvarchar(100),
	@Email nvarchar(300),
	@Address nvarchar(500),
	@CountryID smallint,
	@CreatedByUserID int,
	@CreatedAt datetime2(7),
	@PersonID int output,
	@UserID int output
As
Begin
	Begin Try

		Begin Transaction
			Exec SP_AddNewPerson
			  @FirstName = @FirstName,
			  @LastName = @LastName,
			  @Email = @Email,
			  @Address = @Address,
			  @CountryID = @CountryID,
			  @CreatedByUserID = @CreatedByUserID,
			  @CreatedAt = @CreatedAt,
			  @PersonID = @PersonID OUTPUT;

			Insert Into	Users (UserName, [Password], IsActive, Permission, PersonID)
			Values (@UserName, @Password, @IsActive, @Permission, @PersonID);

			Set @UserID = SCOPE_IDENTITY();

		Commit;
	End Try
	Begin Catch

		IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION;

	End Catch

End
GO
/****** Object:  StoredProcedure [dbo].[SP_AddPhoneNumberByPersonID]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_AddPhoneNumberByPersonID]
	@PhoneNumber nvarchar(30),
	@CountryCodeID smallint,
	@IsPreferred bit,
	@PersonID int,
	@PhoneID int output
As
Begin
	IF @IsPreferred = 1
	BEGIN
    UPDATE PhoneNumbers
    SET IsPreferred = 0
    WHERE PersonID = @PersonID;
	END
	Insert Into PhoneNumbers (PhoneNumber, CountryCodeID, PersonID, IsPreferred)
	Values (@PhoneNumber, @CountryCodeID, @PersonID, @IsPreferred)

	SET @PhoneID = SCOPE_IDENTITY();
End
GO
/****** Object:  StoredProcedure [dbo].[SP_CancelReservationByReservationID]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_CancelReservationByReservationID]
	@ReservationID int,
	@UserID int,
	@IsCancelled BIT output
AS
Begin
	SET NOCOUNT ON;
	SET @IsCancelled = 0;
	Begin Try
	Begin Transaction

		Update ReservationsItems
		Set	IsActive = 0
		Where ReservationID = @ReservationID
		
		IF @@ROWCOUNT = 0
		BEGIN
		    ROLLBACK;
		    RETURN;
		END

		Update Reservations
		Set StatusID = (Select StatusID From ReservationsStatus Where StatusName = 'Cancelled'),
		UpdatedByUserID = @UserID
		Where ReservationID = @ReservationID
		IF @@ROWCOUNT = 0
		BEGIN
		    ROLLBACK;
		    RETURN;
		END
		Commit;
		SET @IsCancelled = 1;
	End Try
	
	Begin Catch
		IF @@TRANCOUNT > 0 
			ROLLBACK TRANSACTION;

		THROW;
	End Catch


End
GO
/****** Object:  StoredProcedure [dbo].[SP_CheckEmailExistForPersonOrGenerally]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_CheckEmailExistForPersonOrGenerally]
	@EmailAddress nvarchar(300),
	@PersonID int
As
Begin
	Select 
		1
	From
		Persons
	Where
		Email = @EmailAddress
		And
		PersonID <> @PersonID
End

GO
/****** Object:  StoredProcedure [dbo].[SP_CheckLoyaltyNumberExistInGuests]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_CheckLoyaltyNumberExistInGuests]
	@LoyaltyNumber nvarchar(10)
As
Begin
	Select 
		1
	From
		Guests
	Where
		LoyaltyNumber = @LoyaltyNumber
End
GO
/****** Object:  StoredProcedure [dbo].[SP_CheckReservationExistInReservations]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_CheckReservationExistInReservations]
	@ReservationNumber nvarchar(11)
As
Begin
	Select 
		1
	From
		Reservations
	Where
		ReservationNumber = @ReservationNumber
End
GO
/****** Object:  StoredProcedure [dbo].[SP_CheckUserNameExistForUserOrGenerally]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_CheckUserNameExistForUserOrGenerally]
	@UserName nvarchar(70),
	@UserID int
As
Begin
	Select 
		1
	From
		Users
	Where
		UserName = @UserName
		And
		UserID <> @UserID
End
GO
/****** Object:  StoredProcedure [dbo].[SP_DeactivateUserByUserID]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_DeactivateUserByUserID]
	@UserID int
As
Begin
	IF dbo.CheckIfSystemUser(@UserID) = 1
	Begin
		RAISERROR ('Access denied: System cannot be deactivated.', 16, 1);
        RETURN;
	End

	IF dbo.CheckIfAdminUser(@UserID) = 1
	Begin
		RAISERROR ('Access denied: Admin cannot be deactivated.', 16, 1);
        RETURN;
	End

	Update Users Set IsActive = 0 Where UserID = @UserID
End
GO
/****** Object:  StoredProcedure [dbo].[SP_DeletePersonByPersonID]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_DeletePersonByPersonID] 
	@PersonID int 
As 
Begin 
	Exec SP_DeletePhoneNumbersByPersonID 
		@PersonID = @PersonID 

	Delete From Persons Where PersonID = @PersonID 
End
GO
/****** Object:  StoredProcedure [dbo].[SP_DeletePhoneNumbersByPersonID]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_DeletePhoneNumbersByPersonID] 
	@PersonID int 
As 
Begin 
	Delete From PhoneNumbers Where PersonID = @PersonID 
End
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteUserByUserID]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_DeleteUserByUserID]
	@UserID int,
	@IsDeleted BIT output
As
Begin

    SET NOCOUNT ON;
	SET @IsDeleted = 0;

	IF dbo.CheckIfSystemUser(@UserID) = 1
    BEGIN
        RAISERROR ('Access denied: System cannot be deleted.', 16, 1);
        RETURN;
    END

	IF dbo.CheckIfAdminUser(@UserID) = 1
	Begin
		RAISERROR ('Access denied: Admin cannot be deleted.', 16, 1);
        RETURN;
	End

	Begin Try
		Begin Transaction

		DECLARE @PersonID int 
		Select @PersonID = PersonID From Users where UserID = @UserID

		Delete From Users Where UserID = @UserID

		Exec SP_DeletePersonByPersonID 
			@PersonID = @PersonID
		



		Commit;
		SET @IsDeleted = 1;
	End Try
	
	Begin Catch
		IF @@TRANCOUNT > 0 
			ROLLBACK TRANSACTION;

		THROW;
	End Catch
End
GO
/****** Object:  StoredProcedure [dbo].[SP_FindGuestByEmail]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindGuestByEmail]
    @Email NVARCHAR(300)
AS
BEGIN

    -- =========================
    -- Guest + Current Membership
    -- =========================
    SELECT
        G.GuestID,
        G.LoyaltyNumber,
        G.EnrollmentDate,
        G.TotalPoints,

        M.MembershipID,
        M.Year,
        M.NumberOfNights,

        T.TierID,
        T.TierName,
        T.RequiredNights,

        P.PersonID,
        P.FirstName,
        P.LastName,
        P.Email,
        P.Address,
        P.CountryID,
        P.CreatedByUserID,
        P.UpdatedByUserID,
        P.CreatedAt,
        P.UpdatedAt,

        C.CountryName
    FROM
        Guests G
        INNER JOIN Persons P
            ON G.PersonID = P.PersonID
        INNER JOIN Countries C
            ON C.CountryID = P.CountryID
        INNER JOIN MembershipsDetails M
            ON G.GuestID = M.GuestID
            AND M.Year = YEAR(GETDATE())
        INNER JOIN Tiers T
            ON M.TierID = T.TierID
    WHERE
        P.Email = @Email;

    -- =========================
    -- Phone Numbers
    -- =========================
    DECLARE @PersonID INT;

	SELECT
		@PersonID = P.PersonID
	FROM
		Persons P
	WHERE
		P.Email = @Email;

	EXEC SP_FindPhoneNumbersByPersonID 
		@PersonID;
END

GO
/****** Object:  StoredProcedure [dbo].[SP_FindGuestByGuestID]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_FindGuestByGuestID]
	@GuestID int
As
Begin
SELECT
        G.GuestID,
        G.LoyaltyNumber,
        G.EnrollmentDate,
        G.TotalPoints,

        M.MembershipID,
        M.Year,
        M.NumberOfNights,

        T.TierID,
        T.TierName,
        T.RequiredNights,

        P.PersonID,
        P.FirstName,
        P.LastName,
        P.Email,
        P.Address,
        P.CountryID,
        P.CreatedByUserID,
        P.UpdatedByUserID,
        P.CreatedAt,
        P.UpdatedAt,

        C.CountryName
    FROM
        Guests G
        INNER JOIN Persons P
            ON G.PersonID = P.PersonID
        INNER JOIN Countries C
            ON C.CountryID = P.CountryID
        INNER JOIN MembershipsDetails M
            ON G.GuestID = M.GuestID
            AND M.Year = YEAR(GETDATE())
        INNER JOIN Tiers T
            ON M.TierID = T.TierID
    WHERE
        G.GuestID = @GuestID;

    -- =========================
    -- Phone Numbers
    -- =========================
    DECLARE @PersonID INT;

    SELECT
        @PersonID = G.PersonID
    FROM
        Guests G
    WHERE
        G.GuestID = @GuestID;

	EXEC SP_FindPhoneNumbersByPersonID 
		@PersonID;








End
GO
/****** Object:  StoredProcedure [dbo].[SP_FindGuestByLoyaltyNumber]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindGuestByLoyaltyNumber]
    @LoyaltyNumber NVARCHAR(10)
AS
BEGIN

    -- =========================
    -- Guest + Current Membership
    -- =========================
    SELECT
        G.GuestID,
        G.LoyaltyNumber,
        G.EnrollmentDate,
        G.TotalPoints,

        M.MembershipID,
        M.Year,
        M.NumberOfNights,

        T.TierID,
        T.TierName,
        T.RequiredNights,

        P.PersonID,
        P.FirstName,
        P.LastName,
        P.Email,
        P.Address,
        P.CountryID,
        P.CreatedByUserID,
        P.UpdatedByUserID,
        P.CreatedAt,
        P.UpdatedAt,

        C.CountryName
    FROM
        Guests G
        INNER JOIN Persons P
            ON G.PersonID = P.PersonID
        INNER JOIN Countries C
            ON C.CountryID = P.CountryID
        INNER JOIN MembershipsDetails M
            ON G.GuestID = M.GuestID
            AND M.Year = YEAR(GETDATE())
        INNER JOIN Tiers T
            ON M.TierID = T.TierID
    WHERE
        G.LoyaltyNumber = @LoyaltyNumber;

    -- =========================
    -- Phone Numbers
    -- =========================
    DECLARE @PersonID INT;

    SELECT
        @PersonID = G.PersonID
    FROM
        Guests G
    WHERE
        G.LoyaltyNumber = @LoyaltyNumber;

    EXEC SP_FindPhoneNumbersByPersonID
        @PersonID;

END

GO
/****** Object:  StoredProcedure [dbo].[SP_FindPhoneNumbersByPersonID]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_FindPhoneNumbersByPersonID] 
	@PersonID int
As
Begin
	Select 
			P.PhoneID, P.PhoneNumber, P.IsPreferred,
			C.CountryCodeID, C.CountryCode,
			CO.CountryID, CO.CountryName
	From
			PhoneNumbers P
	Join	CountriesCodes C On P.CountryCodeID = C.CountryCodeID
	Join	Countries CO On C.CountryID = CO.CountryID
	Where
			PersonID = @PersonID
End
-- This SP will pull up all phone numbers per person, in addition to the corresponding countrycode and countryname.
GO
/****** Object:  StoredProcedure [dbo].[SP_FindReservationByReservationNumber]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_FindReservationByReservationNumber]
	@ReservationNumber nvarchar(11)
As
Begin
	Select
		res.ReservationID, res.ReservationNumber, res.CheckInDate, res.CheckOutDate, res.StatusID, res.SpecialRequests,
		res.CreatedAt, res.UpdatedAt, res.CreatedByUserID, res.UpdatedByUserID, res.GuestID,
		rguest.GuestIDNoMembership, rguest.FirstName, rguest.LastName, rguest.Address, rguest.Email,
		C.CountryName, C.CountryID

	From
		Reservations res
	Join ReservationsGuestDetails rguest On rguest.GuestIDNoMembership = res.GuestIDNoMembership 
	Join Countries C on rguest.CountryID = C.CountryID
	Where
		ReservationNumber = @ReservationNumber


    SELECT
        ri.ReservationItemID,
        ri.ReservationID,
		rt.RoomTypeName,
        ri.RoomTypeID,
        ri.IsActive,
        ri.Adults,
        ri.Children
    FROM ReservationsItems ri
    JOIN Reservations res ON res.ReservationID = ri.ReservationID
	Join RoomsTypes rt On ri.RoomTypeID = rt.RoomTypeID
    WHERE res.ReservationNumber = @ReservationNumber;


    SELECT
        rir.ReservationRateID,
		rir.ReservationItemID,
        rir.Night,
        rir.NightlyRate,
        rir.RateType
    FROM ReservationItemRates rir
    JOIN ReservationsItems ri 
        ON ri.ReservationItemID = rir.ReservationItemID
    JOIN Reservations res 
        ON res.ReservationID = ri.ReservationID
    WHERE res.ReservationNumber = @ReservationNumber;

End
GO
/****** Object:  StoredProcedure [dbo].[SP_FindUserByUserID]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindUserByUserID]
	@UserID int
As
Begin
	IF dbo.CheckIfSystemUser(@UserID) = 1
	Begin
		RAISERROR ('Access denied: System cannot be searched.', 16, 1);
        RETURN;
	End
	Select 
		U.UserID, U.Permission, U.IsActive, U.UserName, U.Password,
		P.PersonID, P.FirstName, P.LastName, P.Email, P.Address, P.CountryID, P.CreatedByUserID, P.UpdatedByUserID, p.CreatedAt, P.UpdatedAt,
		C.CountryName
	From 
		Users U 
	Join Persons P On U.PersonID = P.PersonID
	Join Countries C On C.CountryID = P.CountryID 
	Where 
		UserID = @UserID

	Declare @PersonID int;

	Select
		@PersonID = PersonID
	From
		Users
	Where
		UserID = @UserID
		
    EXEC SP_FindPhoneNumbersByPersonID 
         @PersonID
End
GO
/****** Object:  StoredProcedure [dbo].[SP_FindUserByUserName]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_FindUserByUserName]
	@UserName nvarchar(70)
As
Begin
	IF dbo.CheckIfSystemUserByUserName(@UserName) = 1
	Begin
		RAISERROR ('Access denied: System cannot be searched.', 16, 1);
        RETURN;
	End
	Select 
		U.UserID, U.Permission, U.IsActive, U.UserName, U.Password,
		P.PersonID, P.FirstName, P.LastName, P.Email, P.Address, P.CountryID, P.CreatedByUserID, P.UpdatedByUserID, p.CreatedAt, P.UpdatedAt,
		C.CountryName
	From 
		Users U 
	Join Persons P On U.PersonID = P.PersonID
	Join Countries C On C.CountryID = P.CountryID 
	Where 
		UserName = @UserName

	Declare @PersonID int;

	Select
		@PersonID = PersonID
	From
		Users
	Where
		UserName = @UserName
		
    EXEC SP_FindPhoneNumbersByPersonID 
         @PersonID
End
-- This SP will pull up user info, all phone numbers per user, in addition to the corresponding countrycode and countryname.
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllCountries]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetAllCountries]
As
Begin
    Select * From Countries
End
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllCountryCodes]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_GetAllCountryCodes]
As
Begin
	Select * from CountriesCodes
End
GO
/****** Object:  StoredProcedure [dbo].[SP_GetNightlyRates]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_GetNightlyRates]
	@CheckInDate datetime2,
	@CheckOutDate datetime2
As
Begin
	;WITH Dates AS (
	    SELECT @CheckInDate AS CheckInDate
	    UNION ALL
	    SELECT DATEADD(DAY, 1, CheckInDate)
	    FROM Dates
	    WHERE CheckInDate < DATEADD(DAY, -1, @CheckOutDate)
	)
	
	SELECT 
	    r.RateID,
	    r.RoomTypeID,
	    r.BestAvailableRate,
	    r.MembershipRate,
	    r.PointsRate,
	    d.CheckInDate
	FROM Dates d
	JOIN RoomTypeRates r
	    On d.CheckInDate BETWEEN r.StartDate AND r.EndDate
	Order By RoomTypeID, CheckInDate
	OPTION (MAXRECURSION 1000);
End
GO
/****** Object:  StoredProcedure [dbo].[SP_GetRoomTypes]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_GetRoomTypes]
	@RequestedCheckIn datetime2,
	@RequestedCheckOut datetime2
As
Begin
	Select
		rt.*,
	ISNULL(tr.TotalRooms,0) - ISNULL(rr.ReservedRooms,0) AS AvailableRooms

	From
		RoomsTypes rt
	Left Join (
	    Select RoomTypeID, COUNT(*) As TotalRooms
	    From Rooms
	    Group By RoomTypeID
	) tr On tr.RoomTypeID = rt.RoomTypeID
	Left Join (
	    Select ri.RoomTypeID, COUNT(*) AS ReservedRooms
	    From ReservationsItems ri
	    Join Reservations res 
	        On res.ReservationID = ri.ReservationID
	    Where ri.IsActive = 1
	      And res.CheckInDate < @RequestedCheckOut
	      And res.CheckOutDate > @RequestedCheckIn -- Check out date can be same as check in, as once guest checks out, new guest checks in same day.
	    Group By ri.RoomTypeID						--hence, we don't count it as a reserved room. 
	) rr On rr.RoomTypeID = rt.RoomTypeID
End
GO
/****** Object:  StoredProcedure [dbo].[SP_GetRoomTypesAvailability]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_GetRoomTypesAvailability]
	@RequestedCheckIn datetime2(7),
	@RequestedCheckOut datetime2(7)
AS
Begin
Select
	rt.RoomTypeID,
	rt.RoomTypeName,
	rt.RoomDescription,
	rt.Occupancy,
	rt.ImagePath,
	ISNULL(tr.TotalRooms,0) - ISNULL(rr.ReservedRooms,0) AS AvailableRooms,
	rtr.BestAvailableRate,
	rtr.MembershipRate,
	rtr.PointsRate

From
	RoomsTypes rt
Left Join (
	    Select RoomTypeID, COUNT(*) As TotalRooms
	    From Rooms
	    Group By RoomTypeID
	) tr On tr.RoomTypeID = rt.RoomTypeID
Left Join (
	    Select ri.RoomTypeID, COUNT(*) AS ReservedRooms
	    From ReservationsItems ri
	    Join Reservations res 
	        On res.ReservationID = ri.ReservationID
	    Where ri.IsActive = 1
	      And res.CheckInDate < @RequestedCheckOut
	      And res.CheckOutDate > @RequestedCheckIn -- Check out date can be same as check in, as once guest checks out, new guest checks in same day.
	    Group By ri.RoomTypeID						--hence, we don't count it as a reserved room. 
	) rr On rr.RoomTypeID = rt.RoomTypeID
Left Join (
    Select 
        rtr.RoomTypeID,
        SUM(
            DATEDIFF(
                DAY,
                CASE 
                    WHEN rtr.StartDate > @RequestedCheckIn 
                        THEN rtr.StartDate
                    ELSE @RequestedCheckIn
                END,
                CASE 
                    WHEN rtr.EndDate < @RequestedCheckOut 
                        THEN rtr.EndDate
                    ELSE @RequestedCheckOut
                END
            ) * rtr.BestAvailableRate
        )
        /
        NULLIF(DATEDIFF(DAY, @RequestedCheckIn, @RequestedCheckOut), 0)
        AS BestAvailableRate,
		SUM(
		    DATEDIFF(
                DAY,
                CASE 
                    WHEN rtr.StartDate > @RequestedCheckIn 
                        THEN rtr.StartDate
                    ELSE @RequestedCheckIn
                END,
                CASE 
                    WHEN rtr.EndDate < @RequestedCheckOut 
                        THEN rtr.EndDate
                    ELSE @RequestedCheckOut
                END
            ) * rtr.MembershipRate
        )
        /
        NULLIF(DATEDIFF(DAY, @RequestedCheckIn, @RequestedCheckOut), 0)
		As MembershipRate,
		SUM(
		    DATEDIFF(
                DAY,
                CASE 
                    WHEN rtr.StartDate > @RequestedCheckIn 
                        THEN rtr.StartDate
                    ELSE @RequestedCheckIn
                END,
                CASE 
                    WHEN rtr.EndDate < @RequestedCheckOut 
                        THEN rtr.EndDate
                    ELSE @RequestedCheckOut
                END
            ) * rtr.PointsRate
        )
        /
        NULLIF(DATEDIFF(DAY, @RequestedCheckIn, @RequestedCheckOut), 0)
		As PointsRate
    From RoomTypeRates rtr

    WHERE rtr.StartDate < @RequestedCheckOut
      AND rtr.EndDate   > @RequestedCheckIn

    Group By rtr.RoomTypeID

) rtr ON rtr.RoomTypeID = rt.RoomTypeID
Order By 
	RoomTypeID
End
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateGuest]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_UpdateGuest]
	@GuestID int,
	@LoyaltyNumber nvarchar(10),
	@EnrollmentDate datetime2(7),
	@TotalPoints int,
	@PersonID int,
	@FirstName nvarchar(100),
	@LastName nvarchar(100),
	@Email nvarchar(300),
	@Address nvarchar(500),
	@CountryID smallint,
	@CreatedByUserID int,
	@UpdatedByUserID INT,
	@CreatedAt datetime2(7),
	@UpdatedAt DATETIME2(7)
As
Begin
	Exec SP_UpdatePerson
	  @PersonID = @PersonID,
	  @FirstName = @FirstName,
	  @LastName = @LastName,
	  @Email = @Email,
	  @Address = @Address,
	  @CountryID = @CountryID,
	  @CreatedByUserID = @CreatedByUserID,
	  @UpdatedByUserID = @UpdatedByUserID,
	  @CreatedAt = @CreatedAt,
	  @UpdatedAt = @UpdatedAt

	Update Guests
	Set
	LoyaltyNumber = @LoyaltyNumber,
	EnrollmentDate = @EnrollmentDate,
	TotalPoints = @TotalPoints
	Where
	GuestID = @GuestID
End
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdatePasswordByUserID]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_UpdatePasswordByUserID]
	@UserID int,
	@Password nvarchar(500)
AS
Begin
	Update Users
	Set
		Password = @Password
	Where
		UserID = @UserID
End
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdatePerson]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_UpdatePerson]
	@PersonID INT,
	@FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Email NVARCHAR(300),
    @Address NVARCHAR(500),
    @CountryID SMALLINT,
    @CreatedByUserID INT,
	@UpdatedByUserID INT,
    @CreatedAt DATETIME2(7),
	@UpdatedAt DATETIME2(7)
AS
BEGIN
    Update Persons
	Set 
	FirstName = @FirstName,
	LastName = @LastName,
	Email = @Email,
	Address = @Address,
	CountryID = @CountryID,
	CreatedByUserID = @CreatedByUserID,
	UpdatedByUserID = @UpdatedByUserID,
	CreatedAt = @CreatedAt, 
	UpdatedAt = @UpdatedAt
	Where PersonID = @PersonID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_UpdatePhoneNumbersByPhoneID]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_UpdatePhoneNumbersByPhoneID]
	@PhoneID int,
	@PhoneNumber nvarchar(30),
	@CountryCodeID smallint,
	@IsPreferred bit
As
Begin
	Declare @PersonID int;

	Select @PersonID = PersonID From PhoneNumbers Where PhoneID = @PhoneID

	IF @IsPreferred = 1
	BEGIN
    UPDATE PhoneNumbers
    SET IsPreferred = 0
    WHERE PersonID = @PersonID;
	END
	Update PhoneNumbers
	Set
	PhoneNumber = @PhoneNumber,
	CountryCodeID = @CountryCodeID,
	IsPreferred = @IsPreferred
	Where PhoneID = @PhoneID
End
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateUser]    Script Date: 11/30/2026 9:22:36 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_UpdateUser]
	@UserID int,
	@UserName nvarchar(70),
	@Password nvarchar(500),
	@IsActive bit,
	@Permission smallint,
	@PersonID int,
	@FirstName nvarchar(100),
	@LastName nvarchar(100),
	@Email nvarchar(300),
	@Address nvarchar(500),
	@CountryID smallint,
	@CreatedByUserID int,
	@UpdatedByUserID INT,
	@CreatedAt datetime2(7),
	@UpdatedAt DATETIME2(7)
AS
BEGIN
	
	IF dbo.CheckIfSystemUser(@UserID) = 1
    BEGIN
        RAISERROR ('Access denied: System cannot be updated.', 16, 1);
        RETURN;
    END

	IF dbo.CheckIfAdminUser(@UserID) = 1
	Begin
		RAISERROR ('Access denied: Admin cannot be updated.', 16, 1);
        RETURN;
	End

	Exec SP_UpdatePerson
	  @PersonID = @PersonID,
	  @FirstName = @FirstName,
	  @LastName = @LastName,
	  @Email = @Email,
	  @Address = @Address,
	  @CountryID = @CountryID,
	  @CreatedByUserID = @CreatedByUserID,
	  @UpdatedByUserID = @UpdatedByUserID,
	  @CreatedAt = @CreatedAt,
	  @UpdatedAt = @UpdatedAt
	
	Update Users 
	Set
	UserName = @UserName,
	Password = @Password,
	IsActive = @IsActive,
	Permission = @Permission
	Where UserID = @UserID
END

GO
USE [master]
GO
ALTER DATABASE [ParadiseFalls] SET  READ_WRITE 
GO
