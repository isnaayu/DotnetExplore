using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public partial class Ticket {
        public long Id => TicketId;
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TicketId { get; set; }
        public string TicketType { get; set; }
    }
}
