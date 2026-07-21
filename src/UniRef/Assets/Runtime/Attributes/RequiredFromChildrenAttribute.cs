using System;
using JetBrains.Annotations;

namespace com.karabaev.uniref.Attributes
{
  [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
  [MeansImplicitUse(ImplicitUseKindFlags.Assign)]
  public class RequiredFromChildrenAttribute : Attribute { }
}