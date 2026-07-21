using Microsoft.CodeAnalysis;

namespace UniRef.CodeGeneration
{
  /// <summary>
  /// A member whose type does not match what its UniRef attribute resolves. Collected while inspecting syntax and
  /// carried on <see cref="GeneratorTypeInfo"/>, because a diagnostic can only be reported from the
  /// <see cref="SourceProductionContext"/> of the source output stage.
  /// </summary>
  public class MemberTypeMismatch
  {
    public DiagnosticDescriptor Descriptor = null!;
    public Location Location = null!;
    public string MemberName = null!;
    public string AttributeName = null!;
    public string MemberType = null!;

    public Diagnostic ToDiagnostic()
    {
      return Diagnostic.Create(Descriptor, Location, MemberName, AttributeName, MemberType);
    }
  }
}
