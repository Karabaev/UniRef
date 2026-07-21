namespace UniRef.CodeGeneration
{
  /// <summary>
  /// Full names of the com.karabaev.uniref runtime types the generator matches against, as
  /// <see cref="Microsoft.CodeAnalysis.ISymbol.ToDisplayString()"/> renders them. Keep in sync with
  /// Assets/Runtime.
  /// </summary>
  public static class UniRef
  {
    public const string UniRefComponent = "com.karabaev.uniref.UniRefComponent";

    public static class Attributes
    {
      public const string Required = "com.karabaev.uniref.Attributes.RequiredAttribute";
      public const string RequiredChild = "com.karabaev.uniref.Attributes.RequiredChildAttribute";
      public const string RequiredFromChild = "com.karabaev.uniref.Attributes.RequiredFromChildAttribute";
      public const string RequiredFromChildren = "com.karabaev.uniref.Attributes.RequiredFromChildrenAttribute";
      public const string RequiredFromParents = "com.karabaev.uniref.Attributes.RequiredFromParentsAttribute";
    }
  }
}
