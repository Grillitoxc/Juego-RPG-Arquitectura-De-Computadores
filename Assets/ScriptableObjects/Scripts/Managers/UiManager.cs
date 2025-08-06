using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : Singleton<UIManager>
{
    [Header("Inventory Panel")]
    [SerializeField] private GameObject _inventoryPanel;

    [Header("Bar")]
    [SerializeField] private Image _experienceBar;
    
    [Header("Text")]
    [SerializeField] private TextMeshProUGUI _experienceText;

    private float _actualExperience;
    private float _requiredExperience;

    private void Update()
    {
        UpdateExperienceUI();

    }

    private void UpdateExperienceUI()
    {
        _experienceBar.fillAmount = Mathf.Lerp(_experienceBar.fillAmount, 
            _actualExperience / _requiredExperience, 10f * Time.deltaTime);

        _experienceText.text = $"{((_actualExperience/_requiredExperience) * 100 ):F2}%";

    }
    


    
    public void UpdateExperience(float currentExperience, float maxExperience)
    {
        _actualExperience = currentExperience;
        _requiredExperience= maxExperience;
    }


    #region Inventory Panel

    public void OpenCloseInventoryPanel()
    {
        _inventoryPanel.SetActive(!_inventoryPanel.activeSelf);
    }

    #endregion
}
