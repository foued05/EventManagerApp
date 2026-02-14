using System.ComponentModel.DataAnnotations;

namespace EventManagerApp.Models
{
    public class Event
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Location { get; set; }

        [Range(0, 10000)]
        public decimal Price { get; set; }

        public bool IsDiscounted { get; set; }

        public int Attendees { get; set; }
    }
}
