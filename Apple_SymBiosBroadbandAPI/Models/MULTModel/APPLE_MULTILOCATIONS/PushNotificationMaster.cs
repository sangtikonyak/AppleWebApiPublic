using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS
{
    public partial class PushNotificationMaster
    {
        public long Id { get; set; }
        public string Userid { get; set; } = null!;
        public string Fcmtoken { get; set; } = null!;
        public string? Username { get; set; }
        public string Locationcode { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
    }
}
