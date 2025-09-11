using System.DirectoryServices;


namespace ServiceCatalogue.Web.Helpers
{
    public static class ActiveDirectoryHelper
    {
        public static bool AuthenticateUser(string username, string password, string ldapPath, string serviceAccountUsername, string serviceAccountPassword)
        {
            try
            {
                // First authenticate with service account
                using (System.DirectoryServices.DirectoryEntry entry = new System.DirectoryServices.DirectoryEntry(ldapPath, serviceAccountUsername, serviceAccountPassword))
                {
                    object nativeObject = entry.NativeObject;

                    // Search for the user
                    using (DirectorySearcher searcher = new DirectorySearcher(entry))
                    {
                        searcher.Filter = $"(&(objectClass=user)(sAMAccountName={username}))";
                        SearchResult result = searcher.FindOne();

                        if (result != null)
                        {
                            // Try to authenticate the user by binding with their credentials
                            using (System.DirectoryServices.DirectoryEntry userEntry = result.GetDirectoryEntry())
                            {
                                userEntry.Username = username;
                                userEntry.Password = password;

                                try
                                {
                                    object userObject = userEntry.NativeObject;
                                    return true;
                                }
                                catch
                                {
                                    return false;
                                }
                            }
                        }
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
