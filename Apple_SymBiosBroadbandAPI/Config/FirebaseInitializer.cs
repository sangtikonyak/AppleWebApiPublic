using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

namespace SymBiosBroadbandAPI2.Config
{
    public static class FirebaseInitializer
    {

        public static void Initialize(IWebHostEnvironment env)
        {
            string pathToServiceAccountKey = Path.Combine(env.ContentRootPath, "symbios-notification2024-firebase-adminsdk-dj3nr-acaae7cbad.json");

            if (File.Exists(pathToServiceAccountKey))
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile(pathToServiceAccountKey)
                });
            }
            else
            {
                throw new FileNotFoundException("The Firebase service account key file was not found.", pathToServiceAccountKey);
            }

           
        }
    }
}
