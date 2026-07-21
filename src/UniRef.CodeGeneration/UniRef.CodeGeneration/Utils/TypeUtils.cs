using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UniRef.CodeGeneration.Utils
{
  public static class TypeUtils
  {
    public static bool IsPartial(this BaseTypeDeclarationSyntax syntax)
    {
      return syntax.Modifiers.Any(SyntaxKind.PartialKeyword);
    }
    
    public static bool IsAbstract(this BaseTypeDeclarationSyntax syntax)
    {
      return syntax.Modifiers.Any(SyntaxKind.AbstractKeyword);
    }
    
    public static bool IsType(this ITypeSymbol symbol, string typeFullName)
    {
      return symbol.ToDisplayString() == typeFullName;
    }
    
    public static bool Inherits(this ITypeSymbol type, string typeFullName)
    {
      var baseType = type.BaseType;
      while (baseType != null)
      {
        if (baseType.ToDisplayString() == typeFullName)
          return true;

        baseType = baseType.BaseType;
      }

      return false;
    }

    public static bool DirectlyInherits(this ITypeSymbol type, string typeFullName)
    {
      return type.BaseType?.ToDisplayString() == typeFullName;
    }

    public static bool IsGameObject(this IFieldSymbol symbol) => symbol.Type.IsType(UnityEngine.GameObject);

    public static bool IsGameObject(this IPropertySymbol symbol) => symbol.Type.IsType(UnityEngine.GameObject);

    public static bool IsComponent(this IFieldSymbol symbol) => symbol.Type.Inherits(UnityEngine.Component);

    public static bool IsComponent(this IPropertySymbol symbol) => symbol.Type.Inherits(UnityEngine.Component);
  }
}