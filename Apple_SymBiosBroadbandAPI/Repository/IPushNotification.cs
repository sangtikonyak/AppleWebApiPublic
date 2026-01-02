using SymBiosBroadbandAPI2.DTO;
using SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS;

namespace SymBiosBroadbandAPI2.Repository
{
    public interface IPushNotification
    {
        Task<string> SaveFCMToken(PushNotificationMaster pushNotification);

        Task<string> SentPushNotificationToAll(PushNotificationRequest request);

        Task<string> SendPushNoticationBasedOnLocation(PushNotificationRequest request);

        Task<string> SendPushNotification(PushNotificationRequest request,string userId);
    }
}
