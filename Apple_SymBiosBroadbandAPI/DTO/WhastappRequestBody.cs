namespace SymBiosBroadbandAPI2.DTO
{
    public class WhastappRequestBody
    {
        public string template_name { get; set; }
        public string broadcast_name { get; set; }

        public List<WhatsappRequestParams>? parameters { get; set; }

    }
}
