using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace KutuphaneSistemi;

public class TurkceEditorMetinleri : Localizer
{
    public override string GetLocalizedString(StringId id) => id switch
    {
        StringId.XtraMessageBoxOkButtonText => "Tamam",
        StringId.XtraMessageBoxCancelButtonText => "İptal",
        StringId.XtraMessageBoxYesButtonText => "Evet",
        StringId.XtraMessageBoxNoButtonText => "Hayır",
        StringId.XtraMessageBoxAbortButtonText => "Durdur",
        StringId.XtraMessageBoxRetryButtonText => "Yeniden dene",
        StringId.XtraMessageBoxIgnoreButtonText => "Yoksay",
        _ => base.GetLocalizedString(id)
    };
}

public class TurkceGridMetinleri : GridLocalizer
{
    public override string GetLocalizedString(GridStringId id) => id switch
    {
        GridStringId.FindControlFindButton => "Bul",
        GridStringId.FindControlClearButton => "Temizle",
        GridStringId.FindNullPrompt => "Aranacak metni yazın...",
        GridStringId.GridGroupPanelText => "Gruplamak için bir sütun başlığını buraya sürükleyin",
        _ => base.GetLocalizedString(id)
    };
}
