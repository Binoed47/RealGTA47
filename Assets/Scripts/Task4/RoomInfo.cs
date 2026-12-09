using System;

[Serializable]
public class RoomInfo
{
    public int roomNumber;
    public string residentName;
    public bool hasPet;

    public RoomInfo(int roomNumber, string residentName, bool hasPet)
    {
        this.roomNumber = roomNumber;
        this.residentName = residentName;
        this.hasPet = hasPet;
    }

    public RoomInfo Clone()
    {
        return new RoomInfo(roomNumber, residentName, hasPet);
    }
}
