namespace SymBiosBroadbandAPI2.Jwt_Filter
{

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class SkipJwtFilterAttribute : Attribute
    {
    }
}
