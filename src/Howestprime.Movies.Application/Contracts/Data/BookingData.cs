using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Howestprime.Movies.Application.Contracts.Data
{
    public class BookingData
    {
        public string Id { get; set; }
        public string MovieEventId { get; set; }
        public string BookingStatus { get; set; }
        public string PaymentStatus { get; set; }
        public int StandardVisitors { get; set; }
        public int DiscountVisitors { get; set; }
        public List<string> SeatNumbers { get; set; }
    }
}
