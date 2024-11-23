namespace Duende.IdentityModel;

/// <summary>
/// Constants that indicate how the ClaimValue should be evaluated
/// </summary>
public static class JsonClaimValueTypes
{
    /// <summary>
    /// A value that indicates the ClaimValue is a Json object.
    /// </summary>
    public const string Json = "JSON";
    
    /// <summary>
    /// A value that indicates the ClaimValue is a Json array.
    /// </summary>
    public const string JsonArray = "JSON_ARRAY";
    
    /// <summary>
    /// A value that indicates the ClaimValue is a Json null.
    /// </summary>
    public const string JsonNull = "JSON_NULL";
}