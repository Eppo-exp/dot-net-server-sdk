#if NET8_0_OR_GREATER
using System.Runtime.CompilerServices;
using eppo_sdk;

namespace eppo_sdk_test;

public class TypeForwardsTest
{
    // Without this, a library that was compiled with the netstandard2.0 build gets a
    // MissingMethodException when it uses an init-only setter of the net8.0 build.
    [Test]
    public void Net8BuildForwardsIsExternalInit()
    {
        var forwardedTypes = typeof(EppoClient).Assembly.GetForwardedTypes();

        Assert.That(forwardedTypes, Does.Contain(typeof(IsExternalInit)));
    }
}
#endif
