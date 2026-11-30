namespace ParadiseFalls_Entities
{
    public class clsCreationModificationInfoDTO
    {
        public int CreatedByUserID { get; set; }
        public int UpdatedByUserID { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        //This is for all modes.
        public clsCreationModificationInfoDTO(int CreatedByUserID, int UpdatedByUserID, DateTime CreatedAt, DateTime? UpdatedAt) 
        {
            this.CreatedByUserID = CreatedByUserID;
            this.UpdatedByUserID = UpdatedByUserID;
            this.CreatedAt = CreatedAt;
            this.UpdatedAt = UpdatedAt;
        }
    }
}
