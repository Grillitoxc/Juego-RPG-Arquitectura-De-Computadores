using UnityEngine;

[CreateAssetMenu(menuName = "Minigame/InstructionData", fileName = "InstructionData")]
public class InstructionData : ScriptableObject
{
    [System.Serializable]
    public class Instruction
    {
        [TextArea] public string text;
        public InstructionStage correctStage;
        [TextArea] public string feedbackCorrecto;
        [TextArea] public string feedbackIncorrecto;
    }

    public Instruction[] instructions;
}
