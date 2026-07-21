# UniRef

Attribute-driven wiring of `MonoBehaviour` references for Unity. Mark a field or property with an
attribute, and a Roslyn source generator writes the lookup code for you — no hand-written
`GetComponent` calls, no dragging references in the Inspector.

```csharp
using com.karabaev.uniref;
using com.karabaev.uniref.Attributes;
using UnityEngine;

public partial class Player : UniRefComponent
{
  [SerializeField, HideInInspector, Required]
  private CharacterController _controller = null!;

  [SerializeField, HideInInspector, RequiredFromChildren]
  private Animator _animator = null!;

  [SerializeField, HideInInspector, RequiredChild("Model/Weapon")]
  private GameObject _weapon = null!;
}
```

The generator emits the `InitializeReferences()` override, which `UniRefComponent` calls from `Awake`
and `OnValidate`. Declare the class `partial`.

## Attributes

| Attribute | Applies to | Resolves to |
| --- | --- | --- |
| `[Required]` | `Component` | the component on this GameObject |
| `[RequiredChild(path)]` | `GameObject` | the child GameObject at `path` |
| `[RequiredFromChild(path)]` | `Component` | the component on the child at `path` |
| `[RequiredFromChildren]` | `Component` | the first matching component in any descendant |
| `[RequiredFromParents]` | `Component` | the first matching component in any ancestor |

Every lookup throws `NullReferenceException` with the object and member name if nothing is found, so a
missing reference fails loudly at validation time rather than as a null at runtime.

## Installation

Unity's Package Manager does not resolve transitive git dependencies, so add both packages by Git URL:

1. `https://github.com/Karabaev/utilities.git?path=Assets`
2. `https://github.com/Karabaev/utilities-unity.git?path=Assets`
3. `https://github.com/Karabaev/uniref.git?path=src/UniRef/Assets`

**Your assembly must reference `com.karabaev.uniref` in its asmdef.** Unity applies a source generator
only to assemblies that reference the assembly the generator DLL sits beside, so an asmdef without
that reference gets no generated code (and will fail to compile, since `InitializeReferences()` is
abstract).

## Developing the generator

The generator lives in `src/UniRef.CodeGeneration/` and is shipped as the committed
`Assets/Runtime/UniRefGenerator.dll`.

```
dotnet build src/UniRef.CodeGeneration/CodeGeneration.sln -c Release
```

A **Release** build copies the analyzer into `Assets/Runtime/` — that is how a new generator version is
published. Debug builds deliberately leave the committed DLL alone. `UniRef.CodeGeneration.Examples`
is a console harness that runs the generator against `ExampleUniRefComponent.cs` outside Unity; build
it with `-p:EmitCompilerGeneratedFiles=true` and read the `.g.cs` files it drops under
`obj/Debug/net8.0/generated/` to check output by eye.

The generator project itself compiles nothing but its own sources. It recognises `UniRefComponent` and
the attributes by full type name — the constants in `UnityEngine.cs` and `UniRef.cs` — because Unity's
assemblies are not available to an analyzer. Those constants are the one place a rename in
`Assets/Runtime/` has to be mirrored. The Examples harness is what keeps the real runtime sources under
a compiler: it compiles `Assets/Runtime/**/*.cs` against the local stand-ins in `UnityEngineStubs.cs`,
so a signature change there still breaks the build.
