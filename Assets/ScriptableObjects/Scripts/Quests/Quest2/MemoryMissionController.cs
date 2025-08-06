using UnityEngine;

public class MemoryMissionController : Singleton<MemoryMissionController>
{
    public enum MissionStep { NotStarted, Started, TalkedToDrBit, MinigameStarted, MinigameCompleted }
    public MissionStep currentStep = MissionStep.NotStarted;

    public void StartMission()
    {
        currentStep = MissionStep.Started;
        Debug.Log("Misión de memoria iniciada.");
    }

    public void OnDrBitTalked()
    {
        currentStep = MissionStep.TalkedToDrBit;
        Debug.Log("Has hablado con Dr. Bit. Ahora debes acercarte al PC sobre el procesador.");

        CpuMissionController.Instance.StartCpuMission();

    }

    public bool CanStartMinigame()
    {
        return currentStep >= MissionStep.TalkedToDrBit;
    }


    public void OnMinigameStarted()
    {
        currentStep = MissionStep.MinigameStarted;
        Debug.Log("Minijuego iniciado.");
    }

    public void OnMinigameCompleted(bool success)
    {
        currentStep = MissionStep.MinigameCompleted;
        Debug.Log("Minijuego completado. ¿Éxito?: " + success);
    }

    public void ShowDrBitDialogueAfterShake()
    {
        NPCDialogue dialogue = ScriptableObject.CreateInstance<NPCDialogue>();
        dialogue.Greeting = "¡Alerta piloto! El núcleo arde: llegan ráfagas de instrucciones concurrentes y tu criterio es vital para evitar cuellos de botella y sostener el ritmo del procesador.";
        dialogue.Lines = new DialogueLine[] {
            new DialogueLine { Text = "Clasifica cada instrucción en su fase. El ciclo de la CPU es ordenado: Fetch (traer), Decode (interpretar), Execute (actuar). Si fallas, el CPI sube y la sobrecarga se multiplica." },
            new DialogueLine { Text = "FETCH: la CPU lee la próxima orden en memoria, aún sin revelar su intención. Es como recibir un mensaje cerrado: detecta esta fase al ver que solo se copia la instrucción al buffer de entrada." },
            new DialogueLine { Text = "DECODE: la orden se abre y se traduce a micro-operaciones; se decide qué registros, ALU o buses se usarán. Es como leer el mensaje y planear el paso a paso. Señálalo al notar la traducción." },
            new DialogueLine { Text = "EXECUTE: se disparan cálculos, saltos o movimientos de datos; los transistores hacen el trabajo pesado. Es el momento de actuar, nada más analizar." },
            new DialogueLine { Text = "Para medir tu éxito usamos el CPI, Ciclos Por Instrucción: promedia cuántos pulsos de reloj necesita cada orden. Si clasificas mal y la tubería se detiene, el CPI crece y el juego lo mostrará con retrasos." },
            new DialogueLine { Text = "Observa cada instrucción que aparece, decide rápido su fase y selecciona el área correcta. Anticipar la siguiente fase evita “burbujas”, pausas inútiles que desperdician tiempo de procesador." },
            new DialogueLine { Text = "Cada acierto mantiene la tubería fluida y baja el CPI; tus reflejos ayudan a que la CPU siga a gigahercios. Apunta a una racha perfecta y verás la barra de rendimiento iluminarse." }
            
        };
        dialogue.Goodbye = "¿Listo para optimizar? Respira, sincroniza con el reloj y demuestra que entiendes Fetch-Decode-Execute. ¡Comienza y salva al procesador!";

        AreaDialogueManager.Instance.ShowDialogue(dialogue, () => {
            CpuMissionController.Instance.StartCpuMission();
        });
    }
}