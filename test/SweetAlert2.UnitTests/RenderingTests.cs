using Xunit;

namespace RazorKit.SweetAlert2.UnitTests;

public class RenderingTests
{
    [Fact]
    public void AjaxUsesSafeJsonAndSupportsExplicitLoaderOverride()
    {
        var alert = RKHelperExtensions.Swal(null).AjaxConfirm("/confirm", "</script>", "token");
        var js = alert.Render().ToString();
        Assert.DoesNotContain("</script>", js);
        Assert.Contains("RequestVerificationToken", js);
        Assert.Contains("mode: 'same-origin'", js);
        Assert.Contains("\"showLoaderOnConfirm\": true", js);
        Assert.Contains("\"showLoaderOnConfirm\": false", alert.ShowLoaderOnConfirm(false).Render().ToString());
        Assert.Throws<ArgumentException>(() => alert.AjaxConfirm(""));
    }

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
