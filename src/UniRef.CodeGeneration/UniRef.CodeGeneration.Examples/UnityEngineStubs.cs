// Harness-only stand-ins for the UnityEngine types the examples declare. The generator does not know these
// exist - it matches types by full name (see UniRef.CodeGeneration.UnityEngine) - so the names and the
// inheritance chain are all that has to be right here.
// ReSharper disable once CheckNamespace
namespace UnityEngine
{
  public class Component { }
  public class Transform : Component { }
  public class MonoBehaviour : Component { }
  public class GameObject { }
}
