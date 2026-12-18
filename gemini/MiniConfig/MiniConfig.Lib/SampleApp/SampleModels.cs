// SampleModels.cs (przykładowe klasy do testów)
namespace MiniConfig.Lib.SampleApp;

public interface IRetryConfig { int MaxAttempts { get; } bool Exponential { get; } }
public interface IDbConfig { string Host { get; } int Port { get; } IRetryConfig Retry { get; } string Environment { get; set; } }
public interface IAppConfig { IDbConfig Db { get; } }

[ConfigSection(typeof(IRetryConfig), Cached = true)]
public class RetryConfig(int maxAttempts, bool exponential) : IRetryConfig
{
    public int MaxAttempts { get; } = maxAttempts;
    public bool Exponential { get; } = exponential;
}

[ConfigSection(typeof(IDbConfig))]
public class DbConfig(string host, int port, IRetryConfig retry) : IDbConfig
{
    public string Host { get; } = host;
    public int Port { get; } = port;
    public IRetryConfig Retry { get; } = retry;

    [Setting("env")]
    public string Environment { get; set; } = string.Empty;
}

[ConfigSection(typeof(IAppConfig), Cached = true)]
public class AppConfig(IDbConfig db) : IAppConfig
{
    public IDbConfig Db { get; } = db;
}

// Do Bonusu:
[ConfigSection(typeof(NodeAConfig))]
public class NodeAConfig(NodeBConfig b) { public NodeBConfig B { get; } = b; }

[ConfigSection(typeof(NodeBConfig))]
public class NodeBConfig(NodeAConfig a) { public NodeAConfig A { get; } = a; }