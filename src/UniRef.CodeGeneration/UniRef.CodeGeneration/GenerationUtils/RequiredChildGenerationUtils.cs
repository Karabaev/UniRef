using System.Linq;
using Microsoft.CodeAnalysis;
using UniRef.CodeGeneration.Utils;

namespace UniRef.CodeGeneration.GenerationUtils
{
  public static class RequiredChildGenerationUtils
  {
    public const string AttributeName = "RequiredChild";

    public static bool IsValidMemberType(IFieldSymbol symbol) => symbol.IsGameObject();

    public static bool IsValidMemberType(IPropertySymbol symbol) => symbol.IsGameObject();

    public static string GetLine(string name, string childPath)
    {
      return @$"      {name} = this.RequireChild(""{childPath}"");";
    }

    public static bool TryGetRequiredChildPath(ISymbol symbol, out string? childPath)
    {
      childPath = null;
      
      var attributes = symbol.GetAttributes();
      var attributeData = attributes.FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == UniRef.Attributes.RequiredChild);

      return attributeData.TryGetFirstStringConstructorArg(out childPath);
    }
  }
}