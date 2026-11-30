namespace ParadiseFalls_Business
{
    public class clsCreationModificationInfo
    {
        public int CreatedByUserID { get; set; }
        public int UpdatedByUserID { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        //This constructor is for add new.
        public clsCreationModificationInfo()
        {
            CreatedByUserID = -1;
            CreatedAt = DateTime.Now;
            UpdatedByUserID = -1;
            UpdatedAt = null; //Null so that it is null when adding new, and can't be saved.
        }
        //This constructor is for find mode. 
        public clsCreationModificationInfo(clsCreationModificationInfoDTO CreationModificationDTO) 
        {
            CreatedByUserID = CreationModificationDTO.CreatedByUserID;
            UpdatedByUserID = CreationModificationDTO.UpdatedByUserID;
            CreatedAt = CreationModificationDTO.CreatedAt;
            UpdatedAt = CreationModificationDTO.UpdatedAt;
        }
    }
}
