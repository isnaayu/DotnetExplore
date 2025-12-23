using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public partial class Orders
    {
        public long Id => OrdersId;
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long OrdersId { get; set; }
        //public long TicketId { get; set; }
        //[ForeignKey("TicketId")]
        public Ticket Ticket { get; set; }
        //public long UserId { get; set; }
        //[ForeignKey("UserId")]
        public Users User { get; set; }
    }
}
