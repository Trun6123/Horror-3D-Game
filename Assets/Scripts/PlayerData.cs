using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerData
{
    public Vector3 position { get; set; }
    public string scene { get; set; }
    public bool hasTicket { get; set; }
    public bool hasFlashlight { get; set; }
    public bool playerInteract { get; set; }
    public int currentAmmoInMag {  get; set; }
    public bool hasKeylastdoor { get; set; }
    public bool hasPistol { get; set; }
    public PlayerData(Vector3 position, string scene, bool hasTicket, bool hasFlashlight, bool playerInteract, int currentAmmoInMag, bool hasPistol, bool hasKeylastdoor)
    {
        this.position = position;
        this.scene = scene;
        this.hasTicket = hasTicket;
        this.hasFlashlight = hasFlashlight;
        this.playerInteract = playerInteract;
        this.currentAmmoInMag = currentAmmoInMag;
        this.hasPistol = hasPistol;
        this.hasKeylastdoor = hasKeylastdoor;
    }
}

