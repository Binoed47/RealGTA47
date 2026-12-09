using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TaskSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject[] tasks;
    [SerializeField] private int startTaskIndex;

    private int currentIndex;

    private void Start()
    {
        SwitchTask(startTaskIndex);
    }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null)
            return;

        for (int i = 0; i < tasks.Length && i < 9; i++)
        {
            Key key = Key.Digit1 + i;
            if (Keyboard.current[key].wasPressedThisFrame)
            {
                SwitchTask(i);
                break;
            }
        }
#else
        for (int i = 0; i < tasks.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SwitchTask(i);
                break;
            }
        }
#endif
    }

    public void SwitchTask(int index)
    {
        if (tasks == null || tasks.Length == 0)
            return;

        if (index < 0 || index >= tasks.Length)
            return;

        currentIndex = index;

        for (int i = 0; i < tasks.Length; i++)
        {
            if (tasks[i] != null)
            {
                tasks[i].SetActive(i == currentIndex);
            }
        }
    }

    public void NextTask()
    {
        if (tasks == null || tasks.Length == 0)
            return;

        SwitchTask((currentIndex + 1) % tasks.Length);
    }
}
