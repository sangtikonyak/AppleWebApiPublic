using System;
using System.Collections.Generic;

namespace SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS
{
    public partial class Mailnotification
    {
        public int Id { get; set; }
        public string? Event { get; set; }
        public string? Toname { get; set; }
        public string? Toemails { get; set; }
        public string? Whatsappnumbers { get; set; }
        public string? Mobilenumbers { get; set; }
        public string Ccemails { get; set; } = null!;
        public string Locationcode { get; set; } = null!;
    }
}
