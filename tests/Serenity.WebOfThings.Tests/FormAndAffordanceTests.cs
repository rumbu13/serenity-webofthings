using Serenity.WebOfThings.Affordances;
using Serenity.WebOfThings.Forms;
using Serenity.WebOfThings.Schemas;

namespace Serenity.WebOfThings.Tests;

public class FormAndAffordanceTests
{
    [Theory]
    [InlineData(true, true, true, 3)]
    [InlineData(true, false, false, 1)]
    [InlineData(false, true, false, 1)]
    [InlineData(false, false, false, 0)]
    public void FromPropertyAccess_MapsOnlyRequestedOperations(
        bool readable,
        bool writable,
        bool observable,
        int expectedCount
    )
    {
        var operations = FormOperationExtensions.FromPropertyAccess(readable, writable, observable);

        Assert.Equal(expectedCount, operations.ToOpList().Count);
        Assert.Equal(readable, operations.HasFlag(FormOperation.ReadProperty));
        Assert.Equal(writable, operations.HasFlag(FormOperation.WriteProperty));
        Assert.Equal(observable, operations.HasFlag(FormOperation.ObserveProperty));
    }

    [Fact]
    public void FormFactories_CreateExpectedOperations()
    {
        var read = Form.Read("/status", observable: true);
        var readWrite = Form.ReadWrite("/level");
        var write = Form.Write("/level");
        var invoke = Form.Invoke("/restart");
        var subscribe = Form.Subscribe("/events/status");

        Assert.Equal(["readproperty", "observeproperty"], read.Op);
        Assert.Equal(["readproperty", "writeproperty"], readWrite.Op);
        Assert.Equal(["writeproperty"], write.Op);
        Assert.Equal(["invokeaction"], invoke.Op);
        Assert.Equal(["subscribeevent"], subscribe.Op);
    }

    [Fact]
    public void AffordanceUriVariableHelpers_AddAndDetectVariables()
    {
        var action = AffordanceExtensions.CreateAction("/devices/{deviceId}/set/{level}")
            .WithUriVariable("deviceId", DataSchemaExtensions.FromString())
            .WithForm(Form.Invoke("/alternate/{deviceId}"));

        Assert.Equal(["level"], action.FindUnboundUriVariables());
        Assert.True(action.UriVariables!.ContainsKey("deviceId"));
        Assert.Equal(2, action.Forms.Count);
    }
}
