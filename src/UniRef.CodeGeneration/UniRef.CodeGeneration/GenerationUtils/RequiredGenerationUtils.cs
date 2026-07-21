using Microsoft.CodeAnalysis;
using UniRef.CodeGeneration.Utils;

namespace UniRef.CodeGeneration.GenerationUtils
{
  public static class RequiredGenerationUtils
  {
    public const string AttributeName = "Required";

    public static bool IsRequired(ISymbol symbol)
    {
      return symbol.HasAttribute(UniRef.Attributes.Required);
    }

    /// <summary>RequireComponent&lt;T&gt;() resolves a Component, so the member has to be one.</summary>
    public static bool IsValidMemberType(IFieldSymbol symbol) => symbol.IsComponent();

    public static bool IsValidMemberType(IPropertySymbol symbol) => symbol.IsComponent();

    public static string GetLine(string name, string type)
    {
      return $"      {name} = this.RequireComponent<{type}>();";
    }
  }
}