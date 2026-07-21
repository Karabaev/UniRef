using UnityEngine;

namespace com.karabaev.uniref
{
  public abstract class UniRefComponent : MonoBehaviour
  {
    private void Awake()
    {
      InitializeReferences();
      OnAwake();
    }

    private void OnValidate()
    {
      InitializeReferences();
      OnValidateInternal();
    }

    protected abstract void InitializeReferences();

    protected virtual void OnAwake() { }
    
    protected virtual void OnValidateInternal() { }
  }
}