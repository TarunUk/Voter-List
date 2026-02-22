namespace VoterList.Models
{
    public class ChangeRequest
    {

        public int Id { get; set; }

        public int UserId { get; set; }

        public string FieldName { get; set; }

        public string NewValue { get; set; }

        public string Status { get; set; }  // Pending / Approved / Rejected


    }

}

