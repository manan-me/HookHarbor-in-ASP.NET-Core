namespace HookHarbor.Models
{
    public class ApiKey
    {
        public int Id { get; set; }

        public int ProjectId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string KeyPrefix { get; set; } = string.Empty;

        public string KeyHash { get; set; } = string.Empty;

        public bool IsRevoked { get; set; } = false;


        public DateTime CreatedAt { get; set; } = DateTime.Now;



    }
}
