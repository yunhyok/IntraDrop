using IntraDrop.UI;
using Xunit;

namespace IntraDrop.Tests;

public sealed class ExcelInteractionTests
{
    [Fact]
    public void ExcelCopyStaysLocalAcrossFocusChangesOwnerExitAndWindowsClipboardUpdates()
    {
        var guard = new ExcelClipboardGuard();
        Assert.True(guard.Observe(1, "EXCEL", true));
        Assert.True(guard.Observe(2, "EXCEL", false));
        Assert.True(guard.Observe(3, null, false)); // Rendered formats remain as the owner exits.
        Assert.True(guard.Observe(3, null, false));
        Assert.False(guard.Observe(4, null, false));
        Assert.True(guard.Observe(5, "SVCHOST", true));
        Assert.True(guard.Observe(5, "SVCHOST", false));
        Assert.True(guard.IsLocal(5));
        Assert.False(guard.Observe(6, "SVCHOST", false));
        Assert.False(guard.IsLocal(6));
        Assert.True(guard.Observe(7, null, true));
        Assert.False(guard.Observe(8, "NOTEPAD", true));
        Assert.True(guard.Observe(9, "EXCEL", false));
        guard.Clear();
        Assert.False(guard.IsLocal(9));
        Assert.False(guard.Observe(10, null, false));
        Assert.True(guard.Observe(11, "TVNSERVER", true));
        Assert.True(guard.Observe(12, "TVNVIEWER", true));
        Assert.False(guard.Observe(13, "TVNSERVER", false));
    }

    [Theory]
    [InlineData("measured popup without GUI flags", "XLMAIN", "Net UI Tool Window", "NetUIHWND", 0u, false, false, true)]
    [InlineData("idle worksheet", "XLMAIN", "XLMAIN", "EXCEL7", 0u, false, false, false)]
    [InlineData("cell F2 edit", "XLMAIN", "XLMAIN", "EXCEL6", 0u, false, false, true)]
    [InlineData("menu mode", "XLMAIN", "XLMAIN", "EXCEL7", 0x04u, false, false, true)]
    [InlineData("system menu mode", "XLMAIN", "XLMAIN", "EXCEL7", 0x08u, false, false, true)]
    [InlineData("popup menu mode", "XLMAIN", "XLMAIN", "EXCEL7", 0x10u, false, false, true)]
    [InlineData("caret blink only", "XLMAIN", "XLMAIN", "EXCEL7", 0x01u, false, false, false)]
    [InlineData("mouse capture", "XLMAIN", "XLMAIN", "EXCEL7", 0u, true, false, true)]
    [InlineData("clipboard chord or held input", "XLMAIN", "XLMAIN", "EXCEL7", 0u, false, true, true)]
    [InlineData("unknown foreground class", "XLMAIN", "unexpected", "EXCEL7", 0u, false, false, true)]
    [InlineData("class names ignore case", "xlmain", "XlMain", "excel6", 0u, false, false, true)]
    [InlineData("idle Word document", "OpusApp", "OpusApp", "_WwG", 0u, false, false, false)]
    [InlineData("Word popup", "OpusApp", "Net UI Tool Window", "NetUIHWND", 0u, false, false, true)]
    [InlineData("idle PowerPoint slide", "PPTFrameClass", "PPTFrameClass", "mdiClass", 0u, false, false, false)]
    public void InteractionPolicyMatchesObservedOfficeStates(string scenario, string mainClass, string activeClass,
        string focusClass, uint guiFlags, bool hasMouseCapture, bool inputHeld, bool expected)
    {
        Assert.True(expected == ClipboardReader.IsOfficeInteraction(
            mainClass, activeClass, focusClass, guiFlags, hasMouseCapture, inputHeld), scenario);
    }
}
