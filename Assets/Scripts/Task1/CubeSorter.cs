using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CubeSorter : MonoBehaviour
{
    [SerializeField] private Transform[] cubes;
    [SerializeField] private Vector3 lineStart = Vector3.zero;
    [SerializeField] private float spacing = 1.5f;
    [SerializeField] private bool sortOnStart = true;

    private Vector3[] initialPositions;

    private void Awake()
    {
        if (cubes == null)
            return;

        initialPositions = new Vector3[cubes.Length];
        for (int i = 0; i < cubes.Length; i++)
        {
            if (cubes[i] != null)
            {
                initialPositions[i] = cubes[i].position;
            }
        }
    }

    private void Start()
    {
        if (sortOnStart)
        {
            SortAndArrange();
        }
    }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SortAndArrange();
        }
#else
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SortAndArrange();
        }
#endif
    }

    public void SortAndArrange()
    {
        if (cubes == null || cubes.Length == 0)
            return;

        Transform[] sorted = (Transform[])cubes.Clone();

        for (int i = 0; i < sorted.Length - 1; i++)
        {
            for (int j = 0; j < sorted.Length - 1 - i; j++)
            {
                if (GetSize(sorted[j]) < GetSize(sorted[j + 1]))
                {
                    Transform temp = sorted[j];
                    sorted[j] = sorted[j + 1];
                    sorted[j + 1] = temp;
                }
            }
        }

        float currentX = lineStart.x;

        for (int i = 0; i < sorted.Length; i++)
        {
            Transform cube = sorted[i];
            float halfWidth = cube.localScale.x * 0.5f;

            if (i > 0)
            {
                currentX += halfWidth;
            }

            Vector3 pos = new Vector3(currentX, lineStart.y + cube.localScale.y * 0.5f, lineStart.z);
            cube.position = pos;

            currentX += halfWidth + spacing;
        }
    }

    public void ResetCubes()
    {
        if (cubes == null || initialPositions == null)
            return;

        for (int i = 0; i < cubes.Length; i++)
        {
            if (cubes[i] != null)
            {
                cubes[i].position = initialPositions[i];
            }
        }
    }

    private float GetSize(Transform cube)
    {
        Vector3 s = cube.localScale;
        return s.x * s.y * s.z;
    }
}
