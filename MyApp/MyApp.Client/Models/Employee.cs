namespace MyApp.Client.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Nama { get; set; } = string.Empty;
        public string Jabatan { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? TanggalMasuk { get; set; }   
    }
}
