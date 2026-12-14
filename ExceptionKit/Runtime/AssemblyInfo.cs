using UnityEngine.Scripting;

// Nothing in the game references this assembly; it starts itself through RuntimeInitializeOnLoadMethod. Without this
// UnityLinker skips it in IL2CPP builds with Managed Stripping Level Medium/High and the kit never runs.
// link.xml next to this file keeps its types once the assembly is processed.
[assembly: AlwaysLinkAssembly]
