using Microsoft.CodeAnalysis;
using UniRef.CodeGeneration.Utils;

namespace UniRef.CodeGeneration.GenerationUtils
{
  public static class RequiredFromParentsGenerationUtils
  {
    public const string AttributeName = "RequiredFromParents";

    public static bool IsRequiredFromParents(ISymbol symbol)
    {
      return symbol.HasAttribute(UniRef.Attributes.RequiredFromParents);
    }

    /// <summary>RequireComponentFromParents&lt;T&gt;() resolves a Component, so the member has to be one.</summary>
    public static bool IsValidMemberType(IFieldSymbol symbol) => symbol.IsComponent();

    public static bool IsValidMemberType(IPropertySymbol symbol) => symbol.IsComponent();

    public static string GetLine(string name, string type)
    {
      return $@"      {name} = this.RequireComponentFromParents<{type}>();";
    }
  }
}