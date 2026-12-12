using System;
using System.Threading.Tasks;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Blazor.Extensions.EventCallback.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class EventCallbackExtensionTests : HostedUnitTest
{
    public EventCallbackExtensionTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task Empty_callbacks_complete_and_bound_callbacks_receive_the_value()
    {
        var empty = default(Microsoft.AspNetCore.Components.EventCallback<int>);
        if (!empty.InvokeIfHasDelegate(1).IsCompletedSuccessfully)
            throw new InvalidOperationException("Empty callback should complete synchronously.");

        int seen = 0;
        var callback = Microsoft.AspNetCore.Components.EventCallback.Factory.Create<int>(this, (int value) => { seen = value; });
        await callback.InvokeIfHasDelegate(42);
        await Assert.That(seen).IsEqualTo(42);
    }
}
