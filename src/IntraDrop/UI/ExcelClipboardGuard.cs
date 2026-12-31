namespace IntraDrop.UI;

internal sealed class ExcelClipboardGuard
{
    private bool _excelOwned;
    private uint? _localSequence;

    public bool Observe(uint sequence, string? owner, bool excelInForeground)
    {
        // Windows or a VNC bridge can republish Excel data. Windows can retain formats when Excel exits.
        bool local = _localSequence == sequence || owner == "EXCEL" ||
            (excelInForeground && owner is "SVCHOST" or "TVNSERVER" or "TVNVIEWER" or null) ||
            (_excelOwned && owner == null);
        _excelOwned = owner == "EXCEL";
        _localSequence = local ? sequence : null;
        return local;
    }

    public bool IsLocal(uint sequence) => _localSequence == sequence;

    public void Clear()
    {
        _excelOwned = false;
        _localSequence = null;
    }
}
