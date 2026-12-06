using LogHub.Configuration;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using Microsoft.Extensions.DependencyInjection;

namespace LogHub.Tests;

[TestFixture]
public sealed class ConfigServiceTests
{
    private const string OrderDependentKey = "lab5:order-dependent-value";

    [Test]
    public void ClassicSingleton_ReadsAndWritesValues()
    {
        var service = ClassicConfigService.Instance();
        service.SetValue("lab5:classic-basic", "saved");

        NUnit.Framework.Assert.That(service.GetValue("lab5:classic-basic"), Is.EqualTo("saved"));
        NUnit.Framework.Assert.That(ClassicConfigService.Instance(), Is.SameAs(service));
    }

    [Test, Order(1)]
    public void ClassicSingleton_LeavesSharedStateForTheNextTest()
    {
        ClassicConfigService.Instance().SetValue(OrderDependentKey, "written by another test");
    }

    // Remove Ignore temporarily to reproduce the order dependency:
    // this test passes alone in a fresh test process, but fails after the test above.
    [Test, Order(2), Ignore("Демонстрация общей памяти Singleton: тест проходит отдельно, но падает после записи в предыдущем тесте.")]
    public void ClassicSingleton_IsolatedCheck_ExpectsNoPreviousValue()
    {
        NUnit.Framework.Assert.That(
            ClassicConfigService.Instance().GetValue(OrderDependentKey),
            Is.Null);
    }

    [Test]
    public void LazySingleton_UsesOneSharedInstance()
    {
        var first = LazyConfigService.Instance();
        first.SetValue("lab5:lazy-value", "stored");

        NUnit.Framework.Assert.That(LazyConfigService.Instance(), Is.SameAs(first));
        NUnit.Framework.Assert.That(LazyConfigService.Instance().GetValue("lab5:lazy-value"), Is.EqualTo("stored"));
    }

    [Test]
    public void ContainerSingleton_IsSharedInsideProviderButNotGlobalAcrossProviders()
    {
        using var firstProvider = CreateProvider();
        var firstService = firstProvider.GetRequiredService<IConfigService>();
        firstService.SetValue("lab5:provider-value", "first provider");

        NUnit.Framework.Assert.That(
            firstProvider.GetRequiredService<IConfigService>(),
            Is.SameAs(firstService));

        using var secondProvider = CreateProvider();
        var secondService = secondProvider.GetRequiredService<IConfigService>();

        NUnit.Framework.Assert.That(secondService, Is.Not.SameAs(firstService));
        NUnit.Framework.Assert.That(secondService.GetValue("lab5:provider-value"), Is.Null);
    }

    private static ServiceProvider CreateProvider()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonStream(new MemoryStream(System.Text.Encoding.UTF8.GetBytes("{}")))
            .Build();
        return new ServiceCollection()
            .AddSingleton<IConfiguration>(configuration)
            .AddSingleton<IConfigService, ConfigService>()
            .BuildServiceProvider();
    }
}
