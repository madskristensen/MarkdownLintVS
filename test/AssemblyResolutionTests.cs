using System.Reflection;

namespace MarkdownLintVS.Test;

[TestClass]
public sealed class AssemblyResolutionTests
{
    [TestMethod]
    public void Extension_UsesSignedMarkdig()
    {
        Assembly extension = typeof(AssemblyResolution).Assembly;
        AssemblyName reference = extension.GetReferencedAssemblies().Single(name => name.Name == "Markdig.Signed");

        Assert.IsTrue(reference.GetPublicKeyToken() is { Length: > 0 });
        Assert.AreEqual(reference.FullName, typeof(Markdig.Markdown).Assembly.FullName);
    }

    [TestMethod]
    public void Resolve_HandlesOnlyOwnSignedMarkdigRequest()
    {
        Assembly extension = typeof(AssemblyResolution).Assembly;
        string name = typeof(Markdig.Markdown).Assembly.FullName!;

        Assert.AreEqual(name, AssemblyResolution.Resolve(null!, new ResolveEventArgs(name, extension)).FullName);
        Assert.IsNull(AssemblyResolution.Resolve(null!, new ResolveEventArgs(name, typeof(object).Assembly)));
        Assert.IsNull(AssemblyResolution.Resolve(null!, new ResolveEventArgs("Markdig, Version=1.3.0.0, Culture=neutral, PublicKeyToken=null", extension)));
        Assert.IsNull(AssemblyResolution.Resolve(null!, new ResolveEventArgs(name.Replace("Version=1.3.0.0", "Version=1.6.0.0"), extension)));
    }
}
