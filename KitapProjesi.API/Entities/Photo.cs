using System.ComponentModel.DataAnnotations;

namespace KitapProjesi.API.Entities
{
    public class Photo
    {
        public int Id { get; set; }
        
        [Required]
        public string FileName { get; set; }
        
        [Required]
        public string ContentType { get; set; }
        
        [Required]
        public byte[] Data { get; set; }
        
        public int BookId { get; set; }
        public Book Book { get; set; }
        
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    }
} 