using UnityEngine;

[CreateAssetMenu(menuName = "Minigame/MemoryFeedback", fileName = "MemoryFeedback")]
public class MemoryFeedback : ScriptableObject
{
    [System.Serializable]
    public class FeedbackEntry
    {
        public string cardName;
        public MemoryType correctMemoryType;
        [TextArea] public string correctFeedback;

        [System.Serializable]
        public class WrongDrop
        {
            public MemoryType wrongMemoryType;
            [TextArea] public string[] feedbacks;
        }
        public WrongDrop[] wrongDrops;
    }


    public FeedbackEntry[] feedbacks;

    public FeedbackEntry GetFeedback(string cardName, MemoryType dropZone)
    {
        foreach (var f in feedbacks) {
            if (f.cardName == cardName && f.correctMemoryType == dropZone)
                return f;
            Debug.Log($"Comparando cardName '{cardName}' con '{f.cardName}' con'{f.correctMemoryType}'");
        }
        return null;
    }

    public FeedbackEntry GetFeedbackEntryByName(string cardName)
    {
        foreach (var f in feedbacks)
            if (f.cardName == cardName)
                return f;
        return null;
    }

}
