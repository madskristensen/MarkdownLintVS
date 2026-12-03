using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MarkdownLintVS
{
    internal static class AssemblyResolution
    {
        private static readonly Assembly ExtensionAssembly = typeof(AssemblyResolution).Assembly;
        private static readonly string MarkdigIdentity = ExtensionAssembly.GetReferencedAssemblies()
            .Single(name => name.Name == "Markdig.Signed").FullName;

        [ModuleInitializer]
        internal static void Register()
        {
            AppDomain.CurrentDomain.AssemblyResolve += Resolve;
        }

        internal static Assembly Resolve(object sender, ResolveEventArgs args)
        {
            if (args.RequestingAssembly != ExtensionAssembly ||
                !string.Equals(args.Name, MarkdigIdentity, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string directory = Path.GetDirectoryName(ExtensionAssembly.Location);
            return Assembly.LoadFrom(Path.Combine(directory, "Markdig.Signed.dll"));
        }
    }
}
