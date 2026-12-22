using UnityEngine;

// Bind the matching public method to the Image Target's On Target Found event.
public class PlantScanBridge : MonoBehaviour
{
    private bool opening;

    public void OpenPlant(int id)
    {
        if (opening || id < 1 || id > 5) return;
        opening = true;
        PlantInfoController.OpenPlant(id);
    }

    public void Plant01() => OpenPlant(1);
    public void Plant02() => OpenPlant(2);
    public void Plant03() => OpenPlant(3);
    public void Plant04() => OpenPlant(4);
    public void Plant05() => OpenPlant(5);
}
