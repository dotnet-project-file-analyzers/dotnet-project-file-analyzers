namespace DotNetProjectFile.Diagnostics;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
internal sealed class PrimitiveRequiredAttribute : Attribute { }
