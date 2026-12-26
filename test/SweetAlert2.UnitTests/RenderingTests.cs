using Xunit;

namespace RazorKit.SweetAlert2.UnitTests;

public class RenderingTests
{
    [Fact]
    public void FireCombinesDefaultsAndResultHandler()
    {
        var alert = RKHelperExtensions.Swal(null).Mixin(d => d.Toast(true)).TitleText("Done").Then("app.done");
        Assert.StartsWith("Swal.mixin({\"toast\":true}).fire(", alert.Fire().ToString());
        Assert.EndsWith(".then(app.done);", alert.Fire().ToString());
        Assert.DoesNotContain("toast", alert.Render().ToString());
    }

    [Fact]
    public void PlainTextIsEscapedAndHandlerMustBeNamed()
    {
        var alert = RKHelperExtensions.Swal(null).TitleText("</script>");
        Assert.DoesNotContain("</script>", alert.Fire().ToString());
        Assert.Throws<ArgumentException>(() => alert.Then("run()"));
    }
}
