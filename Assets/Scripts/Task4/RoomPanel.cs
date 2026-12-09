using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomPanel : MonoBehaviour
{
    [SerializeField] private TMP_InputField roomNumberInput;
    [SerializeField] private TMP_InputField residentNameInput;
    [SerializeField] private Toggle hasPetToggle;

    private RoomInfo data;

    public RoomInfo Data => data;

    private void Awake()
    {
        roomNumberInput.onEndEdit.AddListener(OnRoomNumberChanged);
        residentNameInput.onEndEdit.AddListener(OnResidentNameChanged);
        hasPetToggle.onValueChanged.AddListener(OnHasPetChanged);
    }

    public void Bind(RoomInfo roomInfo)
    {
        data = roomInfo;
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (data == null)
            return;

        roomNumberInput.SetTextWithoutNotify(data.roomNumber.ToString());
        residentNameInput.SetTextWithoutNotify(data.residentName);
        hasPetToggle.SetIsOnWithoutNotify(data.hasPet);
    }

    private void OnRoomNumberChanged(string value)
    {
        if (data == null)
            return;

        if (int.TryParse(value, out int number))
        {
            data.roomNumber = number;
        }
        else
        {
            roomNumberInput.SetTextWithoutNotify(data.roomNumber.ToString());
        }
    }

    private void OnResidentNameChanged(string value)
    {
        if (data == null)
            return;

        data.residentName = value;
    }

    private void OnHasPetChanged(bool value)
    {
        if (data == null)
            return;

        data.hasPet = value;
    }
}
