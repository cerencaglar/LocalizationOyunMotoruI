using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class Kontroller : MonoBehaviour
{
    [SerializeField] private LocalizeStringEvent panelMetni;
    public void KeyDegistir(string yeniKey)
    {
        panelMetni.StringReference.TableEntryReference = yeniKey;
        panelMetni.RefreshString();
    }

    public void DilDegistir()
    {
        var diller = LocalizationSettings.AvailableLocales.Locales;
        var aktifDil = LocalizationSettings.SelectedLocale;

        if (diller[0] == aktifDil)
        {
            LocalizationSettings.SelectedLocale = diller[1];
        }
        else
        {
            LocalizationSettings.SelectedLocale = diller[0];
        }
    }
}
