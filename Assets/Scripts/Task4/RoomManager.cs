using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [SerializeField] private RoomPanel roomPrefab;
    [SerializeField] private Transform gridContainer;
    [SerializeField] private TMP_InputField roomCountInput;
    [SerializeField] private RoomInfo[] rooms;

    private RoomInfo[] initialRooms;
    private RoomPanel[] panels = Array.Empty<RoomPanel>();

    private void Start()
    {
        if (rooms == null || rooms.Length == 0)
        {
            rooms = new[]
            {
                new RoomInfo(3, "Смит", true),
                new RoomInfo(5, "Иванов", false),
                new RoomInfo(7, "Петров", true),
                new RoomInfo(9, "Смит", false)
            };
        }

        SaveInitialState();
        RebuildUI();
    }

    public void SetRoomCount()
    {
        if (roomCountInput == null || !int.TryParse(roomCountInput.text, out int newCount) || newCount < 0)
            return;

        ResizeRooms(newCount);
    }

    public void AddRoom()
    {
        ResizeRooms(rooms.Length + 1);
    }

    public void RemoveLastRoom()
    {
        if (rooms.Length == 0)
            return;

        ResizeRooms(rooms.Length - 1);
    }

    public void ResetRooms()
    {
        rooms = new RoomInfo[initialRooms.Length];
        for (int i = 0; i < initialRooms.Length; i++)
        {
            rooms[i] = initialRooms[i].Clone();
        }

        RebuildUI();
    }

    public void RunAllActions()
    {
        PrintStatistics();
        ReverseResidents();
        RemoveRoomsDivisibleByThree();
        SwapLastPetResidentWithLowestRoom();
    }

    public void PrintStatistics()
    {
        int petsCount = 0;
        int smithCount = 0;
        int singleDigitCount = 0;

        for (int i = 0; i < rooms.Length; i++)
        {
            if (rooms[i].hasPet)
                petsCount++;

            if (string.Equals(rooms[i].residentName?.Trim(), "Смит", StringComparison.OrdinalIgnoreCase))
                smithCount++;

            if (rooms[i].roomNumber >= 0 && rooms[i].roomNumber <= 9)
                singleDigitCount++;
        }

        Debug.Log($"Количество жильцов с животными: {petsCount}");
        Debug.Log($"Количество жильцов с именем \"Смит\": {smithCount}");
        Debug.Log($"Количество комнат с однозначными номерами: {singleDigitCount}");
    }

    public void ReverseResidents()
    {
        int left = 0;
        int right = rooms.Length - 1;

        while (left < right)
        {
            SwapResidents(rooms[left], rooms[right]);
            left++;
            right--;
        }

        RefreshAllPanels();
    }

    public void RemoveRoomsDivisibleByThree()
    {
        List<RoomInfo> remainingRooms = new List<RoomInfo>();
        List<RoomPanel> remainingPanels = new List<RoomPanel>();

        for (int i = 0; i < rooms.Length; i++)
        {
            if (rooms[i].roomNumber % 3 == 0)
            {
                if (i < panels.Length && panels[i] != null)
                {
                    Destroy(panels[i].gameObject);
                }
            }
            else
            {
                remainingRooms.Add(rooms[i]);
                if (i < panels.Length)
                {
                    remainingPanels.Add(panels[i]);
                }
            }
        }

        rooms = remainingRooms.ToArray();
        panels = remainingPanels.ToArray();
    }

    public void SwapLastPetResidentWithLowestRoom()
    {
        if (rooms.Length < 2)
            return;

        int lastPetIndex = -1;
        for (int i = rooms.Length - 1; i >= 0; i--)
        {
            if (rooms[i].hasPet)
            {
                lastPetIndex = i;
                break;
            }
        }

        if (lastPetIndex == -1)
            return;

        int minRoomIndex = 0;
        for (int i = 1; i < rooms.Length; i++)
        {
            if (rooms[i].roomNumber < rooms[minRoomIndex].roomNumber)
            {
                minRoomIndex = i;
            }
        }

        if (lastPetIndex != minRoomIndex)
        {
            SwapResidents(rooms[lastPetIndex], rooms[minRoomIndex]);
            RefreshAllPanels();
        }
    }

    private void ResizeRooms(int newCount)
    {
        RoomInfo[] updated = new RoomInfo[newCount];

        for (int i = 0; i < newCount; i++)
        {
            if (i < rooms.Length)
            {
                updated[i] = rooms[i];
            }
            else
            {
                updated[i] = new RoomInfo(i + 1, $"Жилец {i + 1}", false);
            }
        }

        rooms = updated;
        RebuildUI();
    }

    private void SaveInitialState()
    {
        initialRooms = new RoomInfo[rooms.Length];
        for (int i = 0; i < rooms.Length; i++)
        {
            initialRooms[i] = rooms[i].Clone();
        }
    }

    private void RebuildUI()
    {
        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i] != null)
            {
                Destroy(panels[i].gameObject);
            }
        }

        panels = new RoomPanel[rooms.Length];

        for (int i = 0; i < rooms.Length; i++)
        {
            RoomPanel panel = Instantiate(roomPrefab, gridContainer);
            panel.Bind(rooms[i]);
            panels[i] = panel;
        }
    }

    private void RefreshAllPanels()
    {
        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i] != null)
            {
                panels[i].RefreshUI();
            }
        }
    }

    private void SwapResidents(RoomInfo a, RoomInfo b)
    {
        string tempName = a.residentName;
        bool tempPet = a.hasPet;

        a.residentName = b.residentName;
        a.hasPet = b.hasPet;

        b.residentName = tempName;
        b.hasPet = tempPet;
    }
}
