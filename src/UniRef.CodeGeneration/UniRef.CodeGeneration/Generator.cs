using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using UniRef.CodeGeneration.GenerationUtils;
using UniRef.CodeGeneration.Utils;

namespace UniRef.CodeGeneration
{
  [Generator]
  public class Generator : IIncrementalGenerator
  {
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
#if DEBUG_GENERATOR
      // Opt-in only: unconditionally launching the debugger pops a JIT dialog on every Unity compile.
      if (!System.Diagnostics.Debugger.IsAttached)
        System.Diagnostics.Debugger.Launch();
#endif

      var provider = context.SyntaxProvider
        .CreateSyntaxProvider(
          (n, _) => n is ClassDeclarationSyntax,
          CalculateTypesInfo)
        .Where(t => t != null)
        .Select((t, _) => t!);
      
      context.RegisterSourceOutput(provider, GenerateCode);
    }
    
    private GeneratorTypeInfo? CalculateTypesInfo(GeneratorSyntaxContext context, CancellationToken _)
    {
      var typeSyntax = (ClassDeclarationSyntax)context.Node;
      var typeSymbol = typeSyntax.RequireSymbol(context);
      if (!typeSymbol.Inherits(UniRef.UniRefComponent)) return null;

      var requiredMembers = new List<(string name, string type)>();
      var requiredChildMembers = new List<(string name, string childPath)>();
      var requiredFromChildMembers = new List<(string name, string type, string childPath)>();
      var requiredFromChildrenMembers = new List<(string name, string type)>();
      var requiredFromParentsMembers = new List<(string name, string type)>();
      var mismatches = new List<MemberTypeMismatch>();

      foreach (var memberSyntax in typeSyntax.Members)
      {
        if (memberSyntax is FieldDeclarationSyntax fieldSyntax)
        {
          var fieldSymbol = fieldSyntax.RequireSymbol(context);
          var fieldName = fieldSyntax.RequireName();
          if (RequiredGenerationUtils.IsRequired(fieldSymbol))
          {
            if (RequiredGenerationUtils.IsValidMemberType(fieldSymbol))
            {
              requiredMembers.Add((fieldName, fieldSymbol.Type.ToDisplayString()));
            }
            else
            {
              mismatches.Add(Mismatch(fieldSymbol, fieldName, RequiredGenerationUtils.AttributeName, Diagnostics.MemberMustBeComponent));
            }
          } else if (RequiredChildGenerationUtils.TryGetRequiredChildPath(fieldSymbol, out var childPath))
          {
            if (RequiredChildGenerationUtils.IsValidMemberType(fieldSymbol))
            {
              requiredChildMembers.Add((fieldName, childPath!));
            }
            else
            {
              mismatches.Add(Mismatch(fieldSymbol, fieldName, RequiredChildGenerationUtils.AttributeName, Diagnostics.MemberMustBeGameObject));
            }
          } else if (RequiredFromChildGenerationUtils.TryGetRequiredFromChildPath(fieldSymbol, out childPath))
          {
            if (RequiredFromChildGenerationUtils.IsValidMemberType(fieldSymbol))
            {
              requiredFromChildMembers.Add((fieldName, fieldSymbol.Type.ToDisplayString(), childPath!));
            }
            else
            {
              mismatches.Add(Mismatch(fieldSymbol, fieldName, RequiredFromChildGenerationUtils.AttributeName, Diagnostics.MemberMustBeComponent));
            }
          } else if (RequiredFromChildrenGenerationUtils.IsRequiredFromChildren(fieldSymbol))
          {
            if (RequiredFromChildrenGenerationUtils.IsValidMemberType(fieldSymbol))
            {
              requiredFromChildrenMembers.Add((fieldName, fieldSymbol.Type.ToDisplayString()));
            }
            else
            {
              mismatches.Add(Mismatch(fieldSymbol, fieldName, RequiredFromChildrenGenerationUtils.AttributeName, Diagnostics.MemberMustBeComponent));
            }
          } else if (RequiredFromParentsGenerationUtils.IsRequiredFromParents(fieldSymbol))
          {
            if (RequiredFromParentsGenerationUtils.IsValidMemberType(fieldSymbol))
            {
              requiredFromParentsMembers.Add((fieldName, fieldSymbol.Type.ToDisplayString()));
            }
            else
            {
              mismatches.Add(Mismatch(fieldSymbol, fieldName, RequiredFromParentsGenerationUtils.AttributeName, Diagnostics.MemberMustBeComponent));
            }
          }
          continue;
        }

        if (memberSyntax is PropertyDeclarationSyntax propertySyntax)
        {
          var propertySymbol = propertySyntax.RequireSymbol(context);
          var propertyName = propertySyntax.Identifier.Text;
          if (RequiredGenerationUtils.IsRequired(propertySymbol))
          {
            if (RequiredGenerationUtils.IsValidMemberType(propertySymbol))
            {
              requiredMembers.Add((propertyName, propertySymbol.Type.ToDisplayString()));
            }
            else
            {
              mismatches.Add(Mismatch(propertySymbol, propertyName, RequiredGenerationUtils.AttributeName,
                Diagnostics.MemberMustBeComponent));
            }
          } else if (RequiredChildGenerationUtils.TryGetRequiredChildPath(propertySymbol, out var childPath))
          {
            if (RequiredChildGenerationUtils.IsValidMemberType(propertySymbol))
            {
              requiredChildMembers.Add((propertyName, childPath!));
            }
            else
            {
              mismatches.Add(Mismatch(propertySymbol, propertyName, RequiredChildGenerationUtils.AttributeName,
                Diagnostics.MemberMustBeGameObject));
            }
          } else if (RequiredFromChildGenerationUtils.TryGetRequiredFromChildPath(propertySymbol, out childPath))
          {
            if (RequiredFromChildGenerationUtils.IsValidMemberType(propertySymbol))
            {
              requiredFromChildMembers.Add((propertyName, propertySymbol.Type.ToDisplayString(), childPath!));
            }
            else
              mismatches.Add(Mismatch(propertySymbol, propertyName, RequiredFromChildGenerationUtils.AttributeName, Diagnostics.MemberMustBeComponent));
          } else if (RequiredFromChildrenGenerationUtils.IsRequiredFromChildren(propertySymbol))
          {
            if (RequiredFromChildrenGenerationUtils.IsValidMemberType(propertySymbol))
            {
              requiredFromChildrenMembers.Add((propertyName, propertySymbol.Type.ToDisplayString()));
            }
            else
            {
              mismatches.Add(Mismatch(propertySymbol, propertyName, RequiredFromChildrenGenerationUtils.AttributeName, Diagnostics.MemberMustBeComponent));
            }
          } else if (RequiredFromParentsGenerationUtils.IsRequiredFromParents(propertySymbol))
          {
            if (RequiredFromParentsGenerationUtils.IsValidMemberType(propertySymbol))
            {
              requiredFromParentsMembers.Add((propertyName, propertySymbol.Type.ToDisplayString()));
            }
            else
            {
              mismatches.Add(Mismatch(propertySymbol, propertyName, RequiredFromParentsGenerationUtils.AttributeName, Diagnostics.MemberMustBeComponent));
            }
          }
        }
      }

      var typeNamespace = typeSymbol.ContainingNamespace.IsGlobalNamespace
        ? null
        : typeSymbol.ContainingNamespace.ToString();
      return new GeneratorTypeInfo
      {
        TypeName = typeSymbol.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat),
        FileName = typeSyntax.Identifier.Text,
        NameSpace = typeNamespace,
        DirectlyInheritsUniRefComponent = typeSymbol.DirectlyInherits(UniRef.UniRefComponent),
        RequiredMembers = requiredMembers,
        RequiredChildMembers = requiredChildMembers,
        RequiredFromChildMembers = requiredFromChildMembers,
        RequiredFromChildrenMembers = requiredFromChildrenMembers,
        RequiredFromParentsMembers = requiredFromParentsMembers,
        MemberTypeMismatches = mismatches
      };
    }

    private static MemberTypeMismatch Mismatch(ISymbol symbol, string name, string attributeName, DiagnosticDescriptor descriptor)
    {
      var memberType = symbol switch
      {
        IFieldSymbol field => field.Type,
        IPropertySymbol property => property.Type,
        _ => null
      };

      return new MemberTypeMismatch
      {
        Descriptor = descriptor,
        Location = symbol.Locations.FirstOrDefault() ?? Location.None,
        MemberName = name,
        AttributeName = attributeName,
        MemberType = memberType?.ToDisplayString() ?? "?"
      };
    }

    private void GenerateCode(SourceProductionContext context, GeneratorTypeInfo typeInfo)
    {
      foreach (var mismatch in typeInfo.MemberTypeMismatches)
      {
        context.ReportDiagnostic(mismatch.ToDiagnostic());
      }

      using var sourceStream = new MemoryStream();
      using var writer = new StreamWriter(sourceStream, Encoding.UTF8);

      writer.WriteLine("using com.karabaev.utilities.unity.Utils;");
      writer.WriteLine();
      writer.WriteLine($"namespace {typeInfo.NameSpace}");
      writer.WriteLine("{");
      writer.WriteLine($"  public partial class {typeInfo.TypeName}");
      writer.WriteLine("  {");
      writer.WriteLine("    protected override void InitializeReferences()");
      writer.WriteLine("    {");
      
      if (!typeInfo.DirectlyInheritsUniRefComponent)
      {
        writer.WriteLine("      base.InitializeReferences();");
      }
      
      foreach (var (name, type) in typeInfo.RequiredMembers)
      {
        writer.WriteLine(RequiredGenerationUtils.GetLine(name, type));
      }
      
      foreach (var (name, childPath) in typeInfo.RequiredChildMembers)
      {
        writer.WriteLine(RequiredChildGenerationUtils.GetLine(name, childPath));
      }
      
      foreach (var (name, type, childPath) in typeInfo.RequiredFromChildMembers)
      {
        writer.WriteLine(RequiredFromChildGenerationUtils.GetLine(name, type, childPath));
      }
      
      foreach (var (name, type) in typeInfo.RequiredFromChildrenMembers)
      {
        writer.WriteLine(RequiredFromChildrenGenerationUtils.GetLine(name, type));
      }
      
      foreach (var (name, type) in typeInfo.RequiredFromParentsMembers)
      {
        writer.WriteLine(RequiredFromParentsGenerationUtils.GetLine(name, type));
      }
      
      writer.WriteLine("    }"); // method
      writer.WriteLine("  }"); // type
      writer.WriteLine("}"); // namespace

      writer.Flush();
      var sourceText = SourceText.From(sourceStream, Encoding.UTF8, canBeEmbedded: true);
      context.AddSource($"{typeInfo.FileName}_Initialization.g.cs", sourceText);
    }
  }
}