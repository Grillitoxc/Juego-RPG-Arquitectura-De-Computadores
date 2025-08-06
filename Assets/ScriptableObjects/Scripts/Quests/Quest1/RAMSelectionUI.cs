using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class RAMSelectionUI : Singleton<RAMSelectionUI>
{
    [SerializeField] private GameObject panel; 
    [SerializeField] private GameObject panelBody;

    [SerializeField] private Button ramButton1;
    [SerializeField] private Button ramButton2;
    [SerializeField] private Button ramButton3;
    [SerializeField] private TextMeshProUGUI label1;
    [SerializeField] private TextMeshProUGUI label2;
    [SerializeField] private TextMeshProUGUI label3;

    private Action<string> onRAMSelectedCallback;

    private readonly string[] ramTexts = {
        "4 GB, 3200MHz",
        "16 GB, 2400MHz",
        "8 GB, 3600MHz"
    };

    private void Awake()
    {
        if (panelBody != null) panelBody.SetActive(false);
    }

    private void Start() 
    {
        if (!panel || !ramButton1 || !ramButton2 || !ramButton3 || !label1 || !label2 || !label3)
        {
            Debug.LogError("Faltan referencias asignadas en RAMSelectionUI");
            return;
        }

        label1.text = ramTexts[0];
        label2.text = ramTexts[1];
        label3.text = ramTexts[2];

        ramButton1.onClick.AddListener(() => SelectRAM(ramTexts[0], ramButton1));
        ramButton2.onClick.AddListener(() => SelectRAM(ramTexts[1], ramButton2));
        ramButton3.onClick.AddListener(() => SelectRAM(ramTexts[2], ramButton3));
    }

    public void ShowOptions(Action<string> callback)
    {
        onRAMSelectedCallback = callback;
        panelBody.SetActive(true);
    }

    private void SelectRAM(string ram, Button buttonClicked)
    {
        onRAMSelectedCallback?.Invoke(ram);
    }

    public void HideCorrectOption(string correctRAM)
    {
        if (correctRAM == ramTexts[0]) ramButton1.gameObject.SetActive(false);
        if (correctRAM == ramTexts[1]) ramButton2.gameObject.SetActive(false);
        if (correctRAM == ramTexts[2]) ramButton3.gameObject.SetActive(false);
    }

    public void HidePanel()
    {
        panelBody.SetActive(false);
    }
}
