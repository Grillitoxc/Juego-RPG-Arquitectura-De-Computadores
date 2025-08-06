using UnityEngine;

public class CharacterExperience : MonoBehaviour
{
    [SerializeField] private int _maxLevel;
    [SerializeField] private int _expBase;
    [SerializeField] private int _incrementValue;

    public int _level { get; set; }

    private float _actualExp;
    private float _requiredExp;


    void Start()
    {
        _level = 1;
        _requiredExp = _expBase;
        UpdateExperienceBar();
    }

    public void AddExperience(float exp)
    {
        if (exp > 0f)
        {
            float expToLevel = _requiredExp - _actualExp;
            if (exp >= expToLevel)
            {
                exp -= expToLevel;
                LevelUp();
                AddExperience(exp);
            } 
            else
            {
                _actualExp += exp;
                if (_actualExp == _requiredExp)
                {
                    LevelUp();
                }
            }
        }

        UpdateExperienceBar();
    }

    private void LevelUp()
    {
        if (_level < _maxLevel)
        {
            _level++;
            _actualExp = 0f;
            _requiredExp *= _incrementValue;
        }
        else
        {
            Debug.Log("Max level reached!");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            AddExperience(2f);
            Debug.Log($"Level: {_level}, Actual Exp: {_actualExp}, Required Exp: {_requiredExp}");
        }
    }

    private void UpdateExperienceBar(){
        UIManager.Instance.UpdateExperience(_actualExp, _requiredExp);
    }
}
