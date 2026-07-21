using System.Linq;
using Microsoft.CodeAnalysis;
using UniRef.CodeGeneration.Utils;

namespace UniRef.CodeGeneration.GenerationUtils
{
  public static class RequiredFromChildGenerationUtils
  {
    public const string AttributeName = "RequiredFromChild";

    /// <summary>RequireComponentFromChild&lt;T&gt;() resolves a Component, so the member has to be one.</summary>
    public static bool IsValidMemberType(IFieldSymbol symbol) => symbol.IsComponent();

    public static bool IsValidMemberType(IPropertySymbol symbol) => symbol.IsComponent();

    public static string GetLine(string name, string type, string childPath)
    {
      return $@"      {name} = this.RequireComponentFromChild<{type}>(""{childPath}"");";
    }

    public static bool TryGetRequiredFromChildPath(ISymbol symbol, out string? childPath)
    {
      childPath = null;
      
      var attributes = symbol.GetAttributes();
      var attributeData = attributes.FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == UniRef.Attributes.RequiredFromChild);

      return attributeData.TryGetFirstStringConstructorArg(out childPath);
    }
  }
}