#if NET
using System.Runtime.CompilerServices;

// The netstandard2.0 build has its own copy of IsExternalInit, and the type is part of the signature
// of each init-only setter. Forward it, so that a library that was compiled with the netstandard2.0
// build can use these setters when an application loads the net8.0 build.
[assembly: TypeForwardedTo(typeof(IsExternalInit))]
#endif
