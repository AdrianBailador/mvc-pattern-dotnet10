using System.Reflection;
using MvcPattern.Web.Controllers;

namespace MvcPattern.Tests;

public class ControllerBoundaryTests
{
    private const string InfrastructureNamespace = "MvcPattern.Infrastructure";

    [Fact]
    public void Controllers_do_not_depend_on_infrastructure_types()
    {
        var controllerTypes = typeof(CartController).Assembly.GetTypes()
            .Where(t => t.Namespace == "MvcPattern.Web.Controllers");

        var violations = new List<string>();

        foreach (var controller in controllerTypes)
        {
            foreach (var ctor in controller.GetConstructors())
            {
                foreach (var parameter in ctor.GetParameters())
                {
                    if (LeaksInfrastructure(parameter.ParameterType))
                        violations.Add($"{controller.Name} constructor parameter '{parameter.Name}' is {parameter.ParameterType}");
                }
            }

            var memberFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

            foreach (var field in controller.GetFields(memberFlags))
            {
                if (LeaksInfrastructure(field.FieldType))
                    violations.Add($"{controller.Name} field '{field.Name}' is {field.FieldType}");
            }

            foreach (var method in controller.GetMethods(memberFlags))
            {
                if (LeaksInfrastructure(method.ReturnType))
                    violations.Add($"{controller.Name}.{method.Name} returns {method.ReturnType}");

                foreach (var parameter in method.GetParameters())
                {
                    if (LeaksInfrastructure(parameter.ParameterType))
                        violations.Add($"{controller.Name}.{method.Name} parameter '{parameter.Name}' is {parameter.ParameterType}");
                }
            }
        }

        Assert.True(violations.Count == 0, "Controller depends on Infrastructure directly: " + string.Join("; ", violations));
    }

    private static bool LeaksInfrastructure(Type type)
    {
        if (type.Namespace is not null && type.Namespace.StartsWith(InfrastructureNamespace, StringComparison.Ordinal))
            return true;

        if (type.IsGenericType)
            return type.GetGenericArguments().Any(LeaksInfrastructure);

        return false;
    }
}
