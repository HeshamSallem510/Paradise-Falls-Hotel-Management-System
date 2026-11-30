USE [ParadiseFalls]
GO
/****** Object:  Table [dbo].[RoomsTypes]    Script Date: 11/30/2026 9:28:35 AM ******/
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
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__RoomType__4A6B3769F3410CC7]    Script Date: 11/30/2026 9:28:35 AM ******/
ALTER TABLE [dbo].[RoomsTypes] ADD UNIQUE NONCLUSTERED 
(
	[RoomTypeName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[RoomsTypes] ADD  DEFAULT ((1)) FOR [Occupancy]
GO
