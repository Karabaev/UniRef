using Microsoft.CodeAnalysis;

namespace UniRef.CodeGeneration
{
  public static class Diagnostics
  {
    private const string Category = "UniRef";

    /// <summary>
    /// [Required], [RequiredFromChild], [RequiredFromChildren] and [RequiredFromParents] all resolve a
    /// UnityEngine.Component, so a member they are applied to has to be one.
    /// </summary>
    public static readonly DiagnosticDescriptor MemberMustBeComponent = new DiagnosticDescriptor(
      "UNIREF001",
      "Member must be a UnityEngine.Component",
      "'{0}' is marked with [{1}], which resolves a UnityEngine.Component, but its type '{2}' does not inherit UnityEngine.Component",
      Category,
      DiagnosticSeverity.Error,
      isEnabledByDefault: true);

    /// <summary>
    /// [RequiredChild] resolves a UnityEngine.GameObject, so a member it is applied to has to be one.
    /// </summary>
    public static readonly DiagnosticDescriptor MemberMustBeGameObject = new DiagnosticDescriptor(
      "UNIREF002",
      "Member must be a UnityEngine.GameObject",
      "'{0}' is marked with [{1}], which resolves a UnityEngine.GameObject, but its type is '{2}'",
      Category,
      DiagnosticSeverity.Error,
      isEnabledByDefault: true);
  }
}
