using System.Reflection;
using MiniTest.Attributes;

namespace MiniTestRunner;

class TestMethod
{
    public required MethodInfo Method { get; init; }
    public int Priority { get; init; }
    public string? Description { get; init; }
    public List<DataRowAttribute> DataRows { get; init; } = [];
}

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            PrintWarning("Nie podano ścieżek do zestawów (.dll) z testami.");
            return;
        }

        foreach (var arg in args)
        {
            string fullPath = Path.GetFullPath(arg);
            TestLoadContext? context = null;

            try
            {
                context = new TestLoadContext(fullPath);
                var assembly = context.LoadFromAssemblyPath(fullPath);

                int assemblyPassed = 0;
                int assemblyFailed = 0;

                foreach (var type in assembly.GetTypes().OrderBy(t => t.FullName))
                {
                    if (!type.IsDefined(typeof(TestClassAttribute)))
                    {
                        continue;
                    }

                    if (type.IsAbstract || type.GetConstructor(Type.EmptyTypes) is null)
                    {
                        PrintWarning($"Pominięto klasę {type.Name}: brak publicznego konstruktora bezparametrowego lub klasa jest abstrakcyjna.");
                        continue;
                    }

                    MethodInfo? before = null;
                    MethodInfo? after = null;
                    List<TestMethod> metody = [];

                    foreach (var method in type.GetMethods())
                    {
                        if (!method.IsDefined(typeof(TestMethodAttribute)))
                        {
                            if (method.IsDefined(typeof(BeforeEachAttribute)))
                            {
                                if (method.GetParameters().Length != 0)
                                {
                                    PrintWarning($"Pominięto BeforeEach w {type.Name}.{method.Name}: metoda nie może mieć parametrów.");
                                }
                                else if (before is not null)
                                {
                                    PrintWarning($"Pominięto duplikat BeforeEach w {type.Name}.{method.Name}.");
                                }
                                else
                                {
                                    before = method;
                                }
                            }
                            else if (method.IsDefined(typeof(AfterEachAttribute)))
                            {
                                if (method.GetParameters().Length != 0)
                                {
                                    PrintWarning($"Pominięto AfterEach w {type.Name}.{method.Name}: metoda nie może mieć parametrów.");
                                }
                                else if (after is not null)
                                {
                                    PrintWarning($"Pominięto duplikat AfterEach w {type.Name}.{method.Name}.");
                                }
                                else
                                {
                                    after = method;
                                }
                            }

                            continue;
                        }

                        var dataRows = method.GetCustomAttributes<DataRowAttribute>().ToList();
                        List<DataRowAttribute> validRows = [];

                        if (dataRows.Count == 0)
                        {
                            if (method.GetParameters().Length != 0)
                            {
                                PrintWarning($"Pominięto {type.Name}.{method.Name}: metoda wymaga parametrów, ale brak DataRow.");
                                continue;
                            }
                        }
                        else
                        {
                            foreach (var row in dataRows)
                            {
                                object?[] rowData = row.Objects ?? [null];
                                if (!AreParametersValid(method, rowData))
                                {
                                    PrintWarning($"Pominięto DataRow w {type.Name}.{method.Name}: niezgodne parametry.");
                                    continue;
                                }

                                validRows.Add(row);
                            }

                            if (validRows.Count == 0)
                            {
                                continue;
                            }
                        }

                        metody.Add(new TestMethod
                        {
                            Method = method,
                            Priority = method.GetCustomAttribute<PriorityAttribute>()?.Priority ?? 0,
                            Description = method.GetCustomAttribute<DescriptionAttribute>()?.Description,
                            DataRows = validRows
                        });
                    }

                    metody = metody
                        .OrderBy(item => item.Priority)
                        .ThenBy(item => item.Method.Name)
                        .ToList();

                    int classPassed = 0;
                    int classFailed = 0;

                    Console.WriteLine($"Running tests from class {type.FullName}...");
                    string? classDescription = type.GetCustomAttribute<DescriptionAttribute>()?.Description;
                    if (!string.IsNullOrEmpty(classDescription))
                    {
                        Console.WriteLine(classDescription);
                    }

                    foreach (var testMethod in metody)
                    {
                        if (testMethod.DataRows.Count > 0)
                        {
                            Console.WriteLine(testMethod.Method.Name);
                            foreach (var row in testMethod.DataRows)
                            {
                                object?[] rowData = row.Objects ?? [null];
                                var (passed, error) = RunSingleTest(type, before, testMethod.Method, after, rowData);

                                string label = !string.IsNullOrEmpty(row.Description)
                                    ? $"- {row.Description}"
                                    : $"- {string.Join(", ", rowData.Select(o => o ?? "null"))}";

                                PrintTestResult(label, passed, error);
                                if (passed) classPassed++; else classFailed++;
                            }
                        }
                        else
                        {
                            var (passed, error) = RunSingleTest(type, before, testMethod.Method, after, null);
                            PrintTestResult(testMethod.Method.Name, passed, error);
                            if (passed) classPassed++; else classFailed++;
                        }

                        if (!string.IsNullOrEmpty(testMethod.Description))
                        {
                            Console.WriteLine(testMethod.Description);
                        }
                    }

                    PrintSummary(classPassed, classFailed);
                    Console.WriteLine(new string('#', 80));

                    assemblyPassed += classPassed;
                    assemblyFailed += classFailed;
                }

                Console.WriteLine($"Summary of running tests from {assembly.GetName().Name}:");
                PrintSummary(assemblyPassed, assemblyFailed);
            }
            catch (Exception ex)
            {
                PrintWarning($"Nie udało się załadować zestawu '{arg}': {ex.Message}");
            }
            finally
            {
                context?.Unload();
            }
        }
    }

    static bool AreParametersValid(MethodInfo method, object?[] data)
    {
        var parameters = method.GetParameters();
        if (parameters.Length != data.Length)
        {
            return false;
        }

        for (int i = 0; i < parameters.Length; i++)
        {
            var expectedType = parameters[i].ParameterType;
            if (data[i] is null)
            {
                if (expectedType.IsValueType && Nullable.GetUnderlyingType(expectedType) is null)
                {
                    return false;
                }
            }
            else if (!expectedType.IsInstanceOfType(data[i]))
            {
                return false;
            }
        }

        return true;
    }

    static (bool Passed, string? ErrorMessage) RunSingleTest(
        Type type, MethodInfo? before, MethodInfo testMethod, MethodInfo? after, object?[]? parameters)
    {
        object? instance = null;
        bool passed = false;
        string? errorMessage = null;

        try
        {
            instance = Activator.CreateInstance(type);
            before?.Invoke(instance, null);
            testMethod.Invoke(instance, parameters);
            passed = true;
        }
        catch (TargetInvocationException ex)
        {
            errorMessage = ex.InnerException?.Message ?? ex.Message;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
        finally
        {
            if (instance is not null)
            {
                try
                {
                    after?.Invoke(instance, null);
                }
                catch (TargetInvocationException ex)
                {
                    passed = false;
                    errorMessage ??= $"AfterEach failed: {ex.InnerException?.Message ?? ex.Message}";
                }
                catch (Exception ex)
                {
                    passed = false;
                    errorMessage ??= $"AfterEach failed: {ex.Message}";
                }
            }
        }

        return (passed, errorMessage);
    }

    static void PrintWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[WARNING] {message}");
        Console.ResetColor();
    }

    static void PrintTestResult(string label, bool passed, string? errorMessage)
    {
        Console.Write($"{label,-60}: ");
        Console.ForegroundColor = passed ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine(passed ? "PASSED" : "FAILED");
        Console.ResetColor();

        if (!passed && !string.IsNullOrEmpty(errorMessage))
        {
            Console.WriteLine(errorMessage);
        }
    }

    static void PrintSummary(int passed, int failed)
    {
        int total = passed + failed;
        Console.WriteLine(new string('*', 30));
        Console.WriteLine($"* Test passed: {passed,5} / {total,-5} *");
        Console.WriteLine($"* Failed:      {failed,5}         *");
        Console.WriteLine(new string('*', 30));
    }
}