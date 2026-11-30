namespace ParadiseFalls_Entities.Mappers
{
    public static class clsRoomTypeMapper
    {
        public static async Task<List<clsRoomTypeDTO>> ToDTO(SqlDataReader Reader)
        {
            List<clsRoomTypeDTO> RoomTypesDTOs = new List<clsRoomTypeDTO>();

            while (await Reader.ReadAsync())
            {
                clsRoomTypeDTO RoomTypeDTO = new clsRoomTypeDTO
                (
                    Reader.GetByte(Reader.GetOrdinal("RoomTypeID")),
                    Reader.GetString(Reader.GetOrdinal("RoomTypeName")),
                    Reader.GetString(Reader.GetOrdinal("RoomDescription")),
                    Reader.GetByte(Reader.GetOrdinal("Occupancy")),
                    Reader.GetString(Reader.GetOrdinal("ImagePath")),
                    Reader.GetInt32(Reader.GetOrdinal("AvailableRooms"))
                );
                RoomTypesDTOs.Add(RoomTypeDTO);
            }
            return RoomTypesDTOs;
            
        }
    }
}
