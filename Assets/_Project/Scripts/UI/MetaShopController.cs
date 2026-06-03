using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Panel de tienda de meta-progresión. Se construye proceduralmente con UIFactory.
/// Añadir al Canvas de MainMenu y referenciar desde MainMenuController.
/// </summary>
public class MetaShopController : MonoBehaviour
{
    private GameObject       _panel;
    private TextMeshProUGUI  _coinsLabel;
    private UpgradeRowUI[]   _rows;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Start()
    {
        BuildUI();
    }

    // ---------------------------------------------------------------
    // API pública
    // ---------------------------------------------------------------

    public void Show()
    {
        Refresh();
        _panel.SetActive(true);
        _panel.transform.SetAsLastSibling();
    }

    public void Hide() => _panel.SetActive(false);

    // ---------------------------------------------------------------
    // Construcción de UI
    // ---------------------------------------------------------------

    private void BuildUI()
    {
        _panel = UIFactory.CreateOverlay(transform);
        _panel.name = "MetaShopPanel";
        _panel.SetActive(false);

        var box = UIFactory.CreateBox(_panel.transform, new Vector2(560f, 560f));

        // Título
        var title = UIFactory.CreateLabel(box.transform, "MEJORAS PERMANENTES", 30, isTitle: true);
        PlaceAnchored(title, new Vector2(0f, 1f), new Vector2(0f, -22f), new Vector2(0f, 50f));

        // Monedas
        _coinsLabel = UIFactory.CreateLabel(box.transform, "", 22, isTitle: false);
        _coinsLabel.color = new Color(1f, 0.85f, 0.2f);
        PlaceAnchored(_coinsLabel, new Vector2(0f, 1f), new Vector2(0f, -68f), new Vector2(0f, 32f));

        // Filas de upgrades
        _rows = new UpgradeRowUI[MetaProgression.Upgrades.Length];
        for (int i = 0; i < MetaProgression.Upgrades.Length; i++)
        {
            float y = -115f - i * 72f;
            _rows[i] = CreateUpgradeRow(box.transform, MetaProgression.Upgrades[i], y);
        }

        // Botón cerrar
        var closeBtn = UIFactory.CreateButton(box.transform, "VOLVER", UIFactory.ButtonType.Secondary, Hide);
        var closeRect = closeBtn.GetComponent<RectTransform>();
        closeRect.anchorMin        = new Vector2(0.5f, 0f);
        closeRect.anchorMax        = new Vector2(0.5f, 0f);
        closeRect.pivot            = new Vector2(0.5f, 0f);
        closeRect.anchoredPosition = new Vector2(0f, 18f);
        closeRect.sizeDelta        = new Vector2(200f, 50f);
    }

    private static void PlaceAnchored(Component c, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var rt = c.GetComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0f, anchor.y);
        rt.anchorMax        = new Vector2(1f, anchor.y);
        rt.pivot            = new Vector2(0.5f, anchor.y);
        rt.anchoredPosition = pos;
        rt.sizeDelta        = size;
    }

    private UpgradeRowUI CreateUpgradeRow(Transform parent, MetaUpgrade upgrade, float yPos)
    {
        var theme = UITheme.Instance;

        var row = new GameObject($"Row_{upgrade.Name}");
        row.transform.SetParent(parent, false);
        var rowRect = row.AddComponent<RectTransform>();
        rowRect.anchorMin        = new Vector2(0f, 1f);
        rowRect.anchorMax        = new Vector2(1f, 1f);
        rowRect.pivot            = new Vector2(0.5f, 1f);
        rowRect.anchoredPosition = new Vector2(0f, yPos);
        rowRect.sizeDelta        = new Vector2(-40f, 64f);

        var bg = row.AddComponent<Image>();
        bg.color = new Color(0.12f, 0.1f, 0.18f, 1f);

        // Nombre + descripción (izquierda)
        var nameGo = new GameObject("Name");
        nameGo.transform.SetParent(row.transform, false);
        var nameRect = nameGo.AddComponent<RectTransform>();
        nameRect.anchorMin        = new Vector2(0f, 0.5f);
        nameRect.anchorMax        = new Vector2(0.5f, 0.5f);
        nameRect.pivot            = new Vector2(0f, 0.5f);
        nameRect.anchoredPosition = new Vector2(10f, 0f);
        nameRect.sizeDelta        = new Vector2(0f, 60f);
        var nameTmp = nameGo.AddComponent<TextMeshProUGUI>();
        nameTmp.text      = $"<b>{upgrade.Name}</b>\n<size=14><color=#aaaaaa>{upgrade.Description}</color></size>";
        nameTmp.fontSize  = 18;
        nameTmp.alignment = TextAlignmentOptions.Left;
        nameTmp.color     = Color.white;
        if (theme?.fontBody != null) nameTmp.font = theme.fontBody;

        // Nivel (centro)
        var levelGo = new GameObject("Level");
        levelGo.transform.SetParent(row.transform, false);
        var levelRect = levelGo.AddComponent<RectTransform>();
        levelRect.anchorMin        = new Vector2(0.5f, 0.5f);
        levelRect.anchorMax        = new Vector2(0.5f, 0.5f);
        levelRect.pivot            = new Vector2(0.5f, 0.5f);
        levelRect.anchoredPosition = Vector2.zero;
        levelRect.sizeDelta        = new Vector2(80f, 60f);
        var levelTmp = levelGo.AddComponent<TextMeshProUGUI>();
        levelTmp.fontSize  = 18;
        levelTmp.alignment = TextAlignmentOptions.Center;
        levelTmp.color     = theme != null ? theme.colorAccent : new Color(0.85f, 0.6f, 1f);
        if (theme?.fontBody != null) levelTmp.font = theme.fontBody;

        // Botón comprar (derecha)
        var buyBtn = UIFactory.CreateButton(row.transform, "COMPRAR", UIFactory.ButtonType.Primary);
        var buyRect = buyBtn.GetComponent<RectTransform>();
        buyRect.anchorMin        = new Vector2(1f, 0.5f);
        buyRect.anchorMax        = new Vector2(1f, 0.5f);
        buyRect.pivot            = new Vector2(1f, 0.5f);
        buyRect.anchoredPosition = new Vector2(-8f, 0f);
        buyRect.sizeDelta        = new Vector2(130f, 44f);

        var btnImg = buyBtn.GetComponent<Image>();
        var btnTmp = buyBtn.GetComponentInChildren<TextMeshProUGUI>();
        if (btnTmp != null) btnTmp.fontSize = 17;

        var rowUI = new UpgradeRowUI(upgrade, levelTmp, btnTmp, buyBtn, btnImg);
        buyBtn.onClick.AddListener(() => OnBuyClicked(rowUI));

        return rowUI;
    }

    // ---------------------------------------------------------------
    // Lógica
    // ---------------------------------------------------------------

    private void OnBuyClicked(UpgradeRowUI row)
    {
        if (row.Upgrade.TryPurchase())
            Refresh();
    }

    private void Refresh()
    {
        _coinsLabel.text = $"MONEDAS: {MetaProgression.Coins}";
        foreach (var row in _rows)
            row.Refresh();
    }

    // ---------------------------------------------------------------
    // Helper interno
    // ---------------------------------------------------------------

    private class UpgradeRowUI
    {
        public MetaUpgrade      Upgrade;
        private TextMeshProUGUI _levelLabel;
        private TextMeshProUGUI _btnLabel;
        private Button          _btn;
        private Image           _btnImg;

        public UpgradeRowUI(MetaUpgrade upgrade, TextMeshProUGUI levelLabel,
            TextMeshProUGUI btnLabel, Button btn, Image btnImg)
        {
            Upgrade     = upgrade;
            _levelLabel = levelLabel;
            _btnLabel   = btnLabel;
            _btn        = btn;
            _btnImg     = btnImg;
        }

        public void Refresh()
        {
            int lvl = Upgrade.CurrentLevel;
            _levelLabel.text = $"Nv. {lvl}/{Upgrade.MaxLevel}";

            if (Upgrade.IsMaxed)
            {
                if (_btnLabel != null) _btnLabel.text = "MAX";
                if (_btnImg   != null) _btnImg.color  = new Color(0.2f, 0.5f, 0.2f, 1f);
                _btn.interactable = false;
            }
            else
            {
                bool canAfford = MetaProgression.Coins >= Upgrade.NextCost;
                if (_btnLabel != null) _btnLabel.text = $"{Upgrade.NextCost}";
                if (_btnImg   != null)
                    _btnImg.color = canAfford
                        ? Color.white
                        : new Color(0.5f, 0.5f, 0.5f, 1f);
                _btn.interactable = canAfford;
            }
        }
    }
}
