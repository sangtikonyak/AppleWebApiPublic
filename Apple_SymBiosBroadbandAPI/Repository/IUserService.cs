using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR;


namespace SymBiosBroadbandAPI2.Repository
{
    public interface IUserService
    {
         
        Task<IEnumerable<PaymentDTO>> FetchPaymentDetails(string userId);

        Task<PaymentReceiptDTO> FetchReceiptDetailsByReceiptId(string receiptId,string branchID);

        Task<IEnumerable<Servicecallrecord>> FetchServiceCallRecord(string userid);

        Task<UserDetailsDTO>  GetUserDetails(string userId);

        Task<UserCurrentActiveBillPlan> FetchActiveBillPlans(string userid);

        Task<string> UpdateUserBillPlans(string userId, UserBillingInfoDTO userBillingInfoDTO);

        Task<string> FetchDynamicBillPDF(string billNumber,string billCycleId,string userId);

        Task<Object[]> GetSubscriberCurrentMonthInternetUsage(string userid);

        Task<string> SentPushNotificationToAll(PushNotificationRequest request);

        Task<List<AddonMasterDTO>> GetActiveOTTByBillPlanId(string billplanId);

        Task<List<BillDetailsDTO>> GetSubscriberBillsForLast11Months(string userid);

        Task<string> AddFeedback(SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppFeedback mobileAppFeedback);

        Task<List<SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppFaq>> GetFAQ();

        Task<List<Models.MULTModel.APPLE_MULTILOCATIONS.MobileAppBanner>> GetActiveBanners();

        Task<List<Models.MULTModel.APPLE_MULTILOCATIONS.Issuescategorymobileapp>> GetIssueCategory();


        Task<string> AddServiceRequestRecord(RaiseServiceRequestDTO serviceRequestDTO,string userid,string name);

        Task<ServiceRequestRecordsDTO> FetchLatest10ServiceRecords(string userid);
    }
}
