using System.Reflection;
using System.Runtime.Loader;

namespace MiniTestRunner;

sealed class TestLoadContext(string pluginPath, bool collectible = true)
    : AssemblyLoadContext(name: pluginPath, isCollectible: collectible)
{
    private readonly AssemblyDependencyResolver resolver = new(pluginPath);
    protected override Assembly? Load(AssemblyName assemblyName)
    {
        var assemblyInDefaultContext = Default.Assemblies
            .FirstOrDefault(assembly => assembly.FullName == assemblyName.FullName);

        if (assemblyInDefaultContext is not null)
        {
            return assemblyInDefaultContext;
        }

        var assemblyPath = this.resolver.ResolveAssemblyToPath(assemblyName);
        if (assemblyPath != null)
        {
            return this.LoadFromAssemblyPath(assemblyPath);
        }

        return null;
    }
    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
    {
        var libraryPath = this.resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
        if (libraryPath != null)
        {
            return this.LoadUnmanagedDllFromPath(libraryPath);
        }

        return IntPtr.Zero;
    }
}