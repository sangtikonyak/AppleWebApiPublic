using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS
{
    public partial class SubscriberLocation
    {
        public int Id { get; set; }
        public string? LocationCode { get; set; }
        public string? Location { get; set; }
        public string? Status { get; set; }
    }
}
